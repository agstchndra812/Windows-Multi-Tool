# Windows Multi Tool

> Version 1.0 · BY MIAW

`Windows Multi Tool` is a **single-file** Windows utility built with Batch and embedded PowerShell. It provides a simple menu for **system repair**, **temporary file cleanup**, and **hardware information**, with a colored interface and language selection.

---

## Features

### 🌐 Language Selection
The language screen appears **after the splash screen**:

- `[1] English`
- `[2] Bahasa Indonesia`

The selected language is applied to the whole interface, including menus, prompts, cleaner reports, system information, and the exported text file.

---

### 🔐 ACTIVATE WINDOWS
This option **only opens the public Microsoft Activation Scripts (MAS) documentation** in your browser.

- No script is downloaded.
- No activation is performed.
- No licensing bypass or modification is attempted.

> Official Windows activation still requires a valid license/key from Microsoft.

---

### 🛠 WINDOWS REPAIR

| Option | Description |
|--------|-------------|
| `[1] Automatic Repair` | Runs DISM CheckHealth, ScanHealth, RestoreHealth, then SFC Scannow |
| `[2] DISM - CheckHealth` | Checks the component store for corruption |
| `[3] DISM - ScanHealth` | Scans the component store for corruption |
| `[4] DISM - RestoreHealth` | Repairs the Windows component store |
| `[5] SFC - Scannow` | Scans and repairs protected system files |
| `[0]` | Go back to the previous menu |

---

### 🧹 WINDOWS CLEANER

| Option | Description |
|--------|-------------|
| `[1] Automatic Cleaner` | Runs all three cleanup targets in sequence |
| `[2] Clean Temp Folder` | Cleans `%SystemRoot%\Temp` |
| `[3] Clean %TEMP% Folder` | Cleans the current user's Temp folder |
| `[4] Clean Prefetch Folder` | Cleans the Windows Prefetch cache |
| `[0]` | Go back to the previous menu |

All files are **moved to the Recycle Bin**, not permanently deleted. They can still be restored from the Recycle Bin. Disk space is only freed after you empty the Recycle Bin.

---

### 🖥 SYSTEM INFORMATION

Shows hardware details without external tools:

- Computer name
- Operating System and build
- Processor, core/thread count, and clock speed
- Memory total, type, speed, channel, and per-slot details
- Motherboard and BIOS
- GPU and VRAM
- Total and free storage
- Per-disk information
- Uptime

Also available:

- `[1] Export to Text File` → saves the report to the Desktop as `System-Info-yyyyMMdd-HHmmss.txt`
- `[0] Back to Main Menu`

---

## Requirements

- Windows 10 / Windows 11
- Administrator privileges (UAC prompt appears when running)
- PowerShell is included with Windows; no separate installation is needed
- Internet connection is **optional**, only required to open the MAS/GitHub documentation links

---

## Usage

1. Download or clone this repository.
2. Right-click `Windows-Multi-Tool.bat`.
3. Select **Run as administrator**.
4. Wait for the splash screen to finish.
5. Choose a language: `1` for English or `2` for Bahasa Indonesia.
6. Select the desired menu option.
7. Use `0` to go back or exit.

---

## Project Structure

```text
.
├── Windows-Multi-Tool.bat   # Main application (Batch + embedded PowerShell)
└── README.md                # Project documentation
```

The PowerShell code lives inside the same `.bat` file, after the `###PSBEGIN###` marker. No additional support files are required.

---

## Security Notes

- The cleaner moves files to the Recycle Bin, so they can be restored.
- System repair operations may take time and require administrator privileges.
- The MAS option is documentation-only; no third-party script is executed.
- This project does not send data or telemetry.

---

## Credit

Created by **Miaw**  
GitHub: https://github.com/agstchndra812

---

## License

Add a `LICENSE` file before publishing, for example MIT.
