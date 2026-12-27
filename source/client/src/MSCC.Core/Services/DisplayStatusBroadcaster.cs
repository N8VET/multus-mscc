using System.Globalization;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;

namespace MSCC.Core.Services;

/// <summary>
/// One live MSCC-AV status sample for the front-panel display.
/// </summary>
public readonly record struct DisplayStatusSnapshot(
    long FrequencyHz,
    string Band,
    string Mode,
    bool IsTransmitting,
    double SMeter,
    int SMeterDbm,
    bool IsConnected);

/// <summary>
/// LAN UDP status broadcaster for the Maximus front panel. Dedicated port 6998.
/// Does not speak the radio USB protocol. Socket failures stay inside this type.
/// </summary>
public sealed class DisplayStatusBroadcaster : IDisposable
{
    public const int DefaultPort = 6998;

    private const int IdentityIntervalMs = 100;
    private const int MeterIntervalMs = 150;
    private const int HeartbeatIntervalMs = 1000;
    private const int TargetRefreshMs = 30_000;

    private readonly object _gate = new();
    private readonly object _sendGate = new();
    private readonly Action<string>? _capture;
    private readonly Func<long>? _clock;
    private readonly Timer? _timer;

    private UdpClient? _udp;
    private IPEndPoint[] _targets = Array.Empty<IPEndPoint>();
    private long _targetsAt = long.MinValue;

    private bool _disposed;
    private bool _haveSnapshot;
    private bool _sent;
    private bool _lastSentConn1;
    private bool _pendingIdentity;
    private bool _pendingMeter;
    private long _lastIdentitySendMs;
    private long _lastMeterSendMs;
    private long _lastAnySendMs;
    private DisplayStatusSnapshot _latest;
    private DisplayStatusSnapshot _lastSent;

    public DisplayStatusBroadcaster()
        : this(null, null, startTimer: true)
    {
    }

    /// <summary>
    /// Test constructor. Opens no socket and starts no timer.
    /// <paramref name="clockMs"/> is monotonic milliseconds. Call <see cref="Tick"/> to run the coalescing timer.
    /// </summary>
    public DisplayStatusBroadcaster(Action<string> capture, Func<long> clockMs)
        : this(capture, clockMs, startTimer: false)
    {
    }

    private DisplayStatusBroadcaster(Action<string>? capture, Func<long>? clockMs, bool startTimer)
    {
        _capture = capture;
        _clock = clockMs;
        if (startTimer)
            _timer = new Timer(OnTimer, null, IdentityIntervalMs, IdentityIntervalMs);
    }

    public static string FormatJson(DisplayStatusSnapshot s)
    {
        string band = NormalizeBand(s.Band);
        string mode = NormalizeMode(s.Mode);
        string sm = FormatS(s.SMeter);
        int tx = s.IsTransmitting ? 1 : 0;
        int conn = s.IsConnected ? 1 : 0;
        string f = s.FrequencyHz.ToString(CultureInfo.InvariantCulture);
        string dbm = s.SMeterDbm.ToString(CultureInfo.InvariantCulture);
        return "{\"src\":\"mscc\",\"f\":" + f
            + ",\"b\":\"" + Escape(band)
            + "\",\"m\":\"" + Escape(mode)
            + "\",\"tx\":" + tx.ToString(CultureInfo.InvariantCulture)
            + ",\"s\":" + sm
            + ",\"dbm\":" + dbm
            + ",\"conn\":" + conn.ToString(CultureInfo.InvariantCulture)
            + "}";
    }

    public void Update(DisplayStatusSnapshot snapshot)
    {
        string? payload = null;
        lock (_gate)
        {
            if (_disposed)
                return;

            _latest = snapshot;
            _haveSnapshot = true;

            if (!snapshot.IsConnected)
            {
                _pendingIdentity = false;
                _pendingMeter = false;
                if (_lastSentConn1)
                    payload = Commit(snapshot);
            }
            else
            {
                bool first = !_sent || !_lastSent.IsConnected;
                if (first)
                    payload = Commit(snapshot);
                else if (IdentityChanged(_lastSent, snapshot))
                {
                    if (Due(_lastIdentitySendMs, IdentityIntervalMs))
                        payload = Commit(snapshot);
                    else
                        _pendingIdentity = true;
                }
                else if (MeterChanged(_lastSent, snapshot))
                {
                    if (Due(_lastMeterSendMs, MeterIntervalMs))
                        payload = Commit(snapshot);
                    else
                        _pendingMeter = true;
                }
            }
        }

        if (payload != null)
            Dispatch(payload);
    }

    /// <summary>Coalescing timer body. Production runs this every 100 ms. Tests call it directly.</summary>
    public void Tick()
    {
        string? payload = null;
        lock (_gate)
        {
            if (_disposed || !_haveSnapshot || !_latest.IsConnected || !_sent)
                return;

            if (_pendingIdentity && Due(_lastIdentitySendMs, IdentityIntervalMs))
                payload = Commit(_latest);
            else if (_pendingMeter && Due(_lastMeterSendMs, MeterIntervalMs))
                payload = Commit(_latest);
            else if (Due(_lastAnySendMs, HeartbeatIntervalMs))
                payload = Commit(_latest);
        }

        if (payload != null)
            Dispatch(payload);
    }

    public void Dispose()
    {
        string? payload = null;
        Timer? timer;
        lock (_gate)
        {
            if (_disposed)
                return;
            _disposed = true;
            _pendingIdentity = false;
            _pendingMeter = false;
            timer = _timer;
            if (_lastSentConn1 && _haveSnapshot)
            {
                var down = _latest with { IsConnected = false };
                payload = Commit(down);
            }
        }

        if (timer != null)
        {
            try { timer.Dispose(); } catch { /* shutdown must not throw */ }
        }

        if (payload != null)
            Dispatch(payload);

        lock (_sendGate)
        {
            try { _udp?.Dispose(); } catch { /* shutdown must not throw */ }
            _udp = null;
        }
    }

    private string Commit(DisplayStatusSnapshot snapshot)
    {
        long now = Now();
        _sent = true;
        _lastSent = snapshot;
        _lastSentConn1 = snapshot.IsConnected;
        _pendingIdentity = false;
        _pendingMeter = false;
        _lastIdentitySendMs = now;
        _lastMeterSendMs = now;
        _lastAnySendMs = now;
        return FormatJson(snapshot);
    }

    private bool Due(long lastMs, int intervalMs) => Now() - lastMs >= intervalMs;

    private long Now() => _clock?.Invoke() ?? Environment.TickCount64;

    private void OnTimer(object? state)
    {
        try { Tick(); }
        catch { /* a timer fault must not tear down the process */ }
    }

    private void Dispatch(string json)
    {
        try
        {
            if (_capture != null)
            {
                _capture(json);
                return;
            }

            byte[] payload = Encoding.UTF8.GetBytes(json);
            lock (_sendGate)
            {
                if (!EnsureUdp())
                    return;
                EnsureTargets(Now());
                foreach (IPEndPoint ep in _targets)
                {
                    try { _udp!.Send(payload, ep); }
                    catch { /* one bad NIC does not stop the others */ }
                }
            }
        }
        catch { /* never throw into MSCC-AV */ }
    }

    private bool EnsureUdp()
    {
        if (_udp != null)
            return true;
        try
        {
            var udp = new UdpClient { EnableBroadcast = true };
            _udp = udp;
            return true;
        }
        catch
        {
            return false;
        }
    }

    private void EnsureTargets(long now)
    {
        if (_targets.Length > 0 && _targetsAt != long.MinValue && now - _targetsAt < TargetRefreshMs)
            return;

        _targetsAt = now;
        try
        {
            IPEndPoint[] found = CollectBroadcasts();
            _targets = found.Length > 0
                ? found
                : new[] { new IPEndPoint(IPAddress.Broadcast, DefaultPort) };
        }
        catch
        {
            if (_targets.Length == 0)
                _targets = new[] { new IPEndPoint(IPAddress.Broadcast, DefaultPort) };
        }
    }

    private static IPEndPoint[] CollectBroadcasts()
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var list = new List<IPEndPoint>();
        foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (ni.OperationalStatus != OperationalStatus.Up)
                continue;
            if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                continue;

            IPInterfaceProperties props;
            try { props = ni.GetIPProperties(); }
            catch { continue; }

            foreach (UnicastIPAddressInformation ua in props.UnicastAddresses)
            {
                if (ua.Address.AddressFamily != AddressFamily.InterNetwork)
                    continue;
                if (IPAddress.IsLoopback(ua.Address))
                    continue;

                byte[] ip = ua.Address.GetAddressBytes();
                if (SkipInterface(ip))
                    continue;

                byte[] mask = ua.IPv4Mask?.GetAddressBytes() ?? Array.Empty<byte>();
                if (mask.Length != 4)
                    continue;

                var bc = new byte[4];
                for (int i = 0; i < 4; i++)
                    bc[i] = (byte)((ip[i] & mask[i]) | (~mask[i] & 0xFF));

                string key = bc[0].ToString(CultureInfo.InvariantCulture) + "."
                    + bc[1].ToString(CultureInfo.InvariantCulture) + "."
                    + bc[2].ToString(CultureInfo.InvariantCulture) + "."
                    + bc[3].ToString(CultureInfo.InvariantCulture);
                if (!seen.Add(key))
                    continue;

                list.Add(new IPEndPoint(new IPAddress(bc), DefaultPort));
            }
        }

        return list.ToArray();
    }

    /// <summary>Skip link-local and the CGNAT range so a datagram stays on local LAN subnets.</summary>
    private static bool SkipInterface(byte[] ip)
    {
        if (ip.Length != 4)
            return true;
        if (ip[0] == 169 && ip[1] == 254)
            return true;
        if (ip[0] == 100 && (ip[1] & 0xC0) == 0x40)
            return true;
        return false;
    }

    private static bool IdentityChanged(DisplayStatusSnapshot previous, DisplayStatusSnapshot next)
        => previous.FrequencyHz != next.FrequencyHz
           || previous.IsTransmitting != next.IsTransmitting
           || !string.Equals(NormalizeBand(previous.Band), NormalizeBand(next.Band), StringComparison.Ordinal)
           || !string.Equals(NormalizeMode(previous.Mode), NormalizeMode(next.Mode), StringComparison.Ordinal);

    private static bool MeterChanged(DisplayStatusSnapshot previous, DisplayStatusSnapshot next)
        => previous.SMeterDbm != next.SMeterDbm
           || !string.Equals(FormatS(previous.SMeter), FormatS(next.SMeter), StringComparison.Ordinal);

    private static string NormalizeBand(string? band)
    {
        if (string.IsNullOrWhiteSpace(band))
            return "";
        string trimmed = band.Trim();
        return trimmed == "\u2014" ? "" : trimmed;
    }

    private static string NormalizeMode(string? mode)
    {
        if (string.IsNullOrWhiteSpace(mode))
            return "";
        string trimmed = mode.Trim();
        return trimmed == "\u2014" ? "" : trimmed.ToUpperInvariant();
    }

    private static string FormatS(double smeter)
    {
        if (double.IsNaN(smeter) || double.IsInfinity(smeter))
            smeter = 0;
        double clamped = Math.Clamp(smeter, 0.0, 15.0);
        return clamped.ToString("0.0", CultureInfo.InvariantCulture);
    }

    private static string Escape(string value)
    {
        if (value.IndexOf('\\') < 0 && value.IndexOf('"') < 0)
            return value;
        var sb = new StringBuilder(value.Length + 4);
        foreach (char c in value)
        {
            if (c == '\\' || c == '"')
                sb.Append('\\');
            sb.Append(c);
        }
        return sb.ToString();
    }
}
