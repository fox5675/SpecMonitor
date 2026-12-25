# Spec Monitor

**Turn an old Android phone into a live hardware display for your Windows PC.**

Spec Monitor shows temperatures, load, clock speeds, fans, drives and network of your PC on a phone next to your monitor – without being a second screen, so tapping the phone never pulls your game out of focus.

> Developed by **Fox** (Fox-Tech) with the assistance of AI (Claude by Anthropic).

<!-- Screenshots coming soon -->

---

## How it works

| Part | Runs on | Job |
|---|---|---|
| **Spec Monitor Server** | Windows PC | Reads the hardware sensors and sends the values |
| **Spec Monitor App** | Android phone | Receives and displays the values |

Both talk to each other **only inside your home network** (Wi-Fi/LAN). Nothing is sent to the internet.

## Features

- Detects your hardware automatically – CPU, GPU, RAM, motherboard fans, drives, network
- Live overview plus detail pages for every component
- 5 themes: Original, Tiles, Minimal, Terminal, Terminal Live
- Warnings when temperatures get too high
- Night mode, burn-in protection, your own background image
- English and German
- Finds your PC again automatically if its IP address changes
- Starts with Windows (optional)

## Requirements

- **PC:** Windows 10/11, 64-bit
- **Driver:** [PawnIO](https://pawnio.eu) – free driver needed for CPU temperatures, clock speeds and motherboard fans. It is **not** included; the setup checks for it and links to the official website.
- **Phone:** Android 8.0 or newer
- PC and phone in the **same home network**

## Installation

1. Go to [**Releases**](../../releases) and download the latest version:
   - `SpecMonitorServer_Setup_Official_x.y.exe` (PC)
   - `SpecMonitor_Official_x.y.apk` (phone)
2. **PC:** run the setup. Choose your language, read and accept the license, install PawnIO if asked.
3. **Phone:** copy the APK to your phone and open it. Android may ask you to allow installing apps from this source.
4. Open the app – it searches your network and shows your PC. Tap it.
5. On the PC, right-click the purple ring icon in the taskbar → the **pairing code** is shown. Enter it in the app. Done!

## Security

- The phone must be **paired with a 6-digit code** before it gets any data.
- The firewall stays **on**. Setup only adds two rules (TCP 48800, UDP 48801) that allow devices from your **local network**.
- No accounts, no cloud, no tracking.
- Only official server + official app work together. Old demo builds are rejected.

## Building from source

- **Server:** Visual Studio 2022 with ".NET desktop development" → open `server/SpecMonitor.sln`
- **Installer:** [Inno Setup 6](https://jrsoftware.org/isinfo.php) → run `installer/build_installer.bat`
- **App:** Android Studio → open the folder `android/SpecMonitor`

Step-by-step guides (German): `server/ANLEITUNG.md`, `android/ANLEITUNG.md`, `installer/LIESMICH.md`. Protocol between server and app: `PROTOKOLL.md`.

## License

[MIT](LICENSE) with an AI assistance notice – you may use, change and share Spec Monitor freely, as long as the copyright notice (Fox) and the AI assistance notice stay included.

## Third-party software

- [LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor) – MPL-2.0
- [HidSharp](https://www.zer7.com/software/hidsharp) – Apache-2.0
- [.NET](https://github.com/dotnet/runtime) – MIT
- [PawnIO](https://github.com/namazso/PawnIO) – GPL-2.0 (not included, installed separately by the user)
