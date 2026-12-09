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
            A("app.version", "Version 1.7", "Versi 1.7");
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
A("nav.security", "Security", "Keamanan");
            A("nav.lang", "Bahasa Indonesia", "English");
            A("nav.exit", "Exit", "Keluar");

            A("dash.title", "Dashboard", "Dasbor");
            A("dash.sub", "Repair, clean, inspect, and tune your PC from one place.", "Perbaiki, bersihkan, periksa, dan atur PC Anda dari satu tempat.");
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
            A("info.ramLine", "{0}  •  {1} MHz  •  {2}", "{0}  •  {1} MHz  •  {2}");
            A("info.diskLine", "{0} GB free of {1} GB ({2}%)", "{0} GB tersedia dari {1} GB ({2}%)");
            A("info.diskUsed", "used", "terpakai");
            A("info.loaded", "System information loaded.", "Informasi sistem dimuat.");

            A("tools.title", "System Tools", "Alat Sistem");
            A("tools.sub", "Firmware restart, Windows Update & Defender, cleanup, shutdown timer.", "Restart firmware, Windows Update & Defender, pembersihan, timer shutdown.");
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
A("tools.pause1w", "+ 1 week", "+1 minggu");
A("tools.pause1m", "+ 1 month", "+1 bulan");
A("tools.pause3m", "+ 3 months", "+3 bulan");
A("tools.pause1y", "+ 1 year", "+1 tahun");
A("tools.pauseHint", "Tip: pick a day or use a preset. Updates resume automatically on that date, or press \"Resume now\" earlier. Run as administrator.", "Tips: pilih hari atau pakai preset. Update lanjut otomatis di tanggal itu, atau tekan \"Lanjutkan sekarang\" lebih awal. Jalankan sebagai administrator.");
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

            A("tools.disableDefender", "Disable Defender", "Nonaktifkan Defender");
            A("tools.disableDefenderDesc", "Turn off Microsoft Defender real-time protection, cloud protection, and tamper protection.", "Matikan proteksi real-time, proteksi cloud, dan tamper protection Microsoft Defender.");
            A("tools.disableDefenderConfirm", "Disable Microsoft Defender?\n\nThis turns off real-time protection, cloud protection, and tamper protection, leaving your PC less safe. Continue?", "Nonaktifkan Microsoft Defender?\n\nIni mematikan proteksi real-time, proteksi cloud, dan tamper protection, membuat PC Anda kurang aman. Lanjutkan?");
            A("tools.disableDefenderOk", "Microsoft Defender protections disabled.", "Proteksi Microsoft Defender dimatikan.");
            A("tools.disableDefenderFail", "Could not disable Defender. Turn off Tamper Protection in Windows Security first, then run as administrator.", "Tidak bisa menonaktifkan Defender. Matikan Tamper Protection di Keamanan Windows terlebih dahulu, lalu jalankan sebagai administrator.");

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
A("security.title", "Security", "Keamanan");
A("security.sub", "Control Windows security protections.", "Kelola proteksi keamanan Windows.");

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
