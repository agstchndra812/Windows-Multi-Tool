using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Wmt
{
    public partial class MainForm
    {
        private static readonly string HostsPath =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),
                         "drivers", "etc", "hosts");

        private RichTextBox hostsEditor;

        private Control BuildHosts()
        {
            Panel body;
            TableLayoutPanel page = Page(Loc.T("hosts.title"), Loc.T("hosts.sub"), out body);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 3;
            layout.BackColor = Theme.Bg;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.BackColor = Theme.Bg;
            buttons.WrapContents = false;

            Button save = Theme.Flat(Loc.T("hosts.save"), Theme.Green);
            save.Width = 110;
            save.Margin = new Padding(0, 0, 10, 8);
            save.Click += delegate { SaveHosts(); };

            Button reload = Theme.Flat(Loc.T("hosts.reload"), Theme.Accent);
            reload.Width = 120;
            reload.Margin = new Padding(0, 0, 10, 8);
            reload.Click += delegate { LoadHosts(); };

            Button openFolder = Theme.Flat(Loc.T("hosts.openFolder"), Theme.Accent2);
            openFolder.Width = 140;
            openFolder.Margin = new Padding(0, 0, 0, 8);
            openFolder.Click += delegate
            {
                try { System.Diagnostics.Process.Start("explorer.exe", "/select,\"" + HostsPath + "\""); } catch { }
            };

            buttons.Controls.Add(save);
            buttons.Controls.Add(reload);
            buttons.Controls.Add(openFolder);

            Surface noteBg = new Surface();
            noteBg.Dock = DockStyle.Fill;
            noteBg.FillColor = Theme.Panel;
            noteBg.BackColor = Theme.Panel;
            noteBg.AccentStripe = Theme.Yellow;
            noteBg.Radius = 10;
            noteBg.Padding = new Padding(14, 8, 14, 8);
            noteBg.Margin = new Padding(0, 0, 0, 8);
            Label note = Theme.Label(Loc.T("hosts.note"), 8.5f, false, Theme.Muted);
            note.Dock = DockStyle.Fill;
            note.TextAlign = ContentAlignment.MiddleLeft;
            noteBg.Controls.Add(note);

            hostsEditor = new RichTextBox();
            hostsEditor.Dock = DockStyle.Fill;
            hostsEditor.BackColor = Color.FromArgb(8, 13, 24);
            hostsEditor.ForeColor = Color.FromArgb(203, 213, 225);
            hostsEditor.BorderStyle = BorderStyle.None;
            hostsEditor.Font = new Font("Consolas", 10f);
            hostsEditor.WordWrap = false;
            hostsEditor.ScrollBars = RichTextBoxScrollBars.Both;
            hostsEditor.DetectUrls = false;

            layout.Controls.Add(buttons, 0, 0);
            layout.Controls.Add(noteBg, 0, 1);
            layout.Controls.Add(hostsEditor, 0, 2);
            body.Controls.Add(layout);

            LoadHosts();
            return page;
        }

        private void LoadHosts()
        {
            try
            {
                hostsEditor.Text = File.ReadAllText(HostsPath);
                SetStatus(Loc.T("common.ready"));
            }
            catch (Exception ex)
            {
                hostsEditor.Text = "# " + ex.Message;
                SetStatus(ex.Message);
            }
        }

        private void SaveHosts()
        {
            try
            {
                File.WriteAllText(HostsPath, hostsEditor.Text);
                SetStatus(Loc.T("hosts.saved"));
                MessageBox.Show(Loc.T("hosts.saved"), Loc.T("hosts.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show(Loc.T("hosts.saveFail"), Loc.T("hosts.title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SetStatus(Loc.T("hosts.saveFail"));
            }
        }
    }
}
