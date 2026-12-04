using System;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;

namespace Wmt
{
    internal static class Runner
    {
        public static Task<int> RunAsync(string fileName, string arguments, Action<string> onLine)
        {
            return Task.Run<int>(delegate
            {
                return Run(fileName, arguments, onLine);
            });
        }

        private static int Run(string fileName, string arguments, Action<string> onLine)
        {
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
                    p.OutputDataReceived += delegate(object s, DataReceivedEventArgs e)
                    {
                        if (e.Data != null && onLine != null) onLine(e.Data);
                    };
                    p.ErrorDataReceived += delegate(object s, DataReceivedEventArgs e)
                    {
                        if (e.Data != null && onLine != null) onLine(e.Data);
                    };
                    p.Start();
                    p.BeginOutputReadLine();
                    p.BeginErrorReadLine();
                    p.WaitForExit();
                    p.WaitForExit(Int32.MaxValue);
                    code = p.ExitCode;
                }
            }
            catch (Exception ex)
            {
                if (onLine != null) onLine("!" + ex.Message);
            }
            return code;
        }
    }
}
