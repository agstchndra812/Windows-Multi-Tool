using System;
using System.Collections.Generic;
using System.Globalization;
using System.Management;
using System.Text;
using System.Threading;
using Microsoft.Win32;

namespace Wmt
{
    internal sealed class SpecRam
    {
        public int Index;
        public string Slot = "";
        public string Brand = "";
        public string PartNumber = "";
        public string Serial = "";
        public double CapacityGb;
        public long SpeedMhz;
    }

    internal sealed class SpecGpu
    {
        public string Name = "";
        public double VramGb;
    }

    internal sealed class SpecDisk
    {
        public string Name = "";
        public string Model = "";
        public double TotalGb;
        public double FreeGb;
        public int Percent;
    }

    internal sealed class SpecData
    {
        public string Computer = "";
        public string Os = "";
        public string Cpu = "";
        public int Cores;
        public int Threads;
        public double Ghz;
        public double MemoryGb;
        public string MemoryType = "";
        public long MemorySpeed;
        public string MemoryChannel = "";
        public int SlotsUsed;
        public int SlotsTotal;
        public string Motherboard = "";
        public string Bios = "";
        public List<SpecRam> Rams = new List<SpecRam>();
        public List<SpecGpu> Gpus = new List<SpecGpu>();
        public List<SpecDisk> Disks = new List<SpecDisk>();
        public double StorageTotalGb;
        public double StorageFreeGb;
        public int UptimeDays;
        public int UptimeHours;
        public int UptimeMinutes;
        public bool HasData;
    }

    internal static class Specs
    {
        public static SpecData Get()
        {
            return Get(CancellationToken.None);
        }

        public static SpecData Get(CancellationToken token)
        {
            SpecData d = new SpecData();
            d.Computer = Environment.MachineName;
            try
            {
                ManagementObject os = One("SELECT * FROM Win32_OperatingSystem");
                if (token.IsCancellationRequested) return d;
                ManagementObject cpu = One("SELECT * FROM Win32_Processor");
                if (token.IsCancellationRequested) return d;
                ManagementObject board = One("SELECT * FROM Win32_BaseBoard");
                if (token.IsCancellationRequested) return d;
                ManagementObject bios = One("SELECT * FROM Win32_BIOS");
                if (token.IsCancellationRequested) return d;
                ManagementObject memArray = One("SELECT * FROM Win32_PhysicalMemoryArray");
                if (token.IsCancellationRequested) return d;
                List<ManagementObject> gpus = Many("SELECT * FROM Win32_VideoController");
                if (token.IsCancellationRequested) return d;
                List<ManagementObject> rams = Many("SELECT * FROM Win32_PhysicalMemory");
                if (token.IsCancellationRequested) return d;
                List<ManagementObject> disks = Many("SELECT * FROM Win32_LogicalDisk WHERE DriveType=3");
                if (token.IsCancellationRequested) return d;

                d.HasData = os != null || cpu != null || rams.Count > 0;

                if (os != null)
                {
                    d.Os = (P(os, "Caption") + " (build " + P(os, "BuildNumber") + ")").Trim();
                }
                if (cpu != null)
                {
                    d.Cpu = P(cpu, "Name");
                    d.Cores = (int)N(cpu, "NumberOfCores");
                    d.Threads = (int)N(cpu, "NumberOfLogicalProcessors");
                    d.Ghz = Math.Round(N(cpu, "MaxClockSpeed") / 1000.0, 2);
                }
                if (board != null)
                {
                    d.Motherboard = (P(board, "Manufacturer") + " " + P(board, "Product")).Trim();
                }
                if (bios != null)
                {
                    d.Bios = P(bios, "SMBIOSBIOSVersion");
                }

                long memBytes = 0;
                long memSpeed = 0;
                for (int i = 0; i < rams.Count; i++)
                {
                    if (token.IsCancellationRequested) return d;
                    ManagementObject m = rams[i];
                    SpecRam r = new SpecRam();
                    r.Index = i + 1;
                    r.Slot = P(m, "DeviceLocator");
                    if (r.Slot.Length == 0) r.Slot = P(m, "BankLabel");
                    string man = P(m, "Manufacturer");
                    string part = P(m, "PartNumber");
                    r.Brand = BrandName(man, part);
                    r.PartNumber = part;
                    r.Serial = P(m, "SerialNumber");
                    r.CapacityGb = Gb(N(m, "Capacity"));
                    r.SpeedMhz = N(m, "ConfiguredClockSpeed");
                    if (r.SpeedMhz <= 0) r.SpeedMhz = N(m, "Speed");
                    if (r.SpeedMhz > memSpeed) memSpeed = r.SpeedMhz;
                    memBytes += N(m, "Capacity");
                    d.Rams.Add(r);
                }
                d.MemorySpeed = memSpeed;
                if (memBytes > 0) d.MemoryGb = Gb(memBytes);
                else if (os != null) d.MemoryGb = Math.Round(N(os, "TotalVisibleMemorySize") / 1024.0 / 1024.0, 1);
                d.MemoryChannel = d.Rams.Count > 1 ? Loc.T("spec.dual") : (d.Rams.Count == 1 ? Loc.T("spec.single") : Loc.T("spec.na"));

                int typeCode = 0;
                foreach (ManagementObject m in rams)
                {
                    int t = (int)N(m, "SMBIOSMemoryType");
                    if (t <= 0) t = (int)N(m, "MemoryType");
                    if (t > 0) { typeCode = t; break; }
                }
                d.MemoryType = MemoryTypeName(typeCode);
                d.SlotsUsed = d.Rams.Count;
                d.SlotsTotal = (int)N(memArray, "MemoryDevices");
                if (d.SlotsTotal <= 0) d.SlotsTotal = d.SlotsUsed;

                foreach (ManagementObject g in gpus)
                {
                    if (token.IsCancellationRequested) return d;
                    string name = P(g, "Name");
                    if (name.Length == 0) continue;
                    SpecGpu gpu = new SpecGpu();
                    gpu.Name = name;

                    // Win32_VideoController.AdapterRAM is a 32-bit value and
                    // caps out around 4 GB, so read the 64-bit value that the
                    // display driver stores in the registry first.
                    long vram = GetVramBytes(name);
                    if (vram <= 0) vram = N(g, "AdapterRAM");
                    if (vram > 0) gpu.VramGb = Gb(vram);
                    d.Gpus.Add(gpu);
                }

                List<string> ids = new List<string>();
                foreach (ManagementObject disk in disks) ids.Add(P(disk, "DeviceID"));
                ids.Sort(StringComparer.OrdinalIgnoreCase);
                foreach (string id in ids)
                {
                    if (token.IsCancellationRequested) return d;
                    ManagementObject disk = null;
                    foreach (ManagementObject x in disks)
                    {
                        if (P(x, "DeviceID") == id) { disk = x; break; }
                    }
                    if (disk == null) continue;
                    long size = N(disk, "Size");
                    if (size <= 0) continue;
                    SpecDisk s = new SpecDisk();
                    s.Name = id;
                    s.Model = GetDiskModel(id);
                    s.TotalGb = Gb(size);
                    s.FreeGb = Gb(N(disk, "FreeSpace"));
                    s.Percent = (int)Math.Round(100.0 * s.FreeGb / s.TotalGb);
                    d.StorageTotalGb += s.TotalGb;
                    d.StorageFreeGb += s.FreeGb;
                    d.Disks.Add(s);
                }

                if (os != null)
                {
                    try
                    {
                        DateTime boot = ManagementDateTimeConverter.ToDateTime(P(os, "LastBootUpTime"));
                        TimeSpan up = DateTime.Now - boot;
                        if (up.TotalMinutes < 0) up = TimeSpan.Zero;
                        d.UptimeDays = up.Days;
                        d.UptimeHours = up.Hours;
                        d.UptimeMinutes = up.Minutes;
                    }
                    catch { }
                }
            }
            catch { }
            return d;
        }

        public static string ToText(SpecData d)
        {
            StringBuilder sb = new StringBuilder();
            string bar = new string('=', 68);
            sb.AppendLine();
            sb.AppendLine("  " + bar);
            sb.AppendLine("  " + Loc.T("spec.exportTitle"));
            sb.AppendLine("  " + bar);
            sb.AppendLine();

            Line(sb, Loc.T("spec.computer"), d.Computer);
            Line(sb, Loc.T("spec.os"), d.Os);
            Line(sb, Loc.T("spec.cpu"), d.Cpu);
            Line(sb, Loc.T("spec.cores"), Loc.F("spec.threads", d.Cores, d.Threads, Ghz(d.Ghz)));
            Line(sb, Loc.T("spec.memory"), Loc.F("spec.total", Ghz(d.MemoryGb)));
            Line(sb, Loc.T("spec.memType"), d.MemoryType);
            Line(sb, Loc.T("spec.memSpeed"), d.MemorySpeed > 0 ? d.MemorySpeed + " MHz" : Loc.T("spec.na"));
            Line(sb, Loc.T("spec.memChannel"), d.MemoryChannel);
            Line(sb, Loc.T("spec.motherboard"), d.Motherboard);
            Line(sb, Loc.T("spec.bios"), d.Bios);

            foreach (SpecGpu gpu in d.Gpus)
            {
                string vram = gpu.VramGb > 0 ? Loc.F("spec.vram", Ghz(gpu.VramGb)) : Loc.T("spec.vramNa");
                Line(sb, Loc.T("spec.gpu"), gpu.Name + " (" + vram + ")");
            }

            if (d.Disks.Count > 0)
            {
                Line(sb, Loc.T("spec.storage"), Loc.F("spec.across", Ghz(d.StorageTotalGb), d.Disks.Count));
                Line(sb, Loc.T("spec.free"), Loc.F("spec.remaining", Ghz(d.StorageFreeGb)));
                foreach (SpecDisk disk in d.Disks)
                {
                    string value = Loc.F("spec.diskLine", Ghz(disk.FreeGb), Ghz(disk.TotalGb), disk.Percent);
                    if (disk.Model.Length > 0) value = disk.Model + " - " + value;
                    Line(sb, Loc.F("spec.disk", disk.Name), value);
                }
            }

            Line(sb, Loc.T("spec.uptime"), Loc.F("spec.uptimeLine", d.UptimeDays, d.UptimeHours, d.UptimeMinutes));

            if (d.Rams.Count > 0)
            {
                sb.AppendLine();
                for (int i = 0; i < d.Rams.Count; i++)
                {
                    SpecRam r = d.Rams[i];
                    string brand = r.Brand.Length > 0 ? r.Brand : Loc.T("spec.na");
                    string part = r.PartNumber.Length > 0 ? r.PartNumber : Loc.T("spec.na");
                    string value = brand + " " + part + " (" + Ghz(r.CapacityGb) + " GB)";
                    Line(sb, Loc.F("spec.slot", r.Index), value);
                    string serial = r.Serial.Length > 0 ? r.Serial : Loc.T("spec.na");
                    Line(sb, Loc.F("spec.serial", r.Index), serial);
                }
            }

            sb.AppendLine();
            sb.AppendLine("  " + bar);
            return sb.ToString();
        }

        public static string Save(SpecData data)
        {
            string text = ToText(data);
            string dir = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            if (string.IsNullOrEmpty(dir)) dir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string path = System.IO.Path.Combine(dir, "System-Info-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".txt");
            System.IO.File.WriteAllText(path, text, new UTF8Encoding(false));
            return path;
        }

        private static void Line(StringBuilder sb, string label, string value)
        {
            if (string.IsNullOrEmpty(value)) value = Loc.T("spec.na");
            sb.AppendLine("  " + label.PadRight(18) + ": " + value);
        }

        private static string Ghz(double value)
        {
            return Math.Round(value, 1).ToString("0.#", CultureInfo.InvariantCulture);
        }

        private static double Gb(long bytes)
        {
            if (bytes <= 0) return 0;
            return Math.Round(bytes / 1024.0 / 1024.0 / 1024.0, 1);
        }

        private static string MemoryTypeName(int code)
        {
            int[] codes = new int[] { 20, 21, 22, 24, 26, 34 };
            string[] names = new string[] { "DDR", "DDR2", "DDR2 FB-DIMM", "DDR3", "DDR4", "DDR5" };
            for (int i = 0; i < codes.Length; i++)
            {
                if (codes[i] == code) return names[i];
            }
            if (code > 0) return Loc.F("spec.type", code);
            return Loc.T("spec.na");
        }

        private static bool IsHexId(string value)
        {
            if (value.Length == 0 || value.Length > 4) return false;
            foreach (char c in value)
            {
                bool hex = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
                if (!hex) return false;
            }
            return true;
        }

        private static string BrandName(string manufacturer, string partNumber)
        {
            string man = manufacturer.Trim();
            string part = partNumber.Trim().ToUpperInvariant();

            if (man.Length > 0 && !IsHexId(man) && man.ToLowerInvariant() != "undefined" && man.ToLowerInvariant() != "unknown")
            {
                return man;
            }

            if (part.StartsWith("RMSA")) return "Ramaxel";
            if (part.StartsWith("M471") || part.StartsWith("M378") || part.StartsWith("M322") || part.StartsWith("M425")) return "Samsung";
            if (part.StartsWith("HMA") || part.StartsWith("HMC") || part.StartsWith("H5AN") || part.StartsWith("H5M")) return "SK Hynix";
            if (part.StartsWith("CT")) return "Crucial";
            if (part.StartsWith("KVR") || part.StartsWith("KF") || part.StartsWith("KHX")) return "Kingston";
            if (part.StartsWith("MT")) return "Micron";

            string id = man.ToUpperInvariant();
            if (id == "0443") return "Ramaxel";
            if (id == "80CE" || id == "CE") return "Samsung";
            if (id == "80AD" || id == "AD") return "SK Hynix";
            if (id == "802C" || id == "2C") return "Micron";
            if (id == "859B") return "Crucial";
            if (id == "0198" || id == "98") return "Kingston";
            if (id == "0000") return "";
            return man;
        }

        private static string GetDiskModel(string deviceId)
        {
            try
            {
                string safe = deviceId.Replace("\"", "");
                string query = "ASSOCIATORS OF {Win32_LogicalDisk.DeviceID=\"" + safe + "\"} WHERE AssocClass=Win32_LogicalDiskToPartition";
                foreach (ManagementObject partition in Many(query))
                {
                    string partitionId = P(partition, "DeviceID").Replace("\"", "");
                    string query2 = "ASSOCIATORS OF {Win32_DiskPartition.DeviceID=\"" + partitionId + "\"} WHERE AssocClass=Win32_DiskDriveToDiskPartition";
                    foreach (ManagementObject drive in Many(query2))
                    {
                        string model = P(drive, "Model");
                        if (model.Length > 0) return model;
                    }
                }
            }
            catch { }
            return "";
        }

        private static long GetVramBytes(string gpuName)
        {
            const string classPath = @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}";
            try
            {
                // Force the 64-bit view so the 64-bit VRAM value is visible even
                // if the app happens to run as a 32-bit process.
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
                using (RegistryKey classKey = baseKey.OpenSubKey(classPath))
                {
                    if (classKey == null) return 0;

                    string wanted = NormalizeGpu(gpuName);
                    long fallback = 0;
                    int usable = 0;

                    foreach (string subName in classKey.GetSubKeyNames())
                    {
                        if (!IsFourDigits(subName)) continue;
                        using (RegistryKey sub = classKey.OpenSubKey(subName))
                        {
                            if (sub == null) continue;
                            long bytes = ReadVram(sub);
                            if (bytes <= 0) continue;
                            usable++;

                            string candidate = NormalizeGpu(Convert.ToString(sub.GetValue("DriverDesc", "")));
                            if (candidate.Length > 0 && wanted.Length > 0 &&
                                (candidate == wanted ||
                                 candidate.IndexOf(wanted, StringComparison.Ordinal) >= 0 ||
                                 wanted.IndexOf(candidate, StringComparison.Ordinal) >= 0))
                            {
                                return bytes;
                            }
                            fallback = bytes;
                        }
                    }

                    // If the machine has exactly one adapter with a usable
                    // registry value, use it even when the names differ.
                    if (usable == 1) return fallback;
                }
            }
            catch { }
            return 0;
        }

        private static long ReadVram(RegistryKey key)
        {
            long bytes = ReadRegistryLong(key.GetValue("HardwareInformation.qwMemorySize"));
            if (bytes <= 0) bytes = ReadRegistryLong(key.GetValue("HardwareInformation.MemorySize"));
            if (bytes < 0) bytes = 0;
            return bytes;
        }

        private static long ReadRegistryLong(object value)
        {
            if (value == null) return 0;
            if (value is long) return (long)value;
            if (value is int) return (uint)(int)value;
            if (value is uint) return (uint)value;
            if (value is ulong)
            {
                ulong u = (ulong)value;
                return u > (ulong)long.MaxValue ? 0 : (long)u;
            }
            byte[] bytes = value as byte[];
            if (bytes != null)
            {
                if (bytes.Length == 8) return BitConverter.ToInt64(bytes, 0);
                if (bytes.Length == 4) return BitConverter.ToUInt32(bytes, 0);
            }
            try { return Convert.ToInt64(value, CultureInfo.InvariantCulture); }
            catch { return 0; }
        }

        private static bool IsFourDigits(string value)
        {
            if (value == null || value.Length != 4) return false;
            foreach (char c in value)
            {
                if (c < '0' || c > '9') return false;
            }
            return true;
        }

        private static string NormalizeGpu(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            StringBuilder sb = new StringBuilder(value.Length);
            foreach (char c in value)
            {
                if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
            }
            return sb.ToString();
        }

        private static string P(ManagementObject o, string name)
        {
            try
            {
                object v = o[name];
                return v == null ? "" : Convert.ToString(v).Trim();
            }
            catch { return ""; }
        }

        private static long N(ManagementObject o, string name)
        {
            try
            {
                object v = o[name];
                return v == null ? 0 : Convert.ToInt64(v, CultureInfo.InvariantCulture);
            }
            catch { return 0; }
        }

        private static ManagementObject One(string query)
        {
            try
            {
                using (ManagementObjectSearcher s = new ManagementObjectSearcher(query))
                {
                    foreach (ManagementObject o in s.Get()) return o;
                }
            }
            catch { }
            return null;
        }

        private static List<ManagementObject> Many(string query)
        {
            List<ManagementObject> list = new List<ManagementObject>();
            try
            {
                using (ManagementObjectSearcher s = new ManagementObjectSearcher(query))
                {
                    foreach (ManagementObject o in s.Get()) list.Add(o);
                }
            }
            catch { }
            return list;
        }
    }
}
