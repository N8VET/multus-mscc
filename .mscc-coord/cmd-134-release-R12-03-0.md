# cmd-134 -- Bump kit to R12-03-0, write release notes, republish Windows Avalonia (Shack)

> **STOP -- read first.** This brief is for **Shack only**. Follow repo-root `CLAUDE.md` and `AGENTS.md`. If they differ, `CLAUDE.md` wins.
> - **Do not pull, merge, rebase, or push.** Commit only. Stew pushes.
> - **Do not create a GitHub release.** Do not run `gh release create` or `gh release upload`. Do not run Actual Installer. Stew compiles `Avalonia.aip` himself and posts the GitHub release after he pushes.
> - **Do not start or run** `ms-sdr-MKII.exe`, `mscc-recv.exe`, `Mscc-trans.exe`, Avalonia, WPF, or Connect. Shack is the radio PC. Publishing and deploying are allowed. Running is not.
> - **Stew closes MSCC and all three servers before this order starts.** The deploy script refuses to run while any program is running from `C:\mscc-avalonia`. If it refuses, stop and say so. Do not kill any process.
> - **One exception to the "never touch `C:\mscc-avalonia`" rule:** the deploy step writes to `C:\mscc-avalonia` with `deploy-to-working-folder.ps1 -NoShortcut`, and nothing else writes there. This order is the later order that `MSCC-WHERE-THINGS-LIVE.md` asks for.
> - Never run `Initialize.bat`. Never touch `C:\mscc-net9` or any real `%LocalAppData%` folder (including `%LocalAppData%\MSCC-Avalonia`).
> - Do not edit the WPF client (`archive/wpf/`), the Pi server tree, the Ubuntu server tree, protocol headers, or Ron's repo `w4mmp-ron/mscc-station`.
> - **No new protocol commands.** Do not change any server or client behavior. This order is a kit-number bump, release notes, and a Windows republish so the installer filename shows R12-03-0.
> - **The Avalonia app version stays 1.8.0.** Do not edit the `.csproj` `<Version>`. Do not set `Avalonia.aip` `AppVersion` to R12-03-0. The title bar shows `MSCC: 1.8.0` (app version), not the kit number; leave it alone.
> - Never commit `bin/`, `obj/`, `publish/`, `source/servers-windows/output/`, `installer-stage/`, exes, kits, or `.deb` files.
> - Mask every real IP except 192.168.x.x in anything you write (`x.x.x.NNN`). 127.0.0.1, ::1, and 0.0.0.0 may stay. Version numbers that look like IPs are not IPs; leave them.
> - Do not rebuild ms-sdr, recv, or trans. Do not bump any server or package version. Do not edit leftovers listed in `.mscc-coord/MSCC-WISH-LIST-AND-LEFTOVERS.md` except the kit-number and versions-line edits named below.
> - Stop after the report step. Write the report, commit, and reply with only the commit hash and report path.

## What this is

Today's meter and client work (cmd-130 through cmd-133) is in the tree, but the kit number is still **R12-02-0**. Stew already built a Windows installer under that name and wants a new kit **R12-03-0** so the installer filename shows the new number. The app stays 1.8.0. The servers and Linux packages already have today's versions; this order does not rebuild them.

This order does four things on Shack:
1. Bump the kit number R12-02-0 to R12-03-0 in every current kit-number location (including the hardcoded checks in the publish/deploy scripts, or those scripts will refuse).
2. Write the release notes file Stew will paste onto the GitHub release.
3. Publish the Windows Avalonia client and deploy it to `C:\mscc-avalonia` so it matches.
4. Write the report, commit, and stop.

Stew then compiles `Avalonia.aip`, brings the Ubuntu and Pi packages to Shack through the NAS, pushes, and creates GitHub release R12-03-0. Those steps are in the checklist at the end. They are not yours.

## Decisions already made (do not change)

- Kit number and app version are separate. Kit becomes **R12-03-0**. App stays **1.8.0**. The window title (`MainViewModel.WindowTitle`) is `MSCC Avalonia   ·   MSCC: {ClientVersionText} ...` and `ClientVersionText` comes from the assembly informational version, which is 1.8.0. There is no title-bar kit string to bump.
- `Avalonia.aip` `AppVersion` stays a 1.8.0 value (it may already be `1.8.0+<git hash>`). Change only `SetupFileName` to `mscc-avalonia-R12-03-0-install`.
- `source/client/kit-versions.md` is the source of the kit README version table and of the GitHub Release notes table. Bump `kit=` and add meter lines. Leave the already-correct server and firmware lines as they are, including the Windows exe timestamps.
- There was no in-repo release-notes file for R12-02-0. Those notes lived only on the GitHub release (https://github.com/N8VET/multus-mscc/releases/tag/R12-02-0), authored by N8VET on 2026-12-02 at 8:01 PM America/New_York. This order starts `releases/R12-03-0-NOTES.md` as the paste source, in the same shape as that GitHub page.
- Historical mentions of R12-02-0 stay. Do not rewrite `.mscc-coord/cmd-13*.md` reports, the R12-02-0 sections of `releases/ubuntu-amd64/CHANGELOG.md`, or the STALE line in `releases/ubuntu-amd64/install-mscc.sh` (that script is a leftovers item).

## Versions to record (already in the tree; do not bump the programs)

| Component | Version |
|---|---|
| Kit | R12-03-0 (this order) |
| Avalonia app | 1.8.0 |
| Windows servers | ms-sdr 3.220 (exe 2026-12-03 14:16:25), recv 3.158 (`source/servers-windows/SDRcore-recv/sources/extern.h`), trans 3.162 (`source/servers-windows/SDRcore-trans/sources/extern.h`). Exes in `source/servers-windows/output/`: `mscc-recv.exe` 2026-12-02 14:59:16, `Mscc-trans.exe` 2026-12-02 14:59:25. Confirmed `MSCC-VERSION` tags: `ms-sdr 3.220`, `sdrcore-recv 3.158`, `sdrcore-trans 3.162`. |
| Ubuntu | `mscc` 1.0.117 (`mscc_1.0.117_amd64.deb`) — ms-sdr 3.217, recv 3.158, trans 3.164; `mscc-avalonia` 1.8.0-3 (`mscc-avalonia_1.8.0-3_amd64.deb`). From `.mscc-coord/cmd-132-report.md`. |
| Pi | `mscc` 1.0.116 (`mscc_1.0.116_arm64.deb`) — ms-sdr 3.227, recv 3.160, trans 3.167; `mscc-avalonia` 1.8.0-3 (`mscc-avalonia_1.8.0-3_arm64.deb`). From `.mscc-coord/cmd-133-report.md`. The servers package was not rebuilt in cmd-133. |
| PSoC / keyer | Unchanged from `kit-versions.md`. |
| SWR meter HF | R4.3 — `releases/swr-meter-hf/HF_SWR_R4_3.ino.bin` |
| SWR meter LF | R4.3 — `releases/swr-meter-lf/LF_SWR_R4_3.ino.bin` |

## Pre-check

1. `git status` must be clean. `git log -1 --oneline` must show `c3c1d07` (`cmd-133: report`) or a later commit Stew accepted. Record both. **STOP** if the tree has any other change.
2. `source\client\build\publish-win-x64.ps1` and `source\client\build\deploy-to-working-folder.ps1` must exist. `dotnet --list-sdks` must list a 9.x SDK. **STOP** if any is missing.
3. `Get-Process` must show no `ms-sdr-MKII`, `mscc-recv`, `Mscc-trans`, or `MSCC.Avalonia`. **STOP** if any is running.
4. `source/client/kit-versions.md` must still say `kit=R12-02-0` and `gui=1.8.0`. `source/client/Avalonia.aip` `SetupFileName` must still be `mscc-avalonia-R12-02-0-install`. **STOP** if either is already R12-03-0 (someone started this) or if `gui` is not 1.8.0.

## 1. Bump the kit number

Change **R12-02-0** to **R12-03-0** in every current kit-number location below. Do not change historical reports or changelog history.

### `source/client/kit-versions.md`

- `kit=R12-02-0` becomes `kit=R12-03-0`.
- Leave `gui=1.8.0` and the `windows-servers=`, `ubuntu-servers=`, `pi-servers=`, `psoc-firmware=`, and `keyer-firmware=` lines as they are (they already match the table above).
- Add these two lines at the end:

```
swr-meter-hf=R4.3
swr-meter-lf=R4.3
```

### `source/client/Avalonia.aip`

- `SetupFileName=mscc-avalonia-R12-02-0-install` becomes `SetupFileName=mscc-avalonia-R12-03-0-install`.
- Do not change `AppVersion`.

### Hardcoded script checks (required, or deploy will refuse)

Update the string literals:

- `source/client/build/deploy-to-working-folder.ps1` — the `SetupFileName` check (around line 200) and the `if ($kitMap["kit"] -ne "R12-02-0")` guard (around line 272).
- `source/client/build/stage-avalonia-installer.ps1` — the `SetupFileName` check (around line 259) and the `if ($kit -ne "R12-02-0")` guard (around line 439).

Do not run `stage-avalonia-installer.ps1`.

### Current docs that name the live kit

- `source/client/README.md`
- `source/client/build/README.md`
- `source/client/installer/README.md` (all current `mscc-avalonia-R12-02-0-install` strings, including the `testing\windows\` output name)
- Repo-root `README.md` (the kit line)
- Repo-root `CLAUDE.md` (the Versions "Kit **R12-02-0**" line only; do not fix the stale SWR path row, that is a leftovers item)
- Repo-root `AGENTS.md` (the "kit **R12-02-0**" line)
- `.mscc-coord/MSCC-WHERE-THINGS-LIVE.md` — the versions line at the top (kit **R12-03-0**; leave the already-correct server and app numbers) and the "Kit number" row in the Avalonia table. Do not rewrite the stale SWR meters table or the stale Ubuntu/Pi "kit-versions currently records" sentences; those are leftovers.
- `releases/pi-arm64/README.md` ("Kit R12-02-0:")
- `releases/pi-arm64/INSTALL.md` (the "not part of kit R12-02-0" line)
- `releases/windows-avalonia/README.md` — this file is stale (`mscc-avalonia-1.8.0-install.exe`). Set the current file to `mscc-avalonia-R12-03-0-install.exe` (Avalonia 1.8.0, kit R12-03-0). Do not create that exe; Stew compiles it later.

After the edits, search the current (non-history) tree for leftover `R12-02-0` that still means "this is the live kit". Allowed remaining hits: `.mscc-coord/cmd-13*.md` and other historical briefs/reports, `releases/ubuntu-amd64/CHANGELOG.md` historical headings, `releases/ubuntu-amd64/install-mscc.sh` STALE comment, and `.mscc-coord/PROPOSAL-multus-mscc-layout-2026-12-02.md`. Report any other hit.

## 2. Write the release notes

Create `releases/R12-03-0-NOTES.md` with exactly the text below (straight quotes, same tables). This is what Stew pastes onto the GitHub release. Do not invent extra sections.

```
# R12-03-0

Update to [R12-02-0](https://github.com/N8VET/multus-mscc/releases/tag/R12-02-0). The Avalonia program version is still 1.8.0. The kit number is R12-03-0.

## Versions in this release

| Component | Version |
|---|---|
| Kit | R12-03-0 |
| Avalonia client (Windows) | 1.8.0 |
| Avalonia client (Ubuntu) | 1.8.0 (package `mscc-avalonia` 1.8.0-3) |
| Windows servers | ms-sdr 3.220 (built 2026-12-03), recv 3.158, trans 3.162 |
| Ubuntu servers | package `mscc` 1.0.117 — ms-sdr 3.217, recv 3.158, trans 3.164 |
| Pi servers | package `mscc` 1.0.116 — ms-sdr 3.227, recv 3.160, trans 3.167 |
| Avalonia client (Raspberry Pi) | 1.8.0 (package `mscc-avalonia` 1.8.0-3, arm64) |
| PSoC firmware | Geminus-Legacy 5.154, Geminus-MKII 2.156, Proficio-Legacy 1.237, Proficio-MKII-ATU 4.247, Proficio-MKII-PTT 3.246, Ultimus-Legacy 6.237, Ultimus-MKII-ATU 7.247, Ultimus-MKII-PTT 8.246 |
| Keyer firmware | Keyer-MCU-app-20261126 / Keyer-MCU-full-20261126 |
| SWR meter HF | R4.3 |
| SWR meter LF | R4.3 |

## What changed since R12-02-0

- HF SWR meter firmware is now R4.3 (was R4.2). LF SWR meter firmware is now R4.3 (was R4.1).
- Windows ms-sdr is 3.220 (was 3.219). Ubuntu ms-sdr is 3.217 (was 3.216), in package `mscc` 1.0.117 (was 1.0.115). On all three platforms the server now sends meter readings to the client by default, accepts any meter when no IP is set, and selects the HF or LF meter by band and radio.
- The Avalonia client still reports 1.8.0. The Windows installer is `mscc-avalonia-R12-03-0-install.exe`. The Linux client packages are `mscc-avalonia` 1.8.0-3 (was 1.8.0-2) for Ubuntu amd64 and Raspberry Pi arm64. The Settings SWR meter box is gone. Set the meter itself: UDP target is the network broadcast address (for example 192.168.1.255) or the PC that runs the servers, port 6999. The FM button is grayed out.
- The Pi servers package is still `mscc` 1.0.116.

## Which file do I download?

| If you have | Download |
|---|---|
| Windows PC | `mscc-avalonia-R12-03-0-install.exe` |
| Ubuntu / Debian PC (64-bit Intel/AMD) | `mscc_1.0.117_amd64.deb` **and** `mscc-avalonia_1.8.0-3_amd64.deb` |
| Raspberry Pi (64-bit OS) | `mscc_1.0.116_arm64.deb` **and** `mscc-avalonia_1.8.0-3_arm64.deb` |
| HF SWR meter | `HF_SWR_R4_3.ino.bin` |
| LF SWR meter | `LF_SWR_R4_3.ino.bin` |

Do not install the `amd64` packages on a Raspberry Pi, or the `arm64` packages on a PC.

## How to install

- **Windows:** run `mscc-avalonia-R12-03-0-install.exe`. It installs to `C:\mscc-avalonia` and keeps your existing settings. The servers, factory files and radio firmware are included. Notes: [releases/windows-avalonia/README.md](https://github.com/N8VET/multus-mscc/blob/main/releases/windows-avalonia/README.md).
- **Ubuntu:** install the servers package first, then the client. Full steps: [releases/ubuntu-amd64/INSTALL.md](https://github.com/N8VET/multus-mscc/blob/main/releases/ubuntu-amd64/INSTALL.md).
  ```
  sudo apt install ./mscc_1.0.117_amd64.deb
  sudo apt install ./mscc-avalonia_1.8.0-3_amd64.deb
  ```
- **Raspberry Pi:** install the servers package first, then the client. Full steps: [releases/pi-arm64/INSTALL.md](https://github.com/N8VET/multus-mscc/blob/main/releases/pi-arm64/INSTALL.md).
  ```
  sudo apt install ./mscc_1.0.116_arm64.deb
  sudo apt install ./mscc-avalonia_1.8.0-3_arm64.deb
  ```
- **SWR meters:** see [swr-meter-hf](https://github.com/N8VET/multus-mscc/blob/main/releases/swr-meter-hf/README.md) and [swr-meter-lf](https://github.com/N8VET/multus-mscc/blob/main/releases/swr-meter-lf/README.md). On the meter, set the UDP target to the network broadcast address (for example 192.168.1.255) or the host that runs the servers, port 6999. Build the firmware in the Arduino IDE with LVGL 9.4.0 and ESP32 core 3.3.12 (LVGL 9.6.0 will not compile).

Problem reports: <https://multussdr.groups.io/g/main/topics>

## Not in this release

- FM mode is not finished yet. The Avalonia FM button is grayed out.
- Utilities / offline kit (firmware tools and Visual C++ redistributables for PCs without internet).
```

## 3. Publish

From `source\client`:

```
powershell -ExecutionPolicy Bypass -File .\build\publish-win-x64.ps1
```

**STOP** if it fails. Output is `source\client\publish\` (git-ignored). Do not commit it.

## 4. Deploy to the working folder

From `source\client`, check first, then deploy:

```
powershell -ExecutionPolicy Bypass -File .\build\deploy-to-working-folder.ps1 -PathCheck -NoShortcut
powershell -ExecutionPolicy Bypass -File .\build\deploy-to-working-folder.ps1 -NoShortcut
```

The target is the script default, `C:\mscc-avalonia`. The script reads the servers from `source\servers-windows\output\` (the existing ms-sdr 3.220, recv 3.158, trans 3.162). Do not pass `-Target`. Do not pass a servers path. If the script refuses (a program is running, a kit-number check fails, or a server exe check fails), **stop**, report the exact message, and do not work around it.

After the deploy, verify all of these and record them in the report. Do not run any exe.

- `C:\mscc-avalonia\ms-sdr-MKII.exe` carries `MSCC-VERSION ms-sdr 3.220` (`findstr`).
- `C:\mscc-avalonia\mscc-recv.exe` carries `MSCC-VERSION sdrcore-recv 3.158`.
- `C:\mscc-avalonia\Mscc-trans.exe` carries `MSCC-VERSION sdrcore-trans 3.162`.
- `C:\mscc-avalonia\kit-versions.md` says `kit=R12-03-0` and `gui=1.8.0`.
- `source\client\Avalonia.aip` `SetupFileName` is `mscc-avalonia-R12-03-0-install`.

Do not run Actual Installer.

## 5. Report

Write `.mscc-coord/cmd-134-report.md` with:

- starting `git status` and `git log -1 --oneline`
- the list of files you edited for the kit bump, and any remaining `R12-02-0` hits you left on purpose
- confirmation that `AppVersion` and the window title were not changed to R12-03-0
- the path of the notes file
- the publish and deploy results (the scripts' last lines; no IP except 192.168.x.x)
- the verify results from step 4
- anything you did not do, and why
- the Stew checklist below, copied in

Commit (one or more commits is fine; keep the kit edits, the notes file, and the report in git; do not stage publish output, `C:\mscc-avalonia`, or any installer exe) with messages such as:

- `cmd-134: bump kit to R12-03-0 and add release notes`
- `cmd-134: report`

If you prefer a single commit after the report is written, use `cmd-134: bump kit to R12-03-0, add release notes, report`.

Reply in chat with only the final commit hash and the report path.

## Stew's steps after this order (printable)

These are Stew's, not Build's.

- [ ] Close MSCC and the three servers if they are running.
- [ ] Compile `source\client\Avalonia.aip` in Actual Installer. Output is `testing\windows\mscc-avalonia-R12-03-0-install.exe`.
- [ ] Move `releases\windows-avalonia\mscc-avalonia-R12-02-0-install.exe` to `releases\_old\`.
- [ ] Copy the new installer to `releases\windows-avalonia\mscc-avalonia-R12-03-0-install.exe`. Do not commit the exe.
- [ ] Through the NAS, bring the current Ubuntu packages from stew-HP `releases/ubuntu-amd64/` to Shack `releases/ubuntu-amd64/`:
      - `mscc_1.0.117_amd64.deb`
      - `mscc-avalonia_1.8.0-3_amd64.deb`
      On Shack, move any older packages still in that folder (there were `mscc_1.0.102_amd64.deb` and `mscc-avalonia_1.7.08_amd64.deb` on 2026-12-03) to `releases\_old\`.
- [ ] Through the NAS, bring the current Pi packages from the Pi `releases/pi-arm64/` to Shack `releases/pi-arm64/`:
      - `mscc_1.0.116_arm64.deb` (unchanged servers package; include it so the GitHub release has the full set, as R12-02-0 did)
      - `mscc-avalonia_1.8.0-3_arm64.deb`
- [ ] Confirm the two meter images are already on Shack and in git: `releases/swr-meter-hf/HF_SWR_R4_3.ino.bin` and `releases/swr-meter-lf/LF_SWR_R4_3.ino.bin`.
- [ ] Push the cmd-134 commits to GitHub (`N8VET/multus-mscc`, branch `main`). Build does not push.
- [ ] Create GitHub release **R12-03-0** (title `R12-03-0`) from Shack. `gh` on Shack is already logged in as N8VET. Paste the body from `releases/R12-03-0-NOTES.md`. Attach exactly these seven files (same set R12-02-0 used, with today's names):

      - `releases/windows-avalonia/mscc-avalonia-R12-03-0-install.exe`
      - `releases/ubuntu-amd64/mscc_1.0.117_amd64.deb`
      - `releases/ubuntu-amd64/mscc-avalonia_1.8.0-3_amd64.deb`
      - `releases/pi-arm64/mscc_1.0.116_arm64.deb`
      - `releases/pi-arm64/mscc-avalonia_1.8.0-3_arm64.deb`
      - `releases/swr-meter-hf/HF_SWR_R4_3.ino.bin`
      - `releases/swr-meter-lf/LF_SWR_R4_3.ino.bin`

      Example (run only after the push and after the files are in those folders):

      ```
      gh release create R12-03-0 --title "R12-03-0" --notes-file releases/R12-03-0-NOTES.md `
        releases/windows-avalonia/mscc-avalonia-R12-03-0-install.exe `
        releases/ubuntu-amd64/mscc_1.0.117_amd64.deb `
        releases/ubuntu-amd64/mscc-avalonia_1.8.0-3_amd64.deb `
        releases/pi-arm64/mscc_1.0.116_arm64.deb `
        releases/pi-arm64/mscc-avalonia_1.8.0-3_arm64.deb `
        releases/swr-meter-hf/HF_SWR_R4_3.ino.bin `
        releases/swr-meter-lf/LF_SWR_R4_3.ino.bin
      ```

      The GitHub website works just as well. Build and Build Commander do not create this release.
