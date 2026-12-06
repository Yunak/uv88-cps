# UV88 Radio Web CPS (Programming Tool)

A browser-based channel-programming tool for the iRadio UV88 handheld transceiver, built by reverse-engineering the official CPS (`UV88对讲机写频241126.exe`). It uses the Web Serial API, so no installation is required — read and write channels, configuration, zones, FM radio, boot screen, and perform firmware upgrades straight from the browser.

## Features

- **Serial read/write**: Web Serial API @ 115200, connect the USB programming cable directly in Chrome/Edge
- **1024 channel editor**: RX/TX frequency, sub-audio (CTCSS/DCS), power, bandwidth, tone match, TOT, scramble, scan, mute code, channel name
- **Configuration (CFG)**: full field set — power save, VOX, DTMF, remote control, time set, boot screen, Bluetooth, alarms, etc.
- **Zone management**: 256 zones × 200 channels
- **FM radio**: FM/AM/LSB/USB/CW, 4 bands, sub-audio, AGC
- **Boot screen**: 128×64 monochrome bitmap editor (canvas + import/export)
- **Firmware upgrade**: online write of the embedded firmware
- **Data import/export**: JSON (full) + CSV (channels/radio)
- **Local persistence**: localStorage cache, survives refresh

## Protocol (reverse-engineered)

- Baud **115200**, frame length **1028 bytes**
- Connect: `34 52 05 10 9B`, end: `34 52 05 EE 79`
- Read: `52 <addrHi> <addrLo>` → 1028 B (payload at `[3..]`)
- Write: `90/91/92/99/9A <blkHi> <blkLo> <1024B> <sum>`
- Address block map: `8-11` = CFG, `16-63` = channels, `112-239` = zones, `4` = FM radio, `0-3` = boot screen

## Directory

```
app.js        Main logic (~1300 lines, all option tables and codecs)
index.html    Page structure
style.css     Styles
firmware.b64  Embedded firmware (base64, fetched and decoded on demand)
cps_decompiled/  Decompiled source of the original CPS (ilspycmd output)
```

## Usage

**Online (recommended)**: [https://yunak.github.io/uv88-cps/](https://yunak.github.io/uv88-cps/)

1. Open the link above in Chrome/Edge (or open `index.html` locally via `file://` or any static server)
2. Click "Connect" and select the serial port (requires USB programming cable + radio in programming mode)
3. "Read" → edit → "Write"

> Web Serial API requires a user gesture and is supported only in Chrome/Edge.

## Firmware upgrade

1. Turn the radio **off**
2. Hold the **PTT** button and turn the radio **on** (green LED lights up = bootloader mode)
3. Click "Start upgrade" in the tool

## Disclaimer

This project is for personal-device reverse-engineering research and study. Firmware and protocol copyrights belong to the original manufacturer.
