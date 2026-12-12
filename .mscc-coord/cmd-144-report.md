# cmd-144 stop report — Pi servers I/Q streams

**STOP.** Step 0 item 6 failed. The three servers are not running. No code was edited. No build. No install.

**Servers right now: stopped.** Checked 2026-12-12T11:15:31-05:00. `pgrep -a 'ms-sdr|sdrcore|MSCC.Avalonia|MSCC-AV'` printed nothing. `ps -o pid,etime,cmd -C ms-sdr,sdrcore-recv,sdrcore-trans` printed a header and no processes.

Host: Raspberry Pi, user `pi`. Repo: `/home/pi/src/multus-mscc`. Date: 2026-12-12.

No launch of MSCC-AV. No Connect. No radio session. No pull, no merge, no rebase, no push. No `mscc start`. No `kill`, `pkill`, or `systemctl` on any MSCC process.

## What failed

Step 0 item 6. The brief requires `sdrcore-recv`, `sdrcore-trans`, and `ms-sdr` to be running before any edit. They are stopped.

`ps -o pid,etime,cmd -C ms-sdr,sdrcore-recv,sdrcore-trans`:

```
    PID     ELAPSED CMD
```

`mscc status` first block and Servers block:

```
MSCC status — /home/pi/mscc
  sdrcore-recv: stopped
  sdrcore-trans: stopped
  ms-sdr: stopped
```

```
=== Servers ===
        sdrcore-recv: stopped
        sdrcore-trans: stopped
        ms-sdr: stopped
```

Summary of that status: `MSCC status: OK with 1 WARN`, `FAIL=0  WARN=1  (exit 0)`. The WARN is `mscc 1.0.116: newer available (1.0.119+zero1 in R12-11-0)`. Versions in that report: `mscc: 1.0.116`, `mscc-avalonia: not installed`, `ms-sdr: 3.227`, `sdrcore-recv: 3.160`, `sdrcore-trans: 3.167`. Proficio USB was present (`serial=0904032824220D10`). PortAudio listed `Multus IQ: USB Audio (hw:3,0)`.

## Steps done

Step 0 items 1 through 5, 7, and 8 passed. Item 6 failed, so items 9 and 10 and steps 1 through 10 were not done.

`git remote -v`: `https://github.com/N8VET/multus-mscc.git` (fetch and push).

`git log -1 --format=%s`:

```
cmd-144: brief
```

`git rev-parse HEAD~1`:

```
f9fea15f8933266e4ed87ef7a4b74f0802d46851
```

`git log --oneline -4`:

```
0ae4a41 cmd-144: brief
f9fea15 cmd-143: report
031a652 cmd-143: stop report
5069457 cmd-143 brief: Pi arm64 MSCC-AV kit (mscc-av 1.8.0-5)
```

`git status -sb`: `## main...origin/main [ahead 1]`. `git status --short` was empty before this report. HEAD was `0ae4a414361a24605f421c4e0849be402c5417d0`.

These existed: `.mscc-coord/cmd-143-report.md`, `.mscc-coord/pi-r12-02-0-debs.md`, this brief, `source/servers-rpi/mscc-deb/build-deb.sh`, `source/servers-rpi/mscc-deb/packaging/DEBIAN/control`, `source/servers-rpi/mscc-binaries/mscc.sh`, `source/servers-rpi/mscc-portaudio/mscc-portaudio_19.8.3_arm64.deb`, `$HOME/mscc-arm64-build/pa/usr/local/lib/libportaudio.so.2`, `releases/pi-arm64/`, `releases/_old/`, and `releases/pi-arm64/mscc_1.0.116_arm64.deb`.

Versions in the tree: control `Version: 1.0.116`. Recv `VERSION_MINOR 160`. Trans `VERSION_MINOR 167`. ms-sdr `VERSION_MINOR 227`.

Radio: `lsusb | grep -i 16c0:05dc` printed `Bus 003 Device 004: ID 16c0:05dc Van Ooijen Technische Informatica shared ID for use with libusb`. `arecord -l` listed `card 3: IQ [Multus IQ], device 0: USB Audio [USB Audio]`. `/proc/asound/cards` card 3 is `IQ` / `USB-Audio - Multus IQ`.

`pgrep -a 'MSCC.Avalonia|MSCC-AV'` printed nothing.

Tools present: `gcc`, `g++`, `make`, `dpkg-deb`, `readelf`, `pkexec`, `pkg-config`. `libpulse-dev`, `libasound2-dev`, and `libusb-1.0-0-dev` are `install ok installed`. `echo $XDG_SESSION_TYPE $WAYLAND_DISPLAY` printed `wayland wayland-0`.

`dpkg-query` (recorded before the stop, not a full item 9): `mscc 1.0.116 arm64 install ok installed`, `mscc-av 1.8.0-5 arm64 install ok installed`. `strings` on the installed binaries: `@MSCC-VERSION sdrcore-recv 3.160`, `@MSCC-VERSION sdrcore-trans 3.167`. The PipeWire `Active Profile` line and the `releases/` listing were not recorded. The order stopped at item 6.

`git status --short` before this report: empty.

## Report commit

This commit. Message: `cmd-144: stop report`. Not pushed.
