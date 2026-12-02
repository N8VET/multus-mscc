# Client build scripts

One source tree: `source/client/`. These scripts publish a flavor. They do not promote a kit into `releases/`.

Official kits are copied to `releases/` only when a build is stable. This order does not write into `C:\mscc-avalonia`. Do not pass that folder as `-Target`. Pass `-NoShortcut` on every deploy. A firmware-only utilities kit is planned later under `releases/utilities/` and is not built here.

| Script | Flavor | Scratch output (gitignored) | Finished test kit |
|---|---|---|---|
| `publish-win-x64.ps1` | Windows x64 | `source/client/publish/win-x64` and `publish/win-x64-sc` | not a kit by itself |
| `publish-linux-x64.ps1` | Ubuntu / Debian amd64 | `source/client/publish/linux-x64` and `publish/linux-x64-sc` | not a kit by itself |
| `publish-linux-arm64.ps1` | Raspberry Pi 64-bit | `source/client/publish/linux-arm64` and `publish/linux-arm64-sc` | not a kit by itself |
| `deploy-to-working-folder.ps1` | Windows kit copy | — | default live folder is `C:\mscc-avalonia` (do not use it in this order). A test kit target is `testing/windows`. Always pass `-NoShortcut`. |
| `stage-avalonia-installer.ps1` | Actual Installer payload | `source/client/installer-stage` only | not `C:\mscc-avalonia` |
| `build-mscc-avalonia-deb.ps1` | Linux package | publish under `source/client/publish/` | copies the `.deb` to `testing/amd64` or `testing/arm64` |

`$Repo` in the deploy, stage, and deb scripts is the repo root (the folder that contains `.git` and `factory/`). Windows `ServerSource` defaults to `<repo>\source\servers-windows\output`.

The version table comes from `source/client/kit-versions.md`. The app version stays 1.8.0. The kit number starts at R12-02-0.

`-PathCheck` on deploy or stage prints every resolved path and writes nothing.

From the repo root:

```powershell
powershell -ExecutionPolicy Bypass -File .\source\client\build\publish-win-x64.ps1
powershell -ExecutionPolicy Bypass -File .\source\client\build\deploy-to-working-folder.ps1 -PathCheck -NoShortcut
powershell -ExecutionPolicy Bypass -File .\source\client\build\deploy-to-working-folder.ps1 -DryRun -NoShortcut -Target .\testing\windows
```
