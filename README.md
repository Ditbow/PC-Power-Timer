# PC Power Timer Pro

**Version 1.1.1 (in development)** — Windows desktop application with a graphical interface.

## Languages

The app supports nine interface languages:
- English, Русский, Español, 简体中文, 日本語
- Deutsch, Français, Português, Italiano

On first launch, the app detects the Windows display language. If that language is not supported, English is selected. Once the user changes the language manually, that preference is saved and used on later launches.

## Installation

Download **PC-Power-Timer-Setup-1.1.1.exe** from the GitHub Actions artifact or the Releases page when a release is published. Run the installer and follow the setup wizard.

The installer includes all nine languages. Setup creates a Start menu shortcut and offers a desktop shortcut. You can pin the installed app to the taskbar using the normal Windows **Pin to taskbar** command.

## Features

- Fixed-size window to prevent stretched layouts and empty space.
- Light and dark themes, switched with a single sun/moon icon; the selected theme is saved.
- Checks GitHub Releases at startup and offers to open the latest release page when a newer version is available.


- Native Windows graphical interface; no need to open BAT or PS1 files.
- Shutdown, restart, sleep, and restart to BIOS/UEFI.
- Set a countdown in hours and minutes.
- Change language directly in the app.
- A separate background process keeps the countdown running after the window is closed.
- Cancel an active countdown by reopening the app.
- Settings and timer state are stored under the current user's LocalAppData folder.

## Important

- Save all open work before scheduling a power action.
- BIOS/UEFI restart may require administrator privileges and firmware support for the Windows `/fw` option.
- Sleep behavior depends on Windows power settings and hardware support.
- The timer will not survive a reboot, sign-out, or forced termination of its worker process.

## Developer files

The `src/PCPowerTimer` folder contains the Windows Forms app. `installer/PCPowerTimer.iss` defines the installer. The GitHub Actions workflow builds a self-contained Windows x64 installer.
