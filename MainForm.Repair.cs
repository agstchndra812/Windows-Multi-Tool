using System;
using System.Drawing;
using System.Windows.Forms;

namespace Wmt
{
    public partial class MainForm
    {
        private ProgressBar repairBar;
        private Label repairLabel;

        private Control BuildRepair()
        {
            Panel body;
            TableLayoutPanel page = Page(Loc.T("repair.title"), Loc.T("repair.sub"), out body);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 4;
            layout.BackColor = Theme.Bg;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 108));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.BackColor = Theme.Bg;
            buttons.WrapContents = true;
            buttons.Padding = new Padding(0, 0, 0, 4);

            Button auto = Theme.Flat(Loc.T("repair.auto"), Theme.Green);
            auto.Width = 180;
            auto.Margin = new Padding(0, 0, 10, 8);
            auto.Click += delegate
            {
                if (MessageBox.Show(Loc.T("repair.confirmAuto"), Loc.T("repair.auto"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                RunSequence(Loc.T("repair.auto"), new string[]
                {
                    "DISM /Online /Cleanup-Image /CheckHealth",
                    "DISM /Online /Cleanup-Image /ScanHealth",
                    "DISM /Online /Cleanup-Image /RestoreHealth",
                    "sfc /scannow"
                });
            };

            buttons.Controls.Add(auto);
            buttons.Controls.Add(RepairButton(Loc.T("repair.check"), Loc.T("repair.checkDesc"), "DISM /Online /Cleanup-Image /CheckHealth"));
            buttons.Controls.Add(RepairButton(Loc.T("repair.scan"), Loc.T("repair.scanDesc"), "DISM /Online /Cleanup-Image /ScanHealth"));
            buttons.Controls.Add(RepairButton(Loc.T("repair.restore"), Loc.T("repair.restoreDesc"), "DISM /Online /Cleanup-Image /RestoreHealth"));
            buttons.Controls.Add(RepairButton(Loc.T("repair.sfc"), Loc.T("repair.sfcDesc"), "sfc /scannow"));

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

            RichTextBox log = NewLogBox();
            activeLog = log;

            Panel progress = ProgressPanel(out repairBar, out repairLabel);

            layout.Controls.Add(buttons, 0, 0);
            layout.Controls.Add(progress, 0, 1);
            layout.Controls.Add(header, 0, 2);
            layout.Controls.Add(log, 0, 3);
            body.Controls.Add(layout);
            return page;
        }

        private Button RepairButton(string text, string tip, string command)
        {
            Button b = Theme.Flat(text, Theme.Accent);
            b.Width = 160;
            b.Margin = new Padding(0, 0, 10, 8);
            tips.SetToolTip(b, tip);
            b.Click += delegate { RunSequence(text, new string[] { command }); };
            return b;
        }

        private RichTextBox NewLogBox()
        {
            RichTextBox box = new RichTextBox();
            box.Dock = DockStyle.Fill;
            box.BackColor = Color.FromArgb(8, 13, 24);
            box.ForeColor = Color.FromArgb(203, 213, 225);
            box.BorderStyle = BorderStyle.None;
            box.Font = new Font("Consolas", 9f);
            box.ReadOnly = true;
            box.WordWrap = false;
            box.ScrollBars = RichTextBoxScrollBars.Both;
            box.DetectUrls = false;
            box.HideSelection = false;
            return box;
        }
    }
}
