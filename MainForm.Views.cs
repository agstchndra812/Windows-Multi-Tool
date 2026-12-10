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

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 2;
            layout.BackColor = Theme.Bg;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 168));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            HeroBanner hero = new HeroBanner(
                Loc.T("dash.chip.repair"),
                Loc.T("dash.chip.clean"),
                Loc.T("dash.chip.live"),
                Loc.T("dash.chip.cancel"));
            hero.Dock = DockStyle.Fill;
            hero.Margin = new Padding(0, 0, 0, 14);

            TableLayoutPanel cards = new TableLayoutPanel();
            cards.Dock = DockStyle.Fill;
            cards.ColumnCount = 3;
            cards.RowCount = 2;
            cards.BackColor = Theme.Bg;
            cards.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.334f));
            cards.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            cards.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            AddCard(cards, 0, 0, Loc.T("card.activate.title"), Loc.T("card.activate.desc"), Theme.Yellow, delegate { ShowView(ViewActivate); }, Theme.IconActivate);
            AddCard(cards, 1, 0, Loc.T("card.ctt.title"), Loc.T("card.ctt.desc"), Color.FromArgb(251, 146, 60), delegate { ShowView(ViewCtt); }, Theme.IconCtt);
            AddCard(cards, 2, 0, Loc.T("card.repair.title"), Loc.T("card.repair.desc"), Theme.Accent, delegate { ShowView(ViewRepair); }, Theme.IconRepair);
            AddCard(cards, 0, 1, Loc.T("card.cleaner.title"), Loc.T("card.cleaner.desc"), Theme.Green, delegate { ShowView(ViewCleaner); }, Theme.IconCleaner);
            AddCard(cards, 1, 1, Loc.T("card.info.title"), Loc.T("card.info.desc"), Color.FromArgb(167, 139, 250), delegate { ShowView(ViewInfo); }, Theme.IconInfo);
            AddCard(cards, 2, 1, Loc.T("card.tools.title"), Loc.T("card.tools.desc"), Theme.Pink, delegate { ShowView(ViewTools); }, Theme.IconTools);

            layout.Controls.Add(hero, 0, 0);
            layout.Controls.Add(cards, 0, 1);
            body.Controls.Add(layout);

            EventHandler reflow = null;
            reflow = delegate
            {
                int w = cards.ClientSize.Width;
                int cols = w < 560 ? 1 : (w < 820 ? 2 : 3);
                if (cards.ColumnCount == cols) return;
                cards.SuspendLayout();
                cards.ColumnCount = cols;
                cards.ColumnStyles.Clear();
                for (int i = 0; i < cols; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / cols));
                int rows = (int)Math.Ceiling(cards.Controls.Count / (double)cols);
                cards.RowCount = rows;
                cards.RowStyles.Clear();
                for (int r = 0; r < rows; r++) cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));
                Control[] items = new Control[cards.Controls.Count];
                cards.Controls.CopyTo(items, 0);
                cards.Controls.Clear();
                for (int i = 0; i < items.Length; i++)
                {
                    items[i].Margin = new Padding(0, 0, (i % cols == cols - 1) ? 0 : 12, 12);
                    cards.Controls.Add(items[i], i % cols, i / cols);
                }
                cards.ResumeLayout();
            };
            cards.SizeChanged += reflow;
            reflow(cards, EventArgs.Empty);
            return page;
        }

        private void AddCard(TableLayoutPanel cards, int col, int row, string title, string desc, Color accent, EventHandler onClick, string glyph)
        {
            Card card = new Card(title, desc, accent, onClick, glyph);
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(0, 0, 12, 12);
            cards.Controls.Add(card, col, row);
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


