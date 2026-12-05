using System;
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

        private int currentView = ViewDash;
        private bool busy;
        private Panel host;
        private FlowLayoutPanel navList;
        private Label statusLabel;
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
            MinimumSize = new Size(1000, 620);
            DoubleBuffered = true;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); }
            catch { }
            BuildShell();
            ShowView(ViewDash);
        }

        private void BuildShell()
        {
            SuspendLayout();
            Controls.Clear();

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 2;
            root.RowCount = 1;
            root.BackColor = Theme.Bg;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 224));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            Panel side = new Panel();
            side.Dock = DockStyle.Fill;
            side.BackColor = Theme.Side;
            side.Padding = new Padding(16, 18, 16, 16);

            TableLayoutPanel sideLayout = new TableLayoutPanel();
            sideLayout.Dock = DockStyle.Fill;
            sideLayout.ColumnCount = 1;
            sideLayout.RowCount = 3;
            sideLayout.BackColor = Theme.Side;
            sideLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 142));
            sideLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            sideLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));

            Panel brand = new Panel();
            brand.Dock = DockStyle.Fill;
            brand.BackColor = Theme.Side;

            Label logo = Theme.Label("WINDOWS", 17f, true, Theme.Text);
            logo.Dock = DockStyle.Top;
            logo.Height = 30;
            logo.TextAlign = ContentAlignment.MiddleLeft;

            Label logo2 = Theme.Label("MULTI TOOL", 17f, true, Theme.Accent);
            logo2.Dock = DockStyle.Top;
            logo2.Height = 30;
            logo2.TextAlign = ContentAlignment.MiddleLeft;

            Label by = Theme.Label(Loc.T("app.by"), 8.5f, false, Theme.Muted);
            by.Dock = DockStyle.Top;
            by.Height = 22;
            by.TextAlign = ContentAlignment.MiddleLeft;

            Label ver = Theme.Label(Loc.T("app.version"), 8.5f, false, Theme.Muted);
            ver.Dock = DockStyle.Top;
            ver.Height = 20;
            ver.TextAlign = ContentAlignment.MiddleLeft;

            LinkLabel repo = new LinkLabel();
            repo.Text = Loc.T("app.repo");
            repo.Dock = DockStyle.Top;
            repo.Height = 22;
            repo.TextAlign = ContentAlignment.MiddleLeft;
            repo.BackColor = Theme.Side;
            repo.Font = Theme.Font(8.5f, false);
            repo.LinkColor = Theme.Accent;
            repo.ActiveLinkColor = Theme.Text;
            repo.VisitedLinkColor = Theme.Accent;
            repo.LinkBehavior = LinkBehavior.HoverUnderline;
            repo.Cursor = Cursors.Hand;
            repo.Click += delegate { OpenProjectRepo(); };
            tips.SetToolTip(repo, "https://github.com/agstchndra812/Windows-Multi-Tool");

            brand.Controls.Add(repo);
            brand.Controls.Add(ver);
            brand.Controls.Add(by);
            brand.Controls.Add(logo2);
            brand.Controls.Add(logo);

            navList = new FlowLayoutPanel();
            navList.Dock = DockStyle.Fill;
            navList.FlowDirection = FlowDirection.TopDown;
            navList.WrapContents = false;
            navList.AutoScroll = true;
            navList.BackColor = Theme.Side;
            navList.Padding = new Padding(0, 8, 0, 0);

            Panel footer = new Panel();
            footer.Dock = DockStyle.Fill;
            footer.BackColor = Theme.Side;

            Button lang = Theme.Flat(Loc.T("nav.lang"), Theme.Accent);
            lang.Dock = DockStyle.Top;
            lang.Height = 36;
            lang.Click += delegate
            {
                if (busy)
                {
                    MessageBox.Show(Loc.T("common.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                Loc.Lang = Loc.Lang == 0 ? 1 : 0;
                BuildShell();
                ShowView(currentView);
            };

            Button exit = Theme.Flat(Loc.T("nav.exit"), Theme.Red);
            exit.Dock = DockStyle.Top;
            exit.Height = 36;
            exit.Click += delegate { Close(); };

            Panel spacer = new Panel();
            spacer.Dock = DockStyle.Top;
            spacer.Height = 8;
            spacer.BackColor = Theme.Side;

            footer.Controls.Add(exit);
            footer.Controls.Add(spacer);
            footer.Controls.Add(lang);

            sideLayout.Controls.Add(brand, 0, 0);
            sideLayout.Controls.Add(navList, 0, 1);
            sideLayout.Controls.Add(footer, 0, 2);
            side.Controls.Add(sideLayout);

            TableLayoutPanel content = new TableLayoutPanel();
            content.Dock = DockStyle.Fill;
            content.ColumnCount = 1;
            content.RowCount = 2;
            content.BackColor = Theme.Bg;
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

            host = new Panel();
            host.Dock = DockStyle.Fill;
            host.BackColor = Theme.Bg;

            Panel statusPanel = new Panel();
            statusPanel.Dock = DockStyle.Fill;
            statusPanel.BackColor = Theme.Side;

            cancelButton = Theme.Flat(Loc.T("common.cancel"), Theme.Red);
            cancelButton.Dock = DockStyle.Right;
            cancelButton.Width = 110;
            cancelButton.Height = 30;
            cancelButton.Visible = false;
            cancelButton.Enabled = false;
            cancelButton.Click += delegate { CancelCurrent(); };

            statusLabel = Theme.Label(Loc.T("common.ready"), 8.5f, false, Theme.Muted);
            statusLabel.Dock = DockStyle.Fill;
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            statusLabel.Padding = new Padding(28, 0, 16, 0);
            statusLabel.BackColor = Theme.Side;

            statusPanel.Controls.Add(statusLabel);
            statusPanel.Controls.Add(cancelButton);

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
            AddNav(Loc.T("nav.dashboard"), ViewDash);
            AddNav(Loc.T("nav.activate"), ViewActivate);
            AddNav(Loc.T("nav.ctt"), ViewCtt);
            AddNav(Loc.T("nav.repair"), ViewRepair);
            AddNav(Loc.T("nav.cleaner"), ViewCleaner);
            AddNav(Loc.T("nav.info"), ViewInfo);
            AddNav(Loc.T("nav.tools"), ViewTools);
        }

        private void AddNav(string text, int view)
        {
            bool active = currentView == view;
            Button b = new Button();
            b.Text = "  " + text;
            b.Width = 186;
            b.Height = 42;
            b.Margin = new Padding(0, 2, 0, 2);
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = active ? Theme.PanelHover : Theme.Side;
            b.ForeColor = active ? Theme.Accent : Theme.Text;
            b.Font = Theme.Font(9.75f, active);
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
            b.Click += delegate { ShowView(view); };
            b.MouseEnter += delegate
            {
                if (currentView != view) b.BackColor = Theme.Panel;
            };
            b.MouseLeave += delegate
            {
                if (currentView != view) b.BackColor = Theme.Side;
            };
            navList.Controls.Add(b);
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
            page.Padding = new Padding(28, 22, 28, 18);
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label t = Theme.Label(title, 18f, true, Theme.Text);
            t.Dock = DockStyle.Fill;
            t.TextAlign = ContentAlignment.MiddleLeft;

            Label s = Theme.Label(subtitle, 9f, false, Theme.Muted);
            s.Dock = DockStyle.Fill;
            s.TextAlign = ContentAlignment.TopLeft;

            body = new Panel();
            body.Dock = DockStyle.Fill;
            body.BackColor = Theme.Bg;
            body.Padding = new Padding(0, 14, 0, 0);

            page.Controls.Add(t, 0, 0);
            page.Controls.Add(s, 0, 1);
            page.Controls.Add(body, 0, 2);
            return page;
        }

        private void SetStatus(string text)
        {
            if (statusLabel == null || statusLabel.IsDisposed) return;
            if (statusLabel.InvokeRequired) statusLabel.BeginInvoke((MethodInvoker)delegate { statusLabel.Text = text; });
            else statusLabel.Text = text;
        }

        private void SetBusy(bool value)
        {
            busy = value;
            SetButtonsEnabled(host, !value);
            SetButtonsEnabled(navList, !value);
            UpdateCancelButton();
        }

        private static void SetButtonsEnabled(Control parent, bool enabled)
        {
            if (parent == null) return;
            foreach (Control c in parent.Controls)
            {
                Button b = c as Button;
                if (b != null) b.Enabled = enabled;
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
            UpdateCancelButton();
        }

        private void UpdateCancelButton()
        {
            if (cancelButton == null || cancelButton.IsDisposed) return;
            bool active = busy && cancelSource != null;
            cancelButton.Visible = active;
            cancelButton.Enabled = active && !cancelSource.IsCancellationRequested;
        }

        private Panel ProgressPanel(out ProgressBar bar, out Label label)
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.BackColor = Theme.Bg;

            bar = new ProgressBar();
            bar.Dock = DockStyle.Top;
            bar.Height = 14;
            bar.Minimum = 0;
            bar.Maximum = 100;
            bar.Style = ProgressBarStyle.Continuous;

            label = Theme.Label(Loc.T("common.ready"), 9f, false, Theme.Muted);
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.BottomLeft;

            panel.Controls.Add(label);
            panel.Controls.Add(bar);
            return panel;
        }

        private void SetProgress(ProgressBar bar, Label label, int value, string text)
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

        private void SetProgressMarquee(ProgressBar bar, Label label, string text)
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

        private void OpenActivate()
        {
            DialogResult r = MessageBox.Show(Loc.T("activate.confirm"), Loc.T("activate.title"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;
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
