# windows-mscc-av

Stew's current MSCC-AV Windows installer goes here. Only the current kit stays in this folder. The installer is not committed.

Current file: `mscc-av-<kit>-install.exe` (the kit number is decided at release; the kit list is `source/client/kit-versions.md`). Earlier kits in this folder are named `mscc-avalonia-R12-0x-0-install.exe`.

Older kits are moved to `releases/_old/`, not deleted.

## What the installer puts in C:\mscc-av

- `MSCC-AV.exe`: the client (app version 1.8.0).
- `MSCC-Remote.exe`: a window that starts and stops the three Windows servers. `Start-MsccServers.bat` does the same from a command line.
- The Windows servers `ms-sdr-MKII.exe`, `mscc-recv.exe`, `Mscc-trans.exe` and their DLLs. The two Visual C++ DLLs the servers need (`msvcr100.dll`, `vcruntime140.dll`) sit next to them, so a PC runs them without installing anything.
- `utilities\`: `bootloader.exe`, `Bootloader_Utils.dll`, `CyUSB.dll` and the two Visual C++ x86 runtime installers `vc_redist.x86.exe` and `vcredist_x86.exe` (for a PC that needs the full runtime).
- `PSoC Firmware\`, `Keyer Firmware\`, `Black Pill Firmware\`: the radio, keyer and Black Pill firmware with their flash tools.
- `factory\`: the factory calibration tables (`README.md` explains them).
- `init-files\`: default server settings.

Settings and calibration are stored in `%LocalAppData%\MSCC-AV\`. The installer does not touch them.
