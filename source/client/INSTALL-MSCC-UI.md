# Install the Avalonia UI

Build and test kits come from `source/client/build/`. A test `.deb` lands in `testing/arm64/` (Pi) or `testing/amd64/` (Ubuntu). Official kits live in `releases/pi-arm64/` and `releases/ubuntu-amd64/`.

The install prefix `/opt/mscc-ui/` is the path on the Linux machine. It is not a folder in this repo. The launcher command is `mscc-ui`.

Pi operators: [`releases/pi-arm64/INSTALL.md`](../../releases/pi-arm64/INSTALL.md).
Ubuntu operators: [`releases/ubuntu-amd64/INSTALL.md`](../../releases/ubuntu-amd64/INSTALL.md) and [`INSTALL-UBUNTU.md`](../../INSTALL-UBUNTU.md).

## Build a test package

From the repo root, on a machine that is allowed to build:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\source\client\build\build-mscc-avalonia-deb.ps1
```

The `.deb` is copied to `testing\arm64`. It is not written next to the source. Add `-Arch amd64` to build the Ubuntu package into `testing\amd64`.

When that test kit is the one to keep, copy the file into `releases/pi-arm64/` or `releases/ubuntu-amd64/`. The `.deb` is not committed. Attach it to a GitHub Release on <https://github.com/N8VET/multus-mscc>.

## On the Pi or Ubuntu PC

Put the `.deb` in a folder on that computer and install it:

```bash
sudo apt install -y ./mscc-avalonia_*_arm64.deb
```

Use the `amd64` filename on Ubuntu. An older package may still be named `mscc-ui_*.deb`. Install the filename you copied. Do not install an arm64 package on Ubuntu, or an amd64 package on a Pi.

Servers are the separate `mscc` package. Install that from the same `releases/` folder before you expect the UI to talk to a local radio.

## Run

1. Start the servers.
2. Start the UI from the menu, or run `mscc-ui`.

On the same computer the host default is `127.0.0.1` port `8888`.

## Features

| Feature | Notes |
|---|---|
| Remote audio | Left rail. With Phones, device 2 is the mic from Windows MsccRemotePhones. Disabled on Digital. Notes: `source/servers-windows/mscc-remote-audio/`. |
| External electronic keyer | CW tab. |
| CQ memory | CW tab R/P slots. |

## What gets installed

| Path | Purpose |
|---|---|
| `/opt/mscc-ui/` | Self-contained Avalonia app |
| `/usr/bin/mscc-ui` | Launcher |
| `/usr/share/applications/mscc-ui.desktop` | Menu entry |
| `/usr/share/icons/hicolor/*/apps/mscc-ui.png` | Icon |

## Settings

These survive a reinstall:

- `~/.config/MSCC/mscc-avalonia.ini`
- `~/.config/MSCC/mscc-favorites.ini`

## Uninstall

```bash
sudo apt remove mscc-ui
```

If the package name is `mscc-avalonia`, remove that name instead. This does not remove the servers package `mscc` or the settings above.

## Firmware

Firmware upload belongs to the servers package, not to this UI package. Shipping images and flash tools are under `source/firmware/`.
