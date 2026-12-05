using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Wmt
{
    public partial class MainForm
    {
        private ProgressBar cleanBar;
        private Label cleanStatus;
        private RichTextBox cleanLog;

        private Control BuildCleaner()
        {
            Panel body;
            TableLayoutPanel page = Page(Loc.T("cleaner.title"), Loc.T("cleaner.sub"), out body);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 3;
            layout.BackColor = Theme.Bg;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 108));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.BackColor = Theme.Bg;
            buttons.WrapContents = true;
            buttons.Padding = new Padding(0, 0, 0, 4);

            Button auto = Theme.Flat(Loc.T("cleaner.auto"), Theme.Green);
            auto.Width = 180;
            auto.Margin = new Padding(0, 0, 10, 8);
            auto.Click += delegate
            {
                string[] folders = TargetFolders();
                if (!Confirm(string.Join("\n", folders), Loc.T("cleaner.auto"))) return;
                RunCleanup(folders);
            };

            Button temp = Theme.Flat(Loc.T("cleaner.temp"), Theme.Accent);
            temp.Width = 160;
            temp.Margin = new Padding(0, 0, 10, 8);
            temp.Click += delegate
            {
                string folder = TargetFolders()[0];
                if (!Confirm(folder, Loc.T("cleaner.temp"))) return;
                RunCleanup(new string[] { folder });
            };

            Button user = Theme.Flat(Loc.T("cleaner.usertemp"), Theme.Accent);
            user.Width = 160;
            user.Margin = new Padding(0, 0, 10, 8);
            user.Click += delegate
            {
                string folder = TargetFolders()[1];
                if (!Confirm(folder, Loc.T("cleaner.usertemp"))) return;
                RunCleanup(new string[] { folder });
            };

            Button prefetch = Theme.Flat(Loc.T("cleaner.prefetch"), Theme.Accent);
            prefetch.Width = 160;
            prefetch.Margin = new Padding(0, 0, 10, 8);
            prefetch.Click += delegate
            {
                string folder = TargetFolders()[2];
                if (!Confirm(folder, Loc.T("cleaner.prefetch"))) return;
                RunCleanup(new string[] { folder });
            };

            buttons.Controls.Add(auto);
            buttons.Controls.Add(temp);
            buttons.Controls.Add(user);
            buttons.Controls.Add(prefetch);

            Panel progressPanel = new Panel();
            progressPanel.Dock = DockStyle.Fill;
            progressPanel.BackColor = Theme.Bg;

            cleanBar = new ProgressBar();
            cleanBar.Dock = DockStyle.Top;
            cleanBar.Height = 14;
            cleanBar.Minimum = 0;
            cleanBar.Maximum = 100;
            cleanBar.Style = ProgressBarStyle.Continuous;

            cleanStatus = Theme.Label(Loc.T("common.ready"), 9f, false, Theme.Muted);
            cleanStatus.Dock = DockStyle.Fill;
            cleanStatus.TextAlign = ContentAlignment.BottomLeft;

            progressPanel.Controls.Add(cleanStatus);
            progressPanel.Controls.Add(cleanBar);

            Panel header = new Panel();
            header.Dock = DockStyle.Fill;
            header.BackColor = Theme.Bg;

            Label output = Theme.Label(Loc.T("common.output"), 9f, true, Theme.Muted);
            output.Dock = DockStyle.Left;
            output.Width = 120;
            output.TextAlign = ContentAlignment.MiddleLeft;

            Button clear = Theme.Flat(Loc.T("common.clear"), Theme.Accent);
            clear.Dock = DockStyle.Right;
            clear.Width = 90;
            clear.Height = 26;
            clear.Font = Theme.Font(8.5f, true);
            clear.Click += delegate { ClearLog(); };

            header.Controls.Add(clear);
            header.Controls.Add(output);

            cleanLog = NewLogBox();
            activeLog = cleanLog;

            layout.Controls.Add(buttons, 0, 0);
            layout.Controls.Add(progressPanel, 0, 1);
            layout.Controls.Add(cleanLog, 0, 2);
            body.Controls.Add(layout);
            return page;
        }

        private static string[] TargetFolders()
        {
            string win = Environment.GetEnvironmentVariable("SystemRoot");
            if (string.IsNullOrEmpty(win)) win = "C:\\Windows";
            string user = Path.GetTempPath();
            if (!string.IsNullOrEmpty(user)) user = user.TrimEnd('\\');
            return new string[] { Path.Combine(win, "Temp"), user, Path.Combine(win, "Prefetch") };
        }

        private bool Confirm(string target, string title)
        {
            return MessageBox.Show(Loc.F("cleaner.confirm", target), title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private async Task RunCleanup(string[] folders)
        {
            if (busy)
            {
                MessageBox.Show(Loc.T("common.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            SetBusy(true);
            CancellationTokenSource source = BeginCancel();
            CancellationToken token = source.Token;
            try
            {
                ClearLog();
                SetCleanProgress(0, Loc.T("common.ready"));
                long moved = 0;
                long skipped = 0;
                int totalFolders = folders.Length > 0 ? folders.Length : 1;
                bool cancelled = false;

                for (int i = 0; i < folders.Length; i++)
                {
                    if (token.IsCancellationRequested) { cancelled = true; break; }

                    int folderIndex = i;
                    string folder = folders[i];
                    SetStatus(Loc.F("cleaner.running", folder));
                    AppendLog("== " + folder + " ==");

                    CleanResult result = await Cleaner.CleanAsync(folder,
                        delegate(long found, long items)
                        {
                            int basePercent = (folderIndex * 100) / totalFolders;
                            SetCleanProgress(basePercent, Loc.F("cleaner.filesFound", found, items));
                        },
                        delegate(int pct)
                        {
                            int mapped = (folderIndex * 100 + pct) / totalFolders;
                            SetCleanProgress(mapped, Loc.F("cleaner.progress", mapped, folder));
                        },
                        AppendLog,
                        token);

                    moved += result.Moved;
                    skipped += result.Skipped;
                    AppendLog("  " + Loc.T("cleaner.moved") + " : " + result.Moved);
                    AppendLog("  " + Loc.T("cleaner.skipped") + " : " + result.Skipped);
                    AppendLog("");

                    if (result.Cancelled || token.IsCancellationRequested)
                    {
                        cancelled = true;
                        break;
                    }
                }

                if (cancelled)
                {
                    AppendLog(Loc.T("common.cancelled"));
                    SetCleanProgress(0, Loc.T("common.cancelled"));
                    SetStatus(Loc.T("common.cancelled"));
                }
                else
                {
                    SetCleanProgress(100, Loc.T("cleaner.allDone") + " " + Loc.T("cleaner.moved") + ": " + moved + ", " + Loc.T("cleaner.skipped") + ": " + skipped);
                    AppendLog(Loc.T("cleaner.allDone") + " " + Loc.T("cleaner.moved") + ": " + moved + ", " + Loc.T("cleaner.skipped") + ": " + skipped);
                    if (skipped > 0) AppendLog(Loc.T("cleaner.notice"));
                    SetStatus(Loc.T("cleaner.allDone"));
                }
            }
            finally
            {
                EndCancel(source);
                SetBusy(false);
            }
        }

        private void SetCleanProgress(int value, string text)
        {
            if (cleanBar == null || cleanBar.IsDisposed) return;
            if (cleanBar.InvokeRequired)
            {
                cleanBar.BeginInvoke((MethodInvoker)delegate { SetCleanProgress(value, text); });
                return;
            }
            if (value < cleanBar.Minimum) value = cleanBar.Minimum;
            if (value > cleanBar.Maximum) value = cleanBar.Maximum;
            cleanBar.Value = value;
            if (text != null && cleanStatus != null && !cleanStatus.IsDisposed) cleanStatus.Text = text;
        }
    }
}
