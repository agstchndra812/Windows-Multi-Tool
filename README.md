# Windows Multi Tool

![Version](https://img.shields.io/badge/version-1.1-22d3ee)
![Platform](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-34d399)
![.NET](https://img.shields.io/badge/.NET%20Framework-4.x-818cf8)
![License](https://img.shields.io/badge/license-MIT-fbbf24)

**Windows Multi Tool** is a portable Windows maintenance app with a modern dark interface. It brings system repair, safe cleanup, hardware reporting, and useful system tools into one `.exe`, so you can handle routine maintenance without typing commands or opening several built-in tools.

Built with C# WinForms for .NET Framework 4.x. The result is a single executable: no installer, no background service, and no bundled third-party utilities.

This repository contains the C# source code, WinForms interface, build script, application icon, and documentation needed to build the executable.

## What this app is

Windows Multi Tool is designed for users who want a clear, guided way to perform common Windows maintenance tasks.

- **Single executable** — run it directly; no setup required.
- **Administrator-aware** — the app requests UAC elevation automatically when needed.
- **Bilingual** — switch between Indonesian and English from the sidebar.
- **Safe by design** — the cleaner moves files to the Recycle Bin instead of deleting them permanently.
- **Readable hardware report** — system information is presented in cards, not a wall of text.
- **System tools included** — restart to firmware, reset the icon cache, or schedule a shutdown.

It is **not** a Windows activator. The activation page only opens public documentation in your browser.

## At a glance

| Property | Detail |
| --- | --- |
| Application | Windows Multi Tool |
| Version | 1.1 |
| File | `Windows-Multi-Tool-GUI.exe` |
| Platform | Windows 10 / Windows 11 |
| Runtime | .NET Framework 4.x (included with modern Windows) |
| Interface | Dark interface with sidebar navigation |
| Languages | Indonesian / English |
| Privileges | Administrator (UAC prompt) |
| Installation | Not required |
| Network access | Only when opening documentation links |

## Screenshots

![Dashboard](docs/dashboard.png)

![System Information](docs/system-info.png)

## What's new in version 1.1

- New **System Tools** page:
  - Restart to BIOS / UEFI
  - Reset icon and thumbnail cache
  - Shutdown timer and cancellation
- **System Information** redesigned into summary and detail cards.
- Per-slot memory details now include **brand, part number, serial number, capacity, and speed**.
- Exported system reports include the same detailed memory information.

## Main window

The sidebar gives direct access to every section:

| Menu | Purpose |
| --- | --- |
| **Dashboard** | Overview cards for every tool |
| **Activate Windows** | Open the public activation documentation |
| **Windows Repair** | Run DISM and SFC commands with live output |
| **Windows Cleaner** | Clean temporary files with progress and a log |
| **System Information** | View and export hardware details |
| **System Tools** | BIOS restart, icon cache reset, and shutdown timer |

The language button at the bottom of the sidebar switches the entire interface between Indonesian and English.

## Activate Windows

This page **only opens the public Microsoft Activation Scripts (MAS) documentation** in your browser.

- No script is downloaded.
- No activation is performed.
- No licensing bypass or modification is attempted.

Official Windows activation still requires a valid license or key from Microsoft.

## Windows Repair

| Action | Command |
| --- | --- |
| **Automatic Repair** | DISM CheckHealth, ScanHealth, RestoreHealth, then SFC Scannow |
| **DISM — CheckHealth** | `DISM /Online /Cleanup-Image /CheckHealth` |
| **DISM — ScanHealth** | `DISM /Online /Cleanup-Image /ScanHealth` |
| **DISM — RestoreHealth** | `DISM /Online /Cleanup-Image /RestoreHealth` |
| **SFC — Scannow** | `sfc /scannow` |

Command output is shown live in the in-app console. Use the **Clear** button to reset the log.

Repair operations can take a long time. Do not close the app while DISM or SFC is running.

## Windows Cleaner

| Action | Target |
| --- | --- |
| **Automatic Cleaner** | All three cleanup targets in sequence |
| **Clean Temp Folder** | `%SystemRoot%\Temp` |
| **Clean %TEMP% Folder** | Current user's Temp folder |
| **Clean Prefetch Folder** | Windows Prefetch cache |

The cleaner shows a progress bar and a log with moved and skipped file counts.

All files are **moved to the Recycle Bin**, not permanently deleted. They can still be restored. Disk space is only freed after the Recycle Bin is emptied.

## System Information

The page opens with summary cards for processor, memory, storage, and uptime, followed by detailed cards for:

- System and operating system
- Processor
- Memory modules
- Graphics
- Storage

Memory modules are listed per slot with:

- Brand
- Part number
- Serial number
- Capacity
- Speed

Storage cards show free space, total capacity, and a usage bar. Use **Refresh** to reload the data or **Export** to save a report to the Desktop as `System-Info-yyyyMMdd-HHmmss.txt`.

## System Tools

| Action | Description |
| --- | --- |
| **Restart to BIOS / UEFI** | Restart and open firmware settings on the next boot |
| **Reset Icon Cache** | Clear icon and thumbnail cache, then restart Explorer |
| **Shutdown Timer** | Schedule a shutdown after a number of minutes |
| **Cancel Timer** | Abort a running shutdown countdown |

### Notes for System Tools

- **Restart to BIOS / UEFI** uses `shutdown /r /fw /t 0`. It only works on UEFI firmware. Some PCs and virtual machines do not support this command and will show a failure message.
- **Reset Icon Cache** restarts Explorer. Open File Explorer windows may close or refresh.
- **Shutdown Timer** accepts a delay in minutes. Use **Cancel Timer** to abort it.
- Save your work before using the BIOS restart or shutdown timer.

## Requirements

- Windows 10 or Windows 11
- .NET Framework 4.x
- Administrator privileges
- Internet connection is optional; it is only needed when opening the MAS documentation link

## Download

The `.exe` is not stored inside the repository. Download the latest release ZIP from the **Releases** page, extract it, and run `Windows-Multi-Tool-GUI.exe`.

## Build from source

Run PowerShell in the repository folder:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

The build output is:

```text
dist\Windows-Multi-Tool-GUI.exe
```

The script uses the `csc.exe` compiler included with .NET Framework, so Visual Studio is not required.

## Usage

1. Download and extract the release ZIP, or build from source.
2. Run `Windows-Multi-Tool-GUI.exe`.
3. Accept the UAC prompt.
4. Choose a section from the sidebar.
5. Switch the language with the sidebar button if needed.
6. Follow the confirmation prompts before running repair, cleanup, or system tool actions.

## Safety and security

- The cleaner moves files to the Recycle Bin, so they can be restored.
- System repair operations may take time and require administrator privileges.
- The activation page is documentation-only; no third-party script is executed.
- The app does not send data or telemetry.
- Only run the executable from a source you trust.
- The application is not digitally signed. Windows SmartScreen may show a warning; choose **More info → Run anyway** only if you trust the file.

## Known limitations

- BIOS/UEFI restart is not available on legacy BIOS systems or some virtual machines.
- DISM RestoreHealth may require access to Windows Update or installation media.
- Some hardware details may appear as `N/A` depending on the device and drivers.
- Cleaning files does not empty the Recycle Bin automatically.
- .NET Framework 4.x is required; some heavily modified Windows installations may not include it.

## Project

Created by **Miaw**.

- GitHub: https://github.com/agstchndra812
- Microsoft Activation Scripts documentation: https://github.com/massgravel/microsoft-activation-scripts

## License

[MIT](LICENSE) © 2026 Miaw
