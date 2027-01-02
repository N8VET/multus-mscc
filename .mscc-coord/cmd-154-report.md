# cmd-154 report — Ubuntu MSCC-AV deb 1.8.0-6

Date: 2027-01-02. Host: stew-HP (stew-HP-Notebook). No pull, merge, rebase, or push. No MSCC-AV, MSCC-Remote, MSCC Start, MSCC Init, or server was started. Never Connect.

Version commit: `25466750878575161d6ffd02edc2a98a095c42f4` — `cmd-154: Ubuntu MSCC-AV deb revision 1.8.0-6`.

## Pre-check

Passed.

- Branch `main`. `git status --short` empty. The branch was ahead of `origin/main` by 4. No pull, merge, rebase, or push.
- `BRIEF` `8ebb821d8f58def82b92860b2af339af5a214378` — `cmd-154: brief - Ubuntu MSCC-AV deb from current code (1.8.0-6)`.
- HEAD~1 `f78c3d91cba50bce1cbea3cf75394aa2d4674314`.
- `uname -m` printed `x86_64`.
- `dotnet --list-sdks`: `9.0.124 [/usr/lib/dotnet/sdk]` and `10.0.116 [/usr/lib/dotnet/sdk]`.
- `dotnet`, `python3`, `dpkg-deb`, `strings`, and `pkexec` were all present. No `MISSING` line.
- PowerShell: plain `pwsh` printed `2`. `/snap/powershell/current/opt/powershell/pwsh` printed `2`. The build used `/snap/powershell/current/opt/powershell/pwsh`.
- Session line `wayland wayland-0`.
- `pgrep` printed nothing.
- `mscc 1.0.119 install ok installed`, `mscc-av 1.8.0-5 install ok installed`, `mscc-avalonia 1.8.0-3 deinstall ok config-files`.
- `85b18ef` (cmd-150) and `9729aea` (cmd-151) are ancestors of HEAD.
- `CwPitchOptions` is `{ "400Hz", "600Hz", "700Hz", "800Hz" }`. `CwPitchValues` is `{ 400, 600, 700, 800 }`. Tooltip is `Cycle CW pitch (400/600/700/800 Hz)`. csproj `<Version>1.8.0</Version>`. Control was `Version: 1.8.0-5`.

Settings listings were saved to `/tmp/cmd154/settings-before.txt`. Read only.

## Files modified

The version commit contains these two files and no others:

- `source/client/packaging/mscc-av/DEBIAN/control` — `Version: 1.8.0-5` to `Version: 1.8.0-6`. `Architecture: arm64` left as it is in the source file. The built package is `amd64`.
- `source/client/kit-versions.md` — the `ubuntu-servers=` line only:

```text
ubuntu-servers=mscc 1.0.119 and mscc-av 1.8.0-6; ms-sdr 3.218, recv 3.162, trans 3.168
```

`kit=`, `gui=`, `windows-servers=`, `pi-servers=`, and the firmware lines are unchanged. App version stays `1.8.0`. Kit stays `R12-13-0`. `pi-servers=` still lists `mscc-av 1.8.0-5`.

`git status --short` listed exactly those two files. `git diff --check` was clean. Line endings stayed LF.

## Build

`/snap/powershell/current/opt/powershell/pwsh -NoProfile -File source/client/build/build-mscc-av-deb.ps1 -Arch amd64` exited 0.

`grep -c ': warning '` counted 9 warnings. They are existing compiler warnings: CS8602 (2), CS8625 (1), CS0162 (3), and CS0067 (2) in `UdpRadioService.cs` / `UdpRadioTransport.cs`, and CS0414 (1) in `MainViewModel.cs`. No compile error.

The `OK:` line names `testing/amd64/mscc-av_1.8.0-6_amd64.deb`. After the build, `git status --short` still listed only the two version files.

- Package `mscc-av`, version `1.8.0-6`, architecture `amd64`.
- Replaces, Conflicts, and Provides are `mscc-avalonia`.
- Size 45067170 bytes. The script printed `43.0 MB`.
- SHA-256 `167495d9f8afd094aaf40ee45bcd02a5e53ec761648e3926365c299011569614`.
- Packed `usr/bin/mscc-av` and `opt/mscc-av/MSCC-AV` are `-rwxr-xr-x`. `postinst` and `postrm` are `-rwxr-xr-x`.

Packed files match `source/client/publish/linux-x64-sc/`:

- `MSCC-AV` SHA-256 `977368e2b5115588dce528a3d72628ec3e254eb946dd9b75597e24eb1d5f6536`
- `MSCC-AV.dll` SHA-256 `485dc13b1952986a1a9e518fc2c4d8910ce8f6cad9815712835eb98f3956da6b`
- `MSCC.Core.dll` SHA-256 `ed69402832d7cdda9468066f2232d4d56a99d973604757d480e0e5f69a79efea`

Static check of the unpacked deb, against brief `8ebb821d8f58def82b92860b2af339af5a214378`, exited 0:

```text
Hz labels: 100Hz, 200Hz, 300Hz, 400Hz, 500Hz, 600Hz, 700Hz, 75Hz, 800Hz
PASS 700Hz present
PASS 400Hz, 600Hz, 800Hz present
PASS 1000Hz absent
PASS new tooltip present
PASS old tooltip absent
PASS Maximus 9.32 present
PASS display broadcaster present
PASS built from cmd-154 brief commit
```

`apt-get -s install ./testing/amd64/mscc-av_1.8.0-6_amd64.deb` showed only `mscc-av` upgraded, from 1.8.0-5 to 1.8.0-6: `1 upgraded, 0 newly installed, 0 to remove`. The autoremove notice was left alone. Autoremove was not run.

## Install

Both process checks right before the install printed nothing.

`pkexec` starts in `/`, so the order's relative path `./testing/amd64/mscc-av_1.8.0-6_amd64.deb` was not the deb. That command ran 2027-01-02T12:44:32-05:00 to 2027-01-02T12:44:38-05:00 and exited 100 with `Unsupported file`. `mscc-av` was still `1.8.0-5`. Nothing was unpacked.

The same deb was then installed by absolute path, still with `pkexec apt install -y`, and no other package:

`pkexec apt install -y /home/stew/Documents/GitHub/multus-mscc/testing/amd64/mscc-av_1.8.0-6_amd64.deb`

Started 2027-01-02T12:44:59-05:00. Finished 2027-01-02T12:45:46-05:00. Exit code 0. Apt upgraded `mscc-av` only: Upgrading 1, Installing 0, Removing 0. No `sudo`.

Step 7 verification:

- `dpkg -l mscc-av` shows `ii`, version `1.8.0-6`, architecture `amd64`.
- `mscc 1.0.119 install ok installed`
- `mscc-av 1.8.0-6 install ok installed`
- `mscc-avalonia 1.8.0-3 deinstall ok config-files`

Installed `/opt/mscc-av` matches the publish output. The three SHA-256 values are the same three listed above.

Static check of `/opt/mscc-av` against `HEAD~1` (`8ebb821d8f58def82b92860b2af339af5a214378`) exited 0. Every line was `PASS`, with the same Hz labels as the deb check.

Server tags in `$HOME/mscc` are unchanged:

- `MSCC-VERSION ms-sdr 3.218`
- `@MSCC-VERSION sdrcore-recv 3.162`
- `@MSCC-VERSION sdrcore-trans 3.168`

`systemctl --global is-enabled mscc-av-remote-audio.service` printed `enabled`.

`diff` of the settings listings printed `settings unchanged`.

`pgrep` printed nothing after the install.

## Launcher and old copies

The installed desktop file matches the packaging file. `Name=MSCC-AV`. `Exec=mscc-av`. No `TryExec`, `Hidden`, or `NoDisplay` key. `/usr/bin/mscc-av` matches the packaging launcher. It sets `APPDIR="/opt/mscc-av"`, `BIN="$APPDIR/MSCC-AV"`, and `exec "$BIN"`. Both `/usr/bin/mscc-av` and `/opt/mscc-av/MSCC-AV` are `-rwxr-xr-x`.

`which -a mscc-av` prints `/usr/bin/mscc-av` and `/bin/mscc-av`. They are the same inode. `/bin` is `/usr/bin`.

The desktop-file search found one launcher: `/usr/share/applications/mscc-av.desktop`. That icon runs this new 1.8.0-6 app.

Other copies, left in place, nothing deleted:

- `/home/stew/.local/bin/mscc-ui` is a symlink from 2026-10-11 to `/home/stew/mscc-ui/mscc-ui`. The target is missing. It does not launch an app.
- `/home/stew/mscc-backup-pre-catchup-20261102/mscc-ui/` holds `MSCC.Avalonia` and `MSCC.Avalonia.dll` dated 2026-10-11 14:41. That is an older app. It is not on `PATH` and has no desktop file in the searched folders, so the MSCC-AV icon does not launch it.
- `/home/stew/.local/share/MSCC-AV`, `/home/stew/.config/MSCC-AV`, `/home/stew/.config/MSCC`, and `/home/stew/.config/MSCC-Avalonia` are data and settings folders.
- `/usr/local/bin/mscc`, `/usr/local/bin/mscc-desktop-ctl`, and `/usr/local/bin/mscc-virtual-audio` are server helper links from the `mscc` package. They are not a second MSCC-AV.
- No `mscc-av`, `mscc-avalonia`, or `mscc-ui` line in `~/.bashrc`, `~/.profile`, `~/.bash_aliases`, `~/.bash_profile`, or `~/.zshrc`.
- No `~/mscc-av*`, `~/mscc-avalonia*`, `~/mscc-ui` directory, `/usr/bin/mscc-avalonia`, or `/usr/bin/mscc-ui`.

Old deb files were left where they are. `testing/amd64/` still has `mscc-av_1.8.0-3`, `1.8.0-4`, `1.8.0-5`, and `1.8.0-6`, plus `mscc-avalonia_1.8.0-2` and `1.8.0-3`, and `mscc_1.0.115`, `1.0.117`, `1.0.118`, and `1.0.119`. `releases/ubuntu-amd64/` still has `mscc-av_1.8.0-5_amd64.deb` and `mscc_1.0.118_amd64.deb`. The new deb stays in `testing/amd64/`. It was not moved into `releases/`.

`/tmp/cmd154/x` and `/tmp/cmd154/ctrl` were removed. The build log and the settings listings remain in `/tmp/cmd154`.

## Untouched

Left as they were: client source other than the two version files, `source/client/Avalonia.aip`, `source/servers-linux/`, `source/servers-windows/`, `source/servers-rpi/`, `source/firmware/`, `releases/`, `~/.config`, `~/.local/mscc`, and `~/mscc`. No arm64 package was built. `mscc-station` was not opened. No new protocol command. No package was removed or purged. `mscc-avalonia`, `mscc-ui`, and `mscc-portaudio` were not touched. Autoremove was not run. No server or client was started. Never Connect.

## Pi follow-up

The Pi still needs its own arm64 `mscc-av` 1.8.0-6 package. `pi-servers=` still lists `mscc-av 1.8.0-5`:

```text
pi-servers=mscc 1.0.117 and mscc-av 1.8.0-5; ms-sdr 3.227, recv 3.161, trans 3.168
```

## Radio test

Stew runs the printable checklist at the end of `.mscc-coord/cmd-154.md`. Build did not Connect and did not start a server or MSCC-AV.
