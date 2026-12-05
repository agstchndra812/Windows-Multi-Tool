using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Wmt
{
    public partial class MainForm
    {
        private ProgressBar toolsBar;
        private Label toolsLabel;

        private Control BuildTools()
        {
            Panel body;
            TableLayoutPanel page = Page(Loc.T("tools.title"), Loc.T("tools.sub"), out body);

            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.Dock = DockStyle.Fill;
            flow.FlowDirection = FlowDirection.TopDown;
            flow.WrapContents = false;
            flow.AutoScroll = true;
            flow.BackColor = Theme.Bg;
            flow.Padding = new Padding(0, 6, 0, 0);

            Panel progress = ProgressPanel(out toolsBar, out toolsLabel);
            progress.Width = 700;
            progress.Height = 58;
            progress.Margin = new Padding(0, 0, 0, 14);
            flow.Controls.Add(progress);

            Panel bios = Group(Loc.T("tools.bios"), Loc.T("tools.biosDesc"), Theme.Yellow);
            Button biosButton = Theme.Flat(Loc.T("tools.bios"), Theme.Yellow);
            biosButton.Width = 220;
            biosButton.Click += delegate { BiosRestart(); };
            Actions(bios).Controls.Add(biosButton);

            Panel icons = Group(Loc.T("tools.icon"), Loc.T("tools.iconDesc"), Theme.Accent);
            Button iconButton = Theme.Flat(Loc.T("tools.icon"), Theme.Accent);
            iconButton.Width = 200;
            iconButton.Click += delegate { ResetIcons(); };
            Actions(icons).Controls.Add(iconButton);

            Panel timer = Group(Loc.T("tools.timer"), Loc.T("tools.timerDesc"), Theme.Green);

            TableLayoutPanel timerLayout = new TableLayoutPanel();
            timerLayout.Dock = DockStyle.Fill;
            timerLayout.ColumnCount = 1;
            timerLayout.RowCount = 2;
            timerLayout.BackColor = Theme.Panel;
            timerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            timerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            FlowLayoutPanel timerRow = new FlowLayoutPanel();
            timerRow.Dock = DockStyle.Fill;
            timerRow.BackColor = Theme.Panel;
            timerRow.WrapContents = false;

            NumericUpDown minutes = new NumericUpDown();
            minutes.Minimum = 0;
            minutes.Maximum = 525600;
            minutes.Value = 30;
            minutes.Width = 110;
            minutes.Height = 32;
            minutes.Font = Theme.Font(10f, false);
            minutes.BackColor = Theme.PanelHover;
            minutes.ForeColor = Theme.Text;
            minutes.BorderStyle = BorderStyle.FixedSingle;
            minutes.Margin = new Padding(0, 4, 8, 0);

            Label minLabel = Theme.Label(Loc.T("tools.minutes"), 9.5f, false, Theme.Text);
            minLabel.AutoSize = true;
            minLabel.Margin = new Padding(0, 9, 14, 0);

            Button schedule = Theme.Flat(Loc.T("tools.schedule"), Theme.Green);
            schedule.Width = 130;
            schedule.Margin = new Padding(0, 0, 8, 0);
            schedule.Click += delegate { ScheduleShutdown((int)minutes.Value); };

            Button cancel = Theme.Flat(Loc.T("tools.cancel"), Theme.Red);
            cancel.Width = 140;
            cancel.Margin = new Padding(0, 0, 0, 0);
            cancel.Click += delegate { CancelShutdown(); };

            Label hint = Theme.Label(Loc.T("tools.zeroHint"), 8f, false, Theme.Muted);
            hint.Dock = DockStyle.Fill;
            hint.TextAlign = ContentAlignment.MiddleLeft;

            timerRow.Controls.Add(minutes);
            timerRow.Controls.Add(minLabel);
            timerRow.Controls.Add(schedule);
            timerRow.Controls.Add(cancel);
            timerLayout.Controls.Add(timerRow, 0, 0);
            timerLayout.Controls.Add(hint, 0, 1);
            Actions(timer).Controls.Add(timerLayout);

            flow.Controls.Add(bios);
            flow.Controls.Add(icons);
            flow.Controls.Add(timer);
            body.Controls.Add(flow);
            return page;
        }

        private Panel Group(string title, string description, Color accent)
        {
            Panel outer = new Panel();
            outer.Width = 700;
            outer.Height = 152;
            outer.BackColor = Theme.Panel;
            outer.Margin = new Padding(0, 0, 0, 14);

            Panel stripe = new Panel();
            stripe.Dock = DockStyle.Left;
            stripe.Width = 4;
            stripe.BackColor = accent;

            TableLayoutPanel inner = new TableLayoutPanel();
            inner.Dock = DockStyle.Fill;
            inner.ColumnCount = 1;
            inner.RowCount = 3;
            inner.BackColor = Theme.Panel;
            inner.Padding = new Padding(20, 14, 18, 12);
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            inner.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label t = Theme.Label(title, 11.5f, true, Theme.Text);
            t.Dock = DockStyle.Fill;
            t.TextAlign = ContentAlignment.MiddleLeft;

            Label d = Theme.Label(description, 9f, false, Theme.Muted);
            d.Dock = DockStyle.Fill;
            d.TextAlign = ContentAlignment.TopLeft;

            Panel actions = new Panel();
            actions.Dock = DockStyle.Fill;
            actions.BackColor = Theme.Panel;
            actions.Padding = new Padding(0, 6, 0, 0);

            inner.Controls.Add(t, 0, 0);
            inner.Controls.Add(d, 0, 1);
            inner.Controls.Add(actions, 0, 2);
            outer.Controls.Add(inner);
            outer.Controls.Add(stripe);
            outer.Tag = actions;
            return outer;
        }

        private static Panel Actions(Panel group)
        {
            return (Panel)group.Tag;
        }

        private async Task BiosRestart()
        {
            if (busy)
            {
                MessageBox.Show(Loc.T("tools.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show(Loc.T("tools.biosConfirm"), Loc.T("tools.bios"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            SetBusy(true);
            try
            {
                SetStatus(Loc.T("tools.bios"));
                SetProgressMarquee(toolsBar, toolsLabel, Loc.T("tools.bios"));
                int code = await Runner.RunAsync("shutdown.exe", "/r /fw /t 0", null);
                if (code == 0)
                {
                    SetProgress(toolsBar, toolsLabel, 100, Loc.T("tools.biosOk"));
                    SetStatus(Loc.T("tools.biosOk"));
                }
                else
                {
                    SetProgress(toolsBar, toolsLabel, 0, Loc.T("tools.biosFail"));
                    SetStatus(Loc.T("tools.biosFail"));
                    MessageBox.Show(Loc.T("tools.biosFail"), Loc.T("tools.bios"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async Task ResetIcons()
        {
            if (busy)
            {
                MessageBox.Show(Loc.T("tools.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show(Loc.T("tools.iconConfirm"), Loc.T("tools.icon"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            SetBusy(true);
            CancellationTokenSource source = BeginCancel();
            CancellationToken token = source.Token;
            try
            {
                SetStatus(Loc.T("tools.icon"));
                SetProgressMarquee(toolsBar, toolsLabel, Loc.T("tools.iconStep"));
                await Task.Run((Action)delegate
                {
                    ResetIconCache(delegate(int pct)
                    {
                        SetProgress(toolsBar, toolsLabel, pct, Loc.F("tools.iconStepPercent", pct));
                    }, token);
                });

                if (token.IsCancellationRequested)
                {
                    SetProgress(toolsBar, toolsLabel, 0, Loc.T("common.cancelled"));
                    SetStatus(Loc.T("common.cancelled"));
                }
                else
                {
                    SetProgress(toolsBar, toolsLabel, 100, Loc.T("tools.iconDone"));
                    SetStatus(Loc.T("tools.iconDone"));
                    MessageBox.Show(Loc.T("tools.iconDone"), Loc.T("tools.icon"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            finally
            {
                EndCancel(source);
                SetBusy(false);
            }
        }

        private static void ResetIconCache(Action<int> progress, CancellationToken token)
        {
            Report(progress, 5);
            foreach (Process p in Process.GetProcessesByName("explorer"))
            {
                try { p.Kill(); } catch { }
            }
            Thread.Sleep(300);
            Report(progress, 20);

            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string dir = Path.Combine(local, "Microsoft", "Windows", "Explorer");
            for (int attempt = 0; attempt < 4 && !token.IsCancellationRequested; attempt++)
            {
                TryDelete(Path.Combine(local, "IconCache.db"));
                TryDeletePattern(dir, "iconcache*.db");
                TryDeletePattern(dir, "thumbcache*.db");
                Thread.Sleep(250);
                Report(progress, 30 + (attempt + 1) * 12);
            }

            Report(progress, token.IsCancellationRequested ? 100 : 90);
            if (Process.GetProcessesByName("explorer").Length == 0)
            {
                try { Process.Start("explorer.exe"); } catch { }
            }
            Report(progress, 100);
        }

        private static void Report(Action<int> progress, int value)
        {
            if (progress != null) progress(value);
        }

        private static void TryDelete(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); } catch { }
        }

        private static void TryDeletePattern(string folder, string pattern)
        {
            try
            {
                if (!Directory.Exists(folder)) return;
                foreach (string file in Directory.GetFiles(folder, pattern)) TryDelete(file);
            }
            catch { }
        }

        private async Task ScheduleShutdown(int minutes)
        {
            if (busy)
            {
                MessageBox.Show(Loc.T("tools.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (minutes <= 0)
            {
                CancelShutdown();
                return;
            }

            SetBusy(true);
            try
            {
                SetStatus(Loc.T("tools.scheduling"));
                SetProgressMarquee(toolsBar, toolsLabel, Loc.T("tools.scheduling"));
                int code = await Runner.RunAsync("shutdown.exe", "/s /t " + (minutes * 60), null);
                if (code == 0)
                {
                    SetProgress(toolsBar, toolsLabel, 100, Loc.F("tools.scheduled", minutes));
                    SetStatus(Loc.F("tools.scheduled", minutes));
                    MessageBox.Show(Loc.F("tools.scheduled", minutes), Loc.T("tools.timer"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    SetProgress(toolsBar, toolsLabel, 0, Loc.T("tools.timerFail"));
                    SetStatus(Loc.T("tools.timerFail"));
                    MessageBox.Show(Loc.T("tools.timerFail"), Loc.T("tools.timer"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async Task CancelShutdown()
        {
            if (busy)
            {
                MessageBox.Show(Loc.T("tools.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            SetBusy(true);
            try
            {
                SetStatus(Loc.T("tools.cancelling"));
                SetProgressMarquee(toolsBar, toolsLabel, Loc.T("tools.cancelling"));
                int code = await Runner.RunAsync("shutdown.exe", "/a", null);
                if (code == 0)
                {
                    SetProgress(toolsBar, toolsLabel, 100, Loc.T("tools.cancelled"));
                    SetStatus(Loc.T("tools.cancelled"));
                    MessageBox.Show(Loc.T("tools.cancelled"), Loc.T("tools.timer"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    SetProgress(toolsBar, toolsLabel, 0, Loc.T("tools.noTimer"));
                    SetStatus(Loc.T("tools.noTimer"));
                    MessageBox.Show(Loc.T("tools.noTimer"), Loc.T("tools.timer"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            finally
            {
                SetBusy(false);
            }
        }
    }
}
