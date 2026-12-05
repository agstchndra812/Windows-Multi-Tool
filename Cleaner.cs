using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Wmt
{
    internal static class RecycleBin
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 1)]
        private struct OP32
        {
            public IntPtr hwnd;
            public uint func;
            public string src;
            public string dst;
            public ushort flags;
            public int aborted;
            public IntPtr map;
            public string title;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct OP64
        {
            public IntPtr hwnd;
            public uint func;
            public string src;
            public string dst;
            public ushort flags;
            public int aborted;
            public IntPtr map;
            public string title;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHFileOperationW")]
        private static extern int Do32(ref OP32 op);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHFileOperationW")]
        private static extern int Do64(ref OP64 op);

        public static bool Send(string path)
        {
            int result;
            if (IntPtr.Size == 4)
            {
                OP32 op = new OP32();
                op.func = 3;
                op.src = path + "\0";
                op.flags = 0x0454;
                result = Do32(ref op);
            }
            else
            {
                OP64 op = new OP64();
                op.func = 3;
                op.src = path + "\0";
                op.flags = 0x0454;
                result = Do64(ref op);
            }
            return result == 0;
        }
    }

    internal sealed class CleanResult
    {
        public long Moved;
        public long Skipped;
        public long Total;
        public long Items;
        public bool Exists;
        public bool Cancelled;
    }

    internal static class Cleaner
    {
        public static Task<CleanResult> CleanAsync(string folder, Action<long, long> scanned, Action<int> progress, Action<string> log)
        {
            return CleanAsync(folder, scanned, progress, log, CancellationToken.None);
        }

        public static Task<CleanResult> CleanAsync(string folder, Action<long, long> scanned, Action<int> progress, Action<string> log, CancellationToken token)
        {
            TaskCompletionSource<CleanResult> tcs = new TaskCompletionSource<CleanResult>();
            Thread thread = new Thread(delegate()
            {
                try { tcs.SetResult(Clean(folder, scanned, progress, log, token)); }
                catch (Exception ex) { tcs.SetException(ex); }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.IsBackground = true;
            thread.Start();
            return tcs.Task;
        }

        private static CleanResult Clean(string folder, Action<long, long> scanned, Action<int> progress, Action<string> log, CancellationToken token)
        {
            CleanResult result = new CleanResult();
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
            {
                if (log != null) log("  " + Loc.F("cleaner.emptyLabel", folder));
                return result;
            }

            result.Exists = true;
            List<string> items = new List<string>();
            List<long> counts = new List<long>();
            long found = 0;

            try
            {
                foreach (string path in Directory.GetFileSystemEntries(folder))
                {
                    if (token.IsCancellationRequested)
                    {
                        result.Cancelled = true;
                        return result;
                    }

                    long count = 1;
                    try
                    {
                        if (Directory.Exists(path))
                        {
                            count = 0;
                            foreach (string f in Directory.GetFiles(path, "*", SearchOption.AllDirectories)) count++;
                        }
                    }
                    catch { }
                    items.Add(path);
                    counts.Add(count);
                    found += count;
                    if (scanned != null) scanned(found, items.Count);
                }
            }
            catch (Exception ex)
            {
                if (log != null) log("  " + ex.Message);
            }

            result.Total = found;
            result.Items = items.Count;
            if (log != null) log("  " + Loc.F("cleaner.filesFound", found, items.Count));
            if (items.Count == 0) return result;

            int done = 0;
            for (int i = 0; i < items.Count; i++)
            {
                if (token.IsCancellationRequested)
                {
                    result.Cancelled = true;
                    break;
                }

                string path = items[i];
                if (RecycleBin.Send(path))
                {
                    result.Moved += counts[i];
                }
                else if (Directory.Exists(path))
                {
                    foreach (string file in SafeFiles(path))
                    {
                        if (token.IsCancellationRequested)
                        {
                            result.Cancelled = true;
                            break;
                        }
                        if (RecycleBin.Send(file)) result.Moved++;
                        else result.Skipped++;
                    }
                    if (result.Cancelled) break;
                    RecycleBin.Send(path);
                }
                else
                {
                    result.Skipped++;
                }

                done++;
                if (progress != null) progress((int)(100.0 * done / items.Count));
            }
            return result;
        }

        private static IEnumerable<string> SafeFiles(string folder)
        {
            try { return Directory.GetFiles(folder, "*", SearchOption.AllDirectories); }
            catch { return new string[0]; }
        }
    }
}
