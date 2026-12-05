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
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 154));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            HeroBanner hero = new HeroBanner(
                Loc.T("dash.chip.repair"),
                Loc.T("dash.chip.clean"),
                Loc.T("dash.chip.live"),
                Loc.T("dash.chip.cancel"));
            hero.Dock = DockStyle.Fill;
            hero.Margin = new Padding(0, 0, 0, 12);

            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.Dock = DockStyle.Fill;
            flow.BackColor = Theme.Bg;
            flow.WrapContents = true;
            flow.AutoScroll = true;
            flow.Padding = new Padding(0, 0, 0, 0);

            flow.Controls.Add(new Card(Loc.T("card.activate.title"), Loc.T("card.activate.desc"), Theme.Yellow,
                delegate { ShowView(ViewActivate); }, Theme.IconActivate));
            flow.Controls.Add(new Card(Loc.T("card.ctt.title"), Loc.T("card.ctt.desc"), Color.FromArgb(251, 146, 60),
                delegate { ShowView(ViewCtt); }, Theme.IconCtt));
            flow.Controls.Add(new Card(Loc.T("card.repair.title"), Loc.T("card.repair.desc"), Theme.Accent,
                delegate { ShowView(ViewRepair); }, Theme.IconRepair));
            flow.Controls.Add(new Card(Loc.T("card.cleaner.title"), Loc.T("card.cleaner.desc"), Theme.Green,
                delegate { ShowView(ViewCleaner); }, Theme.IconCleaner));
            flow.Controls.Add(new Card(Loc.T("card.info.title"), Loc.T("card.info.desc"), Color.FromArgb(167, 139, 250),
                delegate { ShowView(ViewInfo); }, Theme.IconInfo));
            flow.Controls.Add(new Card(Loc.T("card.tools.title"), Loc.T("card.tools.desc"), Theme.Pink,
                delegate { ShowView(ViewTools); }, Theme.IconTools));

            layout.Controls.Add(hero, 0, 0);
            layout.Controls.Add(flow, 0, 1);
            body.Controls.Add(layout);
            Theme.AttachScroll(body, flow);
            return page;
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
            intro.MaximumSize = new Size(700, 0);
            intro.Margin = new Padding(0, 0, 0, 18);

            Label source = Theme.Label(Loc.T("activate.source") + ": massgravel / Microsoft-Activation-Scripts", 9f, true, Theme.Accent);
            source.AutoSize = true;
            source.Margin = new Padding(0, 0, 0, 4);

            Label link = Theme.Label("https://github.com/massgravel/microsoft-activation-scripts", 9f, false, Theme.Muted);
            link.AutoSize = true;
            link.Margin = new Padding(0, 0, 0, 18);

            FlowLayoutPanel actions = new FlowLayoutPanel();
            actions.AutoSize = true;
            actions.WrapContents = true;
            actions.BackColor = Theme.Bg;
            actions.Margin = new Padding(0, 0, 0, 0);

            Button run = Theme.Flat(Loc.T("activate.run"), Theme.Yellow);
            run.Width = 190;
            run.Margin = new Padding(0, 0, 10, 0);
            run.Click += delegate { LaunchActivate(); };

            Button github = Theme.Flat(Loc.T("activate.github"), Theme.Accent2);
            github.Width = 150;
            github.Margin = new Padding(0, 0, 0, 0);
            github.Click += delegate { OpenActivateRepo(); };

            actions.Controls.Add(run);
            actions.Controls.Add(github);

            flow.Controls.Add(intro);
            flow.Controls.Add(Callout(Loc.T("activate.note"), Theme.Yellow, 132));
            flow.Controls.Add(source);
            flow.Controls.Add(link);
            flow.Controls.Add(actions);
            body.Controls.Add(flow);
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
            intro.MaximumSize = new Size(700, 0);
            intro.Margin = new Padding(0, 0, 0, 18);

            Label source = Theme.Label(Loc.T("activate.source") + ": christitustech / winutil", 9f, true, Theme.Accent);
            source.AutoSize = true;
            source.Margin = new Padding(0, 0, 0, 4);

            Label link = Theme.Label("https://github.com/christitustech/winutil", 9f, false, Theme.Muted);
            link.AutoSize = true;
            link.Margin = new Padding(0, 0, 0, 18);

            FlowLayoutPanel actions = new FlowLayoutPanel();
            actions.AutoSize = true;
            actions.WrapContents = true;
            actions.BackColor = Theme.Bg;
            actions.Margin = new Padding(0, 0, 0, 0);

            Button launch = Theme.Flat(Loc.T("ctt.launch"), Color.FromArgb(251, 146, 60));
            launch.Width = 190;
            launch.Margin = new Padding(0, 0, 10, 0);
            launch.Click += delegate { LaunchCtt(); };

            Button github = Theme.Flat(Loc.T("ctt.github"), Theme.Accent2);
            github.Width = 150;
            github.Margin = new Padding(0, 0, 0, 0);
            github.Click += delegate { OpenCttRepo(); };

            actions.Controls.Add(launch);
            actions.Controls.Add(github);

            flow.Controls.Add(intro);
            flow.Controls.Add(Callout(Loc.T("ctt.note"), Color.FromArgb(251, 146, 60), 132));
            flow.Controls.Add(source);
            flow.Controls.Add(link);
            flow.Controls.Add(actions);
            body.Controls.Add(flow);
            Theme.AttachScroll(body, flow);
            return page;
        }

        private Control Callout(string text, Color accent, int height)
        {
            Surface card = new Surface();
            card.Width = 700;
            card.Height = height;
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
            return card;
        }
    }
}
