using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Wmt
{
    internal sealed class EnvVarItem
    {
        public string Name = "";
        public string Value = "";
        public bool IsSystem;
    }

    public partial class MainForm
    {
        private ListView envList;
        private bool envShowSystem = false;

        private Control BuildEnvVars()
        {
            Panel body;
            TableLayoutPanel page = Page(Loc.T("env.title"), Loc.T("env.sub"), out body);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 2;
            layout.BackColor = Theme.Bg;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.BackColor = Theme.Bg;
            buttons.WrapContents = false;

            Button userBtn = Theme.Flat(Loc.T("env.user"), Theme.Accent);
            userBtn.Width = 160;
            userBtn.Margin = new Padding(0, 0, 10, 8);
            userBtn.Click += delegate { envShowSystem = false; LoadEnvVars(); };

            Button sysBtn = Theme.Flat(Loc.T("env.system"), Theme.Yellow);
            sysBtn.Width = 160;
            sysBtn.Margin = new Padding(0, 0, 10, 8);
            sysBtn.Click += delegate { envShowSystem = true; LoadEnvVars(); };

            Button addBtn = Theme.Flat(Loc.T("env.add"), Theme.Green);
            addBtn.Width = 100;
            addBtn.Margin = new Padding(0, 0, 10, 8);
            addBtn.Click += delegate { EditEnvVar(null); };

            Button editBtn = Theme.Flat(Loc.T("env.edit"), Theme.Accent2);
            editBtn.Width = 90;
            editBtn.Margin = new Padding(0, 0, 10, 8);
            editBtn.Click += delegate
            {
                if (envList != null && envList.SelectedItems.Count > 0)
                    EditEnvVar(envList.SelectedItems[0].Tag as EnvVarItem);
            };

            Button delBtn = Theme.Flat(Loc.T("env.delete"), Theme.Red);
            delBtn.Width = 90;
            delBtn.Margin = new Padding(0, 0, 0, 8);
            delBtn.Click += delegate { DeleteEnvVar(); };

            buttons.Controls.Add(userBtn);
            buttons.Controls.Add(sysBtn);
            buttons.Controls.Add(addBtn);
            buttons.Controls.Add(editBtn);
            buttons.Controls.Add(delBtn);

            envList = new ListView();
            envList.Dock = DockStyle.Fill;
            envList.View = View.Details;
            envList.FullRowSelect = true;
            envList.GridLines = false;
            envList.MultiSelect = false;
            envList.BackColor = Theme.Panel;
            envList.ForeColor = Theme.Text;
            envList.BorderStyle = BorderStyle.None;
            envList.Font = Theme.Font(9f, false);
            envList.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            envList.Columns.Add(Loc.T("env.name"), 220);
            envList.Columns.Add(Loc.T("env.value"), 600);

            layout.Controls.Add(buttons, 0, 0);
            layout.Controls.Add(envList, 0, 1);
            body.Controls.Add(layout);

            LoadEnvVars();
            return page;
        }

        private void LoadEnvVars()
        {
            if (envList == null || envList.IsDisposed) return;
            envList.Items.Clear();
            try
            {
                string regPath = envShowSystem
                    ? @"SYSTEM\CurrentControlSet\Control\Session Manager\Environment"
                    : @"Environment";
                RegistryKey hive = envShowSystem ? Registry.LocalMachine : Registry.CurrentUser;
                using (RegistryKey key = hive.OpenSubKey(regPath, false))
                {
                    if (key == null) return;
                    List<string> names = new List<string>(key.GetValueNames());
                    names.Sort(StringComparer.OrdinalIgnoreCase);
                    foreach (string name in names)
                    {
                        string val = Convert.ToString(key.GetValue(name, "", RegistryValueOptions.DoNotExpandEnvironmentNames));
                        ListViewItem lvi = new ListViewItem(name);
                        lvi.SubItems.Add(val);
                        lvi.Tag = new EnvVarItem { Name = name, Value = val, IsSystem = envShowSystem };
                        envList.Items.Add(lvi);
                    }
                }
            }
            catch { }
            SetStatus(Loc.T("common.ready"));
        }

        private void EditEnvVar(EnvVarItem item)
        {
            bool adding = item == null;
            Form dlg = new Form();
            dlg.Text = adding ? Loc.T("env.addTitle") : Loc.T("env.editTitle");
            dlg.Width = 540;
            dlg.Height = 180;
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false;
            dlg.MinimizeBox = false;
            dlg.BackColor = Theme.Bg;
            dlg.ForeColor = Theme.Text;
            dlg.Font = Theme.Font(9.5f, false);

            TableLayoutPanel t = new TableLayoutPanel();
            t.Dock = DockStyle.Fill;
            t.ColumnCount = 2;
            t.RowCount = 3;
            t.Padding = new Padding(16, 12, 16, 8);
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            t.BackColor = Theme.Bg;

            Label lName = Theme.Label(Loc.T("env.nameLabel"), 9.5f, false, Theme.Text);
            lName.Dock = DockStyle.Fill; lName.TextAlign = ContentAlignment.MiddleLeft;
            TextBox tName = new TextBox();
            tName.Dock = DockStyle.Fill; tName.Text = adding ? "" : item.Name;
            tName.BackColor = Theme.PanelHover; tName.ForeColor = Theme.Text;
            tName.BorderStyle = BorderStyle.FixedSingle;
            tName.Enabled = adding;
            tName.Margin = new Padding(0, 4, 0, 4);

            Label lVal = Theme.Label(Loc.T("env.valueLabel"), 9.5f, false, Theme.Text);
            lVal.Dock = DockStyle.Fill; lVal.TextAlign = ContentAlignment.MiddleLeft;
            TextBox tVal = new TextBox();
            tVal.Dock = DockStyle.Fill; tVal.Text = adding ? "" : item.Value;
            tVal.BackColor = Theme.PanelHover; tVal.ForeColor = Theme.Text;
            tVal.BorderStyle = BorderStyle.FixedSingle;
            tVal.Margin = new Padding(0, 4, 0, 4);

            FlowLayoutPanel acts = new FlowLayoutPanel();
            acts.Dock = DockStyle.Fill; acts.BackColor = Theme.Bg;
            acts.FlowDirection = FlowDirection.RightToLeft;
            Button ok = Theme.Flat(Loc.T("common.ok"), Theme.Accent);
            ok.Width = 90;
            Button cancel = Theme.Flat(Loc.T("common.cancel"), Theme.Accent2);
            cancel.Width = 90; cancel.Margin = new Padding(0, 0, 8, 0);
            ok.Click += delegate
            {
                string n = tName.Text.Trim(); string v = tVal.Text;
                if (n.Length == 0) return;
                try
                {
                    string regPath = envShowSystem
                        ? @"SYSTEM\CurrentControlSet\Control\Session Manager\Environment"
                        : @"Environment";
                    RegistryKey hive = envShowSystem ? Registry.LocalMachine : Registry.CurrentUser;
                    using (RegistryKey key = hive.OpenSubKey(regPath, true))
                    {
                        if (key == null) throw new Exception();
                        key.SetValue(n, v, RegistryValueKind.ExpandString);
                    }
                    SetStatus(Loc.T("env.savedOk"));
                    LoadEnvVars();
                    dlg.Close();
                }
                catch { MessageBox.Show(Loc.T("env.saveFail"), Loc.T("env.title"), MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            };
            cancel.Click += delegate { dlg.Close(); };
            acts.Controls.Add(ok);
            acts.Controls.Add(cancel);

            t.Controls.Add(lName, 0, 0); t.Controls.Add(tName, 1, 0);
            t.Controls.Add(lVal, 0, 1); t.Controls.Add(tVal, 1, 1);
            t.Controls.Add(acts, 0, 2); t.SetColumnSpan(acts, 2);
            dlg.Controls.Add(t);
            dlg.ShowDialog(this);
        }

        private void DeleteEnvVar()
        {
            if (envList == null || envList.SelectedItems.Count == 0) return;
            EnvVarItem item = envList.SelectedItems[0].Tag as EnvVarItem;
            if (item == null) return;
            if (MessageBox.Show(Loc.F("env.deleteConfirm", item.Name), Loc.T("env.title"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                string regPath = envShowSystem
                    ? @"SYSTEM\CurrentControlSet\Control\Session Manager\Environment"
                    : @"Environment";
                RegistryKey hive = envShowSystem ? Registry.LocalMachine : Registry.CurrentUser;
                using (RegistryKey key = hive.OpenSubKey(regPath, true))
                {
                    if (key != null) key.DeleteValue(item.Name, false);
                }
                SetStatus(Loc.T("env.deletedOk"));
                LoadEnvVars();
            }
            catch { MessageBox.Show(Loc.T("env.saveFail"), Loc.T("env.title"), MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}
