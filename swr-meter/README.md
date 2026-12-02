# swr-meter

This is its own project. It talks to MSCC (ms-sdr) over the network.

HF and LF are different meters with different code. This repo does not build them as one program with a switch.

HF current source is `HF/HF_SWR_R4_2/` (Ron's R4.2). Build it in the Arduino IDE by opening that folder. The stable image is `releases/swr-meter-hf/`.

LF current source is `LF/LF_SWR_R4_1/` (Stew's R4.1, behind HF). Build it the same way. The stable image is `releases/swr-meter-lf/`.

The desktop helper is `desktop-app/swr-meter-json.pyw`. More detail is in `docs/SWR-METER-MSCC-SUMMARY.txt`.
