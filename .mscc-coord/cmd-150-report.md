# cmd-150 report — Maximus Major 9, CW pitch 400/600/700/800, CW click-to-tune

Date: 2026-12-21. Windows, Shack. No push. No MSCC process was started.

## Pre-check

Passed.

- Branch `main`, ahead of `origin/main` by 1 (the brief). `git status --short` empty.
- HEAD `b5f9715e45932b5075c84f0cc2a8a0de430b8c6f` — `coord: cmd-150 Maximus Major 9, CW pitch 400/600/700/800, and CW click-to-tune`
- HEAD~1 `3bac45ac9bbd92ef333187ccacee3fba1158a796` — `docs: MSCC-AV feature flyer (PDF and DOCX)`
- `Get-Process` for `MSCC-AV`, `MSCC-Remote`, `ms-sdr-MKII`, `mscc-recv`, `Mscc-trans` printed nothing. Nothing was killed.

## Files created

- `factory/freq/maximus/freq_cal.ini` — PPM 0, temperature 40
- `factory/iq/maximus/iq.ini` — bands 0–9 from proficio-mkii, bands 10–11 from geminus-mkii (offsets 1 and 4)
- `factory/power/maximus/power_cal.ini` — VERSION=3, bands 0–9 from proficio-mkii, bands 10–11 levels 37 and 44

## Files modified

- `factory/README.md` — maximus row under ultimus-mkii: major 9, all-band, PPM ~0, HF from proficio-mkii, LF from geminus-mkii
- `source/servers-windows/ms-sdr-MKII/source/factory_seed.c` — `known_park_major` accepts major 9; `case 9: return "maximus";`
- `source/servers-windows/ms-sdr-MKII/source/user_controls.c` — `CMD_SET_CW_PITCH` index 2 = -700, index 3 = -800
- `source/servers-windows/ms-sdr-MKII/source/version.h` — not edited by hand. PreBuildEvent `increment-version.ps1` printed `VERSION_MINOR 221 -> 222`
- `source/servers-windows/SDRcore-recv/sources/udp_thread.c` — `CMD_SET_CW_PITCH` index 2 = 700.00 / 700.00f, index 3 = 800.00 / 800.00f
- `source/servers-windows/SDRcore-recv/sources/extern.h` — `VERSION_MINOR 162` with the 3.162 (2026-12-21) note prepended
- `source/client/src/MSCC.Avalonia/Services/StartupTune.cs` — `RadioPersonality` Hf / Lf / AllBand. All-band is never illegal. LF still illegal at or above 1.8 MHz. HF still illegal below 1.8 MHz when freq > 0. Idle 0 stays legal.
- `source/client/src/MSCC.Avalonia/Services/ClientSettingsStore.cs` — `RADIO_MODEL=` Maximus / Geminus / Proficio; `GEN_INDEX_MAXIMUS=` (default 7, USER)
- `source/client/src/MSCC.Avalonia/ViewModels/MainViewModel.cs` — CW pitch 400/600/700/800; Major 9 Maximus; all 12 bands enabled for AllBand; combined GEN list; S/W bank follows the active frequency at 1.8 MHz; minimum-firmware line `Maximus 9.32`; Save settings accepts major 9 and parks `maximus`
- `source/client/src/MSCC.Avalonia/Views/MainWindow.axaml` — CW pitch tooltip `400/600/700/800 Hz`. The brief's git path omitted `Views/`. This is the file at line 1970.
- `source/client/src/MSCC.Avalonia/Controls/SpectrumDisplayControl.axaml.cs` — click-to-tune no longer subtracts CW pitch; peak-marker screen position uses true frequency; right-click peak search adds `CwPitchHz / fullSpan`
- `source/client/kit-versions.md` — only the `windows-servers=` line

`set_cw_bandwidth` in `udp_thread.c` was left as the brief specified (only the `CMD_SET_CW_PITCH` assignments). Index 2 / 3 filter edges are still the old 800 Hz / 1000 Hz windows (200 Hz width 700–900 and 900–1100; 400 Hz width 600–1000 and 800–1200). Side tone and `G_CW_pitch` are 700 / 800.

## MSBuild

`C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe`

- `ms-sdr-MKII.sln` Configuration=MFC Platform=Win32: exit 0. Pre-existing warning C4101 in `main-controller.c`. 0 errors.
- `sdrcore-recv.sln` Configuration=MFC Platform=x86: exit 0. Pre-existing conversion warnings. 0 errors. `bench` / trans not built.

`version.h` shows `#define VERSION_MINOR 222`.

| File | Tag | Size | Last write | SHA-256 |
|---|---|---:|---|---|
| `source\servers-windows\output\ms-sdr-MKII.exe` | `MSCC-VERSION ms-sdr 3.222` and `MSCC-AV/server` | 400896 | 2026-12-21 16:45:24 | `31F0B3CE43120F61CE3F5844613CDA3B0C113FBFA0F54000533BB454D5B61294` |
| `source\servers-windows\output\mscc-recv.exe` | `MSCC-VERSION sdrcore-recv 3.162` and `MSCC-AV/server` | 260608 | 2026-12-21 16:45:33 | `86E34DC2414E596B974C4BFCA9E961EE9A48ECAAFBA6AC3513C5F0A1BEA9BF7F` |

`Mscc-trans.exe` still has `MSCC-VERSION sdrcore-trans 3.168`. Not rebuilt.

## Publish and deploy

`Get-Process` printed nothing before publish.

- `publish-win-x64.ps1` exit 0. Framework-dependent, self-contained, and MSCC-Remote outputs written under `source\client\publish\`. Existing nullable / unused warnings only. App version stayed 1.8.0.
- `deploy-to-working-folder.ps1 -NoShortcut` exit 0. 320 files copied, 0 removed. Kit `R12-13-0`. GUI `1.8.0`. Shortcut skipped. Target `C:\mscc-av`.

`C:\mscc-av` checks:

- `ms-sdr-MKII.exe` size 400896, SHA-256 `31F0B3CE43120F61CE3F5844613CDA3B0C113FBFA0F54000533BB454D5B61294` (matches output). `findstr` found `MSCC-VERSION ms-sdr 3.222`.
- `mscc-recv.exe` size 260608, SHA-256 `86E34DC2414E596B974C4BFCA9E961EE9A48ECAAFBA6AC3513C5F0A1BEA9BF7F` (matches output). `findstr` found `MSCC-VERSION sdrcore-recv 3.162`.
- `C:\mscc-av\factory\freq\maximus\freq_cal.ini`, `iq\maximus\iq.ini`, and `power\maximus\power_cal.ini` exist and match `factory\` (SHA-256 `88E6B194836B7DAE0E6EC335C140F31453D7D4E5BFE94F55417398877E6B2623`, `CDC9D4F87388E770EF45085EBFBAF97757B274BA682DC6A344D8904EDFB0726D`, `EE23CEEA709C3CE42FF2C1B629F4B68589B1E25062D67EA6ACAF69CC03EBD5E9`).

`Get-Process` after deploy printed nothing.

## Not touched

No push. No `MSCC-AV`, `MSCC-Remote`, or server exe was run. Never Connect.

Untouched: `source/client/Avalonia.aip`, `%LocalAppData%`, `C:\mscc-net9`, `mscc-station`, `source/servers-linux/`, `source/servers-rpi/`, `source/servers-windows/SDRcore-trans/`, PSoC firmware, keyer firmware.

Not committed: `bin/`, `obj/`, `publish/`, `source/servers-windows/output/`, and any `.exe`, `.dll`, `.deb`, kit, or installer.
