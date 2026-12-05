using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Wmt
{
    internal static class Runner
    {
        public static Task<int> RunAsync(string fileName, string arguments, Action<string> onLine)
        {
            return RunAsync(fileName, arguments, onLine, CancellationToken.None);
        }

        public static Task<int> RunAsync(string fileName, string arguments, Action<string> onLine, CancellationToken token)
        {
            return Task.Run<int>(delegate
            {
                // SFC and DISM only write their progress when they own a
                // real console, so prefer a pseudo console when available.
                if (ConsoleRunner.IsSupported)
                {
                    int code = ConsoleRunner.Run(fileName, arguments, onLine, token);
                    if (code != ConsoleRunner.StartFailure) return code;
                }
                return RunRedirected(fileName, arguments, onLine, token);
            });
        }

        private static int RunRedirected(string fileName, string arguments, Action<string> onLine, CancellationToken token)
        {
            if (token.IsCancellationRequested) return -2;
            int code = -1;
            try
            {
                Encoding enc = Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage);
                using (Process p = new Process())
                {
                    p.StartInfo.FileName = fileName;
                    p.StartInfo.Arguments = arguments;
                    p.StartInfo.UseShellExecute = false;
                    p.StartInfo.CreateNoWindow = true;
                    p.StartInfo.RedirectStandardOutput = true;
                    p.StartInfo.RedirectStandardError = true;
                    p.StartInfo.StandardOutputEncoding = enc;
                    p.StartInfo.StandardErrorEncoding = enc;
                    p.Start();

                    CancellationTokenRegistration reg = default(CancellationTokenRegistration);
                    if (token.CanBeCanceled) reg = token.Register(delegate { KillTree(p); });

                    try
                    {
                        Task outTask = Task.Run(delegate { Pump(p.StandardOutput, onLine); });
                        Task errTask = Task.Run(delegate { Pump(p.StandardError, onLine); });
                        p.WaitForExit();
                        try { Task.WaitAll(new Task[] { outTask, errTask }); }
                        catch { }
                        code = token.IsCancellationRequested ? -2 : p.ExitCode;
                    }
                    finally
                    {
                        reg.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                if (onLine != null) onLine("!" + ex.Message);
            }
            return code;
        }

        private static void Pump(StreamReader reader, Action<string> onLine)
        {
            try
            {
                StringBuilder line = new StringBuilder();
                string lastProgress = null;
                char[] buffer = new char[2048];
                int n;
                while ((n = reader.Read(buffer, 0, buffer.Length)) > 0)
                {
                    for (int i = 0; i < n; i++)
                    {
                        char c = buffer[i];
                        if (c == '\r' || c == '\n')
                        {
                            if (line.Length > 0)
                            {
                                Emit(line.ToString(), onLine);
                                line.Length = 0;
                            }
                            lastProgress = null;
                        }
                        else if (c == '\b')
                        {
                            // SFC and DISM update their percentage in place using
                            // backspaces instead of new lines. Emit the current
                            // line so the UI can update the progress bar live.
                            if (line.Length > 0) line.Length--;
                            string current = line.ToString().TrimEnd();
                            if (current.Length > 0 && current.IndexOf('%') >= 0 &&
                                !string.Equals(current, lastProgress, StringComparison.Ordinal))
                            {
                                Emit(current, onLine);
                                lastProgress = current;
                            }
                        }
                        else if (!char.IsControl(c))
                        {
                            line.Append(c);
                            if (line.Length >= 4096)
                            {
                                Emit(line.ToString(), onLine);
                                line.Length = 0;
                                lastProgress = null;
                            }
                        }
                    }
                }
                if (line.Length > 0) Emit(line.ToString(), onLine);
            }
            catch { }
        }

        private static void Emit(string text, Action<string> onLine)
        {
            if (onLine == null) return;
            string trimmed = text.TrimEnd();
            if (trimmed.Length == 0) return;
            onLine(trimmed);
        }

        internal static void KillTree(int pid)
        {
            if (pid <= 0) return;
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("taskkill.exe", "/PID " + pid + " /T /F");
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                using (Process killer = Process.Start(psi))
                {
                    killer.WaitForExit(4000);
                }
            }
            catch { }
        }

        private static void KillTree(Process p)
        {
            try
            {
                if (p.HasExited) return;
                KillTree(p.Id);
                try { if (!p.HasExited) p.Kill(); }
                catch { }
            }
            catch { }
        }
    }
}
