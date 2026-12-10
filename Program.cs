using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;
using System.Windows.Forms;

namespace Wmt
{
    internal static class Program
    {
        [DllImport("user32.dll")]
        private static extern bool PrintWindow(IntPtr hwnd, IntPtr hdcBlt, uint flags);
        [STAThread]
        private static void Main(string[] args)
        {
            Config.Load();
            if (args.Length > 0 && args[0] == "--selftest")
            {
                try
                {
                    string path = Path.Combine(Path.GetTempPath(), "wmt-gui-selftest.txt");
                    using (MainForm form = new MainForm())
                    {
                        File.WriteAllText(path, "OK|" + Loc.T("app.title") + "|" + Environment.OSVersion.VersionString);
                    }
                }
                catch (Exception ex)
                {
                    try
                    {
                        File.WriteAllText(Path.Combine(Path.GetTempPath(), "wmt-gui-selftest.txt"), "FAIL|" + ex);
                    }
                    catch { }
                }
                return;
            }

            if (args.Length > 0 && args[0] == "--screenshot")
            {
                int view = 0;
                if (args.Length > 1) int.TryParse(args[1], out view);
                string path = Path.Combine(Path.GetTempPath(), "wmt-view-" + view + ".png");
                try
                {
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    using (MainForm form = new MainForm())
                    {
                        form.ShowViewForTest(view);
                        form.Show();
                        for (int i = 0; i < 160; i++)
                        {
                            Application.DoEvents();
                            Thread.Sleep(50);
                            if (i > 12 && !form.IsBusyForTest) break;
                        }
                        Application.DoEvents();
                        using (Bitmap bmp = new Bitmap(form.Width, form.Height))
                        {
                            bool captured = false;
                            using (Graphics g = Graphics.FromImage(bmp))
                            {
                                IntPtr hdc = g.GetHdc();
                                try { captured = PrintWindow(form.Handle, hdc, 2); }
                                finally { g.ReleaseHdc(hdc); }
                            }
                            if (!captured)
                                form.DrawToBitmap(bmp, new Rectangle(0, 0, form.Width, form.Height));
                            bmp.Save(path, ImageFormat.Png);
                        }
                        form.Close();
                    }
                }
                catch (Exception ex)
                {
                    try { File.WriteAllText(path + ".txt", ex.ToString()); } catch { }
                }
                return;
            }

            if (!IsAdmin())
            {
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo(Application.ExecutablePath);
                    psi.Verb = "runas";
                    psi.UseShellExecute = true;
                    Process.Start(psi);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Windows Multi Tool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += delegate(object sender, System.Threading.ThreadExceptionEventArgs e)
            {
                try { MessageBox.Show(e.Exception.ToString(), "Windows Multi Tool", MessageBoxButtons.OK, MessageBoxIcon.Error); } catch { }
            };
            AppDomain.CurrentDomain.UnhandledException += delegate(object sender, UnhandledExceptionEventArgs e)
            {
                try
                {
                    Exception ex = e.ExceptionObject as Exception;
                    MessageBox.Show(ex != null ? ex.ToString() : e.ExceptionObject.ToString(), "Windows Multi Tool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch { }
            };
            Application.Run(new MainForm());
        }

        public static bool IsAdmin()
        {
            using (WindowsIdentity id = WindowsIdentity.GetCurrent())
            {
                return new WindowsPrincipal(id).IsInRole(WindowsBuiltInRole.Administrator);
            }
        }
    }
}
