# cmd-141 report — STOP, MSCC-AV is running from C:\mscc-av

Shack. Commit only. No push, no pull. Stopped before any edit, build, publish, or deploy. The process was not closed or killed. `source/client/Avalonia.aip` and `source/client/Avalonia.aip.bak-2026-12-11-1706` were not touched.

## Step 0

```
git log --oneline -3
f382221 cmd-141 brief: Favorites header text color
8b5809d cmd-140: report
981d434 cmd-140 brief: Windows MSCC-AV rebuild + deploy (cmd-139 filter fixes)

git log -1 --format=%s
cmd-141 brief: Favorites header text color

git rev-parse HEAD~1
8b5809d58b43a61cd0baf2c0f19d317f325e3651

git status -sb
## main...origin/main [ahead 3]
 M source/client/Avalonia.aip
?? source/client/Avalonia.aip.bak-2026-12-11-1706

git status --short
 M source/client/Avalonia.aip
?? source/client/Avalonia.aip.bak-2026-12-11-1706
```

`.mscc-coord/cmd-141-favorites-header-color.md` exists. `.mscc-coord/cmd-141-report.md` did not exist. `MainWindow.axaml` lines 905-912 are the eight Favorites header `TextBlock`s, each with `UiFaceTextBrush`.

Server check:

```
git diff --stat 975ef34 HEAD -- source/servers-windows
```

It printed nothing.

Before values:

| File | Length | LastWriteTime | FileVersion | ProductVersion |
|---|---|---|---|---|
| `C:\mscc-av\MSCC-AV.exe` | 222720 | 2026-12-12T08:54:30.7245910-05:00 | 1.8.0.0 | 1.8.0+981d4344874fbd45f6977d21f3f37ed836b98b17 |
| `C:\mscc-av\MSCC-AV.dll` | 1700352 | 2026-12-12T08:54:30.6222879-05:00 | 1.8.0.0 | 1.8.0+981d4344874fbd45f6977d21f3f37ed836b98b17 |
| `C:\mscc-av\ms-sdr-MKII.exe` | 400896 | 2026-12-11T16:18:37.4133867-05:00 | | |
| `C:\mscc-av\mscc-recv.exe` | 258048 | 2026-12-11T16:22:03.0502569-05:00 | | |
| `C:\mscc-av\Mscc-trans.exe` | 270336 | 2026-12-11T16:22:12.0491544-05:00 | | |

## Stop

A program is running from `C:\mscc-av`. Exact process list:

```
Name           : MSCC-AV.exe
ProcessId      : 26612
ExecutablePath : C:\mscc-av\MSCC-AV.exe
```

The order says to stop when a program is running from `C:\mscc-av`, and not to close or kill it. No code was changed. No build, publish, or deploy was run.

## Not done

- The eight `Foreground` values in `MainWindow.axaml` lines 905-912 were not changed. They still say `UiFaceTextBrush`.
- No code commit.
- No Release build, no publish, no `-PathCheck`, no deploy.
- No servers rebuilt. `kit-versions.md` was not edited. The app version stays 1.8.0.
- Nothing else was started. No Connect. No pull, merge, rebase, or push.
