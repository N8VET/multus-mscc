# cmd-151 report — MSCC-AV UDP 6998 live display status broadcaster

Date: 2026-12-26. Windows, Shack. No push. No MSCC process was started. Never Connect.

Commit subject: `cmd-151: MSCC-AV UDP 6998 live display status broadcaster`. This report is in that commit.

## Pre-check

Passed.

- Branch `main`. `git status --short` empty.
- HEAD `36f3e6f6fcb724a36e903f98b08a82df349fb3ff` — `coord: cmd-151 MSCC-AV UDP 6998 live display status broadcaster`
- HEAD~1 `85b18eff53c83a9d27f38019e6bd17cffbd09c52` — `cmd-150: Maximus Major 9, CW pitch 400/600/700/800, and CW click-to-tune (Windows ms-sdr 3.222, recv 3.162)`
- `Get-Process` for `MSCC-AV`, `MSCC-Remote`, `ms-sdr-MKII`, `mscc-recv`, `Mscc-trans` printed nothing before publish and again before deploy. Nothing was killed. The same check printed nothing after deploy.

## Files created

- `source/client/src/MSCC.Core/Services/DisplayStatusBroadcaster.cs` — `MSCC.Core.Services.DisplayStatusBroadcaster`, port `6998`
- `source/client/tests/MSCC.Core.Tests/DisplayStatusBroadcasterTests.cs` — JSON and coalescing tests
- `source/client/tests/MSCC.Core.Tests/MSCC.Core.Tests.csproj` — there was no test project under `source/client/tests/`. This project exists so the named test file compiles. It references `MSCC.Core` only.

## Files modified

- `source/client/src/MSCC.Avalonia/ViewModels/MainViewModel.cs` — owns one broadcaster, pushes a snapshot when frequency, mode, VFO A band, band text, PTT, TUN, server/CAT TX, S-meter, or connect changes, and disposes it from `Dispose()`
- `source/client/MSCC.Avalonia.sln` — adds `MSCC.Core.Tests` so `dotnet test` on the solution runs the new tests

No server, firmware, protocol, version, or kit file was edited. App version stays `1.8.0`. Kit stays `R12-13-0`. User-facing text was not changed.

## Display packet

UDP port `6998`. One flat UTF-8 JSON line, invariant decimal, no nested objects:

```json
{"src":"mscc","f":14074000,"b":"20m","m":"DIGU","tx":0,"s":7.2,"dbm":-84,"conn":1}
```

- `f` is the tuned VFO frequency in Hz
- `b` is trimmed band text, or empty when the band is blank or an em dash. VFO A band is used when it has text, otherwise `BandText`
- `m` is trimmed mode text in uppercase, or empty when the mode is blank or an em dash
- `tx` is `1` when PTT, TUN, or server/CAT TX is on (`PttOn || TuneMode || TxSetByServer`, the same three flags `SwrFaultPolicy.ShowFace` takes), else `0`
- `s` is the S-meter formatted `0.0` and clamped from `0.0` to `15.0`
- `dbm` is the whole-dBm S-meter value
- `conn` is `1` while MSCC-AV is connected, else `0`

While disconnected, idle packets are not sent. A true-to-false connect transition sends one `conn` `0` packet immediately. `Dispose()` sends that same final packet when the last packet still had `conn` `1`. While connected, a frequency, band, mode, or TX change is sent immediately and at most once every 100 ms; a change inside that window is kept and flushed on the 100 ms tick. S-meter-only changes go out at most once every 150 ms. A heartbeat goes out every 1000 ms. The UI thread only updates the snapshot. A 100 ms timer performs the timed sends. Socket errors are caught inside the broadcaster.

Broadcast uses one UDP client with broadcast enabled. Directed IPv4 subnet broadcasts are computed for operational, non-loopback IPv4 interfaces, deduplicated, and refreshed every 30 seconds. Link-local and the CGNAT range are skipped. If no LAN subnet broadcast is found, the client falls back to the limited broadcast address. This does not add a radio USB command and does not change HDSDR or Quisk paths.

## Tests

From `source\client`: `dotnet test MSCC.Avalonia.sln` exit `0`.

`Passed: 6, Failed: 0, Skipped: 0, Total: 6`.

The six tests check the example JSON line under a comma decimal culture, em-dash and blank normalization, clamped `s`, `tx`/`conn` as `0`/`1`, quote escaping, immediate send on the first connected update, suppression inside 100 ms, flush of the latest frequency when the window elapses, one `conn` `0` on disconnect, no further idle packets, the 150 ms meter limit, the 1000 ms heartbeat, and one `conn` `0` from `Dispose()` with no second packet after a disconnect. The tests use an in-memory capture and a fake clock. They do not open a socket.

`dotnet build src\MSCC.Avalonia\MSCC.Avalonia.csproj -c Release` exit `0`. Warnings were the existing Core nullability warnings and `MainViewModel._suppressAlcCommand` (CS0414). No warning in `DisplayStatusBroadcaster.cs`.

## Publish and deploy

Processes were not running.

`powershell -ExecutionPolicy Bypass -File build\publish-win-x64.ps1` exit `0`.

Processes were not running.

`powershell -ExecutionPolicy Bypass -File build\deploy-to-working-folder.ps1 -NoShortcut` exit `0`.

- Files copied: 320
- Files removed: 0
- Shortcut: skipped
- Kit: `R12-13-0`
- GUI: `1.8.0`
- Target: `C:\mscc-av`

`C:\mscc-av\MSCC-AV.exe` was `2026-12-21 16:46:11`. After deploy it is `2026-12-26 19:12:02`, size `222720`, SHA-256 `D166F80F8E1F308319BD11B4DE5263F2EFE2F2C490BEA97AB93500D9F37C2DE6`. That hash matches `source\client\publish\win-x64-sc\MSCC-AV.exe`.

`C:\mscc-av\MSCC.Core.dll` is `2026-12-26 19:10:54`, size `195072`, SHA-256 `C1E25AA1A6C6569A8E965E914C325BF3B4AB00149B1AE01E5708D15FF0215AD2`, matching the self-contained publish.

MSCC-AV was not started. `Avalonia.aip` was not compiled. Stew compiles that installer.

Not committed: `bin/`, `obj/`, `publish/`, or any `.exe`, `.dll`, kit, or installer.
