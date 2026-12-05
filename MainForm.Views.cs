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

            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.Dock = DockStyle.Fill;
            flow.BackColor = Theme.Bg;
            flow.WrapContents = true;
            flow.AutoScroll = true;
            flow.Padding = new Padding(0, 6, 0, 0);

            flow.Controls.Add(new Card(Loc.T("card.activate.title"), Loc.T("card.activate.desc"), Theme.Yellow,
                delegate { OpenActivate(); }));
            flow.Controls.Add(new Card(Loc.T("card.ctt.title"), Loc.T("card.ctt.desc"), Color.FromArgb(251, 146, 60),
                delegate { ShowView(ViewCtt); }));
            flow.Controls.Add(new Card(Loc.T("card.repair.title"), Loc.T("card.repair.desc"), Theme.Accent,
                delegate { ShowView(ViewRepair); }));
            flow.Controls.Add(new Card(Loc.T("card.cleaner.title"), Loc.T("card.cleaner.desc"), Theme.Green,
                delegate { ShowView(ViewCleaner); }));
            flow.Controls.Add(new Card(Loc.T("card.info.title"), Loc.T("card.info.desc"), Color.FromArgb(167, 139, 250),
                delegate { ShowView(ViewInfo); }));
            flow.Controls.Add(new Card(Loc.T("card.tools.title"), Loc.T("card.tools.desc"), Color.FromArgb(244, 114, 182),
                delegate { ShowView(ViewTools); }));

            body.Controls.Add(flow);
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
            flow.Padding = new Padding(0, 8, 0, 0);

            Label intro = Theme.Label(Loc.T("activate.body"), 10.5f, false, Theme.Text);
            intro.AutoSize = true;
            intro.MaximumSize = new Size(660, 0);
            intro.Margin = new Padding(0, 0, 0, 18);

            Label source = Theme.Label(Loc.T("activate.source") + ": massgravel / Microsoft-Activation-Scripts", 9f, true, Theme.Accent);
            source.AutoSize = true;
            source.Margin = new Padding(0, 0, 0, 6);

            Label link = Theme.Label("https://github.com/massgravel/microsoft-activation-scripts", 9f, false, Theme.Muted);
            link.AutoSize = true;
            link.Margin = new Padding(0, 0, 0, 18);

            Label note = Theme.Label(Loc.T("activate.note"), 9f, false, Theme.Muted);
            note.AutoSize = true;
            note.MaximumSize = new Size(660, 0);
            note.Margin = new Padding(0, 0, 0, 22);

            Button open = Theme.Flat(Loc.T("activate.open"), Theme.Yellow);
            open.Width = 190;
            open.Margin = new Padding(0, 0, 0, 0);
            open.Click += delegate { OpenActivate(); };

            flow.Controls.Add(intro);
            flow.Controls.Add(source);
            flow.Controls.Add(link);
            flow.Controls.Add(note);
            flow.Controls.Add(open);
            body.Controls.Add(flow);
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
            flow.Padding = new Padding(0, 8, 0, 0);

            Label intro = Theme.Label(Loc.T("ctt.body"), 10.5f, false, Theme.Text);
            intro.AutoSize = true;
            intro.MaximumSize = new Size(660, 0);
            intro.Margin = new Padding(0, 0, 0, 18);

            Label source = Theme.Label(Loc.T("activate.source") + ": christitustech / winutil", 9f, true, Theme.Accent);
            source.AutoSize = true;
            source.Margin = new Padding(0, 0, 0, 6);

            Label link = Theme.Label("https://github.com/christitustech/winutil", 9f, false, Theme.Muted);
            link.AutoSize = true;
            link.Margin = new Padding(0, 0, 0, 18);

            Label note = Theme.Label(Loc.T("ctt.note"), 9f, false, Theme.Muted);
            note.AutoSize = true;
            note.MaximumSize = new Size(660, 0);
            note.Margin = new Padding(0, 0, 0, 22);

            FlowLayoutPanel actions = new FlowLayoutPanel();
            actions.AutoSize = true;
            actions.WrapContents = true;
            actions.BackColor = Theme.Bg;
            actions.Margin = new Padding(0, 0, 0, 0);

            Button launch = Theme.Flat(Loc.T("ctt.launch"), Color.FromArgb(251, 146, 60));
            launch.Width = 190;
            launch.Margin = new Padding(0, 0, 10, 0);
            launch.Click += delegate { LaunchCtt(); };

            Button github = Theme.Flat(Loc.T("ctt.github"), Theme.Panel);
            github.Width = 150;
            github.Margin = new Padding(0, 0, 0, 0);
            github.Click += delegate { OpenCttRepo(); };

            actions.Controls.Add(launch);
            actions.Controls.Add(github);

            flow.Controls.Add(intro);
            flow.Controls.Add(source);
            flow.Controls.Add(link);
            flow.Controls.Add(note);
            flow.Controls.Add(actions);
            body.Controls.Add(flow);
            return page;
        }
    }
}
