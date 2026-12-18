# aecast

A lightweight, native Windows WPF desktop client for **scrcpy** and **adb**, built as a single zero-dependency C# file compiled directly with Windows' built-in `.NET Framework 4.0` compiler (`csc.exe`).

![Platform](https://img.shields.io/badge/platform-Windows%2010%20%2F%2011-0078D6?style=flat-square)
![Version](https://img.shields.io/badge/version-2.0.0-4DB6AC?style=flat-square)
![Runtime](https://img.shields.io/badge/.NET%20Framework-4.0%20(zero%20external%20deps)-512BD4?style=flat-square)
![License](https://img.shields.io/badge/license-MIT-green?style=flat-square)

---

## Highlights

- **Glacial Frost UI (Light & Dark)** — Crisp, rounded, borderless window rendered with pure `AllowsTransparency` and drop shadow for clean corners on both Windows 10 and Windows 11 with zero DWM frame glitches.
- **Glass WPF System Tray Menu** — Right-click the tray icon for a themed floating menu to show the window, start/stop mirroring, snap a quick screenshot, or quit. Falls back to the classic WinForms menu if disabled in settings.
- **Full `scrcpy` Control** — Configure resolution, bitrate, FPS, orientation, **video codec (`--video-codec`: H.264 / H.265 / AV1)**, audio forwarding, control flags, and window behavior without touching the terminal.
- **Wired & Wireless ADB** — Switch seamlessly between USB and Wi-Fi devices with inline IP/port validation and one-click connect/disconnect.
- **Recording & Quick Screenshots** — Screen recording saves to `Videos\aecast`, and Quick Screenshot saves to `Pictures\aecast` (or your custom folder) with a built-in timeout guard so hung `adb` calls never freeze the app.
- **Clean Storage & Auto-Migration** — Settings (`config.json`) and crash logs (`crash.log`) live under `%APPDATA%\aecast`, automatically migrating any legacy `config.json` from the executable folder.
- **Built-in Update Checker** — Check GitHub Releases directly from the **About & Updates** tab.
- **Start with Windows** — Optional `--autostart` toggle backed by `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`.

---

## What's New in v2.0.0

- **Redesigned Glacial Frost UI**: Replaced `WindowChrome` with pure `AllowsTransparency` rounded frame, drag-to-move title bar, and double-click maximize toggle.
- **Fixed Invalid Video Codec Flag**: Replaced the invalid `--hwdec=` flag with the official `scrcpy` `--video-codec=` option (`h264`, `h265`, `av1`).
- **Fixed Quick Screenshot Hang**: Added a `System.Threading.Timer` watchdog (default `15s`, configurable `5–60s`) to terminate stalled `adb exec-out screencap -p` processes.
- **Glass WPF Tray Menu**: Added a matching Light/Dark WPF `ContextMenu` (`glassTray`, enabled by default).
- **Storage & Paths Card**: Added `%APPDATA%\aecast` quick-open button and custom `Screenshots Folder` picker inside **Recording & Tools**.
- **About & Updates Tab**: Added a 6th sidebar tab with version details, links, and live GitHub Releases update checking over TLS 1.2.
- **Start with Windows Toggle**: Manage startup registration directly inside **Window & Control**.
- **Standardized App Data Paths**: Migrated `config.json` and `crash.log` to `%APPDATA%\aecast`, recordings to `Videos\aecast`, and screenshots to `Pictures\aecast`.

---

## Requirements

- **Windows 10 or Windows 11** (includes `.NET Framework 4.x` out of the box)
- **[scrcpy](https://github.com/Genymobile/scrcpy)** (with `adb.exe` included in the same folder or available on `PATH`)
- An Android device with **USB Debugging** enabled

---

## Installation

Download the latest build from the **[Releases](https://github.com/Elmoshy/aecast/releases)** page:

| File | Description |
| :--- | :--- |
| `aecast-Setup.exe` | Standard Windows installer (per-user, optional Desktop shortcut & Start with Windows task) |
| `aecast.exe` | Standalone portable executable — drop anywhere and run |

---

## Build from Source

No Visual Studio or NuGet packages required. On any Windows machine, compile `ScrcpyMirrorWpf.cs` with the built-in compiler:

```powershell
$fx = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
$csc = Join-Path $fx "csc.exe"
$wpf = Join-Path $fx "WPF"

New-Item -ItemType Directory -Force -Path "dist" | Out-Null

& $csc `
  /target:winexe `
  /out:dist\aecast.exe `
  /optimize+ `
  /platform:anycpu `
  /lib:$wpf `
  /r:PresentationFramework.dll `
  /r:PresentationCore.dll `
  /r:WindowsBase.dll `
  /r:System.Xaml.dll `
  /r:System.Xml.dll `
  /r:System.Core.dll `
  /r:System.Runtime.Serialization.dll `
  /r:System.Windows.Forms.dll `
  /r:System.Drawing.dll `
  /win32icon:icon.ico `
  ScrcpyMirrorWpf.cs
```

To build the installer (`dist\aecast-Setup.exe`), install [Inno Setup 6](https://jrsoftware.org/isinfo.php) and run:

```powershell
& "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" "installer.iss"
```

---

## Data & Configuration Locations

| Item | Path |
| :--- | :--- |
| Settings | `%APPDATA%\aecast\config.json` |
| Crash log | `%APPDATA%\aecast\crash.log` |
| Recordings (default) | `%USERPROFILE%\Videos\aecast` |
| Screenshots (default) | `%USERPROFILE%\Pictures\aecast` |

---

## License

Released under the [MIT License](LICENSE).
