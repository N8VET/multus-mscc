# cmd-152 report — CW filter centered on 700/800 Hz pitch

Date: 2027-01-02. Windows, NEW-HP. No push. No MSCC process was started. Never Connect.

Commit subject: `cmd-152: Windows CW filter centered on 700/800 Hz pitch (ms-sdr 3.223, recv 3.163)`. This report is in that commit.

## Pre-check

Passed.

- Branch `main`. `git status --short` empty. The branch was ahead of `origin/main` by 1. No pull, merge, rebase, or push.
- HEAD `78f7cad017d52e2a18802b0092c5d89412424674` — `cmd-152: brief - CW filter centered on 700/800 Hz pitch`
- HEAD~1 `9729aea83b965ef3f9f2f9d9eba2cf2f854fcd23` — `cmd-151: MSCC-AV UDP 6998 live display status broadcaster`
- `Get-Process` for `MSCC-AV`, `MSCC-Remote`, `ms-sdr-MKII`, `mscc-recv`, `Mscc-trans` printed nothing before the build, before publish, before deploy, and after deploy. Nothing was killed.
- `MSBuild.exe`, `C:\mscc-av\Mscc-trans.exe`, `libusb-1.0.dll`, `portaudio_x86.dll`, `pthreadVC2.dll`, `msvcr100.dll`, `vcruntime140.dll`, and both `C:\mscc-av\utilities` redistributables were present. The missing-path check printed nothing.

## Files modified

- `source/servers-windows/SDRcore-recv/sources/udp_thread.c` — 200 Hz and 400 Hz CW filter edges for pitch index 2 and 3
- `source/servers-windows/SDRcore-recv/sources/extern.h` — `VERSION_MINOR` 162 to 163, with the 3.163 note prepended to the existing comment
- `source/servers-windows/ms-sdr-MKII/source/version.h` — PreBuildEvent only. `VERSION_MINOR` 222 to 223. No other line in that file changed.
- `source/client/kit-versions.md` — the `windows-servers=` line only

`git diff --check` was clean. Those four files are the only tracked modifications. `source/servers-windows/SDRcore-recv/sources/backup-nr/` is unchanged.

## Filter edges

`set_cw_bandwidth` in `udp_thread.c`. The comment directly above the function says the centres are the client's pitches, 400 / 600 / 700 / 800 Hz (`CMD_SET_CW_PITCH`).

200 Hz filter (`cw_size` 0):

- Index 2, 700 Hz: low 600.0, high 800.0
- Index 3, 800 Hz: low 700.0, high 900.0

400 Hz filter (`cw_size` 1):

- Index 2, 700 Hz: low 500.0, high 900.0
- Index 3, 800 Hz: low 600.0, high 1000.0

The 400 Hz and 600 Hz cases are unchanged. The 1.8k case stays 75–1800 Hz for every pitch. `CMD_SET_CW_PITCH` is unchanged.

## Build

Both builds ran once from the repo root with `/m:1`. Each exited 0 with 0 errors.

- `ms-sdr-MKII.sln`, configuration MFC, platform Win32. Exit 0. 0 errors, 1 warning (`C4101` `band` in `main-controller.c`). PreBuildEvent printed `VERSION_MINOR 222 -> 223`. Elapsed 00:00:11.07. Started 2027-01-02 11:40:08.
- `sdrcore-recv.sln`, configuration MFC, platform x86. Exit 0. 0 errors, 32 warnings (existing conversion warnings in `dsputils.c`, `filter.c`, `iq.c`, `sdrcore.c`, and `wsfirgen.c`). Elapsed 00:00:06.19. Finished 2027-01-02 11:40:26.

Static read of `source/servers-windows/output/`. No server exe was run. `MSCC-AV/server` is present in all three.

- `ms-sdr-MKII.exe` — `MSCC-VERSION ms-sdr 3.223`. Size 400896. Last write 2027-01-02 11:40:19. SHA-256 `63267241AE4B9E64D6E7CBEC701858ACA4BD10613AEB628CF604E97491FE63BF`.
- `mscc-recv.exe` — `MSCC-VERSION sdrcore-recv 3.163`. Size 260608. Last write 2027-01-02 11:40:26. SHA-256 `68FBFB482253153E8C29F8E423ECEE2D1BB1482933FEB2C152A37CE6DDB7E557`.
- `Mscc-trans.exe` — `MSCC-VERSION sdrcore-trans 3.168`. Size 273408. Last write 2026-12-12 14:29:20. SHA-256 `35AA0242A96E1DA13252C8E5E84D3431FA5D500F13DB43A9C414AC9292E63C3A`.

`source/client/kit-versions.md` records those last-write times:

```text
windows-servers=no VERSIONINFO; source/servers-windows/output/; ms-sdr 3.223; ms-sdr-MKII.exe 2027-01-02 11:40:19; mscc-recv.exe 2027-01-02 11:40:26; Mscc-trans.exe 2026-12-12 14:29:20; recv 3.163, trans 3.168
```

`kit=`, `gui=`, `ubuntu-servers=`, `pi-servers=`, and the firmware lines are unchanged. App version stays `1.8.0`. Kit stays `R12-13-0`.

## Files copied from C:\mscc-av

Copied only where the destination was missing. All five destinations are git-ignored.

- `source/servers-windows/output/Mscc-trans.exe` from `C:\mscc-av\Mscc-trans.exe`
- `source/servers-windows/output/msvcr100.dll` from `C:\mscc-av\msvcr100.dll`
- `source/servers-windows/output/vcruntime140.dll` from `C:\mscc-av\vcruntime140.dll`
- `source/firmware/utilities/vc_redist.x86.exe` from `C:\mscc-av\utilities\vc_redist.x86.exe`
- `source/firmware/utilities/vcredist_x86.exe` from `C:\mscc-av\utilities\vcredist_x86.exe`

Already in `source/servers-windows/output/` from the builds, so the fill-in copy left them:

- `libusb-1.0.dll` and `pthreadVC2.dll` — ms-sdr post-build xcopy from `ms-sdr-MKII\LIBS`
- `portaudio_x86.dll` — recv post-build xcopy from `SDRcore-recv\LIBS`

The fill-in copy did not take `ms-sdr-MKII.exe` or `mscc-recv.exe` from `C:\mscc-av`.

## Publish and deploy

`source\client\build\publish-win-x64.ps1` exited 0. It printed no publish error. The compile produced existing warnings and then `Done.` Finished 2027-01-02 11:41:31. Output folders: `publish\win-x64`, `publish\win-x64-sc`, `publish\win-x64-remote`.

`deploy-to-working-folder.ps1 -PathCheck -NoShortcut` exited 1. The only MISSING line is `aip:SetupFolder` (`testing\windows` exists=False). Every client, remote, server, factory, firmware, and utility path existed. Known NEW-HP installer notes, left as they are:

- WARNING: `Avalonia.aip` still has `C:\mscc-avalonia`; Stew edits it by hand
- WARNING: `Avalonia.aip` still has `mscc-avalonia-R12-03-0-install`; Stew edits it by hand
- `aip:SourceDir` reads `C:\mscc-avalonia` (exists=True). `-PathCheck` did not write it.

`deploy-to-working-folder.ps1 -NoShortcut` exited 0. 320 files copied, 2 files removed, shortcut skipped. Kit `R12-13-0`. GUI `1.8.0`. Target `C:\mscc-av`. Finished 2027-01-02 11:41:42.

`C:\mscc-av` matches the Step 3 hashes and tags:

- `C:\mscc-av\ms-sdr-MKII.exe` SHA-256 `63267241AE4B9E64D6E7CBEC701858ACA4BD10613AEB628CF604E97491FE63BF`, tag `MSCC-VERSION ms-sdr 3.223`
- `C:\mscc-av\mscc-recv.exe` SHA-256 `68FBFB482253153E8C29F8E423ECEE2D1BB1482933FEB2C152A37CE6DDB7E557`, tag `MSCC-VERSION sdrcore-recv 3.163`
- `C:\mscc-av\Mscc-trans.exe` SHA-256 `35AA0242A96E1DA13252C8E5E84D3431FA5D500F13DB43A9C414AC9292E63C3A`, tag `MSCC-VERSION sdrcore-trans 3.168`

Published `source\client\publish\win-x64-sc` matches `C:\mscc-av` by SHA-256:

- `MSCC-AV.exe` `98628CFB819A692AF61A138D9C7A0DCC8547FB531F14C3BFC910E2833B64DE00`
- `MSCC-AV.dll` `36264A429CC12E1ED4F830CA136627EC4155D2789E03E97070C64F3ED92D848D`

`Get-Process` after deploy printed nothing.

## Untouched

`source/client/Avalonia.aip`, `%LocalAppData%`, `C:\mscc-net9`, `mscc-station`, MSCC-AV client code, `source/servers-linux/`, `source/servers-rpi/`, and firmware source were not edited. `C:\mscc-av` was written only by `deploy-to-working-folder.ps1 -NoShortcut`. No protocol command was added. No MSCC process was run.
