# Changelog

## v1.9

### New Features

**Startup Manager**
- View all programs that run automatically at Windows startup (HKCU and HKLM)
- Enable or disable startup entries without deleting them (uses StartupApproved keys, same as Task Manager)
- Shows publisher name pulled from each executable's file version info

**Network**
- Displays all active network adapters with IP address, MAC address, and gateway
- One-click Release IP, Renew IP, and Reset Winsock commands
- Built-in Ping tool with live output

**Running Processes**
- Lists all active processes with PID and RAM usage (MB)
- End Task button to kill a selected process directly from the UI

**Hosts File Editor**
- Full text editor for C:\Windows\System32\drivers\etc\hosts
- Save changes from the app (requires administrator), reload from disk, or open the file location in Explorer

**Environment Variables**
- Browse User and System environment variables
- Add, edit, or delete variables with a simple dialog, no need to navigate through System Properties

**Telemetry & Privacy**
- Six individually togglable tweaks: DiagTrack service, telemetry data level, Cortana, feedback notifications, Advertising ID, and Activity Feed
- Each tweak shows its current status (Applied / Default) and can be toggled one at a time or all at once
- Fully reversible - revert any or all tweaks back to Windows defaults at any time

**Flush DNS Cache** (added to System Tools)
- Runs ipconfig /flushdns with one click

**Empty Recycle Bin** (added to System Tools)
- Permanently deletes all items in the Recycle Bin with a confirmation prompt

**Browser Cache Cleaner** (added to System Tools)
- Removes cached files from Chrome, Edge, and Firefox
- Covers Cache, Code Cache, and GPUCache folders for Chromium browsers, and cache2 for Firefox profiles

### Bug Fixes

- System Information: fixed garbled bullet characters in RAM module header and slot labels
- System Information: fixed storage and RAM slot rows stretching unevenly - the last item no longer grows larger than the others

### Other Changes

- Version updated to 1.9
- All new features fully localized in English and Indonesian
- README rewritten to remove broken symbols and updated to reflect all current features
- dist/ folder (compiled exe) removed from the repository; only source code is tracked

---

## v1.8

### New Features
- Optimizer page with RAM cleaner and pagefile (Virtual RAM) manager
- Pause Windows Update until a chosen date with calendar picker
- Disable / Enable Windows Update service
- Clean RAM (trim process working sets)
- Clear File Explorer history (recent files, jump lists, typed paths)

### Bug Fixes
- Fixed System Information card layout and text wrapping
- Fixed storage and RAM card row sizing consistency

---

## v1.7

- Initial public release with GUI interface
- Dashboard, Activate Windows (MAS), CTT WinUtil, Windows Repair (DISM + SFC), Windows Cleaner, System Information, System Tools
- Light and dark theme support
- English and Indonesian localization
- Portable single-executable build via build.ps1
