# Windows Multi Tool

![Platform](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-2563EB)
![.NET](https://img.shields.io/badge/.NET%20Framework-4.x-6b7280)
![License](https://img.shields.io/badge/license-MIT-2563EB)

**Windows Multi Tool** is a portable Windows maintenance app with a clean, minimal interface. It brings system repair, safe cleanup, hardware reporting, network diagnostics, privacy tweaks, and useful system utilities into one executable.

Built with C# WinForms for .NET Framework 4.x. The result is a single application with no installer, no background service, and no bundled third-party tools.

---

## What this app is

Windows Multi Tool is designed for users who want a clear, guided way to perform common Windows maintenance tasks without typing commands or opening several built-in tools.

- **Portable** - run the executable directly; no setup required.
- **Administrator-aware** - the app requests UAC elevation automatically when needed.
- **Light & dark theme** - switch between Light and Dark mode from the sidebar; your choice is remembered.
- **Bilingual** - switch between Indonesian and English from the sidebar.
- **Remembers your preferences** - last used theme and language are saved to `%APPDATA%\WindowsMultiTool\config.ini` and restored on startup.
- **Responsive layout** - the dashboard and pages adapt to different window sizes and resolutions.
- **Safe by design** - the cleaner moves files to the Recycle Bin instead of deleting them permanently.

---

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

---

## Features

### Activate Windows
- Launch **Microsoft Activation Scripts** (MAS) from get.activated.win in a separate PowerShell window after a confirmation prompt. All activation choices are made inside MAS.

### CTT Tools
- Launch **Chris Titus Tech WinUtil** via `irm https://christitus.com/win | iex` after a confirmation prompt. Opens in a separate PowerShell window. Includes debloat, tweaks, app installs, and more.

### Windows Repair
- **Automatic Repair** - runs DISM CheckHealth, ScanHealth, RestoreHealth, and SFC in sequence.
- **DISM CheckHealth / ScanHealth / RestoreHealth** - individual component store checks and repair.
- **SFC Scannow** - scan and repair protected system files.

### Windows Cleaner
- Move **Windows Temp**, **User Temp**, and **Prefetch** files to the Recycle Bin for safe, recoverable cleanup.
- **Automatic Cleaner** - clean all three targets in one go.

### System Information
- Overview cards for CPU, RAM, GPU, storage, and uptime.
- Detailed sections for system, processor, memory modules (per slot), graphics, and storage (per drive with usage bars).
- **Export report** to a text file on the Desktop.

### System Tools
- **Restart to BIOS / UEFI** - reboot directly into firmware settings (UEFI only).
- **Reset Icon Cache** - restart Explorer and clear icon and thumbnail caches.
- **Shutdown Timer** - schedule a shutdown after a countdown (cancellable).
- **Pause Windows Update** - pause updates until a date you choose.
- **Disable / Enable Windows Update** - stop and disable, or re-enable, the Windows Update service.
- **Clean RAM** - trim process working sets to free unused memory.
- **Clear File Explorer History** - clear recent files, jump lists, and typed paths.
- **Flush DNS Cache** - run `ipconfig /flushdns` with one click.
- **Empty Recycle Bin** - permanently delete all items in the Recycle Bin.
- **Browser Cache Cleaner** - remove cached files from Chrome, Edge, and Firefox.

### Optimizer
- **Clean RAM** - trim working sets and free unused memory.
- **Virtual RAM (Pagefile)** - set automatic or custom pagefile size.

### Startup Manager
- View all programs that launch automatically at Windows startup (from HKCU and HKLM).
- Enable or disable individual startup entries without deleting them.
- Shows publisher name from each executable's file version info.

### Network
- View all active network adapters with IP address, MAC address, and gateway.
- One-click **Release IP**, **Renew IP**, and **Reset Winsock**.
- Built-in **Ping** tool with live output.

### Running Processes
- List all active processes with PID and RAM usage.
- **End Task** to kill a selected process directly from the UI.

### Hosts File Editor
- Full text editor for `C:\Windows\System32\drivers\etc\hosts`.
- Save, reload, or open the file location in Explorer.

### Environment Variables
- Browse User and System environment variables.
- Add, edit, or delete variables without navigating through System Properties.

### Telemetry & Privacy
- Six individually togglable tweaks: DiagTrack service, telemetry data level, Cortana, feedback notifications, Advertising ID, and Activity Feed.
- Each tweak shows its current status and can be applied or reverted individually or all at once.

---

## Requirements

- Windows 10 or Windows 11
- .NET Framework 4.x (included with most modern Windows installations)
- Administrator privileges for system changes

---

## Building from source

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

Output: `dist\Windows-Multi-Tool-GUI.exe`

The script uses `csc.exe` from .NET Framework, so Visual Studio is not required.

---

## Usage

1. Download and extract the release ZIP, or build from source.
2. Run `Windows-Multi-Tool-GUI.exe`.
3. Accept the UAC prompt.
4. Choose a section from the sidebar.
5. Use the sidebar controls to switch theme (light/dark) or language (EN/ID).
6. Follow the confirmation prompts before running repair, cleanup, or utility actions.

---

## Safety and security

- The cleaner moves files to the Recycle Bin so they can be restored.
- Repair operations require administrator privileges and may take several minutes.
- **Activate Windows** and **CTT Tools** launch external open-source scripts after a confirmation prompt; review their options carefully and use at your own risk.
- The app itself does not send data or telemetry.
- The application is not digitally signed. Windows SmartScreen may show a warning; choose **More info -> Run anyway** only if you trust the file.
- **Pausing Windows Update** writes pause keys to the registry until your chosen date; it does not remove the need for security updates.
- **Disabling Windows Update** stops the update services. Your PC will not receive security updates until re-enabled.
- **Telemetry tweaks** modify registry keys and may disable certain Windows services. All tweaks can be reverted at any time from within the app.
- **Hosts File Editor** requires administrator rights to save. Incorrect entries can break internet access.
- **Environment Variables (System)** requires administrator rights to modify.

---

## Project

Created by **Miaw**.

- GitHub: https://github.com/agstchndra812
- Microsoft Activation Scripts: https://github.com/massgravel/microsoft-activation-scripts
- Chris Titus Tech WinUtil: https://github.com/christitustech/winutil

## License

[MIT](LICENSE) (c) 2026 Miaw
