# cmd-136 report — STOP at the recv MSBuild

Shack. Commit only. No push, no pull. This order stopped at step 2. The recv solution rejected `MFC|Win32`. The trans build, the static exe checks, the version-recording edits, the publish, and the deploy were not run.

## Pre-check

- `git status -sb` was `## main...origin/main [ahead 7]`. No other change. `source/client/Avalonia.aip` was not modified.
- `git log -1 --oneline` was `85340ff cmd-136: rebuild Windows servers for MSCC-AV brief`. That is later than `35c2c71 cmd-135: report`.
- `.mscc-coord/cmd-136-report.md` did not exist.
- MSBuild exists at `C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe`.
- No `ms-sdr-MKII`, `mscc-recv`, `Mscc-trans`, `MSCC-AV`, or `MSCC.Avalonia` process.
- Version sources before the edit: `VERSION_MINOR 220`, `158`, `162`. The three `main.c` files contain `"/MSCC-AV/server"`. `git grep MSCC-Avalonia` on those three files had no hit.
- Old exes, same file in `source\servers-windows\output\` and in `C:\mscc-av`:

| Exe | Size | Last write |
|---|---|---|
| `ms-sdr-MKII.exe` | 400896 | 2026-12-03T14:16:25.7420464-05:00 |
| `mscc-recv.exe` | 258048 | 2026-12-02T14:59:16.1492906-05:00 |
| `Mscc-trans.exe` | 270336 | 2026-12-02T14:59:25.5399854-05:00 |

- `C:\mscc-avalonia\MSCC.Avalonia.exe` SHA256 `F2C4F7EA2EE514A2074B2855B98960E92B594F034C7BBC8BDCE0B6A3E9F0C30C`. File count of `C:\mscc-avalonia` is 331 (files only).
- `kit=R12-02-0`. `gui=1.8.0`. Not changed.

## Version edits (in the working tree, not committed)

The three version sources were edited before the build, as step 1. They are still uncommitted. The order's content commit is for a finished build plus the step 4 version lines. That commit was not made.

`git diff` of the three files:

```
diff --git a/source/servers-windows/ms-sdr-MKII/source/version.h b/source/servers-windows/ms-sdr-MKII/source/version.h
--- a/source/servers-windows/ms-sdr-MKII/source/version.h
+++ b/source/servers-windows/ms-sdr-MKII/source/version.h
@@ -6,5 +6,5 @@
 // VERSION_MINOR is auto-incremented on every build (PreBuildEvent).
 // Packed wire format: high byte = minor (0-255), low byte = major.
 #define VERSION_MAJOR 3
-#define VERSION_MINOR 220
+#define VERSION_MINOR 221
 #define VERSION_MS_SDRCORE ((((VERSION_MINOR) << 8) & 0xff00) | ((VERSION_MAJOR) & 0x00ff))

diff --git a/source/servers-windows/SDRcore-recv/sources/extern.h b/source/servers-windows/SDRcore-recv/sources/extern.h
--- a/source/servers-windows/SDRcore-recv/sources/extern.h
+++ b/source/servers-windows/SDRcore-recv/sources/extern.h
@@ -37,7 +37,7 @@
 // Release number is in the range of 0 to 9

 #define VERSION_MAJOR 3
-#define VERSION_MINOR 158   /* 3.158 (2026-11-30): Pi catch-up — FM receive filters and squelch, stored CW carrier (off unless CW_CARRIER=1), MSCC-VERSION tag. 3.157 (2026-11-29): servers create the logs folder before opening the log file */
+#define VERSION_MINOR 159   /* 3.158 (2026-11-30): Pi catch-up — FM receive filters and squelch, stored CW carrier (off unless CW_CARRIER=1), MSCC-VERSION tag. 3.157 (2026-11-29): servers create the logs folder before opening the log file.  3.159 (2026-12-11): server data folder %LocalAppData%\MSCC-AV\server (MSCC-AV rename). */
 /* 3.154 (2026-11-13): build-warning fixes, CMD_SET_BW_LOCUT unknown value keeps the low cut */
 #define VERSION_MS_SDRCORE_RECV ((((VERSION_MINOR) << 8) & 0xff00) | ((VERSION_MAJOR) & 0x00ff))

diff --git a/source/servers-windows/SDRcore-trans/sources/extern.h b/source/servers-windows/SDRcore-trans/sources/extern.h
--- a/source/servers-windows/SDRcore-trans/sources/extern.h
+++ b/source/servers-windows/SDRcore-trans/sources/extern.h
@@ -34,7 +34,7 @@
 // Release number is in the range of 0 to 9

 #define VERSION_MAJOR 3
-#define VERSION_MINOR 162   /* 3.162 (2026-11-30): Pi catch-up — FM/CTCSS, cal files written once (5 s, skip unchanged), QRO cal record 0xF8, remote mic BUFFER_MS, stored CW carrier (off unless CW_CARRIER=1), MSCC-VERSION tag. 3.161 (2026-11-29): servers create the logs folder before opening the log file */
+#define VERSION_MINOR 163   /* 3.162 (2026-11-30): Pi catch-up — FM/CTCSS, cal files written once (5 s, skip unchanged), QRO cal record 0xF8, remote mic BUFFER_MS, stored CW carrier (off unless CW_CARRIER=1), MSCC-VERSION tag. 3.161 (2026-11-29): servers create the logs folder before opening the log file.  3.163 (2026-12-11): server data folder %LocalAppData%\MSCC-AV\server (MSCC-AV rename). */
 #define VERSION_MS_SDRCORE_TRANS ((((VERSION_MINOR) << 8) & 0xff00) | ((VERSION_MAJOR) & 0x00ff))
```

## MSBuild

Commands, in order:

```
$msbuild = "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe"
& $msbuild source\servers-windows\ms-sdr-MKII\ms-sdr-MKII.sln /p:Configuration=MFC /p:Platform=Win32 /p:PreBuildEventUseInBuild=false /m
& $msbuild source\servers-windows\SDRcore-recv\sdrcore-recv.sln /p:Configuration=MFC /p:Platform=Win32 /m
& $msbuild source\servers-windows\SDRcore-trans\sdrcore-trans.sln /p:Configuration=MFC /p:Platform=Win32 /m
```

ms-sdr: Build succeeded. 1 warning, 0 errors. The warning is the expected one:

```
main-controller.c(605,9): warning C4101: 'band': unreferenced local variable
```

After that build, `version.h` still says `VERSION_MINOR 221`. The pre-build increment did not run. `source\servers-windows\output\ms-sdr-MKII.exe` is now size 400896, last write `2026-12-11T16:18:37.4133867-05:00`. `C:\mscc-av\ms-sdr-MKII.exe` is still the old file (`2026-12-03T14:16:25.7420464-05:00`). The folder-string and `MSCC-VERSION` searches were not run, because the order stopped before step 3.

recv: Build FAILED. 0 warnings, 1 error. Exact message:

```
C:\Users\n8vet\OneDrive\Documents\github\multus-mscc\source\servers-windows\SDRcore-recv\sdrcore-recv.sln.metaproj : error MSB4126: The specified solution configuration "MFC|Win32" is invalid. Please specify a valid solution configuration using the Configuration and Platform properties (e.g. MSBuild.exe Solution.sln /p:Configuration=Debug /p:Platform="Any CPU") or leave those properties blank to use the default solution configuration.
```

`sdrcore-recv.sln` has one solution platform, `MFC|x86`, and that entry maps the project to `MFC|Win32`. The command was not changed. `mscc-recv.exe` is still the old file.

trans: not started. `Mscc-trans.exe` is still the old file. `sdrcore-trans.sln` also names the MFC solution platform `MFC|x86` and maps it to project `MFC|Win32`. That command was not tried.

## Not done, and why

The order says to stop on an MSBuild error and not work around it. So these were not done:

- No second MSBuild. No build of the `.vcxproj` instead of the solution. No `/p:Platform=x86`.
- Step 3 static checks of the three exes.
- Step 4 edits to `kit-versions.md`, `CLAUDE.md`, `AGENTS.md`, `README.md`, and `MSCC-WHERE-THINGS-LIVE.md`. `kit=` is still `R12-02-0`. The Windows line still says `ms-sdr 3.220`.
- Publish and both deploy commands. No `-AllowPreRenameServers`, and no deploy at all. `C:\mscc-av` was not written.
- No hash comparison of the deployed exes.
- The content commit `cmd-136: Windows servers 3.221 / 3.159 / 3.163 for MSCC-AV server folder` was not made. The three version-source edits are uncommitted in the working tree.
- No exe was run. `Avalonia.aip` was not edited, staged, or committed. No `.vcxproj` or `.sln` was edited. The app version is still 1.8.0. No `.deb` was built. `mscc-init` was not built.

## Stew's steps after this order (printable)

- [ ] Close MSCC and the three servers before Build starts.
- [ ] Build runs this brief (cmd-136). Commit only. No push.
- [ ] Review the report. Push the cmd-135 and cmd-136 commits.
- [ ] Edit `source\client\Avalonia.aip` by hand in Actual Installer (the field table is at the end of `.mscc-coord/cmd-135-rename-mscc-av.md`): `AppName` and `AppDescription` `MSCC-AV`, `SetupFileName` `mscc-av-<kit>-install`, `SourceDir` `C:\mscc-av`, `InstallDir` `<SystemDrive>\mscc-av`, `MainExe` `<InstallDir>\MSCC-AV.exe`, the two `MSCC Avalonia Folder` shortcuts `MSCC-AV Folder`.
- [ ] Compile `Avalonia.aip`. Output goes to `testing\windows\mscc-av-<kit>-install.exe`.
- [ ] Test the installer on NEW-HP or another PC, not Shack:
      - [ ] Installs to `C:\mscc-av`. Shortcuts say MSCC-AV. The exe is `MSCC-AV.exe`.
      - [ ] Title bar reads `MSCC-AV   ·   MSCC: 1.8.0 ...`.
      - [ ] With an old `%LocalAppData%\MSCC-Avalonia` present, the first start copies it to `%LocalAppData%\MSCC-AV`, and the old folder is still there.
      - [ ] The servers write into `%LocalAppData%\MSCC-AV\server`. The server versions shown are ms-sdr 3.221, recv 3.159, trans 3.163.
      - [ ] The brushed-metal face and the band plan still show.
- [ ] Kit number is decided at the next release (`kit=` still says R12-02-0).
