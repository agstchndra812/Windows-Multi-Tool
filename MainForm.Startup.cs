using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Wmt
{
    internal sealed class StartupItem
    {
        public string Name = "";
        public string Command = "";
        public string Source = ""; // HKCU or HKLM
        public bool Enabled = true;
    }

    public partial class MainForm
    {
        private ListView startupList;

        private Control BuildStartup()
        {
            Panel body;
            TableLayoutPanel page = Page(Loc.T("startup.title"), Loc.T("startup.sub"), out body);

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

            Button refresh = Theme.Flat(Loc.T("startup.refresh"), Theme.Accent);
            refresh.Width = 130;
            refresh.Margin = new Padding(0, 0, 10, 8);
            refresh.Click += delegate { LoadStartupItems(); };

            Button enable = Theme.Flat(Loc.T("startup.enable"), Theme.Green);
            enable.Width = 110;
            enable.Margin = new Padding(0, 0, 10, 8);
            enable.Click += delegate { ToggleStartupItem(true); };

            Button disable = Theme.Flat(Loc.T("startup.disable"), Theme.Red);
            disable.Width = 110;
            disable.Margin = new Padding(0, 0, 0, 8);
            disable.Click += delegate { ToggleStartupItem(false); };

            buttons.Controls.Add(refresh);
            buttons.Controls.Add(enable);
            buttons.Controls.Add(disable);

            startupList = new ListView();
            startupList.Dock = DockStyle.Fill;
            startupList.View = View.Details;
            startupList.FullRowSelect = true;
            startupList.GridLines = false;
            startupList.MultiSelect = false;
            startupList.BackColor = Theme.Panel;
            startupList.ForeColor = Theme.Text;
            startupList.BorderStyle = BorderStyle.None;
            startupList.Font = Theme.Font(9f, false);
            startupList.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            startupList.Columns.Add(Loc.T("startup.name"), 220);
            startupList.Columns.Add(Loc.T("startup.publisher"), 160);
            startupList.Columns.Add(Loc.T("startup.status"), 90);
            startupList.Columns.Add(Loc.T("startup.location"), 100);
            startupList.Columns.Add(Loc.T("startup.location") + " Path", 400);

            layout.Controls.Add(buttons, 0, 0);
            layout.Controls.Add(startupList, 0, 1);
            body.Controls.Add(layout);

            LoadStartupItems();
            return page;
        }

        private async Task LoadStartupItems()
        {
            if (busy) return;
            SetBusy(true);
            try
            {
                SetStatus(Loc.T("startup.detecting"));
                List<StartupItem> items = await Task.Run((Func<List<StartupItem>>)delegate { return ReadStartupItems(); });
                if (startupList == null || startupList.IsDisposed) return;
                startupList.Items.Clear();
                if (items.Count == 0)
                {
                    ListViewItem empty = new ListViewItem(Loc.T("startup.none"));
                    startupList.Items.Add(empty);
                }
                else
                {
                    foreach (StartupItem item in items)
                    {
                        ListViewItem lvi = new ListViewItem(item.Name);
                        string publisher = GetPublisherFromCommand(item.Command);
                        lvi.SubItems.Add(publisher);
                        lvi.SubItems.Add(item.Enabled ? Loc.T("startup.enabled") : Loc.T("startup.disabled"));
                        lvi.SubItems.Add(item.Source == "HKCU" ? Loc.T("startup.hkcu") : Loc.T("startup.hklm"));
                        lvi.SubItems.Add(item.Command);
                        lvi.ForeColor = item.Enabled ? Theme.Text : Theme.Muted;
                        lvi.Tag = item;
                        startupList.Items.Add(lvi);
                    }
                }
                SetStatus(Loc.T("common.ready"));
            }
            finally { SetBusy(false); }
        }

        private static List<StartupItem> ReadStartupItems()
        {
            List<StartupItem> items = new List<StartupItem>();
            string[] runPaths = new string[]
            {
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run",
                @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Run"
            };
            foreach (string path in runPaths)
            {
                ReadStartupFromHive(Registry.CurrentUser, path, "HKCU", items);
                ReadStartupFromHive(Registry.LocalMachine, path, "HKLM", items);
            }
            // Also check disabled entries
            string disabledPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";
            HashSet<string> disabledNames = GetDisabledStartupNames(disabledPath);
            string disabledPath32 = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run32";
            HashSet<string> disabledNames32 = GetDisabledStartupNames(disabledPath32);

            foreach (StartupItem item in items)
            {
                if (disabledNames.Contains(item.Name) || disabledNames32.Contains(item.Name))
                    item.Enabled = false;
            }
            return items;
        }

        private static HashSet<string> GetDisabledStartupNames(string regPath)
        {
            HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                // Check both HKCU and HKLM for disabled flags
                RegistryKey[] hives = new RegistryKey[] { Registry.CurrentUser, Registry.LocalMachine };
                foreach (RegistryKey hive in hives)
                {
                    using (RegistryKey key = hive.OpenSubKey(regPath, false))
                    {
                        if (key == null) continue;
                        foreach (string name in key.GetValueNames())
                        {
                            byte[] data = key.GetValue(name) as byte[];
                            if (data != null && data.Length >= 1 && data[0] == 3)
                                set.Add(name); // 3 = disabled
                        }
                    }
                }
            }
            catch { }
            return set;
        }

        private static void ReadStartupFromHive(RegistryKey hive, string path, string source, List<StartupItem> items)
        {
            try
            {
                using (RegistryKey key = hive.OpenSubKey(path, false))
                {
                    if (key == null) return;
                    foreach (string name in key.GetValueNames())
                    {
                        string val = Convert.ToString(key.GetValue(name, ""));
                        if (string.IsNullOrEmpty(val)) continue;
                        // Avoid duplicates
                        bool found = false;
                        foreach (StartupItem existing in items)
                            if (string.Equals(existing.Name, name, StringComparison.OrdinalIgnoreCase)) { found = true; break; }
                        if (found) continue;
                        items.Add(new StartupItem { Name = name, Command = val, Source = source, Enabled = true });
                    }
                }
            }
            catch { }
        }

        private static string GetPublisherFromCommand(string command)
        {
            if (string.IsNullOrEmpty(command)) return "";
            try
            {
                string path = command.Trim().TrimStart('"');
                int end = path.IndexOf('"');
                if (end > 0) path = path.Substring(0, end);
                else { int sp = path.IndexOf(' '); if (sp > 0) path = path.Substring(0, sp); }
                if (System.IO.File.Exists(path))
                {
                    System.Diagnostics.FileVersionInfo fvi = System.Diagnostics.FileVersionInfo.GetVersionInfo(path);
                    if (!string.IsNullOrEmpty(fvi.CompanyName)) return fvi.CompanyName;
                }
            }
            catch { }
            return "";
        }

        private void ToggleStartupItem(bool enable)
        {
            if (startupList == null || startupList.SelectedItems.Count == 0) return;
            ListViewItem lvi = startupList.SelectedItems[0];
            StartupItem item = lvi.Tag as StartupItem;
            if (item == null) return;

            try
            {
                // Use StartupApproved keys to toggle without deleting the entry
                string approvedPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";
                RegistryKey hive = item.Source == "HKCU" ? Registry.CurrentUser : Registry.LocalMachine;
                using (RegistryKey key = hive.OpenSubKey(approvedPath, true) ??
                                        hive.CreateSubKey(approvedPath))
                {
                    if (key == null) throw new Exception("Cannot open registry key");
                    byte[] data = new byte[12];
                    if (enable)
                        data[0] = 2; // enabled
                    else
                        data[0] = 3; // disabled
                    key.SetValue(item.Name, data, RegistryValueKind.Binary);
                }
                item.Enabled = enable;
                lvi.SubItems[2].Text = enable ? Loc.T("startup.enabled") : Loc.T("startup.disabled");
                lvi.ForeColor = enable ? Theme.Text : Theme.Muted;
                SetStatus(enable ? Loc.T("startup.enabledOk") : Loc.T("startup.disabledOk"));
            }
            catch
            {
                MessageBox.Show(Loc.T("startup.changeFail"), Loc.T("startup.title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
