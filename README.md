# PC Power Timer Pro

**Version 1.1** — lightweight Windows power timer. No installer and no complicated interface.

## Languages
Choose the launcher for your language:
- `Timer_RU.bat` — Русский
- `Timer_EN.bat` — English
- `Timer_ES.bat` — Español
- `Timer_ZH.bat` — 简体中文
- `Timer_JA.bat` — 日本語

Keep the selected `.bat` file and `Timer.ps1` in the same folder. Windows PowerShell is included with supported Windows versions.

## Features
- Shutdown, restart, sleep, and restart to BIOS/UEFI.
- Presets from 5 minutes to 5 hours, exact time (HH:MM), or custom minutes/seconds.
- Timer runs in a separate hidden PowerShell process, so closing the menu does not stop it.
- Reopen the launcher to see the active timer; choose 0 to cancel it.
- Five-minute and one-minute balloon notifications.
- Six saved console text colors.

## Version 1.1 fixes
- Shared timer engine for all five languages, reducing translation/version drift.
- Strict time and numeric input validation; invalid input is rejected safely.
- Correct next-day handling for a target time that has already passed.
- A single per-user timer state and cancellation of the actual background process.
- Sleep and BIOS actions are executed by the background worker, not by the menu window.
- User-specific state/config files; saved color is kept in the user's AppData folder.
- Explicit administrator requirement for BIOS/UEFI restart.

## Important
- Save all open work before scheduling shutdown, restart, sleep, or BIOS actions.
- BIOS/UEFI restart requires administrator privileges and firmware support for the Windows `/fw` option.
- Sleep behavior depends on Windows power settings and hardware support.
- The timer is designed for Windows. It is not a service and will not survive a reboot, sign-out, or forced termination of its worker process.

## Run
1. Download the repository files (or the release ZIP).
2. Keep `Timer.ps1` beside the language launcher.
3. Double-click the desired `.bat` file.
