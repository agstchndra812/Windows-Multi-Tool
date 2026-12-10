using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Wmt
{
    internal sealed class AdapterInfo
    {
        public string Name = "";
        public string Ip = "";
        public string Mac = "";
        public string Gateway = "";
        public string Dns = "";
        public bool Up;
    }

    public partial class MainForm
    {
        private FlowLayoutPanel networkFlow;
        private RichTextBox networkLog;
        private SlimBar networkBar;
        private Label networkLabel;

        private Control BuildNetwork()
        {
            Panel body;
            TableLayoutPanel page = Page(Loc.T("network.title"), Loc.T("network.sub"), out body);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 3;
            layout.BackColor = Theme.Bg;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 220));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Buttons row
            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.BackColor = Theme.Bg;
            buttons.WrapContents = true;

            Button refresh = Theme.Flat(Loc.T("network.refresh"), Theme.Accent);
            refresh.Width = 120;
            refresh.Margin = new Padding(0, 0, 10, 8);
            refresh.Click += delegate { LoadNetworkAdapters(); };

            Button release = Theme.Flat(Loc.T("network.release"), Theme.Yellow);
            release.Width = 130;
            release.Margin = new Padding(0, 0, 10, 8);
            release.Click += delegate { RunNetworkCmd("ipconfig.exe", "/release", Loc.T("network.releaseOk")); };

            Button renew = Theme.Flat(Loc.T("network.renew"), Theme.Green);
            renew.Width = 130;
            renew.Margin = new Padding(0, 0, 10, 8);
            renew.Click += delegate { RunNetworkCmd("ipconfig.exe", "/renew", Loc.T("network.renewOk")); };

            Button winsock = Theme.Flat(Loc.T("network.winsock"), Theme.Red);
            winsock.Width = 160;
            winsock.Margin = new Padding(0, 0, 10, 8);
            winsock.Click += delegate { RunNetworkCmd("netsh.exe", "winsock reset", Loc.T("network.winsockOk")); };

            buttons.Controls.Add(refresh);
            buttons.Controls.Add(release);
            buttons.Controls.Add(renew);
            buttons.Controls.Add(winsock);

            // Adapters panel
            networkFlow = new FlowLayoutPanel();
            networkFlow.Dock = DockStyle.Fill;
            networkFlow.FlowDirection = FlowDirection.TopDown;
            networkFlow.WrapContents = false;
            networkFlow.AutoScroll = true;
            networkFlow.BackColor = Theme.Bg;

            // Ping row
            TableLayoutPanel pingRow = new TableLayoutPanel();
            pingRow.Dock = DockStyle.Fill;
            pingRow.ColumnCount = 3;
            pingRow.RowCount = 1;
            pingRow.BackColor = Theme.Bg;
            pingRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
            pingRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            pingRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));

            Label pingLabel = Theme.Label(Loc.T("network.pingHost") + ":", 9.5f, false, Theme.Text);
            pingLabel.Dock = DockStyle.Fill;
            pingLabel.TextAlign = ContentAlignment.MiddleLeft;

            TextBox pingHost = new TextBox();
            pingHost.Dock = DockStyle.Fill;
            pingHost.Text = "8.8.8.8";
            pingHost.Font = Theme.Font(10f, false);
            pingHost.BackColor = Theme.PanelHover;
            pingHost.ForeColor = Theme.Text;
            pingHost.BorderStyle = BorderStyle.FixedSingle;
            pingHost.Margin = new Padding(0, 4, 8, 4);

            Button pingBtn = Theme.Flat(Loc.T("network.pingRun"), Theme.Accent);
            pingBtn.Dock = DockStyle.Fill;
            pingBtn.Margin = new Padding(0, 4, 0, 4);
            pingBtn.Click += delegate { RunPing(pingHost.Text); };

            pingRow.Controls.Add(pingLabel, 0, 0);
            pingRow.Controls.Add(pingHost, 1, 0);
            pingRow.Controls.Add(pingBtn, 2, 0);

            Panel progressPanel = ProgressPanel(out networkBar, out networkLabel);

            layout.Controls.Add(buttons, 0, 0);
            layout.Controls.Add(networkFlow, 0, 1);
            layout.Controls.Add(progressPanel, 0, 2);

            body.Controls.Add(layout);

            LoadNetworkAdapters();
            return page;
        }

        private async Task LoadNetworkAdapters()
        {
            if (busy) return;
            SetBusy(true);
            try
            {
                SetStatus(Loc.T("network.detecting"));
                List<AdapterInfo> adapters = await Task.Run((Func<List<AdapterInfo>>)delegate { return ReadAdapters(); });
                if (networkFlow == null || networkFlow.IsDisposed) return;
                networkFlow.Controls.Clear();
                if (adapters.Count == 0)
                {
                    Label none = Theme.Label(Loc.T("network.none"), 9.5f, false, Theme.Muted);
                    none.AutoSize = true;
                    networkFlow.Controls.Add(none);
                }
                else
                {
                    foreach (AdapterInfo a in adapters)
                        networkFlow.Controls.Add(BuildAdapterCard(a));
                }
                SetStatus(Loc.T("common.ready"));
            }
            finally { SetBusy(false); }
        }

        private Panel BuildAdapterCard(AdapterInfo a)
        {
            Surface card = new Surface();
            card.Width = 700;
            card.Height = 130;
            card.FillColor = Theme.Panel;
            card.BackColor = Theme.Panel;
            card.AccentStripe = a.Up ? Theme.Green : Theme.Muted;
            card.Radius = 12;
            card.Padding = new Padding(16, 10, 16, 10);
            card.Margin = new Padding(0, 0, 0, 10);

            TableLayoutPanel inner = new TableLayoutPanel();
            inner.Dock = DockStyle.Fill;
            inner.ColumnCount = 2;
            inner.RowCount = 4;
            inner.BackColor = Theme.Panel;
            inner.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            inner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 4; i++) inner.RowStyles.Add(new RowStyle(SizeType.Percent, 25));

            AddNetRow(inner, 0, Loc.T("network.adapter"), a.Name + "  (" + (a.Up ? Loc.T("network.up") : Loc.T("network.down")) + ")", a.Up ? Theme.Green : Theme.Muted);
            AddNetRow(inner, 1, Loc.T("network.ip"), a.Ip.Length > 0 ? a.Ip : "-", Theme.Text);
            AddNetRow(inner, 2, Loc.T("network.mac"), a.Mac.Length > 0 ? a.Mac : "-", Theme.Text);
            AddNetRow(inner, 3, Loc.T("network.gateway"), a.Gateway.Length > 0 ? a.Gateway : "-", Theme.Text);

            card.Controls.Add(inner);
            return card;
        }

        private static void AddNetRow(TableLayoutPanel t, int row, string label, string value, Color valueColor)
        {
            Label l = Theme.Label(label, 8.5f, false, Theme.Muted);
            l.Dock = DockStyle.Fill;
            l.TextAlign = ContentAlignment.MiddleLeft;
            Label v = Theme.Label(value, 9f, true, valueColor);
            v.Dock = DockStyle.Fill;
            v.TextAlign = ContentAlignment.MiddleLeft;
            v.AutoEllipsis = true;
            t.Controls.Add(l, 0, row);
            t.Controls.Add(v, 1, row);
        }

        private static List<AdapterInfo> ReadAdapters()
        {
            List<AdapterInfo> list = new List<AdapterInfo>();
            try
            {
                foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (nic.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                    if (nic.NetworkInterfaceType == NetworkInterfaceType.Tunnel) continue;
                    AdapterInfo a = new AdapterInfo();
                    a.Name = nic.Name + " — " + nic.Description;
                    a.Up = nic.OperationalStatus == OperationalStatus.Up;
                    a.Mac = nic.GetPhysicalAddress().ToString();
                    if (a.Mac.Length == 12)
                        a.Mac = string.Join(":", new string[] { a.Mac.Substring(0, 2), a.Mac.Substring(2, 2), a.Mac.Substring(4, 2), a.Mac.Substring(6, 2), a.Mac.Substring(8, 2), a.Mac.Substring(10, 2) });
                    IPInterfaceProperties props = nic.GetIPProperties();
                    foreach (UnicastIPAddressInformation ip in props.UnicastAddresses)
                    {
                        if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                        { a.Ip = ip.Address.ToString(); break; }
                    }
                    foreach (GatewayIPAddressInformation gw in props.GatewayAddresses)
                    {
                        if (gw.Address.AddressFamily == AddressFamily.InterNetwork)
                        { a.Gateway = gw.Address.ToString(); break; }
                    }
                    List<string> dnsAddrs = new List<string>();
                    foreach (IPAddress d in props.DnsAddresses)
                        if (d.AddressFamily == AddressFamily.InterNetwork) dnsAddrs.Add(d.ToString());
                    a.Dns = string.Join(", ", dnsAddrs.ToArray());
                    list.Add(a);
                }
            }
            catch { }
            return list;
        }

        private async Task RunNetworkCmd(string exe, string args, string okMsg)
        {
            if (busy) { MessageBox.Show(Loc.T("tools.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            SetBusy(true);
            try
            {
                SetStatus(exe + " " + args);
                SetProgressMarquee(networkBar, networkLabel, exe + " " + args);
                int code = await Runner.RunAsync(exe, args, null);
                string msg = code == 0 ? okMsg : Loc.T("network.cmdFail");
                SetProgress(networkBar, networkLabel, code == 0 ? 100 : 0, msg);
                SetStatus(msg);
                MessageBox.Show(msg, Loc.T("network.title"), MessageBoxButtons.OK, code == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (code == 0) LoadNetworkAdapters();
            }
            finally { SetBusy(false); }
        }

        private async Task RunPing(string host)
        {
            if (busy) { MessageBox.Show(Loc.T("tools.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (string.IsNullOrWhiteSpace(host)) return;
            SetBusy(true);
            try
            {
                SetStatus(Loc.T("network.pingRunning"));
                SetProgressMarquee(networkBar, networkLabel, Loc.T("network.pingRunning"));
                await Runner.RunAsync("ping.exe", "-n 4 " + host, delegate(string line) { SetStatus(line.Trim()); });
                SetProgress(networkBar, networkLabel, 100, Loc.T("network.pingDone"));
                SetStatus(Loc.T("network.pingDone"));
            }
            finally { SetBusy(false); }
        }
    }
}
