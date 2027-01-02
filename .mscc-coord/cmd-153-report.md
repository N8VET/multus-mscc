# cmd-153 report — Ubuntu CW pitch 700/800 and centered filter

Date: 2027-01-02. Host: stew-HP (stew-HP-Notebook). No pull, merge, rebase, or push. No MSCC-AV, MSCC-Remote, or server was started. Never Connect.

Code commit: `0bb1173c3808fbb43c1fc9012580b7c68bddb182` — `cmd-153: Ubuntu CW pitch 700/800 and centered filter (ms-sdr 3.218, recv 3.162, mscc 1.0.119)`.

## Pre-check

Passed.

- Branch `main`. `git status --short` empty. The branch was ahead of `origin/main` by 1. No pull, merge, rebase, or push.
- HEAD `6e8578275d4a1c4ac98831beb5c897a8f867341c` — `cmd-153: brief - Ubuntu CW pitch 700/800 and centered filter`.
- HEAD~1 `633e5b5c974a0b1fb0b3e7019352768145f7a0c6`.
- `gcc`, `g++`, `make`, `dpkg-deb`, `readelf`, `pkexec`, `python3`, and `strings` were all present. No `MISSING` line.
- `uname -m` printed `x86_64`. The session line printed `wayland wayland-0`.
- `pgrep` for `MSCC.Avalonia`, `MSCC-AV`, `MSCC-Remote`, `ms-sdr`, and `sdrcore` printed nothing. No MSCC-AV or MSCC-Remote process. No server was running.
- `mscc 1.0.118 install ok installed`, `mscc-av 1.8.0-5 install ok installed`, `mscc-avalonia 1.8.0-3 deinstall ok config-files`.
- `$HOME/mscc` tags: `MSCC-VERSION ms-sdr 3.217`, `@MSCC-VERSION sdrcore-recv 3.161`, `@MSCC-VERSION sdrcore-trans 3.168`.
- control `Version: 1.0.118`. ms-sdr `VERSION_MINOR 217`. recv line 29 begins `#define VERSION_MINOR 161   /* 3.161`.

## Files modified

The code commit contains these six files and no others:

- `source/servers-linux/ms-sdr/source/user_controls.c` — `CMD_SET_CW_PITCH` index 2 offset `-800` to `-700`, index 3 offset `-1000` to `-800`.
- `source/servers-linux/ms-sdr/source/version.h` — `VERSION_MINOR` 217 to 218. `bump-version.sh` was not run.
- `source/servers-linux/recv/sources/udp_thread.c` — pitch and side tone for index 2 and 3, the 200 Hz and 400 Hz filter edges for those indexes, and the centre comment above `set_cw_bandwidth`.
- `source/servers-linux/recv/sources/extern.h` — `VERSION_MINOR` 161 to 162, with the 3.162 note prepended to the existing comment.
- `source/servers-linux/packaging/mscc/packaging/DEBIAN/control` — `Version: 1.0.118` to `Version: 1.0.119`. No other line in that file changed.
- `source/client/kit-versions.md` — the `ubuntu-servers=` line only:

```text
ubuntu-servers=mscc 1.0.119 and mscc-av 1.8.0-5; ms-sdr 3.218, recv 3.162, trans 3.168
```

`kit=`, `gui=`, `windows-servers=`, `pi-servers=`, and the firmware lines are unchanged. App version stays `1.8.0`. Kit stays `R12-13-0`.

Before the kit-versions edit, `git status --short` listed exactly the five `source/servers-linux/` files. `git diff -U0 -- source/servers-linux` showed only the lines named in Steps 1-5. `git diff --check` was clean. Line endings stayed LF.

## Pitch and filter

ms-sdr `G_CW_Offset`: index 0 `-400`, index 1 `-600`, index 2 `-700`, index 3 `-800`.

recv `G_CW_pitch` and `G_side_tone_pitch`: index 0 `400`, index 1 `600`, index 2 `700`, index 3 `800`.

200 Hz filter (`cw_size` 0):

- Index 2: 600–800 Hz
- Index 3: 700–900 Hz

400 Hz filter (`cw_size` 1):

- Index 2: 500–900 Hz
- Index 3: 600–1000 Hz

The 400 Hz and 600 Hz cases are unchanged. The 1.8k case stays 75–1800 Hz. The comment directly above `set_cw_bandwidth` says the centres are the client's pitches, 400 / 600 / 700 / 800 Hz (`CMD_SET_CW_PITCH`).

The pitch grep shows no 800/1000 pair left for index 2 and 3 in those switches.

## Build

`source/servers-linux/build/build-servers-deb.sh` exited 0. Both that script and `build-portaudio-deb.sh` are mode 644 in git. They were made executable for this run and restored to 644 before the code commit. `git status --short` after the restore listed only the five server files.

Warning counts printed by the script:

- ms-sdr: 8 warnings
- recv: 18 warnings
- trans: 19 warnings
- `ms-sdr version (not bumped): 3.218`

No compile or link error line. The script wrote `testing/amd64/mscc_1.0.119_amd64.deb`.

- Package `mscc`, version `1.0.119`, architecture `amd64`.
- Size 1266086 bytes. The script printed `1.3M`.
- SHA-256 `b9931de702520b327655cad4cdd2ae26c797b7812e43173c498fa6134b8b0b8f`.
- Packed tags: `MSCC-VERSION ms-sdr 3.218`, `@MSCC-VERSION sdrcore-recv 3.162`, `@MSCC-VERSION sdrcore-trans 3.168`.

`testing/amd64/` and `releases/ubuntu-amd64/` were left as they were. The deb is not committed.

## Factory folders inside the deb

`/usr/share/mscc/factory/` contains `README.md`, `freq`, `iq`, and `power`.

`factory/freq` contains:

- `geminus-legacy`
- `geminus-mkii`
- `maximus`
- `proficio-legacy`
- `proficio-mkii`
- `ultimus-legacy`
- `ultimus-mkii`

`maximus` is present. It is also present under `factory/iq/maximus` and `factory/power/maximus`.

## Install

No server was running before the install, so `mscc stop` was not run by this order. `pgrep` printed nothing.

`pkexec apt install -y /home/stew/Documents/GitHub/multus-mscc/testing/amd64/mscc_1.0.119_amd64.deb` started 2027-01-02T12:22:42-05:00 and finished 2027-01-02T12:23:31-05:00. Exit code 0. Apt upgraded `mscc` only: Upgrading 1, Installing 0, Removing 0. No `sudo`. No package was removed or purged. `mscc-ui` and `mscc-portaudio` remain `deinstall ok config-files`.

Step 10 verification:

- `mscc 1.0.119 install ok installed`
- `mscc-av 1.8.0-5 install ok installed`
- `mscc-avalonia 1.8.0-3 deinstall ok config-files`

Tags and SHA-256, each pair matches:

- `ms-sdr`: `MSCC-VERSION ms-sdr 3.218` in `/usr/share/mscc/binaries/ms-sdr` and `$HOME/mscc/ms-sdr`. SHA-256 `272dca9980415a05618cd502425fab7d7893f2b73d36eab3af8bed5139f78de4`.
- `sdrcore-recv`: `@MSCC-VERSION sdrcore-recv 3.162` in both paths. SHA-256 `3eac66d87db68125fa2c300210da6bd46137640ef16513df20dc4e1d337a4bfd`.
- `sdrcore-trans`: `@MSCC-VERSION sdrcore-trans 3.168` in both paths. SHA-256 `8a9474709b72154d58375ab5620522c80d02f37662d061b6b8505af571be0e05`.

The `~/.local/mscc/*.ini` listing matches the pre-check listing, same names, sizes, and timestamps. The package left that config untouched.

`pgrep` for `ms-sdr`, `sdrcore`, `MSCC.Avalonia`, and `MSCC-AV` printed nothing after the install. Servers were not started. MSCC-AV was not launched.

## Untouched

Left as they were: `source/servers-rpi/`, `source/servers-windows/`, MSCC-AV client code other than the `ubuntu-servers=` line, `source/servers-linux/trans/`, `source/servers-linux/mscc-init/`, `source/firmware/`, `releases/`, `source/client/Avalonia.aip`, `~/.config`, and `mscc-station`. `mscc-station` was not opened. No new protocol command.

## Pi follow-up

`source/servers-rpi/` is unchanged. `source/servers-rpi/ms-sdr-linux/source/user_controls.c` lines 1376 and 1379 still have `G_CW_Offset = -800` / `-1000`. `source/servers-rpi/SDRcore-recv-linux/sources/udp_thread.c` lines 1115-1120 still have 800 / 1000 pitch and side tone, and lines 489-514 still have the old filter table. Pi ms-sdr is still `VERSION_MINOR 227`. Pi recv is still `VERSION_MINOR 161`. The Pi cmd makes the same edits, bumps Pi ms-sdr from 3.227 and Pi recv from 3.161, and updates the `pi-servers=` line.

## Ubuntu Maximus

`source/servers-linux/ms-sdr/source/factory_seed.c` still accepts majors 1-8 only (`known_park_major` is `major >= 1 && major <= 8`) and has no `case 9: return "maximus";`. This is not part of the CW change and is left for the Linux Maximus pass. The factory tables named `maximus` are already inside the deb.

## Radio test

Stew runs the printable checklist at the end of `.mscc-coord/cmd-153.md`. Build did not Connect and did not start a server or MSCC-AV.
