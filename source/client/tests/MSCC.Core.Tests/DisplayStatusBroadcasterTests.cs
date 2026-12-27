using System.Globalization;
using MSCC.Core.Services;
using Xunit;

namespace MSCC.Core.Tests;

public class DisplayStatusBroadcasterTests
{
    [Fact]
    public void FormatJson_matches_the_display_line_and_uses_an_invariant_decimal()
    {
        var culture = CultureInfo.CurrentCulture;
        var ui = CultureInfo.CurrentUICulture;
        try
        {
            var german = CultureInfo.GetCultureInfo("de-DE");
            CultureInfo.CurrentCulture = german;
            CultureInfo.CurrentUICulture = german;

            var sample = new DisplayStatusSnapshot(14074000, "20m", "DIGU", false, 7.2, -84, true);
            Assert.Equal(
                "{\"src\":\"mscc\",\"f\":14074000,\"b\":\"20m\",\"m\":\"DIGU\",\"tx\":0,\"s\":7.2,\"dbm\":-84,\"conn\":1}",
                DisplayStatusBroadcaster.FormatJson(sample));
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = ui;
        }
    }

    [Fact]
    public void FormatJson_normalizes_blank_and_em_dash_clamps_s_and_escapes()
    {
        var blank = new DisplayStatusSnapshot(0, " \u2014 ", null!, true, -2, -130, false);
        Assert.Equal(
            "{\"src\":\"mscc\",\"f\":0,\"b\":\"\",\"m\":\"\",\"tx\":1,\"s\":0.0,\"dbm\":-130,\"conn\":0}",
            DisplayStatusBroadcaster.FormatJson(blank));

        var high = new DisplayStatusSnapshot(137500, " 2200m ", " cw ", false, 15.04, -40, true);
        Assert.Equal(
            "{\"src\":\"mscc\",\"f\":137500,\"b\":\"2200m\",\"m\":\"CW\",\"tx\":0,\"s\":15.0,\"dbm\":-40,\"conn\":1}",
            DisplayStatusBroadcaster.FormatJson(high));

        var escaped = new DisplayStatusSnapshot(1, "a\"b\\c", "USB", false, 0, 0, true);
        Assert.Equal(
            "{\"src\":\"mscc\",\"f\":1,\"b\":\"a\\\"b\\\\c\",\"m\":\"USB\",\"tx\":0,\"s\":0.0,\"dbm\":0,\"conn\":1}",
            DisplayStatusBroadcaster.FormatJson(escaped));
    }

    [Fact]
    public void Coalesce_sends_first_holds_spam_flushes_latest_then_one_disconnect()
    {
        long now = 0;
        var sent = new List<string>();
        using var broadcaster = new DisplayStatusBroadcaster(sent.Add, () => now);

        var tuned = new DisplayStatusSnapshot(14074000, "20m", "DIGU", false, 7.2, -84, true);
        broadcaster.Update(tuned);
        Assert.Equal(
            new[] { "{\"src\":\"mscc\",\"f\":14074000,\"b\":\"20m\",\"m\":\"DIGU\",\"tx\":0,\"s\":7.2,\"dbm\":-84,\"conn\":1}" },
            sent);

        now = 40;
        broadcaster.Update(tuned with { FrequencyHz = 14074100 });
        broadcaster.Tick();
        Assert.Single(sent);

        now = 99;
        broadcaster.Update(tuned with { FrequencyHz = 14075000 });
        broadcaster.Tick();
        Assert.Single(sent);

        now = 100;
        broadcaster.Tick();
        Assert.Equal(2, sent.Count);
        Assert.Equal(
            "{\"src\":\"mscc\",\"f\":14075000,\"b\":\"20m\",\"m\":\"DIGU\",\"tx\":0,\"s\":7.2,\"dbm\":-84,\"conn\":1}",
            sent[1]);

        now = 200;
        broadcaster.Update(tuned with { FrequencyHz = 14076000 });
        Assert.Equal(3, sent.Count);
        Assert.Contains("\"f\":14076000", sent[2], StringComparison.Ordinal);

        now = 210;
        broadcaster.Update(tuned with { FrequencyHz = 14076000, IsConnected = false });
        Assert.Equal(4, sent.Count);
        Assert.Equal(
            "{\"src\":\"mscc\",\"f\":14076000,\"b\":\"20m\",\"m\":\"DIGU\",\"tx\":0,\"s\":7.2,\"dbm\":-84,\"conn\":0}",
            sent[3]);

        now = 5000;
        broadcaster.Update(tuned with { FrequencyHz = 1, IsConnected = false });
        broadcaster.Tick();
        Assert.Equal(4, sent.Count);
    }

    [Fact]
    public void Meter_is_limited_to_150ms_and_heartbeat_is_1000ms()
    {
        long now = 0;
        var sent = new List<string>();
        using var broadcaster = new DisplayStatusBroadcaster(sent.Add, () => now);

        var sample = new DisplayStatusSnapshot(1000000, "160m", "CW", false, 1.0, -121, true);
        broadcaster.Update(sample);
        Assert.Single(sent);

        now = 149;
        broadcaster.Update(sample with { SMeter = 4.0, SMeterDbm = -100 });
        broadcaster.Tick();
        Assert.Single(sent);

        now = 150;
        broadcaster.Tick();
        Assert.Equal(
            "{\"src\":\"mscc\",\"f\":1000000,\"b\":\"160m\",\"m\":\"CW\",\"tx\":0,\"s\":4.0,\"dbm\":-100,\"conn\":1}",
            sent[1]);

        now = 1149;
        broadcaster.Tick();
        Assert.Equal(2, sent.Count);

        now = 1150;
        broadcaster.Tick();
        Assert.Equal(3, sent.Count);
        Assert.Contains("\"s\":4.0", sent[2], StringComparison.Ordinal);
    }

    [Fact]
    public void Idle_while_disconnected_sends_nothing_and_dispose_sends_one_conn0()
    {
        long now = 0;
        var sent = new List<string>();
        var broadcaster = new DisplayStatusBroadcaster(sent.Add, () => now);

        broadcaster.Update(new DisplayStatusSnapshot(0, "\u2014", "\u2014", false, 9, -73, false));
        broadcaster.Tick();
        Assert.Empty(sent);

        broadcaster.Update(new DisplayStatusSnapshot(7000000, "40m", "USB", true, 3, -100, true));
        Assert.Contains("\"conn\":1", sent[0], StringComparison.Ordinal);
        Assert.Contains("\"tx\":1", sent[0], StringComparison.Ordinal);

        broadcaster.Dispose();
        Assert.Equal(2, sent.Count);
        Assert.Contains("\"conn\":0", sent[1], StringComparison.Ordinal);
        Assert.Contains("\"tx\":1", sent[1], StringComparison.Ordinal);

        broadcaster.Dispose();
        Assert.Equal(2, sent.Count);
    }

    [Fact]
    public void Dispose_after_disconnect_does_not_send_a_second_conn0()
    {
        long now = 0;
        var sent = new List<string>();
        var broadcaster = new DisplayStatusBroadcaster(sent.Add, () => now);
        var up = new DisplayStatusSnapshot(3500000, "80m", "LSB", false, 2, -110, true);
        broadcaster.Update(up);
        broadcaster.Update(up with { IsConnected = false });
        Assert.Equal(2, sent.Count);
        Assert.Contains("\"conn\":0", sent[1], StringComparison.Ordinal);

        broadcaster.Dispose();
        Assert.Equal(2, sent.Count);
    }
}
