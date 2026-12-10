# Windows Multi Tool

![Platform](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-2563EB)
![.NET](https://img.shields.io/badge/.NET%20Framework-4.x-6b7280)
![License](https://img.shields.io/badge/license-MIT-2563EB)

**Windows Multi Tool** is a portable Windows maintenance app with a clean, minimal interface. It brings system repair, safe cleanup, hardware reporting, optional debloating, and useful system utilities into one executable.

Built with C# WinForms for .NET Framework 4.x. The result is a single application with no installer, no background service, and no bundled third-party tools.

## What this app is

Windows Multi Tool is designed for users who want a clear, guided way to perform common Windows maintenance tasks without typing commands or opening several built-in tools.

- **Portable** — run the executable directly; no setup required.
- **Administrator-aware** — the app requests UAC elevation automatically when needed.
- **Light & dark theme** — switch between Light and Dark mode from the sidebar; your choice is remembered.
- **Bilingual** — switch between Indonesian and English from the sidebar.
- **Remembers your preferences** — last used theme and language are saved to %APPDATA%\WindowsMultiTool\config.ini and restored on startup.
- **Responsive layout** — the dashboard and pages adapt to different window sizes and resolutions.
- **Safe by design** — the cleaner moves files to the Recycle Bin instead of deleting them permanently.
- **Readable reports** — system information is presented in cards, not a wall of text.

## Screenshots

<table>
  <tr>
    <td align="center"><img src="docs/dashboard.png" alt="Dashboard" width="100%"><br><sub>Dashboard</sub></td>
    <td align="center"><img src="docs/activate.png" alt="Activate Windows" width="100%"><br><sub>Activate Windows</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="docs/ctt.png" alt="CTT Tools" width="100%"><br><sub>CTT Tools</sub></td>
    <td align="center"><img src="docs/system-info.png" alt="System Information" width="100%"><br><sub>System Information</sub></td>
  </tr>
</table>

## Features

### Activate Windows
- **Run Microsoft Activation Scripts** (MAS / AIO) �?" opens the official MAS PowerShell launcher after confirmation, then you pick an option inside MAS (separate PowerShell window, admin required). Not run automatically.
- **Open Documentation** �?" view the official MAS README on GitHub.

### CTT Tools
- **Chris Titus Tech WinUtil** �?" launches the WinUtil interface with irm "https://christitus.com/win" | iex after confirmation (opens in a separate PowerShell window). Includes debloat, tweaks, installs, and more. Not run automatically.
- **Open Repository** �?" view the source code on GitHub.

### Windows Repair
- **SFC Scan** �?" system file integrity check (sfc /scannow).
- **DISM Check / Scan / Restore** �?" component store health checks and repair.
- **Reset Windows Update** �?" restarts update services and clears caches.
- **Full Repair** �?" runs the full repair sequence in one flow.
- **Network Reset** �?" flush DNS, reset Winsock, and reset TCP/IP.
- **Clear Temp Files** �?" removes temporary files through Windows cleanup.
- **Restart Explorer** �?" restarts the Windows shell.

### Windows Cleaner
- Shows how much space can be reclaimed before cleaning.
- Scans **Temporary Files**, **Recycle Bin**, **Downloads**, and **Windows Update Cache**.
- Select only the categories you want to clean.
- Moves selected files to the Recycle Bin for safer recovery.

### System Information
- Overview cards for OS, CPU, RAM, GPU, storage, and uptime.
- Detailed sections for system, processor, memory, graphics, storage, and network.
- **Export report** to a text file.
- **Copy** the full report to the clipboard.

### System Tools
- **Debloat** �?" list and remove selected Microsoft Store apps for the current user.
- **Nsudo** �?" open a TrustedInstaller PowerShell or Command Prompt via NSudoLC (downloaded on demand after confirmation; source shown in the app).
- **Timeout** �?" shut down, restart, or sign out after a timer (cancellable).
- **Restart** to BIOS/UEFI or Advanced Startup.
- **Block / Unblock Microsoft Edge** with firewall rules.
- **Skip OOBE** on a new Windows setup.
- **Disable / Enable Windows Update** (pause until your chosen date, disable services, or restore updates) with status display.
- **Disable / Enable Microsoft Defender** real-time protection (Tamper Protection must be off to disable).

## Requirements

- Windows 10 or Windows 11
- .NET Framework 4.x (included with most modern Windows installations)
- Administrator privileges for system changes

## Building from source

`powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
`

The build output is:

`	ext
dist\Windows-Multi-Tool-GUI.exe
`

The script uses the csc.exe compiler included with .NET Framework, so Visual Studio is not required.

## Usage

1. Download and extract the release ZIP, or build from source.
2. Run Windows-Multi-Tool-GUI.exe.
3. Accept the UAC prompt.
4. Choose a section from the sidebar.
5. Use the sidebar controls to switch theme (light/dark) or language (EN/ID) as needed.
6. Follow the confirmation prompts before running repair, cleanup, system utility, or WinUtil actions.

## Safety and security

- The cleaner moves files to the Recycle Bin, so they can be restored.
- System repair operations may take time and require administrator privileges.
- **Activate Windows** launches Microsoft Activation Scripts from get.activated.win, an external open-source script fetched after a confirmation prompt. Activation runs in a separate PowerShell window and needs administrator rights. Review its options carefully and use it at your own risk.
- **CTT Tools** launches Chris Titus Tech's WinUtil, an external open-source script fetched from christitustech/winutil after a confirmation prompt. All changes made by WinUtil are outside this app; review its options carefully.
- The app itself does not send data or telemetry.
- Only run the executable from a source you trust.
- The application is not digitally signed. Windows SmartScreen may show a warning; choose **More info → Run anyway** only if you trust the file.
- **Pausing Windows Update** writes pause keys under HKLM\SOFTWARE\Microsoft\WindowsUpdate\UX\Settings until your chosen date; it does not remove the need for security updates, and Windows may apply updates after the pause expires.
- **Disabling Windows Update** stops and disables the wuauserv, WaaSMedicSvc, and UsoSvc services and sets NoAutoUpdate. Your PC will no longer download or install security updates until re-enabled. This weakens security.
- **Enabling Windows Update** turns the Windows Update services back on (wuauserv, WaaSMedicSvc, UsoSvc) and clears the NoAutoUpdate policy, so updates can download and install again. Use it to undo a disable.
- **Disabling Microsoft Defender** turns off real-time, cloud, and behavior protection and disables WinDefend. It reduces protection against malware. Windows **Tamper Protection** must be turned off first in Windows Security; success is verified afterward and reported.

## Project

Created by **Miaw**.

- GitHub: https://github.com/agstchndra812
- Microsoft Activation Scripts documentation: https://github.com/massgravel/microsoft-activation-scripts
- Chris Titus Tech WinUtil: https://github.com/christitustech/winutil

## License

[MIT](LICENSE) © 2026 Miaw
