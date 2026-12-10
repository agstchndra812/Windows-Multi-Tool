using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Wmt
{
    public partial class MainForm
    {
        private SlimBar toolsBar;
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
            progress.Height = 64;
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

            // Pause Windows Update until a chosen date.
            Panel pauseUpdate = Group(Loc.T("tools.pauseUpdate"), Loc.T("tools.pauseUpdateDesc"), Theme.Yellow);
            pauseUpdate.Height = 220;

            TableLayoutPanel pauseLayout = new TableLayoutPanel();
            pauseLayout.Dock = DockStyle.Fill;
            pauseLayout.ColumnCount = 1;
            pauseLayout.RowCount = 3;
            pauseLayout.BackColor = Theme.Panel;
            pauseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));   // pause until + picker
            pauseLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));   // actions
            pauseLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // hint

            // Row 0: clear label + friendly calendar picker (click to pick day/month/year). Manual date only.
            TableLayoutPanel pauseDateRow = new TableLayoutPanel();
            pauseDateRow.Dock = DockStyle.Fill;
            pauseDateRow.ColumnCount = 2;
            pauseDateRow.RowCount = 1;
            pauseDateRow.BackColor = Theme.Panel;
            pauseDateRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            pauseDateRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            Label pauseLabel = Theme.Label(Loc.T("tools.pauseUntil"), 9.5f, true, Theme.Text);
            pauseLabel.Dock = DockStyle.Fill;
            pauseLabel.TextAlign = ContentAlignment.MiddleLeft;

            DateTimePicker until = new DateTimePicker();
            until.Format = DateTimePickerFormat.Custom;
            until.CustomFormat = "dddd, dd MMMM yyyy";
            until.ShowCheckBox = false;
            until.ShowUpDown = false; // calendar dropdown for manual date selection
            until.Dock = DockStyle.Fill;
            until.MinDate = DateTime.Today;
            until.MaxDate = DateTime.MaxValue; // no upper limit: any future date can be paused until
            until.Value = DateTime.Today.AddDays(7);
            until.Font = Theme.Font(10f, false);
            until.Margin = new Padding(0, 5, 0, 5);

            // Row 1: main actions.
            FlowLayoutPanel pauseButtons = new FlowLayoutPanel();
            pauseButtons.Dock = DockStyle.Fill;
            pauseButtons.BackColor = Theme.Panel;
            pauseButtons.WrapContents = true;
            pauseButtons.Padding = new Padding(0, 6, 0, 0);

            Button pauseApply = Theme.Flat(Loc.T("tools.pauseApply"), Theme.Yellow);
            pauseApply.Width = 190;
            pauseApply.Margin = new Padding(0, 0, 8, 4);
            pauseApply.Click += delegate { PauseWindowsUpdate(until.Value); };

            Button pauseResume = Theme.Flat(Loc.T("tools.pauseResume"), Theme.Accent2);
            pauseResume.Width = 150;
            pauseResume.Margin = new Padding(0, 0, 0, 4);
            pauseResume.Click += delegate { ResumeWindowsUpdate(); };

            pauseButtons.Controls.Add(pauseApply);
            pauseButtons.Controls.Add(pauseResume);

            // Row 2: plain-language hint.
            Label pauseHint = Theme.Label(Loc.T("tools.pauseHint"), 8.5f, false, Theme.Muted);
            pauseHint.Dock = DockStyle.Fill;
            pauseHint.TextAlign = ContentAlignment.TopLeft;
            pauseHint.Padding = new Padding(0, 4, 0, 0);

            pauseDateRow.Controls.Add(pauseLabel, 0, 0);
            pauseDateRow.Controls.Add(until, 1, 0);
            pauseLayout.Controls.Add(pauseDateRow, 0, 0);
            pauseLayout.Controls.Add(pauseButtons, 0, 1);
            pauseLayout.Controls.Add(pauseHint, 0, 2);
            Actions(pauseUpdate).Controls.Add(pauseLayout);
            flow.Controls.Add(pauseUpdate);

            // Disable / enable Windows Update.
            Panel disableUpdate = Group(Loc.T("tools.disableUpdate"), Loc.T("tools.disableUpdateDesc"), Theme.Red);
            disableUpdate.Height = 200;
            FlowLayoutPanel disableActions = new FlowLayoutPanel();
            disableActions.Dock = DockStyle.Fill;
            disableActions.BackColor = Theme.Panel;
            disableActions.WrapContents = true;
            disableActions.Padding = new Padding(0, 6, 0, 0);

            Button disableUpdateButton = Theme.Flat(Loc.T("tools.disableUpdate"), Theme.Red);
            disableUpdateButton.Width = 220;
            disableUpdateButton.Click += delegate { DisableWindowsUpdate(); };

            Button enableUpdateButton = Theme.Flat(Loc.T("tools.enableUpdate"), Theme.Green);
            enableUpdateButton.Width = 220;
            enableUpdateButton.Click += delegate { EnableWindowsUpdate(); };

            disableActions.Controls.Add(disableUpdateButton);
            disableActions.Controls.Add(enableUpdateButton);
            Actions(disableUpdate).Controls.Add(disableActions);
            flow.Controls.Add(disableUpdate);

            // Clear File Explorer history.
            Panel clearHistory = Group(Loc.T("tools.clearHistory"), Loc.T("tools.clearHistoryDesc"), Theme.Green);
            Button clearHistoryButton = Theme.Flat(Loc.T("tools.clearHistory"), Theme.Green);
            clearHistoryButton.Width = 240;
            clearHistoryButton.Click += delegate { ClearExplorerHistory(); };
            Actions(clearHistory).Controls.Add(clearHistoryButton);
            flow.Controls.Add(clearHistory);

            // Flush DNS cache.
            Panel flushDns = Group(Loc.T("tools.flushDns"), Loc.T("tools.flushDnsDesc"), Theme.Accent);
            Button flushDnsButton = Theme.Flat(Loc.T("tools.flushDns"), Theme.Accent);
            flushDnsButton.Width = 200;
            flushDnsButton.Click += delegate { FlushDns(); };
            Actions(flushDns).Controls.Add(flushDnsButton);
            flow.Controls.Add(flushDns);

            // Empty Recycle Bin.
            Panel emptyBin = Group(Loc.T("tools.emptyBin"), Loc.T("tools.emptyBinDesc"), Theme.Red);
            Button emptyBinButton = Theme.Flat(Loc.T("tools.emptyBin"), Theme.Red);
            emptyBinButton.Width = 200;
            emptyBinButton.Click += delegate { EmptyRecycleBin(); };
            Actions(emptyBin).Controls.Add(emptyBinButton);
            flow.Controls.Add(emptyBin);

            // Browser cache cleaner.
            Panel browserCache = Group(Loc.T("tools.browserCache"), Loc.T("tools.browserCacheDesc"), Theme.Green);
            Button browserCacheButton = Theme.Flat(Loc.T("tools.browserCache"), Theme.Green);
            browserCacheButton.Width = 240;
            browserCacheButton.Click += delegate { ClearBrowserCache(); };
            Actions(browserCache).Controls.Add(browserCacheButton);
            flow.Controls.Add(browserCache);

            body.Controls.Add(flow);
            Theme.MakeResponsive(flow, 860);
            Theme.AttachScroll(body, flow);
            return page;
        }

        private Panel Group(string title, string description, Color accent)
        {
            Surface outer = new Surface();
            outer.Width = 700;
            outer.Height = 152;
            outer.FillColor = Theme.Panel;
            outer.BackColor = Theme.Panel;
            outer.AccentStripe = accent;
            outer.Radius = 14;
            outer.Padding = new Padding(22, 14, 18, 12);
            outer.Margin = new Padding(0, 0, 0, 14);

            TableLayoutPanel inner = new TableLayoutPanel();
            inner.Dock = DockStyle.Fill;
            inner.ColumnCount = 1;
            inner.RowCount = 3;
            inner.BackColor = Theme.Panel;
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

        // ---- Pause Windows Update ----

        private const string UpdateSettingsKey = @"SOFTWARE\Microsoft\WindowsUpdate\UX\Settings";
        private static readonly string[] PauseValueNames = new string[]
        {
            "PauseUpdatesStartTime",
            "PauseUpdatesExpiryTime",
            "PauseFeatureUpdatesStartTime",
            "PauseFeatureUpdatesEndTime",
            "PauseQualityUpdatesStartTime",
            "PauseQualityUpdatesEndTime"
        };

        private async Task PauseWindowsUpdate(DateTime until)
        {
            if (busy)
            {
                MessageBox.Show(Loc.T("tools.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // Pause through the end of the chosen day.
            DateTime target = until.Date.AddDays(1);

            SetBusy(true);
            try
            {
                SetStatus(Loc.T("tools.pauseUpdate"));
                SetProgressMarquee(toolsBar, toolsLabel, Loc.T("tools.pauseUpdate"));
                bool ok = await Task.Run((Func<bool>)delegate { return SetPauseRegistry(target); });
                if (ok)
                {
                    // Stop Windows Update Medic so it cannot clamp or reset the pause back to ~1 month.
                    await Runner.RunAsync("sc.exe", "stop WaaSMedicSvc", null);
                    await Runner.RunAsync("sc.exe", "config WaaSMedicSvc start= disabled", null);

                    string shown = until.Date.ToString("dd MMMM yyyy", CultureInfo.CurrentCulture);
                    SetProgress(toolsBar, toolsLabel, 100, Loc.F("tools.pauseOk", shown));
                    SetStatus(Loc.F("tools.pauseOk", shown));
                    MessageBox.Show(Loc.F("tools.pauseOk", shown), Loc.T("tools.pauseUpdate"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    SetProgress(toolsBar, toolsLabel, 0, Loc.T("tools.pauseFail"));
                    SetStatus(Loc.T("tools.pauseFail"));
                    MessageBox.Show(Loc.T("tools.pauseFail"), Loc.T("tools.pauseUpdate"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async Task ResumeWindowsUpdate()
        {
            if (busy)
            {
                MessageBox.Show(Loc.T("tools.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SetBusy(true);
            try
            {
                SetStatus(Loc.T("tools.pauseResume"));
                SetProgressMarquee(toolsBar, toolsLabel, Loc.T("tools.pauseResume"));
                bool ok = await Task.Run((Func<bool>)delegate { return ClearPauseRegistry(); });
                // Restore Windows Update Medic.
                await Runner.RunAsync("sc.exe", "config WaaSMedicSvc start= demand", null);
                await Runner.RunAsync("sc.exe", "start WaaSMedicSvc", null);
                string msg = ok ? Loc.T("tools.pauseResumeOk") : Loc.T("tools.pauseFail");
                SetProgress(toolsBar, toolsLabel, ok ? 100 : 0, msg);
                SetStatus(msg);
                MessageBox.Show(msg, Loc.T("tools.pauseUpdate"), MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private static bool SetPauseRegistry(DateTime until)
        {
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(UpdateSettingsKey, true))
                {
                    RegistryKey target = key;
                    if (target == null) target = Registry.LocalMachine.CreateSubKey(UpdateSettingsKey);
                    if (target == null) return false;
                    try
                    {
                        string start = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
                        string end = until.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
                        target.SetValue("PauseUpdatesStartTime", start, RegistryValueKind.String);
                        target.SetValue("PauseUpdatesExpiryTime", end, RegistryValueKind.String);
                        target.SetValue("PauseFeatureUpdatesStartTime", start, RegistryValueKind.String);
                        target.SetValue("PauseFeatureUpdatesEndTime", end, RegistryValueKind.String);
                        target.SetValue("PauseQualityUpdatesStartTime", start, RegistryValueKind.String);
                        target.SetValue("PauseQualityUpdatesEndTime", end, RegistryValueKind.String);
                        return true;
                    }
                    finally
                    {
                        if (target != key && target != null) target.Close();
                    }
                }
            }
            catch { return false; }
        }

        private static bool ClearPauseRegistry()
        {
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(UpdateSettingsKey, true))
                {
                    if (key != null)
                    {
                        foreach (string name in PauseValueNames)
                        {
                            try { key.DeleteValue(name, false); } catch { }
                        }
                    }
                }
                return true;
            }
            catch { return false; }
        }

        // ---- Disable Windows Update ----

        private async Task DisableWindowsUpdate()
        {
            if (busy)
            {
                MessageBox.Show(Loc.T("tools.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show(Loc.T("tools.disableUpdateConfirm"), Loc.T("tools.disableUpdate"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            SetBusy(true);
            try
            {
                SetStatus(Loc.T("tools.disableUpdate"));
                SetProgressMarquee(toolsBar, toolsLabel, Loc.T("tools.disableUpdate"));

                await Runner.RunAsync("sc.exe", "stop wuauserv", null);
                int configCode = await Runner.RunAsync("sc.exe", "config wuauserv start= disabled", null);

                await Runner.RunAsync("sc.exe", "stop WaaSMedicSvc", null);
                await Runner.RunAsync("sc.exe", "config WaaSMedicSvc start= disabled", null);
                await Runner.RunAsync("sc.exe", "stop UsoSvc", null);
                await Runner.RunAsync("sc.exe", "config UsoSvc start= disabled", null);

                try
                {
                    const string policyPath = @"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate\AU";
                    using (RegistryKey key = Registry.LocalMachine.OpenSubKey(policyPath, true))
                    {
                        RegistryKey target = key;
                        if (target == null) target = Registry.LocalMachine.CreateSubKey(policyPath);
                        if (target != null)
                        {
                            try { target.SetValue("NoAutoUpdate", 1, RegistryValueKind.DWord); }
                            finally { if (target != key) target.Close(); }
                        }
                    }
                }
                catch { }

                bool ok = configCode == 0;
                string msg = ok ? Loc.T("tools.disableUpdateOk") : Loc.T("tools.disableUpdateFail");
                SetProgress(toolsBar, toolsLabel, ok ? 100 : 0, msg);
                SetStatus(msg);
                MessageBox.Show(msg, Loc.T("tools.disableUpdate"), MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                SetProgress(toolsBar, toolsLabel, 0, Loc.T("tools.disableUpdateFail"));
                SetStatus(Loc.T("tools.disableUpdateFail"));
                MessageBox.Show(Loc.T("tools.disableUpdateFail") + "\n\n" + ex.Message, Loc.T("tools.disableUpdate"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async Task EnableWindowsUpdate()
        {
            if (busy)
            {
                MessageBox.Show(Loc.T("tools.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show(Loc.T("tools.enableUpdateConfirm"), Loc.T("tools.enableUpdate"), MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes) return;

            SetBusy(true);
            try
            {
                SetStatus(Loc.T("tools.enableUpdate"));
                SetProgressMarquee(toolsBar, toolsLabel, Loc.T("tools.enableUpdate"));

                // Re-enable the Windows Update services.
                int configCode = await Runner.RunAsync("sc.exe", "config wuauserv start= demand", null);
                await Runner.RunAsync("sc.exe", "config WaaSMedicSvc start= demand", null);
                await Runner.RunAsync("sc.exe", "config UsoSvc start= demand", null);
                await Runner.RunAsync("sc.exe", "start wuauserv", null);
                await Runner.RunAsync("sc.exe", "start WaaSMedicSvc", null);
                await Runner.RunAsync("sc.exe", "start UsoSvc", null);

                // Clear the NoAutoUpdate policy so Windows Update can download and install again.
                try
                {
                    const string policyPath = @"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate\AU";
                    using (RegistryKey key = Registry.LocalMachine.OpenSubKey(policyPath, true))
                    {
                        if (key != null)
                        {
                            try { key.DeleteValue("NoAutoUpdate", false); } catch { }
                        }
                    }
                }
                catch { }

                // Clear any pending pause so updates can resume.
                ClearPauseRegistry();

                bool ok = configCode == 0;
                string msg = ok ? Loc.T("tools.enableUpdateOk") : Loc.T("tools.enableUpdateFail");
                SetProgress(toolsBar, toolsLabel, ok ? 100 : 0, msg);
                SetStatus(msg);
                MessageBox.Show(msg, Loc.T("tools.enableUpdate"), MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                SetProgress(toolsBar, toolsLabel, 0, Loc.T("tools.enableUpdateFail"));
                SetStatus(Loc.T("tools.enableUpdateFail"));
                MessageBox.Show(Loc.T("tools.enableUpdateFail") + "\n\n" + ex.Message, Loc.T("tools.enableUpdate"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                SetBusy(false);
            }
        }

        // ---- Clean RAM ----

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetProcessWorkingSetSize(IntPtr hProcess, IntPtr dwMinimumWorkingSetSize, IntPtr dwMaximumWorkingSetSize);

        private async Task CleanRam()
        {
            if (busy)
            {
                MessageBox.Show(Loc.T("tools.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SetBusy(true);
            try
            {
                SetStatus(Loc.T("tools.cleanRam"));
                SetProgressMarquee(toolsBar, toolsLabel, Loc.T("tools.cleanRam"));
                await Task.Run((Action)delegate { TrimWorkingSets(); });
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                SetProgress(toolsBar, toolsLabel, 100, Loc.T("tools.cleanRamOk"));
                SetStatus(Loc.T("tools.cleanRamOk"));
                MessageBox.Show(Loc.T("tools.cleanRamOk"), Loc.T("tools.cleanRam"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                SetProgress(toolsBar, toolsLabel, 0, Loc.T("tools.cleanRamFail"));
                SetStatus(Loc.T("tools.cleanRamFail"));
                MessageBox.Show(Loc.T("tools.cleanRamFail") + "\n\n" + ex.Message, Loc.T("tools.cleanRam"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private static void TrimWorkingSets()
        {
            int self = Process.GetCurrentProcess().Id;
            Process[] all = Process.GetProcesses();
            foreach (Process p in all)
            {
                try
                {
                    if (p.Id == self) continue;
                    SetProcessWorkingSetSize(p.Handle, new IntPtr(-1), new IntPtr(-1));
                }
                catch { }
                finally { try { p.Dispose(); } catch { } }
            }
            try { SetProcessWorkingSetSize(Process.GetCurrentProcess().Handle, new IntPtr(-1), new IntPtr(-1)); }
            catch { }
        }

        // ---- Clear File Explorer history ----

        private async Task ClearExplorerHistory()
        {
            if (busy)
            {
                MessageBox.Show(Loc.T("tools.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SetBusy(true);
            try
            {
                SetStatus(Loc.T("tools.clearHistory"));
                SetProgressMarquee(toolsBar, toolsLabel, Loc.T("tools.clearHistory"));
                await Task.Run((Action)delegate { ClearRecent(); });
                SetProgress(toolsBar, toolsLabel, 100, Loc.T("tools.clearHistoryOk"));
                SetStatus(Loc.T("tools.clearHistoryOk"));
                MessageBox.Show(Loc.T("tools.clearHistoryOk"), Loc.T("tools.clearHistory"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                SetProgress(toolsBar, toolsLabel, 0, Loc.T("tools.clearHistoryFail"));
                SetStatus(Loc.T("tools.clearHistoryFail"));
                MessageBox.Show(Loc.T("tools.clearHistoryFail") + "\n\n" + ex.Message, Loc.T("tools.clearHistory"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private static void ClearRecent()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string recent = Path.Combine(appData, "Microsoft", "Windows", "Recent");
            ClearFolderFiles(recent);
            ClearFolderFiles(Path.Combine(recent, "AutomaticDestinations"));
            ClearFolderFiles(Path.Combine(recent, "CustomDestinations"));

            const string explorer = @"Software\Microsoft\Windows\CurrentVersion\Explorer";
            ClearRegistryKeyValues(explorer + @"\RecentDocs");
            ClearRegistrySubKeys(explorer + @"\RecentDocs");
            ClearRegistryKeyValues(explorer + @"\TypedPaths");
            ClearRegistryKeyValues(explorer + @"\RunMRU");
            ClearRegistryKeyValues(explorer + @"\WordWheelQuery");
        }

        private static void ClearFolderFiles(string folder)
        {
            try
            {
                if (!Directory.Exists(folder)) return;
                foreach (string file in Directory.GetFiles(folder)) TryDelete(file);
            }
            catch { }
        }

        private static void ClearRegistryKeyValues(string path)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(path, true))
                {
                    if (key == null) return;
                    foreach (string name in key.GetValueNames()) key.DeleteValue(name, false);
                }
            }
            catch { }
        }

        private static void ClearRegistrySubKeys(string path)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(path, true))
                {
                    if (key == null) return;
                    foreach (string sub in key.GetSubKeyNames())
                    {
                        try { key.DeleteSubKeyTree(sub); } catch { }
                    }
                }
            }
            catch { }
        }

        // ---- Optimizer category ----

        private Control BuildOptimizer()
        {
            Panel body;
            TableLayoutPanel page = Page(Loc.T("optimizer.title"), Loc.T("optimizer.sub"), out body);

            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.Dock = DockStyle.Fill;
            flow.FlowDirection = FlowDirection.TopDown;
            flow.WrapContents = false;
            flow.AutoScroll = true;
            flow.BackColor = Theme.Bg;
            flow.Padding = new Padding(0, 6, 0, 0);

            // Clean RAM.
            Panel cleanRam = Group(Loc.T("tools.cleanRam"), Loc.T("tools.cleanRamDesc"), Theme.Accent);
            Button cleanRamButton = Theme.Flat(Loc.T("tools.cleanRam"), Theme.Accent);
            cleanRamButton.Width = 160;
            cleanRamButton.Click += delegate { CleanRam(); };
            Actions(cleanRam).Controls.Add(cleanRamButton);
            flow.Controls.Add(cleanRam);

            // Virtual RAM / pagefile.
            Panel pagefile = Group(Loc.T("tools.pagefile"), Loc.T("tools.pagefileDesc"), Theme.Yellow);
            pagefile.Height = 250;

            TableLayoutPanel pagefileLayout = new TableLayoutPanel();
            pagefileLayout.Dock = DockStyle.Fill;
            pagefileLayout.ColumnCount = 1;
            pagefileLayout.RowCount = 4;
            pagefileLayout.BackColor = Theme.Panel;
            pagefileLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            pagefileLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            pagefileLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            pagefileLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            FlowLayoutPanel modeRow = new FlowLayoutPanel();
            modeRow.Dock = DockStyle.Fill;
            modeRow.BackColor = Theme.Panel;
            modeRow.WrapContents = false;

            RadioButton radioAuto = new RadioButton();
            radioAuto.Text = Loc.T("tools.pagefileAuto");
            radioAuto.AutoSize = true;
            radioAuto.Checked = true;
            radioAuto.BackColor = Theme.Panel;
            radioAuto.ForeColor = Theme.Text;
            radioAuto.Font = Theme.Font(9.5f, false);
            radioAuto.Margin = new Padding(0, 6, 14, 0);

            RadioButton radioCustom = new RadioButton();
            radioCustom.Text = Loc.T("tools.pagefileCustom");
            radioCustom.AutoSize = true;
            radioCustom.BackColor = Theme.Panel;
            radioCustom.ForeColor = Theme.Text;
            radioCustom.Font = Theme.Font(9.5f, false);
            radioCustom.Margin = new Padding(0, 6, 0, 0);

            FlowLayoutPanel customRow = new FlowLayoutPanel();
            customRow.Dock = DockStyle.Fill;
            customRow.BackColor = Theme.Panel;
            customRow.WrapContents = true;
            customRow.Enabled = false;

            Label initialLabel = Theme.Label(Loc.T("tools.pagefileInitial"), 9f, false, Theme.Text);
            initialLabel.AutoSize = true;
            initialLabel.Margin = new Padding(0, 9, 8, 0);
            NumericUpDown initial = MakeNum(512, 1, 1048576, 4, 8);
            Label maxLabel = Theme.Label(Loc.T("tools.pagefileMax"), 9f, false, Theme.Text);
            maxLabel.AutoSize = true;
            maxLabel.Margin = new Padding(12, 9, 8, 0);
            NumericUpDown max = MakeNum(1024, 1, 1048576, 4, 8);
            Label mbLabel = Theme.Label("MB", 9f, false, Theme.Muted);
            mbLabel.AutoSize = true;
            mbLabel.Margin = new Padding(4, 9, 0, 0);

            customRow.Controls.Add(initialLabel);
            customRow.Controls.Add(initial);
            customRow.Controls.Add(maxLabel);
            customRow.Controls.Add(max);
            customRow.Controls.Add(mbLabel);

            // Load current pagefile settings so the UI reflects real state.
            bool currentAuto;
            int currentInit;
            int currentMax;
            ReadPagefileSetting(out currentAuto, out currentInit, out currentMax);
            if (currentAuto)
            {
                radioAuto.Checked = true;
                radioCustom.Checked = false;
                customRow.Enabled = false;
            }
            else
            {
                radioAuto.Checked = false;
                radioCustom.Checked = true;
                customRow.Enabled = true;
                initial.Value = Math.Max(initial.Minimum, Math.Min(initial.Maximum, currentInit));
                max.Value = Math.Max(max.Minimum, Math.Min(max.Maximum, currentMax));
            }

            radioAuto.CheckedChanged += delegate { customRow.Enabled = radioCustom.Checked; };
            radioCustom.CheckedChanged += delegate { customRow.Enabled = radioCustom.Checked; };

            modeRow.Controls.Add(radioAuto);
            modeRow.Controls.Add(radioCustom);

            Button applyPagefile = Theme.Flat(Loc.T("tools.pagefileApply"), Theme.Yellow);
            applyPagefile.Width = 160;
            applyPagefile.Height = 38;
            applyPagefile.Margin = new Padding(0, 4, 0, 0);
            applyPagefile.Click += delegate { ManagePagefile(radioCustom.Checked, (int)initial.Value, (int)max.Value); };

            Label pagefileHint = Theme.Label(Loc.T("tools.pagefileHint"), 8.5f, false, Theme.Muted);
            pagefileHint.Dock = DockStyle.Fill;
            pagefileHint.TextAlign = ContentAlignment.TopLeft;

            pagefileLayout.Controls.Add(modeRow, 0, 0);
            pagefileLayout.Controls.Add(customRow, 0, 1);
            pagefileLayout.Controls.Add(applyPagefile, 0, 2);
            pagefileLayout.Controls.Add(pagefileHint, 0, 3);

            Actions(pagefile).Controls.Add(pagefileLayout);
            flow.Controls.Add(pagefile);

            body.Controls.Add(flow);
            Theme.AttachScroll(body, flow);
            return page;
        }

        private static NumericUpDown MakeNum(int value, int min, int max, int paddingLeft, int marginRight)
        {
            NumericUpDown n = new NumericUpDown();
            n.Minimum = min;
            n.Maximum = max;
            n.Value = value;
            n.Width = 110;
            n.Height = 32;
            n.Font = Theme.Font(10f, false);
            n.BackColor = Theme.PanelHover;
            n.ForeColor = Theme.Text;
            n.BorderStyle = BorderStyle.FixedSingle;
            n.Margin = new Padding(paddingLeft, 4, marginRight, 4);
            return n;
        }

        // ---- Virtual RAM / pagefile ----

        private const string MemoryManagementKey = @"SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management";

        private static void ReadPagefileSetting(out bool auto, out int initialMB, out int maxMB)
        {
            auto = true;
            initialMB = 4096;
            maxMB = 4096;
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(MemoryManagementKey, false))
                {
                    if (key == null) return;
                    object managedValue = key.GetValue("AutomaticManagedPagefile");
                    bool managed = managedValue != null && Convert.ToInt32(managedValue) != 0;

                    string[] pagingFiles = key.GetValue("PagingFiles") as string[];
                    int parsedInit = 0;
                    int parsedMax = 0;
                    bool hasCustomSize = false;
                    if (pagingFiles != null)
                    {
                        for (int i = 0; i < pagingFiles.Length; i++)
                        {
                            string line = (pagingFiles[i] ?? string.Empty).Trim();
                            if (line.Length == 0) continue;
                            // Format: "C:\pagefile.sys 1024 4096" or "C:\pagefile.sys 0 0"
                            int firstSpace = line.IndexOf(' ');
                            if (firstSpace < 0) continue;
                            string rest = line.Substring(firstSpace + 1).Trim();
                            string[] parts = rest.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                            if (parts.Length >= 2)
                            {
                                int initVal;
                                int maxVal;
                                if (int.TryParse(parts[0], out initVal) && int.TryParse(parts[1], out maxVal))
                                {
                                    if (initVal > 0 || maxVal > 0)
                                    {
                                        parsedInit = initVal;
                                        parsedMax = maxVal;
                                        hasCustomSize = true;
                                        break;
                                    }
                                }
                            }
                        }
                    }

                    if (hasCustomSize)
                    {
                        // If custom sizes are set, show custom mode even if the managed flag is inconsistent.
                        auto = managed && !hasCustomSize;
                        if (!managed) auto = false;
                        // Explicit rule: managed flag wins as "auto" only when no explicit custom sizes exist.
                        if (managed && !hasCustomSize) auto = true;
                        if (!managed && hasCustomSize) auto = false;
                        // Simpler: custom sizes present => custom unless managed is true but sizes exist (contradictory) -> prefer showing custom sizes.
                        auto = false;
                        initialMB = Math.Max(16, parsedInit);
                        maxMB = Math.Max(initialMB, parsedMax);
                        return;
                    }

                    // No explicit custom sizes found.
                    auto = true;
                    // Keep defaults; if managed flag is 0 but sizes are 0 0, it's effectively system-managed.
                }
            }
            catch { }
        }

        private async Task ManagePagefile(bool custom, int initialMB, int maxMB)
        {
            if (busy)
            {
                MessageBox.Show(Loc.T("tools.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (custom && maxMB < initialMB)
            {
                MessageBox.Show(Loc.T("tools.pagefileBad"), Loc.T("tools.pagefile"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string modeText = custom ? (initialMB + " / " + maxMB + " MB") : Loc.T("tools.pagefileAuto");
            string confirm = Loc.F("tools.pagefileConfirm", modeText);
            if (MessageBox.Show(confirm, Loc.T("tools.pagefile"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            SetBusy(true);
            try
            {
                SetStatus(Loc.T("tools.pagefile"));
                SetProgressMarquee(toolsBar, toolsLabel, Loc.T("tools.pagefile"));
                bool ok = await Task.Run((Func<bool>)delegate { return SetPagefileRegistry(custom, initialMB, maxMB); });
                string msg = ok ? Loc.T("tools.pagefileOk") : Loc.T("tools.pagefileFail");
                SetProgress(toolsBar, toolsLabel, ok ? 100 : 0, msg);
                SetStatus(msg);
                MessageBox.Show(msg, Loc.T("tools.pagefile"), MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                SetProgress(toolsBar, toolsLabel, 0, Loc.T("tools.pagefileFail"));
                SetStatus(Loc.T("tools.pagefileFail"));
                MessageBox.Show(Loc.T("tools.pagefileFail") + "\n\n" + ex.Message, Loc.T("tools.pagefile"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private static bool SetPagefileRegistry(bool custom, int initialMB, int maxMB)
        {
            try
            {
                string drive = Environment.GetEnvironmentVariable("SystemDrive");
                if (string.IsNullOrEmpty(drive)) drive = "C:";
                string pfPath = drive + @"\pagefile.sys";

                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(MemoryManagementKey, true))
                {
                    if (key == null) return false;
                    if (!custom)
                    {
                        key.SetValue("AutomaticManagedPagefile", 1, RegistryValueKind.DWord);
                    }
                    else
                    {
                        key.SetValue("AutomaticManagedPagefile", 0, RegistryValueKind.DWord);
                        key.SetValue("PagingFiles", new string[] { pfPath + " " + initialMB + " " + maxMB }, RegistryValueKind.MultiString);
                    }
                }
                return true;
            }
            catch { return false; }
        }

        // ---- Flush DNS ----

        private async Task FlushDns()
        {
            if (busy) { MessageBox.Show(Loc.T("tools.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            SetBusy(true);
            try
            {
                SetStatus(Loc.T("tools.flushDns"));
                SetProgressMarquee(toolsBar, toolsLabel, Loc.T("tools.flushDns"));
                int code = await Runner.RunAsync("ipconfig.exe", "/flushdns", null);
                string msg = code == 0 ? Loc.T("tools.flushDnsOk") : Loc.T("tools.flushDnsFail");
                SetProgress(toolsBar, toolsLabel, code == 0 ? 100 : 0, msg);
                SetStatus(msg);
                MessageBox.Show(msg, Loc.T("tools.flushDns"), MessageBoxButtons.OK, code == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            finally { SetBusy(false); }
        }

        // ---- Empty Recycle Bin ----

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern uint SHEmptyRecycleBin(IntPtr hwnd, string pszRootPath, uint dwFlags);

        private async Task EmptyRecycleBin()
        {
            if (busy) { MessageBox.Show(Loc.T("tools.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show(Loc.T("tools.emptyBinConfirm"), Loc.T("tools.emptyBin"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            SetBusy(true);
            try
            {
                SetStatus(Loc.T("tools.emptyBin"));
                SetProgressMarquee(toolsBar, toolsLabel, Loc.T("tools.emptyBin"));
                uint result = await Task.Run((Func<uint>)delegate { return SHEmptyRecycleBin(IntPtr.Zero, null, 0x00000001 | 0x00000002); });
                bool ok = result == 0 || result == 0x80070057; // S_OK or already empty
                string msg = ok ? Loc.T("tools.emptyBinOk") : Loc.T("tools.emptyBinFail");
                SetProgress(toolsBar, toolsLabel, ok ? 100 : 0, msg);
                SetStatus(msg);
                MessageBox.Show(msg, Loc.T("tools.emptyBin"), MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            finally { SetBusy(false); }
        }

        // ---- Browser Cache Cleaner ----

        private async Task ClearBrowserCache()
        {
            if (busy) { MessageBox.Show(Loc.T("tools.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show(Loc.T("tools.browserCacheConfirm"), Loc.T("tools.browserCache"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            SetBusy(true);
            CancellationTokenSource source = BeginCancel();
            try
            {
                SetStatus(Loc.T("tools.browserCache"));
                SetProgressMarquee(toolsBar, toolsLabel, Loc.T("tools.browserCache"));
                long deleted = await Task.Run((Func<long>)delegate { return DoBrowserCacheClean(); });
                string msg = deleted > 0 ? Loc.T("tools.browserCacheOk") : Loc.T("tools.browserCacheNone");
                SetProgress(toolsBar, toolsLabel, 100, msg);
                SetStatus(msg);
                MessageBox.Show(msg, Loc.T("tools.browserCache"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally { EndCancel(source); SetBusy(false); }
        }

        private static long DoBrowserCacheClean()
        {
            long count = 0;
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string[] paths = new string[]
            {
                // Chrome
                Path.Combine(local, "Google", "Chrome", "User Data", "Default", "Cache"),
                Path.Combine(local, "Google", "Chrome", "User Data", "Default", "Code Cache"),
                Path.Combine(local, "Google", "Chrome", "User Data", "Default", "GPUCache"),
                // Edge
                Path.Combine(local, "Microsoft", "Edge", "User Data", "Default", "Cache"),
                Path.Combine(local, "Microsoft", "Edge", "User Data", "Default", "Code Cache"),
                Path.Combine(local, "Microsoft", "Edge", "User Data", "Default", "GPUCache"),
                // Firefox
                Path.Combine(appData, "Mozilla", "Firefox", "Profiles"),
            };
            foreach (string p in paths)
            {
                if (!Directory.Exists(p)) continue;
                // Firefox profiles need one level deeper
                if (p.EndsWith("Profiles", StringComparison.OrdinalIgnoreCase))
                {
                    foreach (string profile in Directory.GetDirectories(p))
                        count += DeleteDirContents(Path.Combine(profile, "cache2"));
                }
                else
                {
                    count += DeleteDirContents(p);
                }
            }
            return count;
        }

        private static long DeleteDirContents(string dir)
        {
            long count = 0;
            if (!Directory.Exists(dir)) return 0;
            try
            {
                foreach (string f in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
                {
                    try { File.Delete(f); count++; } catch { }
                }
                foreach (string d in Directory.GetDirectories(dir))
                {
                    try { Directory.Delete(d, true); count++; } catch { }
                }
            }
            catch { }
            return count;
        }
    }
}

