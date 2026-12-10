using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Wmt
{
    public partial class MainForm : Form
    {
        private const int ViewDash = 0;
        private const int ViewActivate = 1;
        private const int ViewRepair = 2;
        private const int ViewCleaner = 3;
        private const int ViewInfo = 4;
        private const int ViewTools = 5;
        private const int ViewCtt = 6;
        private const int ViewOptimizer = 7;
        private const int ViewStartup = 8;
        private const int ViewNetwork = 9;
        private const int ViewProcesses = 10;
        private const int ViewHosts = 11;
        private const int ViewEnvVars = 12;
        private const int ViewTelemetry = 13;

        private int currentView = ViewDash;
        private bool busy;
        private Panel host;
        private FlowLayoutPanel navList;
        private Label statusLabel;
        private StatusDot statusDot;
        private Button cancelButton;
        private CancellationTokenSource cancelSource;
        private RichTextBox activeLog;
        private readonly ToolTip tips = new ToolTip();

        public MainForm()
        {
            Text = "Windows Multi Tool by Miaw - GUI Edition";
            BackColor = Theme.Bg;
            ForeColor = Theme.Text;
            Font = Theme.Font(9.5f, false);
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1060, 700);
            MinimumSize = new Size(680, 460);
            AutoScaleMode = AutoScaleMode.Dpi;
            DoubleBuffered = true;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); }
            catch { }
            BuildShell();
            ShowView(ViewDash);
        }

        private void BuildShell()
        {
            SuspendLayout();
            BackColor = Theme.Bg;
            ForeColor = Theme.Text;
            Controls.Clear();

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 2;
            root.RowCount = 1;
            root.BackColor = Theme.Bg;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            Panel side = new Panel();
            side.Dock = DockStyle.Fill;
            side.BackColor = Theme.Side;

            // --- Footer: pinned to bottom, never scrolled away ---
            Panel footer = new Panel();
            footer.Dock = DockStyle.Bottom;
            footer.BackColor = Theme.Side;
            footer.Height = 118;
            footer.Padding = new Padding(15, 6, 15, 14);

            Button themeBtn = Theme.Flat(Loc.T(Theme.IsDark ? "nav.theme.light" : "nav.theme.dark"), Theme.Accent);
            themeBtn.Dock = DockStyle.Top;
            themeBtn.Height = 34;
            themeBtn.Click += delegate
            {
                if (busy)
                {
                    MessageBox.Show(Loc.T("common.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                Theme.Apply(!Theme.IsDark);
                Config.Save();
                BuildShell();
                ShowView(currentView);
            };

            Panel spacerTheme = new Panel();
            spacerTheme.Dock = DockStyle.Top;
            spacerTheme.Height = 6;
            spacerTheme.BackColor = Theme.Side;

            Button lang = Theme.Flat(Loc.T("nav.lang"), Theme.Accent2);
            lang.Dock = DockStyle.Top;
            lang.Height = 34;
            lang.Click += delegate
            {
                if (busy)
                {
                    MessageBox.Show(Loc.T("common.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                Loc.Lang = Loc.Lang == 0 ? 1 : 0;
                Config.Save();
                BuildShell();
                ShowView(currentView);
            };

            Button exit = Theme.Flat(Loc.T("nav.exit"), Theme.Red);
            exit.Dock = DockStyle.Top;
            exit.Height = 26;
            exit.Click += delegate { Close(); };

            Panel spacer = new Panel();
            spacer.Dock = DockStyle.Top;
            spacer.Height = 8;
            spacer.BackColor = Theme.Side;

            footer.Controls.Add(exit);
            footer.Controls.Add(spacer);
            footer.Controls.Add(lang);
            footer.Controls.Add(spacerTheme);
            footer.Controls.Add(themeBtn);

            // --- Brand card: pinned to top ---
            BrandCard brand = new BrandCard(delegate { OpenProjectRepo(); });
            brand.Dock = DockStyle.Top;
            brand.Height = 150;
            brand.Padding = new Padding(15, 16, 15, 0);
            tips.SetToolTip(brand, "https://github.com/agstchndra812/Windows-Multi-Tool");

            // --- Nav list: fills remaining space, scrolls when needed ---
            navList = new FlowLayoutPanel();
            navList.Dock = DockStyle.Fill;
            navList.FlowDirection = FlowDirection.TopDown;
            navList.WrapContents = false;
            navList.AutoScroll = true;
            navList.BackColor = Theme.Side;
            navList.Padding = new Padding(15, 4, 15, 4);
            navList.SizeChanged += delegate
            {
                int itemW = Math.Max(180, navList.ClientSize.Width - navList.Padding.Horizontal - 2);
                foreach (Control c in navList.Controls)
                    if (c.Width != itemW) c.Width = itemW;
            };

            Panel sideBorder = new Panel();
            sideBorder.Dock = DockStyle.Right;
            sideBorder.Width = 1;
            sideBorder.BackColor = Theme.Line;

            // Add in reverse dock order: Bottom first, then Top, then Fill
            side.Controls.Add(navList);
            side.Controls.Add(brand);
            side.Controls.Add(footer);
            side.Controls.Add(sideBorder);

            TableLayoutPanel content = new TableLayoutPanel();
            content.Dock = DockStyle.Fill;
            content.ColumnCount = 1;
            content.RowCount = 2;
            content.BackColor = Theme.Bg;
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));

            host = new Panel();
            host.Dock = DockStyle.Fill;
            host.BackColor = Theme.Bg;

            Panel statusPanel = new Panel();
            statusPanel.Dock = DockStyle.Fill;
            statusPanel.BackColor = Theme.Side;
            statusPanel.Padding = new Padding(0, 7, 8, 7);

            statusLabel = Theme.Label(Loc.T("common.ready"), 8.5f, false, Theme.Muted);
            statusLabel.Dock = DockStyle.Fill;
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            statusLabel.Padding = new Padding(8, 0, 12, 0);
            statusLabel.BackColor = Theme.Side;

            cancelButton = Theme.Flat(Loc.T("common.cancel"), Theme.Red);
            cancelButton.Dock = DockStyle.Right;
            cancelButton.Width = 112;
            cancelButton.Height = 32;
            cancelButton.Font = Theme.Font(8.5f, true);
            cancelButton.Visible = false;
            cancelButton.Enabled = false;
            cancelButton.Click += delegate { CancelCurrent(); };

            statusDot = new StatusDot();
            statusDot.Dock = DockStyle.Left;
            statusDot.Width = 30;
            statusDot.Height = 30;

            Panel topLine = new Panel();
            topLine.Dock = DockStyle.Top;
            topLine.Height = 1;
            topLine.BackColor = Theme.Line;

            statusPanel.Controls.Add(statusLabel);
            statusPanel.Controls.Add(cancelButton);
            statusPanel.Controls.Add(statusDot);
            statusPanel.Controls.Add(topLine);

            content.Controls.Add(host, 0, 0);
            content.Controls.Add(statusPanel, 0, 1);

            root.Controls.Add(side, 0, 0);
            root.Controls.Add(content, 1, 0);
            Controls.Add(root);
            ResumeLayout();

            RebuildNav();
        }

        private void RebuildNav()
        {
            if (navList == null) return;
            navList.Controls.Clear();
            AddNav(Loc.T("nav.dashboard"), Theme.IconDashboard, ViewDash);
            AddNav(Loc.T("nav.activate"), Theme.IconActivate, ViewActivate);
            AddNav(Loc.T("nav.ctt"), Theme.IconCtt, ViewCtt);
            AddNav(Loc.T("nav.repair"), Theme.IconRepair, ViewRepair);
            AddNav(Loc.T("nav.cleaner"), Theme.IconCleaner, ViewCleaner);
            AddNav(Loc.T("nav.info"), Theme.IconInfo, ViewInfo);
            AddNav(Loc.T("nav.tools"), Theme.IconTools, ViewTools);
            AddNav(Loc.T("nav.optimizer"), Theme.IconOptimizer, ViewOptimizer);
            AddNav(Loc.T("nav.startup"), Theme.IconStartup, ViewStartup);
            AddNav(Loc.T("nav.network"), Theme.IconNetwork, ViewNetwork);
            AddNav(Loc.T("nav.processes"), Theme.IconProcesses, ViewProcesses);
            AddNav(Loc.T("nav.hosts"), Theme.IconHosts, ViewHosts);
            AddNav(Loc.T("nav.envvars"), Theme.IconEnvVars, ViewEnvVars);
            AddNav(Loc.T("nav.telemetry"), Theme.IconTelemetry, ViewTelemetry);
        }

        private void AddNav(string text, string glyph, int view)
        {
            NavItem item = new NavItem(text, glyph, currentView == view);
            item.Width = Math.Max(180, navList.ClientSize.Width - navList.Padding.Horizontal - 2);
            item.Click += delegate { ShowView(view); };
            navList.Controls.Add(item);
        }

        internal void ShowViewForTest(int view)
        {
            ShowView(view);
        }

        internal bool IsBusyForTest
        {
            get { return busy; }
        }

        private void ShowView(int view)
        {
            if (busy)
            {
                MessageBox.Show(Loc.T("common.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            currentView = view;
            RebuildNav();
            activeLog = null;

            Control page;
            switch (view)
            {
                case ViewActivate: page = BuildActivate(); break;
                case ViewCtt: page = BuildCtt(); break;
                case ViewRepair: page = BuildRepair(); break;
                case ViewCleaner: page = BuildCleaner(); break;
                case ViewInfo: page = BuildInfo(); break;
                case ViewTools: page = BuildTools(); break;
                case ViewOptimizer: page = BuildOptimizer(); break;
                case ViewStartup: page = BuildStartup(); break;
                case ViewNetwork: page = BuildNetwork(); break;
                case ViewProcesses: page = BuildProcesses(); break;
                case ViewHosts: page = BuildHosts(); break;
                case ViewEnvVars: page = BuildEnvVars(); break;
                case ViewTelemetry: page = BuildTelemetry(); break;
                default: page = BuildDashboard(); break;
            }

            host.SuspendLayout();
            host.Controls.Clear();
            page.Dock = DockStyle.Fill;
            host.Controls.Add(page);
            if (busy) SetButtonsEnabled(page, false);
            host.ResumeLayout();
        }

        private TableLayoutPanel Page(string title, string subtitle, out Panel body)
        {
            TableLayoutPanel page = new TableLayoutPanel();
            page.Dock = DockStyle.Fill;
            page.ColumnCount = 1;
            page.RowCount = 3;
            page.BackColor = Theme.Bg;
            page.Padding = new Padding(36, 28, 36, 24);
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label t = Theme.Label(title, 19f, true, Theme.Text);
            t.Dock = DockStyle.Fill;
            t.TextAlign = ContentAlignment.MiddleLeft;

            Label s = Theme.Label(subtitle, 9.5f, false, Theme.Muted);
            s.Dock = DockStyle.Fill;
            s.TextAlign = ContentAlignment.TopLeft;

            body = new Panel();
            body.Dock = DockStyle.Fill;
            body.BackColor = Theme.Bg;
            body.Padding = new Padding(0, 18, 0, 0);

            page.Controls.Add(t, 0, 0);
            page.Controls.Add(s, 0, 1);
            page.Controls.Add(body, 0, 2);
            return page;
        }

        private void SetStatus(string text)
        {
            if (statusLabel == null || statusLabel.IsDisposed) return;
            if (statusLabel.InvokeRequired)
            {
                statusLabel.BeginInvoke((MethodInvoker)delegate { ApplyStatus(text); });
                return;
            }
            ApplyStatus(text);
        }

        private void ApplyStatus(string text)
        {
            if (statusLabel != null && !statusLabel.IsDisposed) statusLabel.Text = text;
            if (statusDot != null && !statusDot.IsDisposed)
                statusDot.DotColor = busy ? Theme.Yellow : Theme.Green;
        }

        private List<ScrollState> savedScroll = new List<ScrollState>();

        private void SetBusy(bool value)
        {
            busy = value;

            // Disabling the focused button makes WinForms move focus, and a
            // closing MessageBox restores focus to a (now disabled) button; on an
            // AutoScroll panel that scrolls back to the top. Capture scroll once
            // when work starts and always restore to that captured position.
            if (value)
            {
                savedScroll = new List<ScrollState>();
                CaptureScroll(host, savedScroll);
                CaptureScroll(navList, savedScroll);
            }

            ActiveControl = null;

            SetButtonsEnabled(host, !value);
            SetButtonsEnabled(navList, !value);

            if (statusDot != null && !statusDot.IsDisposed)
                statusDot.DotColor = value ? Theme.Yellow : Theme.Green;
            UpdateCancelButton();

            RestoreScroll(savedScroll);
        }

        private struct ScrollState
        {
            public ScrollableControl Control;
            public Point Position;
        }

        private static void CaptureScroll(Control root, List<ScrollState> list)
        {
            if (root == null) return;
            ScrollableControl sc = root as ScrollableControl;
            if (sc != null && sc.AutoScroll)
            {
                list.Add(new ScrollState { Control = sc, Position = sc.AutoScrollPosition });
            }
            Control[] snapshot = new Control[root.Controls.Count];
            root.Controls.CopyTo(snapshot, 0);
            foreach (Control c in snapshot) CaptureScroll(c, list);
        }

        private static void RestoreScroll(List<ScrollState> list)
        {
            foreach (ScrollState s in list)
            {
                if (s.Control == null || s.Control.IsDisposed) continue;
                try
                {
                    Point restore = new Point(-s.Position.X, -s.Position.Y);
                    s.Control.AutoScrollPosition = restore;
                    s.Control.Update();
                    s.Control.AutoScrollPosition = restore;
                }
                catch { }
            }
        }

        private static void SetButtonsEnabled(Control parent, bool enabled)
        {
            if (parent == null) return;
            foreach (Control c in parent.Controls)
            {
                Button b = c as Button;
                if (b != null) b.Enabled = enabled;
                NavItem nav = c as NavItem;
                if (nav != null) nav.Enabled = enabled;
                Card card = c as Card;
                if (card != null) card.Enabled = enabled;
                if (c.HasChildren) SetButtonsEnabled(c, enabled);
            }
        }

        private CancellationTokenSource BeginCancel()
        {
            cancelSource = new CancellationTokenSource();
            UpdateCancelButton();
            return cancelSource;
        }

        private void EndCancel(CancellationTokenSource source)
        {
            if (source == null) return;
            if (object.ReferenceEquals(cancelSource, source)) cancelSource = null;
            source.Dispose();
            UpdateCancelButton();
        }

        private void CancelCurrent()
        {
            CancellationTokenSource source = cancelSource;
            if (source == null || source.IsCancellationRequested) return;
            try { source.Cancel(); }
            catch { }
            SetStatus(Loc.T("common.cancelling"));
            if (statusDot != null && !statusDot.IsDisposed) statusDot.DotColor = Theme.Red;
            UpdateCancelButton();
        }

        private void UpdateCancelButton()
        {
            if (cancelButton == null || cancelButton.IsDisposed) return;
            bool active = busy && cancelSource != null;
            cancelButton.Visible = active;
            cancelButton.Enabled = active && !cancelSource.IsCancellationRequested;
        }

        private Panel ProgressPanel(out SlimBar bar, out Label label)
        {
            Surface panel = new Surface();
            panel.Dock = DockStyle.Fill;
            panel.FillColor = Theme.Panel;
            panel.BackColor = Theme.Panel;
            panel.Radius = 12;
            panel.Padding = new Padding(16, 13, 16, 11);

            bar = new SlimBar();
            bar.Dock = DockStyle.Top;
            bar.Height = 8;
            bar.Minimum = 0;
            bar.Maximum = 100;
            bar.Style = ProgressBarStyle.Continuous;

            label = Theme.Label(Loc.T("common.ready"), 9f, false, Theme.Muted);
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.BottomLeft;
            label.BackColor = Theme.Panel;

            panel.Controls.Add(label);
            panel.Controls.Add(bar);
            return panel;
        }

        private void SetProgress(SlimBar bar, Label label, int value, string text)
        {
            if (bar == null || bar.IsDisposed) return;
            if (bar.InvokeRequired)
            {
                bar.BeginInvoke((MethodInvoker)delegate { SetProgress(bar, label, value, text); });
                return;
            }
            if (bar.Style != ProgressBarStyle.Continuous) bar.Style = ProgressBarStyle.Continuous;
            if (value < bar.Minimum) value = bar.Minimum;
            if (value > bar.Maximum) value = bar.Maximum;
            bar.Value = value;
            if (text != null && label != null && !label.IsDisposed) label.Text = text;
        }

        private void SetProgressMarquee(SlimBar bar, Label label, string text)
        {
            if (bar == null || bar.IsDisposed) return;
            if (bar.InvokeRequired)
            {
                bar.BeginInvoke((MethodInvoker)delegate { SetProgressMarquee(bar, label, text); });
                return;
            }
            bar.Style = ProgressBarStyle.Marquee;
            bar.MarqueeAnimationSpeed = 25;
            if (text != null && label != null && !label.IsDisposed) label.Text = text;
        }

        private static bool TryParsePercent(string line, out int percent)
        {
            percent = 0;
            if (string.IsNullOrEmpty(line)) return false;
            MatchCollection matches = Regex.Matches(line, @"(\d{1,3})(?:[.,]\d+)?\s*%");
            if (matches.Count == 0) return false;
            int value;
            if (!int.TryParse(matches[matches.Count - 1].Groups[1].Value, out value)) return false;
            if (value < 0) value = 0;
            if (value > 100) value = 100;
            percent = value;
            return true;
        }

        private void AppendLog(string line)
        {
            RichTextBox box = activeLog;
            if (box == null || box.IsDisposed) return;
            if (box.InvokeRequired)
            {
                box.BeginInvoke((MethodInvoker)delegate { AppendLogTo(box, line); });
            }
            else
            {
                AppendLogTo(box, line);
            }
        }

        private static void AppendLogTo(RichTextBox box, string line)
        {
            if (box.IsDisposed) return;
            box.AppendText(line + Environment.NewLine);
            box.SelectionStart = box.TextLength;
            box.ScrollToCaret();
        }

        private void ClearLog()
        {
            if (activeLog != null && !activeLog.IsDisposed) activeLog.Clear();
        }

        private async Task RunSequence(string title, string[] commands)
        {
            if (busy)
            {
                MessageBox.Show(Loc.T("common.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SetBusy(true);
            CancellationTokenSource source = BeginCancel();
            CancellationToken token = source.Token;
            ClearLog();
            try
            {
                int total = commands.Length > 0 ? commands.Length : 1;
                bool cancelled = false;

                for (int i = 0; i < commands.Length; i++)
                {
                    if (token.IsCancellationRequested) { cancelled = true; break; }

                    int stepIndex = i;
                    int basePercent = (100 * stepIndex) / total;
                    int span = 100 / total;
                    int highest = basePercent;
                    int lastShown = -1;
                    int lastLogged = -1;
                    object logGate = new object();
                    string command = commands[stepIndex];
                    string stepText = Loc.F("repair.step", stepIndex + 1, total, command);

                    SetProgressMarquee(repairBar, repairLabel, stepText);
                    SetStatus(Loc.F("repair.running", title));
                    AppendLog("> " + command);

                    int code = await Runner.RunAsync("cmd.exe", "/c " + command + " 2>&1", delegate(string line)
                    {
                        int found;
                        if (TryParsePercent(line, out found))
                        {
                            lock (logGate)
                            {
                                // SFC and DISM rewrite the same line with backspaces,
                                // so only move the bar when the percentage changes.
                                if (found != lastShown)
                                {
                                    lastShown = found;
                                    int mapped = basePercent + (span * found) / 100;
                                    int limit = basePercent + span - 1;
                                    if (mapped > limit) mapped = limit;
                                    if (mapped < highest) mapped = highest;
                                    highest = mapped;

                                    string progressText = Loc.F("repair.percent", stepText, found);
                                    SetProgress(repairBar, repairLabel, mapped, progressText);
                                    SetStatus(Loc.F("repair.runningPercent", title, found));
                                }

                                if (lastLogged < 0 || (found >= 100 && lastLogged < 100) || found - lastLogged >= 10)
                                {
                                    lastLogged = found;
                                    string text = line.Trim();
                                    bool complete = text.Length <= 200 &&
                                        (text.EndsWith(".") || text.EndsWith("]") || text.EndsWith(")"));
                                    AppendLog("  " + (complete ? text : Loc.F("common.percent", found)));
                                }
                            }
                        }
                        else
                        {
                            AppendLog(line);
                        }
                    }, token);

                    if (token.IsCancellationRequested)
                    {
                        cancelled = true;
                        break;
                    }

                    AppendLog("[exit code " + code + "]");
                    AppendLog("");
                    SetProgress(repairBar, repairLabel, basePercent + span, Loc.F("repair.percent", stepText, 100));
                }

                if (cancelled)
                {
                    AppendLog(Loc.T("common.cancelled"));
                    SetProgress(repairBar, repairLabel, 0, Loc.T("common.cancelled"));
                    SetStatus(Loc.T("common.cancelled"));
                }
                else
                {
                    SetProgress(repairBar, repairLabel, 100, Loc.T("repair.finished"));
                    SetStatus(Loc.T("repair.finished"));
                }
            }
            finally
            {
                EndCancel(source);
                SetBusy(false);
            }
        }

        private void LaunchActivate()
        {
            if (busy)
            {
                MessageBox.Show(Loc.T("common.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult r = MessageBox.Show(Loc.T("activate.confirm"), Loc.T("activate.title"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (r != DialogResult.Yes) return;
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(
                    "powershell.exe",
                    "-NoProfile -ExecutionPolicy Bypass -Command \"irm https://get.activated.win | iex\"");
                psi.UseShellExecute = true;
                psi.WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                Process.Start(psi);
                SetStatus(Loc.T("activate.launched"));
            }
            catch (Exception ex)
            {
                MessageBox.Show(Loc.T("activate.fail") + "\n\n" + ex.Message, Loc.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenActivateRepo()
        {
            try
            {
                Process.Start("https://github.com/massgravel/microsoft-activation-scripts");
                SetStatus(Loc.T("activate.done"));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, Loc.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LaunchCtt()
        {
            if (busy)
            {
                MessageBox.Show(Loc.T("common.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult r = MessageBox.Show(Loc.T("ctt.confirm"), Loc.T("ctt.title"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (r != DialogResult.Yes) return;
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(
                    "powershell.exe",
                    "-NoProfile -ExecutionPolicy Bypass -Command \"irm https://christitus.com/win | iex\"");
                psi.UseShellExecute = true;
                psi.WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                Process.Start(psi);
                SetStatus(Loc.T("ctt.launched"));
            }
            catch (Exception ex)
            {
                MessageBox.Show(Loc.T("ctt.fail") + "\n\n" + ex.Message, Loc.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenCttRepo()
        {
            try
            {
                Process.Start("https://github.com/christitustech/winutil");
                SetStatus(Loc.T("activate.done"));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, Loc.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenProjectRepo()
        {
            try
            {
                Process.Start("https://github.com/agstchndra812/Windows-Multi-Tool");
                SetStatus(Loc.T("activate.done"));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, Loc.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

