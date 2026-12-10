using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Wmt
{
    public partial class MainForm
    {
        private ListView processList;
        private System.Windows.Forms.Timer procRefreshTimer;

        private Control BuildProcesses()
        {
            Panel body;
            TableLayoutPanel page = Page(Loc.T("proc.title"), Loc.T("proc.sub"), out body);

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

            Button refresh = Theme.Flat(Loc.T("proc.refresh"), Theme.Accent);
            refresh.Width = 120;
            refresh.Margin = new Padding(0, 0, 10, 8);
            refresh.Click += delegate { LoadProcesses(); };

            Button kill = Theme.Flat(Loc.T("proc.kill"), Theme.Red);
            kill.Width = 120;
            kill.Margin = new Padding(0, 0, 0, 8);
            kill.Click += delegate { KillSelectedProcess(); };

            buttons.Controls.Add(refresh);
            buttons.Controls.Add(kill);

            processList = new ListView();
            processList.Dock = DockStyle.Fill;
            processList.View = View.Details;
            processList.FullRowSelect = true;
            processList.GridLines = false;
            processList.MultiSelect = false;
            processList.BackColor = Theme.Panel;
            processList.ForeColor = Theme.Text;
            processList.BorderStyle = BorderStyle.None;
            processList.Font = Theme.Font(9f, false);
            processList.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            processList.Sorting = SortOrder.Ascending;
            processList.Columns.Add(Loc.T("proc.name"), 240);
            processList.Columns.Add(Loc.T("proc.pid"), 70);
            processList.Columns.Add(Loc.T("proc.ram"), 90);

            layout.Controls.Add(buttons, 0, 0);
            layout.Controls.Add(processList, 0, 1);
            body.Controls.Add(layout);

            LoadProcesses();
            return page;
        }

        private async Task LoadProcesses()
        {
            if (busy) return;
            SetBusy(true);
            try
            {
                SetStatus(Loc.T("proc.detecting"));
                List<ProcessInfo> procs = await Task.Run((Func<List<ProcessInfo>>)delegate { return ReadProcesses(); });
                if (processList == null || processList.IsDisposed) return;
                processList.BeginUpdate();
                processList.Items.Clear();
                foreach (ProcessInfo p in procs)
                {
                    ListViewItem lvi = new ListViewItem(p.Name);
                    lvi.SubItems.Add(p.Pid.ToString());
                    lvi.SubItems.Add(p.RamMb.ToString("0.0"));
                    lvi.Tag = p;
                    processList.Items.Add(lvi);
                }
                processList.EndUpdate();
                SetStatus(Loc.T("common.ready"));
            }
            finally { SetBusy(false); }
        }

        private static List<ProcessInfo> ReadProcesses()
        {
            List<ProcessInfo> list = new List<ProcessInfo>();
            try
            {
                Process[] all = Process.GetProcesses();
                foreach (Process p in all)
                {
                    try
                    {
                        ProcessInfo info = new ProcessInfo();
                        info.Name = p.ProcessName;
                        info.Pid = p.Id;
                        info.RamMb = p.WorkingSet64 / 1024.0 / 1024.0;
                        list.Add(info);
                    }
                    catch { }
                }
                list.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
            }
            catch { }
            return list;
        }

        private void KillSelectedProcess()
        {
            if (processList == null || processList.SelectedItems.Count == 0) return;
            ListViewItem lvi = processList.SelectedItems[0];
            ProcessInfo info = lvi.Tag as ProcessInfo;
            if (info == null) return;

            if (MessageBox.Show(
                Loc.F("proc.killConfirm", info.Name, info.Pid),
                Loc.T("proc.kill"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                Process p = Process.GetProcessById(info.Pid);
                p.Kill();
                processList.Items.Remove(lvi);
                SetStatus(Loc.T("proc.killOk"));
            }
            catch
            {
                MessageBox.Show(Loc.T("proc.killFail"), Loc.T("proc.kill"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private sealed class ProcessInfo
        {
            public string Name;
            public int Pid;
            public double RamMb;
        }
    }
}
