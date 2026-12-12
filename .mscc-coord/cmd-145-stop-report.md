# cmd-145 stop report — Ubuntu servers keep-I/Q-open

Host: stew-HP-Notebook. Repo: `/home/stew/Documents/GitHub/multus-mscc`. Date: 2026-12-12.

**STOP at step 5, the build.** The commanded script did not run. Steps 0 through 4 are done. The step 5 static audit is done. The deb was not built, not installed, and not copied. The six source edits are uncommitted, as this brief requires on a stop. No server is running.

## What failed

From the repo root, the step 5 command was:

```
source/servers-linux/build/build-servers-deb.sh
```

Exact output:

```
--: line 1: source/servers-linux/build/build-servers-deb.sh: Permission denied
EXIT:126
```

`ls -l` shows `-rw-r--r--` on `source/servers-linux/build/build-servers-deb.sh`, `source/servers-linux/build/build-portaudio-deb.sh`, and `source/servers-linux/packaging/mscc/build-deb.sh`. `git ls-files -s` shows mode `100644` for all three. `core.filemode` is `true`. No mode was changed. The build script was not edited. Nothing was apt-installed. `bash` was not used as a substitute, and `build-portaudio-deb.sh` was not chmod'd.

## Servers right now

Stopped. No `ms-sdr`, `sdrcore-recv`, or `sdrcore-trans` process was running at step 0, and none was started. `pgrep -a 'ms-sdr|sdrcore|MSCC.Avalonia|MSCC-AV'` prints nothing. The radio is plugged in (`lsusb` shows `16c0:05dc`, and `arecord -l` lists card `IQ [Multus IQ]`). Servers were not started because the build never ran.

## git status --short

```
 M source/servers-linux/packaging/mscc/packaging/DEBIAN/control
 M source/servers-linux/recv/sources/extern.h
 M source/servers-linux/recv/sources/main.c
 M source/servers-linux/trans/sources/extern.h
 M source/servers-linux/trans/sources/main.c
 M source/servers-linux/trans/sources/udp_thread.c
```

## git diff --stat

```
 .../packaging/mscc/packaging/DEBIAN/control        |   2 +-
 source/servers-linux/recv/sources/extern.h         |   2 +-
 source/servers-linux/recv/sources/main.c           | 544 +++++++++----------
 source/servers-linux/trans/sources/extern.h        |   2 +-
 source/servers-linux/trans/sources/main.c          | 590 +++++++++------------
 source/servers-linux/trans/sources/udp_thread.c    |  11 +-
 6 files changed, 501 insertions(+), 650 deletions(-)
```

Those six files are the only edits. They are not committed.

## Steps done

### Step 0

`git remote -v`: `https://github.com/N8VET/multus-mscc.git` (fetch and push).

`git log -1 --format=%s`:

```
cmd-145: brief - port keep-I/Q-open audio switch fix to servers-linux
```

`git rev-parse HEAD~1`:

```
24ccc280101ad07970a23a27f14966f4141ff134
```

`git log --oneline -5` at the start of this order:

```
483e8ed cmd-145: brief - port keep-I/Q-open audio switch fix to servers-linux
24ccc28 cmd-144: report
df5b62b cmd-144: keep I/Q streams open across audio switches (recv 3.161, trans 3.168, mscc 1.0.117)
ece2bc3 cmd-144: stop report
0ae4a41 cmd-144: brief
```

`git status -sb` was `## main...origin/main [ahead 1]`. `git rev-list --left-right --count origin/main...HEAD` printed `0	1`. `git status --short` was empty. `git cat-file -t df5b62b` printed `commit`. The required files and `releases/_old/` exist.

Versions before the edits: control `Version: 1.0.117`, recv `VERSION_MINOR 158`, trans `VERSION_MINOR 164`, ms-sdr `VERSION_MINOR 217`.

Tools present: gcc 15.2.0, g++ 15.2.0, GNU Make 4.4.1, dpkg-deb 1.23.7 (amd64), readelf 2.46, pkexec 127, python3 3.14.4, pkg-config 2.5.1. `uname -m` printed `x86_64`. `libpulse-dev`, `libasound2-dev`, and `libusb-1.0-0-dev` are installed. `echo $XDG_SESSION_TYPE $WAYLAND_DISPLAY` printed `wayland wayland-0`.

`pgrep -a 'MSCC.Avalonia|MSCC-AV'` printed nothing. `ps -o pid,etime,cmd -C ms-sdr,sdrcore-recv,sdrcore-trans` printed only the header.

`dpkg-query` before any install:

```
mscc 1.0.117 amd64 install ok installed
mscc-av 1.8.0-5 amd64 install ok installed
mscc-avalonia 1.8.0-3 amd64 deinstall ok config-files
```

`strings` on the installed binaries: `@MSCC-VERSION sdrcore-recv 3.158`, `@MSCC-VERSION sdrcore-trans 3.164`, `MSCC-VERSION ms-sdr 3.217`.

`~/.local/mscc/*.ini`, `~/.config/MSCC`, and `~/.config/MSCC-AV` were listed read-only and were not changed by this order (the build never ran, and nothing was written under those paths).

### Step 1

Recorded sites, before the patch. recv `main.c`: `sdrAudioCallback` prototype 103, definition 405; `gNumNoInputs` 119; `g_split_streams` 131; `stream_out` 132; `digi_ring_reset` 156; `sdrIqOnlyCallback` 430; `sdrPlayOnlyCallback` 449; `manage_stream_close_all` 506; `manage_stream_locked` 535 with `static int started` at 538; full-duplex branch 711-750; `Sleep(80)` 776; startup log `Opening FULL-DUPLEX stream` 1219; shutdown `manage_stream_close_all()` 1250.

trans `main.c`: `g_split_streams` 148; `stream_mic` 149; `mic_ring_reset` 172; `mic_ring_begin_block` 191; `sdrAudioCallback` 440; `sdrMicOnlyCallback` 486; `sdrIqPlayOnlyCallback` 512; `manage_stream_close_all` 545; `open_start_stream_once` 569; `manage_stream_locked` 872 with `static int stream_running` at 875; `Sleep(80)` 933; startup output-only and operator-mic block 1290-1343; shutdown `Pa_CloseStream(stream)` 1359.

trans `udp_thread.c`: Digital fallback `manage_stream(1, -1, 2)` at 588 (open log 578-588); Remote case `manage_stream` calls 647-650; `CMD_SET_MAIN_MODE` Digital branch 1462-1492, R-DIGITAL voice `manage_stream` at 1482.

Outside `main.c`, after leaving out comment lines and the unbuilt `sdrcore-trans.c`, the only users of the `stream` variable are `recv/sources/cw_carrier_rx.c` and `trans/sources/cw_carrier.c` (`Pa_IsStreamActive`, `Pa_StopStream`, `Pa_StartStream`). No other user of `stream`, `stream_out`, or `stream_mic` was found. trans `Makefile` builds `cw_carrier.c` and does not build `sdrcore-trans.c`.

`git apply --check -v` on all three patches exited 0. recv `main.c`: hunks at offsets 3, 3, 3, and 6. trans `main.c`: hunk at offset 3. trans `udp_thread.c`: hunks at offsets 3, 3, and 4.

### Steps 2, 3, and 4

Each `git apply -v` printed `Applied patch ... cleanly.` and exited 0:

- `source/servers-linux/recv/sources/main.c`
- `source/servers-linux/trans/sources/main.c`
- `source/servers-linux/trans/sources/udp_thread.c`

recv `extern.h`: `VERSION_MINOR` is now 161, and the named 3.161 comment is first in that line, before `3.158 (2026-11-30)`. trans `extern.h`: `VERSION_MINOR` is now 168, and the named 3.168 comment is first in that line, before `3.164 (2026-11-30)`. `VERSION_MAJOR` was not changed. Control `Version:` is now `1.0.118`. No other line of those three files was edited.

### Step 5 static audit (done before the build command)

`git status --short` listed exactly the six files above. `git diff --stat` is the block above (501 insertions, 650 deletions).

recv `main.c`: `Pa_OpenStream(&stream,` is one hit, line 550, inside `iq_open_locked` (line 513). `Pa_CloseStream(stream)` is lines 506 (`manage_stream_close_all`), 529 and 563 (both inside `iq_open_locked`). `sdrAudioCallback` and `Sleep(80)` show nothing.

trans `main.c`: `Pa_OpenStream(&stream,` is one hit, line 576, inside `iq_open_locked` (line 543). `Pa_CloseStream(stream)` is lines 536 (`manage_stream_close_all`), 558 and 590 (both inside `iq_open_locked`). `sdrAudioCallback` and `Sleep(80)` show nothing.

`git diff -U0` added lines matching `retry` or `fallback` are only:

```
+                        "[%d] manage_stream. dual: mic retry OK rate=%.0f\n",
+                    "[%d] manage_stream. retry open with 2 channels\n", line_number++);
```

## Not done

Steps 5 build onward: no deb, no code commit, no `mscc stop` or `mscc start`, no `pkexec apt install`, no log check, no move into `releases/`. `~/mscc` was not written. `~/.config` and `~/.local/mscc` were only read. No MSCC-AV launch, no Connect, no client test, no command sent to the servers. No pull, merge, rebase, or push. `servers-rpi` and `servers-windows` were not edited. The client was not edited. No PipeWire, PulseAudio, ALSA, or systemd change. No new protocol command. `Avalonia.aip` was not in `git status`. No `kill`, `pkill`, or `systemctl` on any MSCC process.
