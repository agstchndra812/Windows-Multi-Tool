# Windows Multi Tool

![Platform](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-34d399)
![.NET](https://img.shields.io/badge/.NET%20Framework-4.x-818cf8)
![License](https://img.shields.io/badge/license-MIT-fbbf24)

**Windows Multi Tool** is a portable Windows maintenance app with a modern dark interface. It brings system repair, safe cleanup, hardware reporting, optional debloating, and useful system utilities into one executable.

Built with C# WinForms for .NET Framework 4.x. The result is a single application with no installer, no background service, and no bundled third-party tools.

## What this app is

Windows Multi Tool is designed for users who want a clear, guided way to perform common Windows maintenance tasks without typing commands or opening several built-in tools.

- **Portable** — run the executable directly; no setup required.
- **Administrator-aware** — the app requests UAC elevation automatically when needed.
- **Bilingual** — switch between Indonesian and English from the sidebar.
- **Safe by design** — the cleaner moves files to the Recycle Bin instead of deleting them permanently.
- **Readable reports** — system information is presented in cards, not a wall of text.
- **Accurate hardware details** — VRAM is read from the 64-bit driver value when available, so larger GPUs are not capped at 4 GB.
- **Live progress** — repair, cleanup, and system tool actions show the current step, percentage, and status while they run.
- **Cancel and one-at-a-time** — long-running tasks can be cancelled, and other actions stay locked until the current task ends.
- **Optional debloat** — launch Chris Titus Tech's WinUtil directly from the sidebar.
- **Optional activation** — launch Microsoft Activation Scripts from the sidebar when needed.
- **Practical utilities** - firmware restart, icon cache reset, pause or disable Windows Update (until a chosen date, or re-enable it), clear File Explorer history, and shutdown timer.\n- **Optimizer** - clean RAM and manage virtual RAM / pagefile (Windows automatic, or custom initial + maximum size).\n- **Security** - disable Microsoft Defender (real-time, cloud, behavior) on your own machine.

This repository contains the C# source code, WinForms interface, build script, application icon, and documentation needed to build the executable.

## Interface

The app opens on a gradient dashboard with quick-access cards for every module. Navigation uses a compact icon sidebar, content sits on rounded cards, and the status bar shows live progress and feedback. A language button switches the entire interface between Indonesian and English.

## Screenshots

![Dashboard](docs/dashboard.png)

![Activate Windows](docs/activate.png)

![System Information](docs/system-info.png)

![CTT Tools](docs/ctt.png)

## Requirements

- Windows 10 or Windows 11
- .NET Framework 4.x
- Administrator privileges
- Internet connection is optional; it is only needed when launching Microsoft Activation Scripts or WinUtil

## Download

The executable is distributed through **Releases**. Download the latest ZIP, extract it, and run `Windows-Multi-Tool-GUI.exe`. Release notes and changelog are available on the same page.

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
6. Follow the confirmation prompts before running repair, cleanup, system utility, or WinUtil actions.

## Safety and security

- The cleaner moves files to the Recycle Bin, so they can be restored.
- System repair operations may take time and require administrator privileges.
- **Activate Windows** launches Microsoft Activation Scripts from `get.activated.win`, an external open-source script fetched after a confirmation prompt. Activation runs in a separate PowerShell window and needs administrator rights. Review its options carefully and use it at your own risk.
- **CTT Tools** launches Chris Titus Tech's WinUtil, an external open-source script fetched from `christitustech/winutil` after a confirmation prompt. All changes made by WinUtil are outside this app; review its options carefully.
- The app itself does not send data or telemetry.
- Only run the executable from a source you trust.
- The application is not digitally signed. Windows SmartScreen may show a warning; choose **More info → Run anyway** only if you trust the file.
- **Pausing Windows Update** writes pause keys under `HKLM\SOFTWARE\Microsoft\WindowsUpdate\UX\Settings` until your chosen date; it does not remove the need for security updates, and Windows may apply updates after the pause expires.
- **Disabling Windows Update** stops and disables the `wuauserv`, `WaaSMedicSvc`, and `UsoSvc` services and sets `NoAutoUpdate`. Your PC will no longer download or install security updates until re-enabled. This weakens security.
- **Enabling Windows Update** turns the Windows Update services back on (`wuauserv`, `WaaSMedicSvc`, `UsoSvc`) and clears the `NoAutoUpdate` policy, so updates can download and install again. Use it to undo a disable.
- **Disabling Microsoft Defender** turns off real-time, cloud, and behavior protection and disables `WinDefend`. It reduces protection against malware. Windows **Tamper Protection** must be turned off first in Windows Security; success is verified afterward and reported.

## Project

Created by **Miaw**.

- GitHub: https://github.com/agstchndra812
- Microsoft Activation Scripts documentation: https://github.com/massgravel/microsoft-activation-scripts
- Chris Titus Tech WinUtil: https://github.com/christitustech/winutil

## License

[MIT](LICENSE) © 2026 Miaw
