# cmd-143 stop report — Pi arm64 MSCC-AV kit

**STOP.** Step 5 failed. `mscc start` did not leave the three servers running. This order stopped there. No retry.

**Servers right now: stopped.** Checked 2026-12-12T10:10:39-05:00. `pgrep -a 'ms-sdr|sdrcore|MSCC.Avalonia|MSCC-AV'` printed nothing. `ps -o pid,etime,cmd -C ms-sdr,sdrcore-recv,sdrcore-trans` printed a header and no processes.

Host: Raspberry Pi, user `pi`. Repo: `/home/pi/src/multus-mscc`. Date: 2026-12-12.

The client package **is installed**: `mscc-av` 1.8.0-5 arm64. `mscc` 1.0.116 arm64 is still installed. `mscc-avalonia` is `deinstall ok config-files` (rc). The new deb was **not** copied to `releases/pi-arm64/`. `releases/pi-arm64/mscc-avalonia_1.8.0-3_arm64.deb` was **not** moved.

No launch of MSCC-AV. No Connect. No radio session. No pull, no merge, no rebase, no push. No `.deb` committed. `~/.config` was only read. The servers deb was not rebuilt. No server code was edited. `kit-versions.md` and the release docs were not edited. No code was edited. `Avalonia.aip` was not in `git status` and was not touched. No `Avalonia.aip.bak-*` file is in the tree. No `kill`, no `pkill`, and no `systemctl` start, stop, enable, or disable of any MSCC process. The only `systemctl` commands were the read-only `is-enabled` and `status` queries in steps 0 and 4. `mscc-station` and other trees under `~/src` were not touched.

## What failed

Step 5. `mscc start` exited 0 and printed warnings that `sdrcore-recv` and `sdrcore-trans` may have exited. It reported `ms-sdr` started as pid 7248. The following `mscc status` showed `sdrcore-recv` stopped, `sdrcore-trans` stopped, and `ms-sdr` running (pid 7248) in the first block, then `ms-sdr: stopped` in the Servers block. `pgrep` then printed nothing. The three servers were down.

Not retried. Not killed.

Last 10 lines of `/home/pi/mscc/logs/sdrcore-recv.stdout` (7758 lines in the file):

```
ALSA lib pcm.c:2722:(snd_pcm_open_noupdate) Unknown PCM cards.pcm.modem
ALSA lib pcm.c:2722:(snd_pcm_open_noupdate) Unknown PCM cards.pcm.phoneline
ALSA lib pcm.c:2722:(snd_pcm_open_noupdate) Unknown PCM cards.pcm.phoneline
ALSA lib pcm_direct.c:1257:(snd1_pcm_direct_initialize_slave) requested or auto-format is not available
ALSA lib pcm_dmix.c:1012:(snd_pcm_dmix_open) unable to initialize slave
Expression 'paInvalidSampleRate' failed in '/home/pi/src/multus-mscc/source/servers-linux/portaudio/src/hostapi/alsa/pa_linux_alsa.c', line: 2106
Expression 'PaAlsaStreamComponent_InitialConfigure( &self->capture, inParams, self->primeBuffers, hwParamsCapture, &approximateSampleRate )' failed in '/home/pi/src/multus-mscc/source/servers-linux/portaudio/src/hostapi/alsa/pa_linux_alsa.c', line: 2778
Expression 'PaAlsaStream_Configure( stream, inputParameters, outputParameters, sampleRate, framesPerBuffer, &inputLatency, &outputLatency, &hostBufferSizeMode )' failed in '/home/pi/src/multus-mscc/source/servers-linux/portaudio/src/hostapi/alsa/pa_linux_alsa.c', line: 2917
[MessageBox] SDRcore-recv: SDRcore-recv initialization FAILED.  Send logs to Multus SDR, LLC
[0] Open_log_file -> Finished: /home/pi/.local/mscc/sdrcore-recv.log
```

Last 10 lines of `/home/pi/mscc/logs/sdrcore-trans.stdout` (7705 lines in the file):

```
ALSA lib pcm_direct.c:1257:(snd1_pcm_direct_initialize_slave) requested or auto-format is not available
ALSA lib pcm_dmix.c:1012:(snd_pcm_dmix_open) unable to initialize slave
[MessageBox] SDRcore-trans: THE TRANSCEIVER I/Q AUDIO DEVICE HAS NOT BEEN FOUND.
Is the Transceiver Powered ON?
Is the Multus sound device visible to PortAudio/ALSA?
Then restart MSCC

[MessageBox] SDRcore-trans: SDRcore-trans initialization FAILED.  Send logs to Multus SDR, LLC
Open_log_file
[0] Open_log_file. Finished: /home/pi/.local/mscc/sdrcore-trans.log
```

Last 10 lines of `/home/pi/mscc/logs/ms-sdr.stdout` (23 lines in the file). These lines do not name an error:

```
[0] Open_log_file. Finished -> /home/pi/.local/mscc/ms-sdr.log
[0] Open_log_file. Finished -> /home/pi/.local/mscc/ms-sdr.log
[0] Open_log_file. Finished -> /home/pi/.local/mscc/ms-sdr.log
[0] Open_log_file. Finished -> /home/pi/.local/mscc/ms-sdr.log
[0] Open_log_file. Finished -> /home/pi/.local/mscc/ms-sdr.log
[0] Open_log_file. Finished -> /home/pi/.local/mscc/ms-sdr.log
[0] Open_log_file. Finished -> /home/pi/.local/mscc/ms-sdr.log
[0] Open_log_file. Finished -> /home/pi/.local/mscc/ms-sdr.log
[0] Open_log_file. Finished -> /home/pi/.local/mscc/ms-sdr.log
[0] Open_log_file. Finished -> /home/pi/.local/mscc/ms-sdr.log
```

Earlier in that same 23-line file, before those last 10 lines, ms-sdr had printed twice:

```
[ms-sdr] Kenwood CAT PTY ready: /home/pi/ms-sdr-cat -> /dev/pts/0
[ms-sdr] Point digital apps at: /home/pi/ms-sdr-cat
```

`~/sdrcore-recv.log`, `~/sdrcore-trans.log`, and `~/ms-sdr.log` do not exist. The stdout lines point at `/home/pi/.local/mscc/sdrcore-recv.log` and `/home/pi/.local/mscc/sdrcore-trans.log`. Those files were not opened for this report.

The step 3 `mscc status`, while the three servers were still running, already had the same three WARNs that step 5 printed again: `mscc 1.0.116: newer available (1.0.119+zero1 in R12-11-0)`, no PortAudio name containing Proficio/Multus, and Proficio control USB not seen. Those three WARNs were present before the install.

## Steps done and not done

Done: step 0, step 1, step 2, step 3, step 4, step 5 (start failed; stopped).

Not done: step 6 and step 7. The printable test checklist was not reached. Do not launch MSCC-AV against this stopped server set as the cmd-143 test.

## Pre-check (step 0)

`git remote -v`: `https://github.com/N8VET/multus-mscc.git` (fetch and push).

`git log -1 --format=%s`:

```
cmd-143 brief: Pi arm64 MSCC-AV kit (mscc-av 1.8.0-5)
```

`git rev-parse HEAD~1`:

```
fe1c3731b8d84491a934a4447a06839a7ea089bf
```

`git log --oneline -4`:

```
5069457 cmd-143 brief: Pi arm64 MSCC-AV kit (mscc-av 1.8.0-5)
fe1c373 cmd-142: report
40dd2a4 cmd-142: mscc-av deb revision 1.8.0-5
4bd0587 cmd-142 brief: amd64 deb 1.8.0-5 + Pi arm64 MSCC-AV kit
```

`git status -sb`: `## main...origin/main [ahead 1]`. `git status --short` was empty. HEAD was `5069457dc987f095782c689ef9a699cad4f8ca9e`.

These existed: `.mscc-coord/cmd-142-report.md`, `.mscc-coord/cmd-139-report.md`, `.mscc-coord/cmd-133-report.md`, this brief, `source/client/build/build-mscc-av-deb.ps1`, `source/client/packaging/mscc-av/DEBIAN/control`, `source/client/packaging/mscc-av/usr/share/mscc-av/bin/mscc-av-remote-audio.sh`, `releases/pi-arm64/mscc_1.0.116_arm64.deb`, `releases/pi-arm64/mscc-avalonia_1.8.0-3_arm64.deb`, and the folder `releases/_old/`.

`grep -E '^(Package|Version|Architecture|Replaces|Conflicts|Provides):' source/client/packaging/mscc-av/DEBIAN/control`:

```
Package: mscc-av
Version: 1.8.0-5
Architecture: arm64
Conflicts: mscc-avalonia
Replaces: mscc-avalonia
Provides: mscc-avalonia
```

`source/servers-rpi/mscc-deb/packaging/DEBIAN/control` line 2: `Version: 1.0.116`. `source/servers-rpi/ms-sdr-linux/source/version.h` line 11: `#define VERSION_MINOR 227`. `source/client/src/MSCC.Avalonia/MSCC.Avalonia.csproj` line 8: `<Version>1.8.0</Version>`. Line 4: `<TargetFramework>net9.0</TargetFramework>`.

Environment exports, set in the shell used for the order:

```
export DOTNET_ROOT=$HOME/.dotnet
export PATH=$HOME/.dotnet:$HOME/.local/bin:$PATH
export DOTNET_CLI_TELEMETRY_OPTOUT=1
```

`DOTNET_ROOT` was `/home/pi/.dotnet`. `dotnet --list-sdks` printed `9.0.318 [/home/pi/.dotnet/sdk]`. `pwsh -NoProfile -Command '1+1'` printed `2`. `dpkg-deb` is `/usr/bin/dpkg-deb`, `readelf` is `/usr/bin/readelf`, `python3` is `/usr/bin/python3`, `pkexec` is `/usr/bin/pkexec`. `echo $XDG_SESSION_TYPE $WAYLAND_DISPLAY` printed `wayland wayland-0`.

`pgrep -a 'MSCC.Avalonia|MSCC-AV'` printed nothing.

Servers running at step 0:

```
    PID     ELAPSED CMD
   2496    15:07:59 /home/pi/mscc/sdrcore-recv
   2519    15:07:58 /home/pi/mscc/sdrcore-trans
   2540    15:07:57 /home/pi/mscc/ms-sdr
```

`pgrep -a 'ms-sdr|sdrcore'`:

```
2496 /home/pi/mscc/sdrcore-recv
2519 /home/pi/mscc/sdrcore-trans
2540 /home/pi/mscc/ms-sdr
```

`dpkg-query` before install. Exact output, including the missing-package line:

```
dpkg-query: no packages found matching mscc-av
mscc 1.0.116 arm64 install ok installed
mscc-avalonia 1.8.0-3 arm64 install ok installed
```

`systemctl --user status mscc-avalonia-remote-audio.service --no-pager`: loaded and enabled, **active (exited)** since Fri 2026-12-11 17:06:41 EST. ExecStart `/usr/share/mscc-avalonia/bin/mscc-avalonia-remote-audio.sh` exited 0. It had made `MSCC_Remote_RX` and `MSCC_Remote_TX`.

`systemctl --global is-enabled mscc-avalonia-remote-audio.service` printed `enabled`. `systemctl --global is-enabled mscc-av-remote-audio.service` printed `not-found`.

`pactl list short sinks` filtered for `MSCC`:

```
45	MSCC_Remote_RX	PipeWire	float32le 2ch 48000Hz	SUSPENDED
50	MSCC_Remote_TX	PipeWire	float32le 2ch 48000Hz	SUSPENDED
```

`pactl list short sources` filtered for `MSCC`:

```
45	MSCC_Remote_RX.monitor	PipeWire	float32le 2ch 48000Hz	SUSPENDED
50	MSCC_Remote_TX.monitor	PipeWire	float32le 2ch 48000Hz	SUSPENDED
```

`ls -la --time-style=full-iso` of the config folders. `~/.config/MSCC-AV` was absent:

```
ls: cannot access '/home/pi/.config/MSCC-AV': No such file or directory
/home/pi/.config/MSCC:
total 20
drwxrwxr-x  2 pi pi 4096 2026-09-09 12:51:26.508205306 -0400 .
drwx------ 28 pi pi 4096 2026-12-11 17:21:41.417197221 -0500 ..
-rw-rw-r--  1 pi pi 2327 2026-10-05 11:30:41.100381124 -0400 mscc-avalonia.ini
-rw-rw-r--  1 pi pi 1070 2026-12-03 15:38:47.950953433 -0500 mscc-lastused.ini
-rw-rw-r--  1 pi pi  233 2026-10-04 10:01:48.515118266 -0400 mscc-lastused-vfob.ini

/home/pi/.config/MSCC-Avalonia:
total 20
drwxrwxr-x  4 pi pi 4096 2026-12-03 17:15:41.398056241 -0500 .
drwx------ 28 pi pi 4096 2026-12-11 17:21:41.417197221 -0500 ..
drwxrwxr-x  2 pi pi 4096 2026-12-03 15:36:43.205559707 -0500 host
-rw-rw-r--  1 pi pi 2831 2026-12-03 20:48:06.766001722 -0500 mscc-avalonia.ini
drwxrwxr-x  2 pi pi 4096 2026-12-03 17:17:49.083669161 -0500 skins
```

`releases/_old/` held `mscc-avalonia_1.8.0-2_arm64.deb` (43074122 bytes, 2026-12-02 20:21:34.732558221 -0500). `releases/pi-arm64/` held `INSTALL.md`, `README.md`, `mscc_1.0.116_arm64.deb` (998996 bytes), and `mscc-avalonia_1.8.0-3_arm64.deb` (43064830 bytes, 2026-12-03 15:29:22.030527681 -0500). `testing/arm64/` held `mscc_1.0.116_arm64.deb`, `mscc-avalonia_1.8.0-2_arm64.deb`, and `mscc-avalonia_1.8.0-3_arm64.deb`. None of those debs are tracked.

## Step 1

Read `source/client/build/build-mscc-av-deb.ps1`. It reads `Version` from `source/client/packaging/mscc-av/DEBIAN/control`, runs `dotnet publish` of `src/MSCC.Avalonia/MSCC.Avalonia.csproj` self-contained for `linux-arm64`, and packs `testing/arm64/mscc-av_<Version>_arm64.deb` from `source/client/packaging/mscc-av/`. A search of that script found no `source/servers-rpi`, no `mscc-deb/build-deb.sh`, and no `mscc-binaries`. It does not rebuild the servers.

`git show --stat 888fa4b` lists only `MainWindow.axaml`:

```
 source/client/src/MSCC.Avalonia/Views/MainWindow.axaml | 16 ++++++++--------
 1 file changed, 8 insertions(+), 8 deletions(-)
```

## Step 2 — build

`pwsh -NoProfile -File source/client/build/build-mscc-av-deb.ps1 -Arch arm64` exited 0. The script printed:

```
=== mscc-av deb builder ===
  version: 1.8.0-5
  arch:    arm64 (linux-arm64)
  out:     /home/pi/src/multus-mscc/testing/arm64/mscc-av_1.8.0-5_arm64.deb
OK: /home/pi/src/multus-mscc/testing/arm64/mscc-av_1.8.0-5_arm64.deb
  size: 41.1 MB
```

The publish did not print a counted warning summary. Count of `: warning ` lines: **10**. Nine are in `MSCC.Core` (CS8602 twice, CS1998, CS8625, CS0162 three times, CS0067 twice). One is `MainViewModel.cs(75,18)` CS0414.

Deb: `testing/arm64/mscc-av_1.8.0-5_arm64.deb`. Size `43066824` bytes. mtime `2026-12-12 10:05:03.707723040 -0500`. `sha256sum`:

```
276609b0bc7c20fba0d5dae6e206599ee97de919cda5e02aed4e10e3158f4202  testing/arm64/mscc-av_1.8.0-5_arm64.deb
```

`dpkg-deb -f` :

```
Package: mscc-av
Version: 1.8.0-5
Architecture: arm64
Replaces: mscc-avalonia
Conflicts: mscc-avalonia
Provides: mscc-avalonia
```

`dpkg-deb -c` mode lines:

```
-rwxr-xr-x root/root      1040 2026-12-12 10:04 usr/bin/mscc-av
-rw-r--r-- root/root       373 2026-12-12 10:04 usr/lib/systemd/user/mscc-av-remote-audio.service
-rw-r--r-- root/root       314 2026-12-12 10:04 usr/share/applications/mscc-av.desktop
-rwxr-xr-x root/root      1882 2026-12-12 10:04 usr/share/mscc-av/bin/mscc-av-remote-audio.sh
-rwxr-xr-x root/root     74976 2026-12-12 10:04 opt/mscc-av/MSCC-AV
```

`dpkg-deb -e` into `/tmp/cmd143-ctrl`: `postinst` and `postrm` were `-rwxr-xr-x`. `/tmp/cmd143-ctrl` was deleted.

`dpkg-deb -x` into `/tmp/cmd143-x`, then `readelf -h` on `opt/mscc-av/MSCC-AV`: **Machine: AArch64** (ELF64, DYN). `/tmp/cmd143-x` was deleted.

`git diff --stat` was empty. `git status --short` was empty.

## Step 3 — stop

`mscc stop` exited 0:

```
MSCC stop — /home/pi/mscc
Stopping ms-sdr (pid 2540) ...
  ms-sdr stopped
Stopping sdrcore-trans (pid 2519) ...
  sdrcore-trans stopped
Stopping sdrcore-recv (pid 2496) ...
  sdrcore-recv stopped

Still running (if any):
```

`mscc status` exited 0. Server lines:

```
  sdrcore-recv: stopped
  sdrcore-trans: stopped
  ms-sdr: stopped
```

Versions block at that moment: `mscc: 1.0.116`, `mscc-avalonia: 1.8.0-3`, `ms-sdr: 3.227`, `sdrcore-recv: 3.160`, `sdrcore-trans: 3.167`. Summary: `MSCC status: OK with 3 WARN`, `FAIL=0  WARN=3  (exit 0)`. The three WARNs are the ones named under "What failed".

`pgrep -a 'ms-sdr|sdrcore|MSCC.Avalonia|MSCC-AV'` printed nothing (exit 1).

## Step 4 — install

The password prompt was shown on the Pi desktop at **2026-12-12 10:06:14 EST** (`2026-12-12T10:06:14-05:00`), immediately before:

```
pkexec apt install -y /home/pi/src/multus-mscc/testing/arm64/mscc-av_1.8.0-5_arm64.deb
```

Install exit code: **0**.

apt printed `Installing: mscc-av` and `REMOVING: mscc-avalonia`. Download size `0 B / 43.1 MB`. debconf could not open Dialog, Readline, or Teletype (no controlling tty) and fell back to Noninteractive. Setup printed:

```
Setting up mscc-av (1.8.0-5) ...
mscc-av installed. Menu: MSCC -> MSCC-AV (or run: mscc-av)
Remote Digital audio: MSCC_Remote_RX / MSCC_Remote_TX (made at login).
  WSJT-X Input = MSCC_Remote_RX.monitor, Output = MSCC_Remote_TX
Start servers first with MSCC Start, then open MSCC-AV.
```

apt also listed packages it said were no longer required. `apt autoremove` was not run.

`dpkg-query -W -f='${Package} ${Version} ${Architecture} ${Status}\n' mscc mscc-av mscc-avalonia` (exit 0):

```
mscc 1.0.116 arm64 install ok installed
mscc-av 1.8.0-5 arm64 install ok installed
mscc-avalonia 1.8.0-3 arm64 deinstall ok config-files
```

`mscc-avalonia` is `deinstall ok config-files` (rc), not absent.

`ls -l` of the three installed files, all `-rwxr-xr-x`:

```
-rwxr-xr-x 1 root root 74976 Dec 12 10:04 /opt/mscc-av/MSCC-AV
-rwxr-xr-x 1 root root  1040 Dec 12 10:04 /usr/bin/mscc-av
-rwxr-xr-x 1 root root  1882 Dec 12 10:04 /usr/share/mscc-av/bin/mscc-av-remote-audio.sh
```

`readelf -h /opt/mscc-av/MSCC-AV`: **Machine: AArch64**. `/opt/mscc-avalonia` is **gone**.

`grep -E '^(Name|Exec|Icon)=' /usr/share/applications/mscc-av.desktop`:

```
Name=MSCC-AV
Exec=mscc-av
Icon=mscc-av
```

`ls /usr/share/applications | grep -i mscc`:

```
mscc-av.desktop
mscc-blackpill-flash.desktop
mscc-bootloader.desktop
mscc-init-gui.desktop
mscc-keyer-flash.desktop
mscc-start.desktop
mscc-status.desktop
mscc-stop.desktop
mscc-volume.desktop
```

`mscc-avalonia.desktop` is not in that list.

`strings /opt/mscc-av/MSCC-AV.dll | grep -c 'MSCC-AV'` printed `1528`. The binary was not run.

`strings` on `$HOME/mscc/` (not executed):

```
MSCC-VERSION ms-sdr 3.227
@MSCC-VERSION sdrcore-recv 3.160
@MSCC-VERSION sdrcore-trans 3.167
```

`strings` on `/usr/share/mscc/binaries/` (not executed). Same three tags. The recv and trans lines have the leading `@` on the same line as the tag. `mscc.sh`, `mscc-status-report`, and `psoc-bootloader` have no `MSCC-VERSION` line.

Remote audio after install. Nothing was started, restarted, enabled, or disabled by this order:

- `systemctl --global is-enabled mscc-av-remote-audio.service` printed `enabled` (exit 0).
- `systemctl --global is-enabled mscc-avalonia-remote-audio.service` printed `not-found` (exit 4).
- `systemctl --user status mscc-av-remote-audio.service --no-pager`: loaded and enabled, **inactive (dead)**. That is not a failure of this order. **Starts at next login.**
- `MSCC_Remote_RX` and `MSCC_Remote_TX` still exist from the old unit. Sinks and the `.monitor` sources are still `SUSPENDED`, same ids 45 and 50 as step 0.

`ls -la --time-style=full-iso` of `~/.config/MSCC`, `~/.config/MSCC-Avalonia`, and `~/.config/MSCC-AV` after install matched the step 0 listing, including every timestamp. `~/.config/MSCC-AV` is still absent. The step 4 listing is the same text as the step 0 listing above. Nothing under `~/.config/MSCC`, `~/.config/MSCC-Avalonia`, `~/.config/MSCC-AV`, or `~/.local/mscc` was created, edited, or deleted by this order. The package `postinst` ran as part of `apt install`.

## Step 5 — start (failed)

`mscc start` exited 0:

```
MSCC start — /home/pi/mscc
ALSA operator levels (re-apply 100% every start — not .asoundrc):
  ALSA card 2 → 100%/unmute (amixer)
Starting sdrcore-recv ...
  WARNING: sdrcore-recv may have exited — check /home/pi/mscc/logs/sdrcore-recv.stdout and ~/*.log
Starting sdrcore-trans ...
  WARNING: sdrcore-trans may have exited — check /home/pi/mscc/logs/sdrcore-trans.stdout and ~/*.log
Starting ms-sdr ...
  ms-sdr started (pid 7248)

Running:
7248 /home/pi/mscc/ms-sdr

Stdout logs: /home/pi/mscc/logs/
App logs:    ~/sdrcore-recv.log  ~/sdrcore-trans.log  ~/ms-sdr.log
```

`mscc status` exited 0. First block:

```
  sdrcore-recv: stopped
  sdrcore-trans: stopped
  ms-sdr: running (pid 7248)
```

Versions block then: `mscc: 1.0.116`, `mscc-avalonia: not installed`, `ms-sdr: 3.227`, `sdrcore-recv: 3.160`, `sdrcore-trans: 3.167`. It did not list `mscc-av`. Servers block:

```
        sdrcore-recv: stopped
        sdrcore-trans: stopped
        ms-sdr: stopped
```

Summary again: `OK with 3 WARN`, `FAIL=0  WARN=3  (exit 0)`. PortAudio device count was 28 in this status (27 in the step 3 status).

`pgrep -a 'ms-sdr|sdrcore'` printed nothing (exit 1). `pgrep -a 'MSCC.Avalonia|MSCC-AV'` printed nothing. `ps -o pid,etime,cmd -C ms-sdr,sdrcore-recv,sdrcore-trans` printed no processes.

Stopped. Did not run `mscc start` again.

## Not done (steps 6 and 7)

`releases/pi-arm64/` is unchanged. It still holds `mscc_1.0.116_arm64.deb` and `mscc-avalonia_1.8.0-3_arm64.deb`. The new deb is only the scratch copy:

`testing/arm64/mscc-av_1.8.0-5_arm64.deb` (`43066824` bytes, sha256 `276609b0bc7c20fba0d5dae6e206599ee97de919cda5e02aed4e10e3158f4202`).

`releases/pi-arm64/README.md`, `releases/pi-arm64/INSTALL.md`, `source/client/kit-versions.md`, and `CHANGELOG.md` were not edited. They still name `mscc-avalonia` 1.8.0-3.

Before this report file, `git status --short` was empty and `git log --oneline -1` was still `5069457 cmd-143 brief: Pi arm64 MSCC-AV kit (mscc-av 1.8.0-5)`.

`~/.config` was not listed again after step 4. Nothing after that step writes settings. The step 4 listing matched step 0.

## Report commit

This commit. Message: `cmd-143: stop report`. Not pushed.

## Still for a later order

The Pi kit docs (`releases/pi-arm64/README.md` and `INSTALL.md`), `source/client/kit-versions.md` (`pi-servers=` still names `mscc-avalonia` 1.8.0-3), the Ubuntu kit docs, the kit number, and the GitHub Release uploads are decided and done at release. This order did not put `mscc-av_1.8.0-5_arm64.deb` into `releases/pi-arm64/` and did not move `mscc-avalonia_1.8.0-3_arm64.deb` to `releases/_old/`.

`mscc status` after the install listed `mscc-avalonia: not installed` and did not list `mscc-av`. The installed `mscc` package is 1.0.116, built before cmd-135. That report-text gap needs a servers deb rebuild at release. This order did not rebuild it.
