# PC Power Timer Pro

**Latest release: [v1.2.2 — UI Layout Fix](https://github.com/Ditbow/PC-Power-Timer/releases/tag/v1.2.2)**

PC Power Timer Pro is a lightweight Windows desktop app for scheduling common PC power actions. It has a graphical interface, a live countdown, notifications, and nine interface languages.

[**Download the latest installer**](https://github.com/Ditbow/PC-Power-Timer/releases/download/v1.2.2/PC-Power-Timer-Setup-1.2.2.exe) · [All releases](https://github.com/Ditbow/PC-Power-Timer/releases)

## Features

- **Four power actions:** shut down, restart, sleep, and restart to BIOS/UEFI.
- **Flexible countdown:** choose hours and minutes directly in the main window.
- **Background countdown:** the timer continues if you close the main window.
- **Notifications:** get reminders when 5 minutes and 1 minute remain, plus a notification when the timer finishes.
- **Cancel anytime:** reopen the app and use **Cancel** while a timer is active.
- **Light and dark themes:** your selected theme is saved.
- **Language selection:** choose the interface language in Settings.
- **Update check:** the GitHub button checks the latest published release and offers to open its download page. Updates are not downloaded or installed automatically.

## Languages

The interface is available in nine languages:

English · Русский · Español · 简体中文 · 日本語 · Deutsch · Français · Português · Italiano

On first launch, the app detects the Windows display language. If it is not supported, English is used. Your manual language selection is saved and restored on the next launch.

## Installation

1. Download **PC-Power-Timer-Setup-1.2.2.exe** from the [latest release](https://github.com/Ditbow/PC-Power-Timer/releases/tag/v1.2.2).
2. Run the installer and follow the setup wizard.
3. Launch **PC Power Timer Pro** from the Start menu or the desktop shortcut (if selected during setup).

The installer contains a self-contained Windows x64 application. You do not need to install .NET separately.

## How to use

1. Select **Shut down**, **Restart**, **Sleep**, or **BIOS / UEFI**.
2. Set the countdown using the Hours and Minutes fields.
3. Click **Start timer** and confirm the reminder to save your work.
4. To stop an active countdown, reopen the app and click **Cancel**.

The app stores its settings and timer state in:

`%LOCALAPPDATA%\PCPowerTimer`

## Important notes

- Save your work before scheduling a shutdown or restart.
- Sleep availability depends on Windows power settings and hardware support.
- Restart to BIOS/UEFI uses the Windows firmware restart option (`shutdown /r /fw`). Support depends on your Windows installation and UEFI firmware; elevation may be requested.
- The countdown runs in a separate background process, so closing the main window does not cancel it. A reboot, sign-out, or forced termination of that process will interrupt the timer.
- The app checks GitHub for updates, but you choose whether to open the release page and install an update.

## For developers

### Requirements

- Windows 10 or later (x64)
- .NET 8 SDK
- Inno Setup 6 (to build the installer)

### Build the application

The recommended way to build a release is to run the GitHub Actions workflow **Build PC Power Timer installer**. It prepares the application icon assets, publishes the self-contained Windows x64 app, and creates the Inno Setup installer.

For a local build, use the same icon-preparation step from `.github/workflows/package.yml` before running:

```powershell
dotnet publish src/PCPowerTimer/PCPowerTimer.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

Then compile `installer/PCPowerTimer.iss` with Inno Setup 6.

### Repository structure

```text
.
├── .github/workflows/
│   ├── package.yml             # Build the Windows installer
│   └── validate.yml            # Validate the .NET project
├── installer/
│   └── PCPowerTimer.iss        # Inno Setup configuration
├── src/PCPowerTimer/
│   ├── PCPowerTimer.csproj     # .NET 8 Windows Forms project
│   ├── Program.cs              # Application source
│   └── app-icon.png.b64        # Source app icon used by CI
├── LICENSE
└── README.md
```

## License

This project is licensed under the [MIT License](LICENSE).
