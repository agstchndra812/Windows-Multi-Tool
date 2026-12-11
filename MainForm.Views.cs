using System;
using System.Drawing;
using System.Windows.Forms;

namespace Wmt
{
    public partial class MainForm
    {
        private Control BuildDashboard()
        {
            Panel body;
            TableLayoutPanel page = Page(Loc.T("dash.title"), Loc.T("dash.sub"), out body);

            Panel scroll = new Panel();
            scroll.Dock = DockStyle.Fill;
            scroll.AutoScroll = true;
            scroll.BackColor = Theme.Bg;

            TableLayoutPanel cards = new TableLayoutPanel();
            cards.Location = new Point(0, 0);
            cards.ColumnCount = 2;
            cards.RowCount = 0;
            cards.BackColor = Theme.Bg;
            cards.GrowStyle = TableLayoutPanelGrowStyle.AddRows;

            AddCard(cards, Loc.T("card.activate.title"), Loc.T("card.activate.desc"), delegate { ShowView(ViewActivate); }, Theme.IconActivate);
            AddCard(cards, Loc.T("card.ctt.title"), Loc.T("card.ctt.desc"), delegate { ShowView(ViewCtt); }, Theme.IconCtt);
            AddCard(cards, Loc.T("card.repair.title"), Loc.T("card.repair.desc"), delegate { ShowView(ViewRepair); }, Theme.IconRepair);
            AddCard(cards, Loc.T("card.cleaner.title"), Loc.T("card.cleaner.desc"), delegate { ShowView(ViewCleaner); }, Theme.IconCleaner);
            AddCard(cards, Loc.T("card.info.title"), Loc.T("card.info.desc"), delegate { ShowView(ViewInfo); }, Theme.IconInfo);
            AddCard(cards, Loc.T("card.tools.title"), Loc.T("card.tools.desc"), delegate { ShowView(ViewTools); }, Theme.IconTools);
            AddCard(cards, Loc.T("card.startup.title"), Loc.T("card.startup.desc"), delegate { ShowView(ViewStartup); }, Theme.IconStartup);
            AddCard(cards, Loc.T("card.network.title"), Loc.T("card.network.desc"), delegate { ShowView(ViewNetwork); }, Theme.IconNetwork);
            AddCard(cards, Loc.T("card.processes.title"), Loc.T("card.processes.desc"), delegate { ShowView(ViewProcesses); }, Theme.IconProcesses);
            AddCard(cards, Loc.T("card.hosts.title"), Loc.T("card.hosts.desc"), delegate { ShowView(ViewHosts); }, Theme.IconHosts);
            AddCard(cards, Loc.T("card.envvars.title"), Loc.T("card.envvars.desc"), delegate { ShowView(ViewEnvVars); }, Theme.IconEnvVars);
            AddCard(cards, Loc.T("card.telemetry.title"), Loc.T("card.telemetry.desc"), delegate { ShowView(ViewTelemetry); }, Theme.IconTelemetry);

            scroll.Controls.Add(cards);
            body.Controls.Add(scroll);
            Theme.AttachScroll(body, scroll);

            int lastCols = -1;
            int lastW = -1;
            EventHandler reflow = null;
            reflow = delegate
            {
                int w = scroll.ClientSize.Width - 4;
                if (scroll.VerticalScroll.Visible) w -= SystemInformation.VerticalScrollBarWidth;
                if (w < 300) w = 300;
                int cols = w < 620 ? 1 : (w < 1100 ? 2 : 3);
                int rows = (int)Math.Ceiling(cards.Controls.Count / (double)cols);
                int rowH = 124;
                if (cols == lastCols && w == lastW) return;
                lastCols = cols;
                lastW = w;

                cards.SuspendLayout();
                cards.Width = w;
                cards.Height = rows * rowH;
                cards.ColumnCount = cols;
                cards.ColumnStyles.Clear();
                for (int i = 0; i < cols; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / cols));
                cards.RowCount = rows;
                cards.RowStyles.Clear();
                for (int r = 0; r < rows; r++) cards.RowStyles.Add(new RowStyle(SizeType.Absolute, rowH));

                Control[] items = new Control[cards.Controls.Count];
                cards.Controls.CopyTo(items, 0);
                cards.Controls.Clear();
                for (int i = 0; i < items.Length; i++)
                {
                    bool lastCol = (i % cols == cols - 1);
                    bool lastRow = (i / cols == rows - 1);
                    items[i].Margin = new Padding(0, 0, lastCol ? 0 : 12, lastRow ? 0 : 12);
                    items[i].Dock = DockStyle.Fill;
                    cards.Controls.Add(items[i], i % cols, i / cols);
                }
                cards.ResumeLayout(true);
            };
            scroll.SizeChanged += reflow;
            scroll.Layout += delegate { reflow(scroll, EventArgs.Empty); };
            scroll.HandleCreated += delegate { lastCols = -1; lastW = -1; reflow(scroll, EventArgs.Empty); };
            return page;
        }

        private void AddCard(TableLayoutPanel cards, string title, string desc, EventHandler onClick, string glyph)
        {
            Card card = new Card(title, desc, Theme.Text, onClick, glyph);
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(0, 0, 12, 12);
            cards.Controls.Add(card);
        }

        private Control BuildActivate()
        {
            Panel body;
            TableLayoutPanel page = Page(Loc.T("activate.title"), Loc.T("activate.sub"), out body);

            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.Dock = DockStyle.Fill;
            flow.FlowDirection = FlowDirection.TopDown;
            flow.WrapContents = false;
            flow.AutoScroll = true;
            flow.BackColor = Theme.Bg;
            flow.Padding = new Padding(0, 6, 0, 0);

            Label intro = Theme.Label(Loc.T("activate.body"), 10.5f, false, Theme.Text);
            intro.AutoSize = true;
            intro.MaximumSize = new Size(900, 0);
            intro.Margin = new Padding(0, 0, 0, 18);

            Label source = Theme.Label(Loc.T("activate.source") + ": massgravel / Microsoft-Activation-Scripts", 9f, true, Theme.Accent);
            source.AutoSize = true;
            source.Margin = new Padding(0, 0, 0, 4);

            Label link = Theme.Label("https://github.com/massgravel/microsoft-activation-scripts", 9f, false, Theme.Muted);
            link.AutoSize = true;
            link.MaximumSize = new Size(900, 0);
            link.Margin = new Padding(0, 0, 0, 18);

            FlowLayoutPanel actions = new FlowLayoutPanel();
            actions.AutoSize = true;
            actions.WrapContents = true;
            actions.BackColor = Theme.Bg;
            actions.Margin = new Padding(0, 0, 0, 0);

            Button run = Theme.Flat(Loc.T("activate.run"), Theme.Yellow);
            run.Width = 190;
            run.Margin = new Padding(0, 0, 10, 8);
            run.Click += delegate { LaunchActivate(); };

            Button github = Theme.Flat(Loc.T("activate.github"), Theme.Accent2);
            github.Width = 150;
            github.Margin = new Padding(0, 0, 0, 8);
            github.Click += delegate { OpenActivateRepo(); };

            actions.Controls.Add(run);
            actions.Controls.Add(github);

            flow.Controls.Add(intro);
            flow.Controls.Add(Callout(Loc.T("activate.note"), Theme.Yellow, 152));
            flow.Controls.Add(source);
            flow.Controls.Add(link);
            flow.Controls.Add(actions);
            body.Controls.Add(flow);
            Theme.MakeResponsive(flow, 860);
            Theme.AttachScroll(body, flow);
            return page;
        }

        private Control BuildCtt()
        {
            Panel body;
            TableLayoutPanel page = Page(Loc.T("ctt.title"), Loc.T("ctt.sub"), out body);

            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.Dock = DockStyle.Fill;
            flow.FlowDirection = FlowDirection.TopDown;
            flow.WrapContents = false;
            flow.AutoScroll = true;
            flow.BackColor = Theme.Bg;
            flow.Padding = new Padding(0, 6, 0, 0);

            Label intro = Theme.Label(Loc.T("ctt.body"), 10.5f, false, Theme.Text);
            intro.AutoSize = true;
            intro.MaximumSize = new Size(900, 0);
            intro.Margin = new Padding(0, 0, 0, 18);

            Label source = Theme.Label(Loc.T("activate.source") + ": christitustech / winutil", 9f, true, Theme.Accent);
            source.AutoSize = true;
            source.Margin = new Padding(0, 0, 0, 4);

            Label link = Theme.Label("https://github.com/christitustech/winutil", 9f, false, Theme.Muted);
            link.AutoSize = true;
            link.MaximumSize = new Size(900, 0);
            link.Margin = new Padding(0, 0, 0, 18);

            FlowLayoutPanel actions = new FlowLayoutPanel();
            actions.AutoSize = true;
            actions.WrapContents = true;
            actions.BackColor = Theme.Bg;
            actions.Margin = new Padding(0, 0, 0, 0);

            Button launch = Theme.Flat(Loc.T("ctt.launch"), Color.FromArgb(251, 146, 60));
            launch.Width = 190;
            launch.Margin = new Padding(0, 0, 10, 8);
            launch.Click += delegate { LaunchCtt(); };

            Button github = Theme.Flat(Loc.T("ctt.github"), Theme.Accent2);
            github.Width = 150;
            github.Margin = new Padding(0, 0, 0, 8);
            github.Click += delegate { OpenCttRepo(); };

            actions.Controls.Add(launch);
            actions.Controls.Add(github);

            flow.Controls.Add(intro);
            flow.Controls.Add(Callout(Loc.T("ctt.note"), Color.FromArgb(251, 146, 60), 132));
            flow.Controls.Add(source);
            flow.Controls.Add(link);
            flow.Controls.Add(actions);
            body.Controls.Add(flow);
            Theme.MakeResponsive(flow, 860);
            Theme.AttachScroll(body, flow);
            return page;
        }

        private Control Callout(string text, Color accent, int height)
        {
            Surface card = new Surface();
            card.Width = 700;
            card.Height = height;
            card.MinimumSize = new Size(320, height);
            card.FillColor = Theme.Panel;
            card.BackColor = Theme.Panel;
            card.AccentStripe = accent;
            card.Radius = 14;
            card.Padding = new Padding(22, 14, 18, 12);
            card.Margin = new Padding(0, 0, 0, 16);

            Label body = Theme.Label(text, 9.5f, false, Theme.Muted);
            body.BackColor = Theme.Panel;
            body.Dock = DockStyle.Fill;
            body.TextAlign = ContentAlignment.MiddleLeft;

            card.Controls.Add(body);

            EventHandler relayout = null;
            relayout = delegate
            {
                int innerW = Math.Max(100, card.ClientSize.Width - card.Padding.Horizontal);
                Size proposed = new Size(innerW, 10000);
                Size measured = TextRenderer.MeasureText(body.Text, body.Font, proposed, TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
                int needed = measured.Height + card.Padding.Vertical + 10;
                if (needed < height) needed = height;
                if (card.Height != needed) card.Height = needed;
            };
            card.SizeChanged += relayout;
            body.TextChanged += relayout;
            return card;
        }
    }
}


