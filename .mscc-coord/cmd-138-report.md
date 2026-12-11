# cmd-138 report — STOP at step 0

Host: stew-HP. Repo: `/home/stew/Documents/GitHub/multus-mscc`. Date: 2026-12-11.

Stopped at step 0 item 2. No build. No `git update-index`. No `pkexec apt install`. No launch. No Connect. No radio session. No pull, no merge, no rebase, no push. `~/.config` was not read. Servers were not rebuilt. `kit-versions.md` was not edited. No `.deb` was created or committed.

## Pre-check

Item 1 passed. `git remote -v`:

```
origin	https://github.com/N8VET/multus-mscc.git (fetch)
origin	https://github.com/N8VET/multus-mscc.git (push)
```

Item 2 failed. Exact output:

```
$ git log --oneline -1
cd8b221 cmd-138: MSCC-AV amd64 deb on stew-HP brief

$ git status -sb
## main...origin/main [ahead 1]

$ git status --short
```

`git status --short` printed nothing. The other two lines do not match the brief.

The brief requires all of these:

- `git log --oneline -1` is `c71b54a cmd-137: per-band filter save fix (buttons, startup tune order, close save)`
- `git status -sb` shows `main...origin/main` with no ahead/behind
- `git status --short` is empty

HEAD is `cd8b2214bf938cf581d3dc31f4b0043a097e6f1e`. Its parent is `c71b54a cmd-137: per-band filter save fix (buttons, startup tune order, close save)`. `git rev-list --left-right --count origin/main...HEAD` printed `0	1`.

Item 3: `.mscc-coord/cmd-137-report.md` and `.mscc-coord/cmd-138-mscc-av-deb-stew-hp.md` both exist.

Item 4 was collected in the same read-only command, before the stop. `dpkg -l mscc mscc-avalonia mscc-av` printed `dpkg-query: no packages found matching mscc-av` and:

```
ii  mscc           1.0.117      amd64        MSCC stack for Multus/Proficio on Ubuntu / Debian PC (amd64)
ii  mscc-avalonia  1.8.0-3      amd64        MSCC Avalonia connect-only client for Multus / Proficio
```

That package list matches the brief. The order had already failed item 2.

Items 5 through 9 were not run. `git ls-files -s`, the control file, the csproj, `dotnet`, `python3`, `dpkg-deb`, `pkexec`, and PowerShell were not checked. `pgrep` was not run. `~/.config/MSCC-Avalonia`, `~/.config/MSCC`, and `~/.config/MSCC-AV` were not listed.

## Not started

- Step 1 mode fix
- Step 2 `build-mscc-av-deb.ps1 -Arch amd64`
- Step 3 install and verify
- Step 4 move and copy of the deb
- Step 5 mode-fix commit
- Printable test checklist (the deb was not installed)

No workaround. The tree was left as it was, plus this report.
