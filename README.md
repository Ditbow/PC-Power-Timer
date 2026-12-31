# PC Power Timer Pro

**Version 1.2.0 (in development)** — redesigned Windows desktop application.

## Interface
- New dark-blue, modern interface with four large action tiles.
- Countdown hours and minutes are directly on the main screen.
- Settings dialog contains the language selector; the selected language is saved.
- Dark/light theme toggle remains available in the header.
- GitHub button checks published Releases and offers the release page when a newer version is available.

## Languages
Nine interface languages: English, Русский, Español, 简体中文, 日本語, Deutsch, Français, Português, Italiano.
The app detects the Windows display language on first launch, uses English as fallback, and remembers manual selection.

## Features
- Shutdown, restart, sleep, and restart to BIOS/UEFI.
- Countdown in hours and minutes.
- Background worker keeps the countdown running after the main window is closed.
- Cancel an active countdown by reopening the app.
- Settings and timer state are stored under the current user's LocalAppData folder.

## Installation
Download **PC-Power-Timer-Setup-1.2.0.exe** from GitHub Actions artifacts or the Releases page after publication. Run the installer and follow the setup wizard.

## Important
- Save all open work before scheduling a power action.
- BIOS/UEFI restart may require administrator privileges and firmware support for Windows `/fw`.
- Sleep behavior depends on Windows power settings and hardware support.
- The timer will not survive a reboot, sign-out, or forced termination of its worker process.

## Developer files
The Windows Forms app is in `src/PCPowerTimer`. Installer configuration: `installer/PCPowerTimer.iss`. GitHub Actions builds a self-contained Windows x64 installer.
