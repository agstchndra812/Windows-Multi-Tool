using System;
using System.Collections.Generic;
using System.Globalization;

namespace Wmt
{
    internal static class Loc
    {
        public static int Lang = 0; // 0 = English, 1 = Indonesian
        private static readonly Dictionary<string, string[]> Map =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        private static void A(string key, string en, string id)
        {
            Map[key] = new string[] { en, id };
        }

        static Loc()
        {
            A("app.title", "Windows Multi Tool", "Windows Multi Tool");
            A("app.by", "by Miaw - GUI Edition", "oleh Miaw - Edisi GUI");
            A("app.version", "Version 1.9", "Versi 1.9");
            A("app.repo", "Visit Repository", "Kunjungi Repositori");
            A("app.admin", "Administrator", "Administrator");

            A("nav.dashboard", "Dashboard", "Dasbor");
            A("nav.activate", "Activate Windows", "Aktivasi Windows");
            A("nav.ctt", "CTT Tools", "Alat CTT");
            A("nav.repair", "Windows Repair", "Perbaikan Windows");
            A("nav.cleaner", "Windows Cleaner", "Pembersih Windows");
            A("nav.info", "System Information", "Informasi Sistem");
            A("nav.tools", "System Tools", "Alat Sistem");
A("nav.optimizer", "Optimizer", "Optimizer");
            A("nav.startup", "Startup Manager", "Manajer Startup");
            A("nav.network", "Network", "Jaringan");
            A("nav.processes", "Processes", "Proses");
            A("nav.hosts", "Hosts File", "File Hosts");
            A("nav.envvars", "Env Variables", "Variabel Lingkungan");
            A("nav.telemetry", "Telemetry", "Telemetri");
            A("nav.lang", "Bahasa Indonesia", "English");
            A("nav.theme.dark", "Dark Theme", "Tema Gelap");
            A("nav.theme.light", "Light Theme", "Tema Terang");
            A("nav.exit", "Exit", "Keluar");

            A("dash.title", "Dashboard", "Dasbor");
            A("dash.sub", "Select a tool below to maintain or inspect your PC.", "Pilih alat di bawah untuk merawat atau memeriksa PC Anda.");
            A("dash.pick", "Choose a tool to get started.", "Pilih alat untuk memulai.");
            A("dash.hero.title", "Windows, tuned up.", "Windows, siap dipakai.");
            A("dash.hero.sub", "A modern control center for everyday maintenance.", "Pusat kendali modern untuk perawatan harian.");
            A("dash.chip.repair", "System repair", "Perbaikan sistem");
            A("dash.chip.clean", "Safe cleanup", "Pembersihan aman");
            A("dash.chip.live", "Live progress", "Progres langsung");
            A("dash.chip.cancel", "Cancel anytime", "Bisa dibatalkan");

            A("card.activate.title", "Activate Windows", "Aktivasi Windows");
            A("card.activate.desc", "Launch Microsoft Activation Scripts to activate Windows.", "Jalankan Microsoft Activation Scripts untuk aktivasi Windows.");
            A("card.ctt.title", "CTT Tools", "Alat CTT");
            A("card.ctt.desc", "Debloat Windows with Chris Titus Tech's WinUtil.", "Debloat Windows dengan WinUtil dari Chris Titus Tech.");
            A("card.repair.title", "Windows Repair", "Perbaikan Windows");
            A("card.repair.desc", "DISM and SFC tools to repair Windows system files.", "Alat DISM dan SFC untuk memperbaiki file sistem Windows.");
            A("card.cleaner.title", "Windows Cleaner", "Pembersih Windows");
            A("card.cleaner.desc", "Move temporary files and caches to the Recycle Bin.", "Pindahkan file sementara dan cache ke Recycle Bin.");
            A("card.info.title", "System Information", "Informasi Sistem");
            A("card.info.desc", "View hardware specifications and export a report.", "Lihat spesifikasi hardware dan ekspor laporan.");
            A("card.tools.title", "System Tools", "Alat Sistem");
            A("card.tools.desc", "BIOS restart, icon cache reset, and shutdown timer.", "Restart BIOS, reset cache ikon, dan timer shutdown.");
            A("card.startup.title", "Startup Manager", "Manajer Startup");
            A("card.startup.desc", "View and disable programs that launch at Windows startup.", "Lihat dan nonaktifkan program yang berjalan saat startup.");
            A("card.network.title", "Network", "Jaringan");
            A("card.network.desc", "View adapters, IP info, and run network diagnostics.", "Lihat adapter, info IP, dan jalankan diagnostik jaringan.");
            A("card.processes.title", "Processes", "Proses");
            A("card.processes.desc", "View running processes and end tasks by name or PID.", "Lihat proses berjalan dan akhiri tugas berdasarkan nama atau PID.");
            A("card.hosts.title", "Hosts File", "File Hosts");
            A("card.hosts.desc", "Edit the Windows hosts file to block or redirect domains.", "Edit file hosts Windows untuk memblokir atau mengalihkan domain.");
            A("card.envvars.title", "Env Variables", "Variabel Lingkungan");
            A("card.envvars.desc", "View and edit system and user environment variables.", "Lihat dan edit variabel lingkungan sistem dan pengguna.");
            A("card.telemetry.title", "Telemetry", "Telemetri");
            A("card.telemetry.desc", "Disable Windows telemetry and data collection features.", "Nonaktifkan telemetri Windows dan fitur pengumpulan data.");

            A("common.output", "Output", "Keluaran");
            A("common.clear", "Clear", "Bersihkan");
            A("common.busy", "Another task is still running. Please wait.", "Tugas lain masih berjalan. Mohon tunggu.");
            A("common.ready", "Ready.", "Siap.");
            A("common.running", "Running...", "Berjalan...");
            A("common.done", "Done.", "Selesai.");
            A("common.error", "Error", "Kesalahan");
            A("common.confirm", "Confirmation", "Konfirmasi");
            A("common.ok", "OK", "OK");
            A("common.cancel", "Cancel", "Batal");
            A("common.cancelling", "Cancelling...", "Membatalkan...");
            A("common.cancelled", "Cancelled.", "Dibatalkan.");
            A("common.percent", "{0}%", "{0}%");
            A("common.yes", "Yes", "Ya");
            A("common.no", "No", "Tidak");

            A("activate.title", "Activate Windows", "Aktivasi Windows");
            A("activate.sub", "Launch Microsoft Activation Scripts from get.activated.win in a separate window.", "Jalankan Microsoft Activation Scripts dari get.activated.win di jendela terpisah.");
            A("activate.body", "This launches Microsoft Activation Scripts (MAS), the open-source launcher at get.activated.win, in a new PowerShell window. The app only starts the script; every activation choice is made inside MAS.", "Ini menjalankan Microsoft Activation Scripts (MAS), launcher open-source di get.activated.win, dalam jendela PowerShell baru. Aplikasi hanya menjalankan skripnya; semua pilihan aktivasi dilakukan di dalam MAS.");
            A("activate.note", "Turn off Windows Defender real-time protection first (Windows Security > Virus & threat protection > Manage settings > Real-time protection = Off); Microsoft Activation Scripts is often blocked or quarantined otherwise. MAS needs administrator rights and may show a UAC prompt. Review every option before applying changes. Use at your own risk.", "Matikan proteksi real-time Windows Defender dulu (Keamanan Windows > Proteksi virus & ancaman > Kelola pengaturan > Proteksi real-time = Off); Microsoft Activation Scripts sering diblokir atau dikarantina. MAS membutuhkan hak administrator dan mungkin menampilkan prompt UAC. Periksa setiap opsi sebelum menerapkan perubahan. Gunakan dengan risiko Anda sendiri.");
            A("activate.run", "Run Activation", "Jalankan Aktivasi");
            A("activate.github", "Open GitHub", "Buka GitHub");
            A("activate.confirm", "Turn off Windows Defender real-time protection first or Microsoft Activation Scripts may be blocked.\n\nThis downloads and runs Microsoft Activation Scripts from get.activated.win in a new PowerShell window.\n\nContinue?", "Matikan proteksi real-time Windows Defender dulu atau Microsoft Activation Scripts bisa diblokir.\n\nIni akan mengunduh dan menjalankan Microsoft Activation Scripts dari get.activated.win di jendela PowerShell baru.\n\nLanjutkan?");
            A("activate.launched", "Microsoft Activation Scripts is starting in PowerShell...", "Microsoft Activation Scripts sedang dijalankan di PowerShell...");
            A("activate.fail", "Failed to launch Microsoft Activation Scripts.", "Gagal menjalankan Microsoft Activation Scripts.");
            A("activate.done", "Browser opened.", "Browser dibuka.");
            A("activate.source", "Source", "Sumber");

            A("ctt.title", "CTT Tools", "Alat CTT");
            A("ctt.sub", "Launch Chris Titus Tech's WinUtil to debloat Windows, apply tweaks, and install apps.", "Jalankan WinUtil dari Chris Titus Tech untuk debloat Windows, menerapkan tweak, dan memasang aplikasi.");
            A("ctt.body", "WinUtil is an open-source Windows utility by Chris Titus Tech. It can remove built-in apps, adjust services and privacy settings, and install common software. This app only launches the official script; all changes are made by WinUtil.", "WinUtil adalah utilitas Windows open-source dari Chris Titus Tech. WinUtil dapat menghapus aplikasi bawaan, mengatur service dan privasi, serta memasang software umum. Aplikasi ini hanya menjalankan skrip resminya; semua perubahan dilakukan oleh WinUtil.");
            A("ctt.note", "WinUtil is downloaded from christitustech/winutil and runs in a separate PowerShell window. Review every option before applying changes. Use at your own risk.", "WinUtil diunduh dari christitustech/winutil dan berjalan di jendela PowerShell terpisah. Periksa setiap opsi sebelum menerapkan perubahan. Gunakan dengan risiko Anda sendiri.");
            A("ctt.launch", "Launch WinUtil", "Jalankan WinUtil");
            A("ctt.github", "Open GitHub", "Buka GitHub");
            A("ctt.confirm", "This downloads and runs Chris Titus Tech's WinUtil from christitustech/winutil in a new PowerShell window.\n\nContinue?", "Ini akan mengunduh dan menjalankan WinUtil dari christitustech/winutil di jendela PowerShell baru.\n\nLanjutkan?");
            A("ctt.launched", "WinUtil is starting in PowerShell...", "WinUtil sedang dijalankan di PowerShell...");
            A("ctt.fail", "Failed to launch WinUtil.", "Gagal menjalankan WinUtil.");

            A("repair.title", "Windows Repair", "Perbaikan Windows");
            A("repair.sub", "Repair Windows system components and files. This may take a while.", "Perbaiki komponen dan file sistem Windows. Proses ini bisa memakan waktu.");
            A("repair.auto", "Automatic Repair", "Perbaikan Otomatis");
            A("repair.autoDesc", "Run CheckHealth, ScanHealth, RestoreHealth and SFC in sequence.", "Jalankan CheckHealth, ScanHealth, RestoreHealth dan SFC secara berurutan.");
            A("repair.check", "DISM CheckHealth", "DISM CheckHealth");
            A("repair.checkDesc", "Quickly check the component store for corruption.", "Periksa cepat kerusakan pada component store.");
            A("repair.scan", "DISM ScanHealth", "DISM ScanHealth");
            A("repair.scanDesc", "Scan the component store for corruption.", "Pindai component store untuk kerusakan.");
            A("repair.restore", "DISM RestoreHealth", "DISM RestoreHealth");
            A("repair.restoreDesc", "Repair the Windows component store.", "Perbaiki Windows component store.");
            A("repair.sfc", "SFC Scannow", "SFC Scannow");
            A("repair.sfcDesc", "Scan and repair protected system files.", "Pindai dan perbaiki file sistem yang dilindungi.");
            A("repair.running", "Running: {0}", "Menjalankan: {0}");
            A("repair.runningPercent", "Running: {0} ({1}%)", "Menjalankan: {0} ({1}%)");
            A("repair.step", "Step {0} of {1}: {2}", "Langkah {0} dari {1}: {2}");
            A("repair.percent", "{0} - {1}%", "{0} - {1}%");
            A("repair.finished", "All steps finished. Review the output above.", "Semua langkah selesai. Periksa keluaran di atas.");
            A("repair.confirmAuto", "Run the full automatic repair now?", "Jalankan perbaikan otomatis lengkap sekarang?");

            A("cleaner.title", "Windows Cleaner", "Pembersih Windows");
            A("cleaner.sub", "Move temporary files and caches to the Recycle Bin. You can restore them later.", "Pindahkan file sementara dan cache ke Recycle Bin. Anda bisa memulihkannya nanti.");
            A("cleaner.auto", "Automatic Cleaner", "Pembersih Otomatis");
            A("cleaner.autoDesc", "Clean all 3 targets in sequence.", "Bersihkan ketiga target secara berurutan.");
            A("cleaner.temp", "Windows Temp", "Temp Windows");
            A("cleaner.tempDesc", "Move Windows temporary files to the Recycle Bin.", "Pindahkan file sementara Windows ke Recycle Bin.");
            A("cleaner.usertemp", "User Temp", "Temp Pengguna");
            A("cleaner.usertempDesc", "Move current user temporary files to the Recycle Bin.", "Pindahkan file sementara pengguna ke Recycle Bin.");
            A("cleaner.prefetch", "Prefetch", "Prefetch");
            A("cleaner.prefetchDesc", "Move the Windows prefetch cache to the Recycle Bin.", "Pindahkan cache prefetch Windows ke Recycle Bin.");
            A("cleaner.confirm", "Move files from:\n{0}\n\nTo the Recycle Bin?", "Pindahkan file dari:\n{0}\n\nKe Recycle Bin?");
            A("cleaner.running", "Cleaning: {0}", "Membersihkan: {0}");
            A("cleaner.moved", "Moved to Recycle Bin", "Dipindahkan ke Recycle Bin");
            A("cleaner.skipped", "Skipped / locked", "Dilewati / terkunci");
            A("cleaner.notice", "Some files were in use and skipped automatically. Restore files from the Recycle Bin if needed.", "Beberapa file sedang digunakan dan dilewati otomatis. Pulihkan dari Recycle Bin jika perlu.");
            A("cleaner.allDone", "Cleaning finished.", "Pembersihan selesai.");
            A("cleaner.emptyLabel", "Nothing to clean. The folder is empty or missing.", "Tidak ada yang dibersihkan. Folder kosong atau tidak ditemukan.");
            A("cleaner.step", "Step {0} of {1}: {2}", "Langkah {0} dari {1}: {2}");
            A("cleaner.folder", "Folder", "Folder");
            A("cleaner.filesFound", "{0} files found in {1} items.", "{0} file ditemukan dalam {1} item.");
            A("cleaner.progress", "{0}% - {1}", "{0}% - {1}");

            A("info.title", "System Information", "Informasi Sistem");
            A("info.sub", "Hardware and operating system overview.", "Ringkasan hardware dan sistem operasi.");
            A("info.refresh", "Refresh", "Muat Ulang");
            A("info.export", "Export to Desktop", "Ekspor ke Desktop");
            A("info.detecting", "Detecting hardware...", "Mendeteksi hardware...");
            A("info.exported", "Saved: {0}", "Disimpan: {0}");
            A("info.exportFail", "Export failed. Could not write the file.", "Ekspor gagal. Tidak dapat menulis file.");

            A("spec.computer", "Computer", "Komputer");
            A("spec.os", "Operating System", "Sistem Operasi");
            A("spec.cpu", "Processor", "Prosesor");
            A("spec.cores", "CPU Cores", "Inti CPU");
            A("spec.memory", "Memory", "Memori");
            A("spec.memType", "Memory Type", "Tipe Memori");
            A("spec.memSpeed", "Memory Speed", "Kecepatan RAM");
            A("spec.memChannel", "Memory Channel", "Kanal Memori");
            A("spec.motherboard", "Motherboard", "Motherboard");
            A("spec.bios", "BIOS", "BIOS");
            A("spec.gpu", "Graphics", "Grafis");
            A("spec.gpu2", "Graphics 2", "Grafis 2");
            A("spec.storage", "Storage Total", "Total Storage");
            A("spec.free", "Storage Free", "Sisa Storage");
            A("spec.uptime", "Uptime", "Waktu Aktif");
            A("spec.slot", "Memory Slot {0}", "Slot Memori {0}");
            A("spec.disk", "Disk {0}", "Disk {0}");
            A("spec.total", "{0} GB total", "{0} GB total");
            A("spec.across", "{0} GB across {1} disk(s)", "{0} GB pada {1} disk");
            A("spec.remaining", "{0} GB remaining", "{0} GB tersisa");
            A("spec.diskLine", "{0}/{1} GB free ({2}%)", "{0}/{1} GB tersedia ({2}%)");
            A("spec.na", "N/A", "T/A");
            A("spec.uptimeLine", "{0} day(s), {1} hour(s), {2} minute(s)", "{0} hari, {1} jam, {2} menit");
            A("spec.threads", "{0} cores / {1} threads @ {2} GHz", "{0} core / {1} thread @ {2} GHz");
            A("spec.dual", "Dual channel", "Dual channel");
            A("spec.single", "Single channel", "Single channel");
            A("spec.type", "Type {0}", "Tipe {0}");
            A("spec.vram", "{0} GB VRAM", "{0} GB VRAM");
            A("spec.vramNa", "VRAM N/A", "VRAM T/A");
            A("spec.exportTitle", "SYSTEM INFORMATION - Windows Multi Tool", "INFORMASI SISTEM - Windows Multi Tool");
            A("spec.serial", "RAM Serial {0}", "Serial RAM {0}");

            A("info.card.system", "System", "Sistem");
            A("info.card.cpu", "Processor", "Prosesor");
            A("info.card.memory", "Memory Modules", "Modul Memori");
            A("info.card.gpu", "Graphics", "Grafis");
            A("info.card.storage", "Storage", "Penyimpanan");
            A("info.card.uptime", "Uptime", "Waktu Aktif");
            A("info.sinceBoot", "since last boot", "sejak boot terakhir");
            A("info.clock", "Clock", "Clock");
            A("info.freeOf", "{0} GB free of {1} GB", "{0} GB tersedia dari {1} GB");
            A("info.slotsUsed", "{0} of {1} slots used", "{0} dari {1} slot terisi");
            A("info.brand", "Brand", "Merk");
            A("info.partNumber", "Part number", "Part number");
            A("info.serial", "Serial number", "Serial number");
            A("info.slotLabel", "Slot {0}", "Slot {0}");
            A("info.noRam", "No memory module information available.", "Informasi modul memori tidak tersedia.");
            A("info.noGpu", "No graphics information available.", "Informasi grafis tidak tersedia.");
            A("info.noDisk", "No storage information available.", "Informasi penyimpanan tidak tersedia.");
            A("info.ramLine", "{0}  \u2022  {1} MHz  \u2022  {2}", "{0}  \u2022  {1} MHz  \u2022  {2}");
            A("info.diskLine", "{0} GB free of {1} GB ({2}%)", "{0} GB tersedia dari {1} GB ({2}%)");
            A("info.diskUsed", "used", "terpakai");
            A("info.loaded", "System information loaded.", "Informasi sistem dimuat.");

            A("tools.title", "System Tools", "Alat Sistem");
            A("tools.sub", "Firmware restart, Windows Update, cleanup, shutdown timer.", "Restart firmware, Windows Update, pembersihan, timer shutdown.");
            A("tools.bios", "Restart to BIOS / UEFI", "Restart ke BIOS / UEFI");
            A("tools.biosDesc", "Restart the PC and open firmware settings on next boot (UEFI only).", "Restart PC dan buka pengaturan firmware saat boot berikutnya (hanya UEFI).");
            A("tools.biosConfirm", "Restart now and open BIOS/UEFI settings?\n\nPlease save your work first.", "Restart sekarang dan buka pengaturan BIOS/UEFI?\n\nSimpan pekerjaan Anda terlebih dahulu.");
            A("tools.biosFail", "Failed. This PC may not support UEFI firmware settings.", "Gagal. PC ini mungkin tidak mendukung pengaturan firmware UEFI.");
            A("tools.icon", "Reset Icon Cache", "Reset Cache Ikon");
            A("tools.iconDesc", "Restart Explorer and clear the icon and thumbnail cache.", "Restart Explorer dan bersihkan cache ikon serta thumbnail.");
            A("tools.iconConfirm", "Explorer will be restarted to apply the changes.\n\nContinue?", "Explorer akan di-restart untuk menerapkan perubahan.\n\nLanjutkan?");
            A("tools.iconDone", "Icon cache has been reset.", "Cache ikon telah direset.");
            A("tools.timer", "Shutdown Timer", "Timer Shutdown");
            A("tools.timerDesc", "Schedule a shutdown after a countdown, or cancel it.", "Jadwalkan shutdown setelah hitungan mundur, atau batalkan.");
            A("tools.minutes", "Minutes", "Menit");
            A("tools.schedule", "Schedule", "Jadwalkan");
            A("tools.cancel", "Cancel Timer", "Batalkan Timer");
            A("tools.scheduled", "Shutdown scheduled in {0} minute(s).", "Shutdown dijadwalkan dalam {0} menit.");
            A("tools.cancelled", "Shutdown timer cancelled.", "Timer shutdown dibatalkan.");
            A("tools.noTimer", "No shutdown timer is active.", "Tidak ada timer shutdown yang aktif.");
            A("tools.timerFail", "Failed to schedule shutdown.", "Gagal menjadwalkan shutdown.");
            A("tools.busy", "Please wait for the current task to finish.", "Mohon tunggu hingga tugas saat ini selesai.");
            A("tools.biosOk", "Restart command sent. The PC will reboot into firmware settings.", "Perintah restart dikirim. PC akan reboot ke pengaturan firmware.");
            A("tools.zeroHint", "Set 0 and press Schedule to cancel.", "Isi 0 lalu tekan Jadwalkan untuk membatalkan.");
            A("tools.iconStep", "Resetting icon cache...", "Mereset cache ikon...");
            A("tools.iconStepPercent", "Resetting icon cache... {0}%", "Mereset cache ikon... {0}%");
            A("tools.scheduling", "Scheduling shutdown...", "Menjadwalkan shutdown...");
            A("tools.cancelling", "Cancelling shutdown timer...", "Membatalkan timer shutdown...");

            A("tools.pauseUpdate", "Pause Windows Update", "Jeda Windows Update");
            A("tools.pauseUpdateDesc", "Stop Windows from installing updates until a date you choose. No updates are downloaded or installed while paused.", "Hentikan Windows memasang update sampai tanggal pilihan. Tidak ada update yang diunduh atau dipasang selama dijeda.");
            A("tools.pauseUntil", "Pause updates until", "Jeda update sampai");
            A("tools.pauseApply", "Pause until this date", "Jeda sampai tanggal ini");
            A("tools.pauseResume", "Resume now", "Lanjutkan sekarang");
            A("tools.pauseHint", "Tip: pick a date manually. Updates resume automatically on that date, or press \"Resume now\" earlier. Run as administrator.", "Tips: pilih tanggal secara manual. Update lanjut otomatis di tanggal itu, atau tekan \"Lanjutkan sekarang\" lebih awal. Jalankan sebagai administrator.");
            A("tools.pauseOk", "Windows Update paused until {0}.", "Windows Update dijeda sampai {0}.");
            A("tools.pauseResumeOk", "Windows Update pause removed.", "Jeda Windows Update dihapus.");
            A("tools.pauseFail", "Could not change Windows Update settings. Run as administrator.", "Tidak bisa mengubah pengaturan Windows Update. Jalankan sebagai administrator.");

            A("tools.disableUpdate", "Disable Windows Update", "Nonaktifkan Windows Update");
            A("tools.disableUpdateDesc", "Stop and disable the Windows Update service so no updates are downloaded or installed.", "Hentikan dan nonaktifkan layanan Windows Update agar tidak ada update yang diunduh atau dipasang.");
            A("tools.disableUpdateConfirm", "Disable Windows Update?\n\nYour PC will no longer download or install security updates. Continue?", "Nonaktifkan Windows Update?\n\nPC Anda tidak akan lagi mengunduh atau memasang update keamanan. Lanjutkan?");
            A("tools.disableUpdateOk", "Windows Update service stopped and disabled.", "Layanan Windows Update dihentikan dan dinonaktifkan.");
            A("tools.disableUpdateFail", "Could not disable Windows Update. Run as administrator.", "Tidak bisa menonaktifkan Windows Update. Jalankan sebagai administrator.");
            A("tools.enableUpdate", "Enable Windows Update", "Aktifkan Windows Update");
            A("tools.enableUpdateDesc", "Turn the Windows Update service back on so updates can download and install again.", "Aktifkan kembali layanan Windows Update agar update dapat diunduh dan dipasang lagi.");
            A("tools.enableUpdateConfirm", "Enable Windows Update?\n\nUpdates will download and install again. Continue?", "Aktifkan Windows Update?\n\nUpdate akan kembali diunduh dan dipasang. Lanjutkan?");
            A("tools.enableUpdateOk", "Windows Update service enabled.", "Layanan Windows Update diaktifkan.");
            A("tools.enableUpdateFail", "Could not enable Windows Update. Run as administrator.", "Tidak bisa mengaktifkan Windows Update. Jalankan sebagai administrator.");

            A("tools.cleanRam", "Clean RAM", "Bersihkan RAM");
            A("tools.cleanRamDesc", "Trim working sets and free unused memory.", "Rampingkan working set dan kosongkan memori tidak terpakai.");
            A("tools.cleanRamOk", "RAM cleaned.", "RAM dibersihkan.");
            A("tools.cleanRamFail", "Could not clean RAM.", "Tidak bisa membersihkan RAM.");

            A("tools.clearHistory", "Clear File Explorer History", "Hapus Riwayat File Explorer");
            A("tools.clearHistoryDesc", "Clear recent items, jump lists, and typed paths.", "Bersihkan item terbaru, jump list, dan path yang diketik.");
            A("tools.clearHistoryOk", "File Explorer history cleared.", "Riwayat File Explorer dihapus.");
            A("tools.clearHistoryFail", "Could not clear File Explorer history.", "Tidak bisa menghapus riwayat File Explorer.");

A("optimizer.title", "Optimizer", "Optimizer");
A("optimizer.sub", "Clean memory and tune virtual RAM / pagefile.", "Bersihkan memori dan atur virtual RAM / pagefile.");

A("tools.pagefile", "Virtual RAM (Pagefile)", "Virtual RAM (Pagefile)");
A("tools.pagefileDesc", "Let Windows manage the pagefile, or set a custom initial and maximum size in MB.", "Biarkan Windows mengelola pagefile, atau atur ukuran awal dan maksimum kustom dalam MB.");
A("tools.pagefileAuto", "Automatic (Windows managed)", "Otomatis (dikelola Windows)");
A("tools.pagefileCustom", "Custom size", "Ukuran kustom");
A("tools.pagefileInitial", "Initial size (MB)", "Ukuran awal (MB)");
A("tools.pagefileMax", "Maximum size (MB)", "Ukuran maksimum (MB)");
A("tools.pagefileApply", "Apply pagefile", "Terapkan pagefile");
A("tools.pagefileHint", "Changes require a restart. Custom maximum must be greater than or equal to initial.", "Perubahan butuh restart. Maksimum kustom harus lebih besar atau sama dengan awal.");
A("tools.pagefileConfirm", "Apply pagefile setting ({0})?\n\nA restart is required for changes to take effect.", "Terapkan pengaturan pagefile ({0})?\n\nPerlu restart agar perubahan berlaku.");
A("tools.pagefileOk", "Pagefile setting applied. Restart your PC for it to take effect.", "Pengaturan pagefile diterapkan. Restart PC agar berlaku.");
A("tools.pagefileFail", "Could not change pagefile settings. Run as administrator.", "Tidak bisa mengubah pengaturan pagefile. Jalankan sebagai administrator.");
A("tools.pagefileBad", "Maximum size must be greater than or equal to initial size.", "Ukuran maksimum harus lebih besar atau sama dengan ukuran awal.");

            // ---- Cleaner extras ----
            A("tools.flushDns", "Flush DNS Cache", "Flush DNS Cache");
            A("tools.flushDnsDesc", "Clear the Windows DNS resolver cache so name lookups start fresh.", "Hapus cache DNS resolver Windows agar pencarian nama dimulai dari awal.");
            A("tools.flushDnsOk", "DNS cache flushed.", "Cache DNS telah dihapus.");
            A("tools.flushDnsFail", "Could not flush DNS cache. Run as administrator.", "Tidak bisa menghapus cache DNS. Jalankan sebagai administrator.");

            A("tools.emptyBin", "Empty Recycle Bin", "Kosongkan Recycle Bin");
            A("tools.emptyBinDesc", "Permanently delete all items currently in the Recycle Bin.", "Hapus permanen semua item yang ada di Recycle Bin.");
            A("tools.emptyBinConfirm", "Permanently delete everything in the Recycle Bin?\n\nThis cannot be undone.", "Hapus permanen semua item di Recycle Bin?\n\nTindakan ini tidak dapat dibatalkan.");
            A("tools.emptyBinOk", "Recycle Bin emptied.", "Recycle Bin telah dikosongkan.");
            A("tools.emptyBinFail", "Could not empty the Recycle Bin.", "Tidak bisa mengosongkan Recycle Bin.");

            A("tools.browserCache", "Browser Cache Cleaner", "Pembersih Cache Browser");
            A("tools.browserCacheDesc", "Remove cached files from Chrome, Firefox, and Edge.", "Hapus file cache dari Chrome, Firefox, dan Edge.");
            A("tools.browserCacheConfirm", "Close all browser windows first.\n\nClear browser cache for Chrome, Firefox, and Edge?", "Tutup semua jendela browser terlebih dahulu.\n\nHapus cache browser Chrome, Firefox, dan Edge?");
            A("tools.browserCacheOk", "Browser cache cleared.", "Cache browser telah dihapus.");
            A("tools.browserCacheFail", "Could not clear browser cache.", "Tidak bisa menghapus cache browser.");
            A("tools.browserCacheNone", "No browser cache found.", "Cache browser tidak ditemukan.");

            // ---- Startup Manager ----
            A("startup.title", "Startup Manager", "Manajer Startup");
            A("startup.sub", "View and disable programs that run automatically when Windows starts.", "Lihat dan nonaktifkan program yang berjalan otomatis saat Windows mulai.");
            A("startup.refresh", "Refresh", "Muat Ulang");
            A("startup.enable", "Enable", "Aktifkan");
            A("startup.disable", "Disable", "Nonaktifkan");
            A("startup.name", "Name", "Nama");
            A("startup.publisher", "Publisher", "Penerbit");
            A("startup.location", "Location", "Lokasi");
            A("startup.status", "Status", "Status");
            A("startup.enabled", "Enabled", "Aktif");
            A("startup.disabled", "Disabled", "Nonaktif");
            A("startup.none", "No startup items found.", "Tidak ada item startup yang ditemukan.");
            A("startup.enabledOk", "Startup item enabled.", "Item startup diaktifkan.");
            A("startup.disabledOk", "Startup item disabled.", "Item startup dinonaktifkan.");
            A("startup.changeFail", "Could not change startup item. Run as administrator.", "Tidak bisa mengubah item startup. Jalankan sebagai administrator.");
            A("startup.detecting", "Detecting startup items...", "Mendeteksi item startup...");
            A("startup.hkcu", "Current User", "Pengguna Saat Ini");
            A("startup.hklm", "All Users", "Semua Pengguna");

            // ---- Network ----
            A("network.title", "Network", "Jaringan");
            A("network.sub", "View network adapters and run diagnostics.", "Lihat adapter jaringan dan jalankan diagnostik.");
            A("network.refresh", "Refresh", "Muat Ulang");
            A("network.adapter", "Adapter", "Adapter");
            A("network.ip", "IP Address", "Alamat IP");
            A("network.mac", "MAC Address", "Alamat MAC");
            A("network.gateway", "Gateway", "Gateway");
            A("network.dns", "DNS", "DNS");
            A("network.status", "Status", "Status");
            A("network.up", "Connected", "Terhubung");
            A("network.down", "Disconnected", "Terputus");
            A("network.none", "No active network adapters found.", "Tidak ada adapter jaringan aktif yang ditemukan.");
            A("network.detecting", "Detecting network adapters...", "Mendeteksi adapter jaringan...");
            A("network.release", "Release IP", "Lepaskan IP");
            A("network.renew", "Renew IP", "Perbarui IP");
            A("network.winsock", "Reset Winsock", "Reset Winsock");
            A("network.releaseOk", "IP address released.", "Alamat IP dilepaskan.");
            A("network.renewOk", "IP address renewed.", "Alamat IP diperbarui.");
            A("network.winsockOk", "Winsock reset. Restart your PC to apply.", "Winsock direset. Restart PC agar berlaku.");
            A("network.cmdFail", "Command failed. Run as administrator.", "Perintah gagal. Jalankan sebagai administrator.");
            A("network.ping", "Ping", "Ping");
            A("network.pingHost", "Host", "Host");
            A("network.pingRun", "Ping", "Ping");
            A("network.pingRunning", "Pinging...", "Melakukan ping...");
            A("network.pingDone", "Ping complete.", "Ping selesai.");

            // ---- Processes ----
            A("proc.title", "Running Processes", "Proses Berjalan");
            A("proc.sub", "View active processes and their resource usage.", "Lihat proses aktif dan penggunaan sumber dayanya.");
            A("proc.refresh", "Refresh", "Muat Ulang");
            A("proc.kill", "End Task", "Akhiri Tugas");
            A("proc.name", "Process", "Proses");
            A("proc.pid", "PID", "PID");
            A("proc.cpu", "CPU %", "CPU %");
            A("proc.ram", "RAM (MB)", "RAM (MB)");
            A("proc.killConfirm", "End process \"{0}\" (PID {1})?\n\nUnsaved work in that process will be lost.", "Akhiri proses \"{0}\" (PID {1})?\n\nPekerjaan yang belum disimpan di proses tersebut akan hilang.");
            A("proc.killOk", "Process ended.", "Proses diakhiri.");
            A("proc.killFail", "Could not end the process. Run as administrator.", "Tidak bisa mengakhiri proses. Jalankan sebagai administrator.");
            A("proc.none", "No processes found.", "Tidak ada proses yang ditemukan.");
            A("proc.detecting", "Loading processes...", "Memuat proses...");

            // ---- Hosts File ----
            A("hosts.title", "Hosts File Editor", "Editor File Hosts");
            A("hosts.sub", "Edit the Windows hosts file to block domains or redirect them.", "Edit file hosts Windows untuk memblokir domain atau mengalihkannya.");
            A("hosts.save", "Save", "Simpan");
            A("hosts.reload", "Reload", "Muat Ulang");
            A("hosts.openFolder", "Open Folder", "Buka Folder");
            A("hosts.saved", "Hosts file saved.", "File hosts disimpan.");
            A("hosts.saveFail", "Could not save hosts file. Run as administrator.", "Tidak bisa menyimpan file hosts. Jalankan sebagai administrator.");
            A("hosts.note", "Changes take effect immediately. Incorrect entries can break internet access. Run the app as administrator to save changes.", "Perubahan langsung berlaku. Entri yang salah dapat memutus akses internet. Jalankan aplikasi sebagai administrator untuk menyimpan perubahan.");

            // ---- Environment Variables ----
            A("env.title", "Environment Variables", "Variabel Lingkungan");
            A("env.sub", "View and edit system and user environment variables.", "Lihat dan edit variabel lingkungan sistem dan pengguna.");
            A("env.user", "User Variables", "Variabel Pengguna");
            A("env.system", "System Variables", "Variabel Sistem");
            A("env.name", "Name", "Nama");
            A("env.value", "Value", "Nilai");
            A("env.add", "Add", "Tambah");
            A("env.edit", "Edit", "Edit");
            A("env.delete", "Delete", "Hapus");
            A("env.addTitle", "Add Variable", "Tambah Variabel");
            A("env.editTitle", "Edit Variable", "Edit Variabel");
            A("env.nameLabel", "Name:", "Nama:");
            A("env.valueLabel", "Value:", "Nilai:");
            A("env.deleteConfirm", "Delete variable \"{0}\"?", "Hapus variabel \"{0}\"?");
            A("env.savedOk", "Variable saved.", "Variabel disimpan.");
            A("env.deletedOk", "Variable deleted.", "Variabel dihapus.");
            A("env.saveFail", "Could not save variable. Run as administrator.", "Tidak bisa menyimpan variabel. Jalankan sebagai administrator.");
            A("env.none", "No variables found.", "Tidak ada variabel yang ditemukan.");

            // ---- Telemetry ----
            A("telemetry.title", "Telemetry & Privacy", "Telemetri & Privasi");
            A("telemetry.sub", "Disable Windows telemetry and data collection features.", "Nonaktifkan telemetri Windows dan fitur pengumpulan data.");
            A("telemetry.apply", "Apply All", "Terapkan Semua");
            A("telemetry.revert", "Revert All", "Kembalikan Semua");
            A("telemetry.applyConfirm", "Apply all telemetry tweaks?\n\nThis modifies registry keys and disables certain Windows services. You can revert at any time.", "Terapkan semua tweak telemetri?\n\nIni mengubah registry key dan menonaktifkan beberapa layanan Windows. Anda bisa mengembalikan kapan saja.");
            A("telemetry.revertConfirm", "Revert all telemetry tweaks to Windows defaults?", "Kembalikan semua tweak telemetri ke default Windows?");
            A("telemetry.applyOk", "Telemetry tweaks applied.", "Tweak telemetri diterapkan.");
            A("telemetry.revertOk", "Telemetry tweaks reverted.", "Tweak telemetri dikembalikan.");
            A("telemetry.fail", "Some tweaks could not be applied. Run as administrator.", "Beberapa tweak tidak bisa diterapkan. Jalankan sebagai administrator.");
            A("telemetry.diagtrack", "Disable DiagTrack Service", "Nonaktifkan Layanan DiagTrack");
            A("telemetry.diagtrackDesc", "Stops and disables the Connected User Experiences and Telemetry service.", "Menghentikan dan menonaktifkan layanan Connected User Experiences and Telemetry.");
            A("telemetry.level", "Set Telemetry Level to Security", "Atur Level Telemetri ke Keamanan");
            A("telemetry.levelDesc", "Sets the data collection level to the minimum (Security / 0).", "Mengatur level pengumpulan data ke minimum (Keamanan / 0).");
            A("telemetry.cortana", "Disable Cortana", "Nonaktifkan Cortana");
            A("telemetry.cortanaDesc", "Prevents Cortana from running and collecting search data.", "Mencegah Cortana berjalan dan mengumpulkan data pencarian.");
            A("telemetry.feedback", "Disable Feedback Notifications", "Nonaktifkan Notifikasi Feedback");
            A("telemetry.feedbackDesc", "Turns off Windows feedback request prompts.", "Mematikan permintaan feedback Windows.");
            A("telemetry.advertising", "Disable Advertising ID", "Nonaktifkan Advertising ID");
            A("telemetry.advertisingDesc", "Prevents apps from using your advertising ID for personalized ads.", "Mencegah aplikasi menggunakan Advertising ID untuk iklan personal.");
            A("telemetry.activityFeed", "Disable Activity Feed", "Nonaktifkan Activity Feed");
            A("telemetry.activityFeedDesc", "Disables the Windows Timeline / Activity History feature.", "Menonaktifkan fitur Windows Timeline / Activity History.");
            A("telemetry.applied", "Applied", "Diterapkan");
            A("telemetry.notApplied", "Default", "Default");

            // ---- Monitor (real-time CPU/RAM) ----
            A("monitor.cpu", "CPU", "CPU");
            A("monitor.ram", "RAM", "RAM");
            A("monitor.used", "used", "terpakai");
            A("monitor.free", "free", "bebas");
        }

        public static string T(string key)
        {
            string[] v;
            if (Map.TryGetValue(key, out v)) return v[Lang];
            return key;
        }

        public static string F(string key, params object[] args)
        {
            string text = T(key);
            return string.Format(CultureInfo.CurrentCulture, text, args);
        }
    }
}

