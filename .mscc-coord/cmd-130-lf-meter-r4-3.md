# cmd-130 -- LF SWR meter R4.3 (Shack)

> **STOP -- read first.** This brief is for **Shack only**. Follow repo-root `CLAUDE.md` and `AGENTS.md`.
> - **Do not pull, merge, rebase, or push.** Commit only. Stew pushes.
> - No GitHub release. No installers.
> - **Do not start or run** the server programs, Avalonia, WPF, or Connect. Shack is the radio PC.
> - **Do not flash the meter.** Stew flashes it from the meter's web page after this command.
> - **Do not edit the HF source** in `swr-meter/HF/HF_SWR_R4_3/`. It is Ron's R4.3 as Stew copied it. Read it only.
> - Do not touch Ron's repo `w4mmp-ron/mscc-station`.
> - Mask every real IP except 192.168.x.x in anything you write.
> - Stop after step 6. Write the report, commit, and reply with only the commit hash and report path.

## What this is

The LF meter runs R4.1. The HF meter runs Ron's R4.3. R4.3 has the LF build inside it: the toggle at the top of the `.ino` picks LF or HF. In R4.3, every LF/HF branch tests `VERSION_HF`, so the LF build is the R4.3 source with `VERSION_HF` not defined.

Build Commander already checked these against LF R4.1, and they match:
- the LF power tables in `powerTables.h` (the `#ifndef VERSION_HF` block, lines 5-85)
- LF range switching at 210 W up and 200 W down
- `CrossNeedle.h`, `User_Setup.h`, `lv_conf.h` and `montserrat_64_swr.h` are the same; `KS9A.h` differs only in its `#ifdef` line

The LF build gains the tune API, the Wi-Fi join retry, PEAK/AVG, the 100 ms fault repeat, and the `lf-swr-meter.local` name.

## Steps

1. **Commit Stew's HF move first.** The working tree already has Stew's change: `swr-meter/HF/HF_SWR_R4_2/` and `releases/swr-meter-hf/HF_SWR_R4_2.ino.bin` deleted, `swr-meter/HF/HF_SWR_R4_3/` and `releases/swr-meter-hf/HF_SWR_R4_3.ino.bin` added. Stage only those paths and commit them as `HF meter R4.3 (Ron 2026-12-01) replaces R4.2`. Update `releases/swr-meter-hf/README.md` to say R4.3 in the same commit if it says R4.2.

2. **Make the LF source.** Copy `swr-meter/HF/HF_SWR_R4_3/` to `swr-meter/LF/LF_SWR_R4_3/`. Rename the sketch to `LF_SWR_R4_3.ino` (Arduino needs the folder and sketch names to match). Change only the toggle at the top to:
   ```
   // ---   LF/HF VERSION TOGGLE   ---
   #define VERSION_LF       // 630m/2200m
   #undef VERSION_HF
   // --------------------------------
   ```
   Add one header comment line under the R4.3 line: `// LF build (2026-12-03): Ron's R4.3 with the LF toggle; no other changes.` Make no other edits.

3. **Check the LF branches.** With `VERSION_HF` undefined, confirm each of these takes the LF branch and list the line numbers in the report:
   - header title `LONGWAVE SWR METER` (display and web page)
   - Wi-Fi hostname `LF-SWR-METER`
   - mDNS name `lf-swr-meter`
   - range switching 210 W / 200 W
   - the LF power tables in `powerTables.h`
   - `KS9A.h` splash
   Also confirm that Ron's HF-only changes (the 345/390 W thresholds and the HF 30 W table fix) stay inside the HF branches. If anything LF-specific is missing or wrong, stop and report it; do not fix it.

4. **Compile HF first to confirm the board settings.** Use the Arduino IDE's bundled CLI: `C:\Users\n8vet\AppData\Local\Programs\Arduino IDE\resources\app\lib\backend\resources\arduino-cli.exe`, with the esp32 core 3.3.11 already installed. Find the board and options (FQBN, partition scheme) Stew uses for the E32R35T meter. Compile `swr-meter/HF/HF_SWR_R4_3/` into a temp folder outside the repo. The output `.bin` should come out about the size of `releases/swr-meter-hf/HF_SWR_R4_3.ino.bin` (1,509,600 bytes). If the size is far off, the settings are wrong: stop and report the FQBN you tried. Do not replace the HF bin.

5. **Compile LF.** With the same FQBN and options, compile `swr-meter/LF/LF_SWR_R4_3/` into a temp folder outside the repo. Copy the app `.bin` to `releases/swr-meter-lf/LF_SWR_R4_3.ino.bin`. Then:
   - delete `swr-meter/LF/LF_SWR_R4_1/` and `releases/swr-meter-lf/LF_SWR_R4_1.ino.bin` (git history keeps them; this matches what Stew did for HF)
   - update `releases/swr-meter-lf/README.md` to say R4.3
   - commit as `LF meter R4.3 (Ron's R4.3 with LF toggle) replaces R4.1`
   Commit no build folders or temp files; only the one LF `.bin` in `releases/swr-meter-lf/`.

6. **Report.** Write `.mscc-coord/cmd-130-report.md` with:
   - both commit hashes
   - the FQBN and options used, the HF test size and the LF bin size
   - the step 3 line numbers
   - any warnings from the compile
   - the flash checklist below, copied in

   Commit the report as `cmd-130: report`. Reply in chat with only the commit hash and report path.

## Flash checklist for Stew (after the command)

- [ ] Flash `releases/swr-meter-lf/LF_SWR_R4_3.ino.bin` from the LF meter's web page firmware upload.
- [ ] The display and web page title read LONGWAVE SWR METER.
- [ ] The meter rejoins Wi-Fi on its own after a power cycle.
- [ ] `http://lf-swr-meter.local` opens the web page.
- [ ] On the meter's UDP setup page, the target is the network's broadcast address (for example 192.168.1.255) and port 6999.
- [ ] FWD and REF read correctly on 630 m and 2200 m at low power.
- [ ] The range switches up above 210 W and back below 200 W.
- [ ] PEAK and AVG both work.
- [ ] With the Pi as host, the MSCC client shows the LF meter's readings (clear `SWR_LF_IP` in the client settings if a stale IP is there).
- [ ] TUNE from MSCC reaches the LF meter.
