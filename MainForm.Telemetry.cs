using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Wmt
{
    internal sealed class TelemetryTweak
    {
        public string TitleKey;
        public string DescKey;
        public Action Apply;
        public Action Revert;
        public Func<bool> IsApplied;
    }

    public partial class MainForm
    {
        private FlowLayoutPanel telemetryFlow;
        private List<TelemetryTweak> tweaks;
        private List<Label> tweakStatusLabels;

        private Control BuildTelemetry()
        {
            Panel body;
            TableLayoutPanel page = Page(Loc.T("telemetry.title"), Loc.T("telemetry.sub"), out body);

            tweaks = BuildTweakList();
            tweakStatusLabels = new List<Label>();

            FlowLayoutPanel outer = new FlowLayoutPanel();
            outer.Dock = DockStyle.Fill;
            outer.FlowDirection = FlowDirection.TopDown;
            outer.WrapContents = false;
            outer.AutoScroll = true;
            outer.BackColor = Theme.Bg;
            outer.Padding = new Padding(0, 6, 0, 0);

            // Top action buttons
            FlowLayoutPanel topBtns = new FlowLayoutPanel();
            topBtns.AutoSize = true;
            topBtns.WrapContents = false;
            topBtns.BackColor = Theme.Bg;
            topBtns.Margin = new Padding(0, 0, 0, 14);

            Button applyAll = Theme.Flat(Loc.T("telemetry.apply"), Theme.Red);
            applyAll.Width = 160;
            applyAll.Margin = new Padding(0, 0, 10, 0);
            applyAll.Click += delegate { ApplyAllTweaks(); };

            Button revertAll = Theme.Flat(Loc.T("telemetry.revert"), Theme.Accent2);
            revertAll.Width = 160;
            revertAll.Click += delegate { RevertAllTweaks(); };

            topBtns.Controls.Add(applyAll);
            topBtns.Controls.Add(revertAll);
            outer.Controls.Add(topBtns);

            // Individual tweak cards
            foreach (TelemetryTweak tweak in tweaks)
            {
                bool applied = false;
                try { applied = tweak.IsApplied(); } catch { }

                Surface card = new Surface();
                card.Width = 700;
                card.Height = 100;
                card.FillColor = Theme.Panel;
                card.BackColor = Theme.Panel;
                card.AccentStripe = Theme.Red;
                card.Radius = 12;
                card.Padding = new Padding(16, 10, 16, 10);
                card.Margin = new Padding(0, 0, 0, 10);

                TableLayoutPanel inner = new TableLayoutPanel();
                inner.Dock = DockStyle.Fill;
                inner.ColumnCount = 2;
                inner.RowCount = 3;
                inner.BackColor = Theme.Panel;
                inner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                inner.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
                inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
                inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
                inner.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

                Label title = Theme.Label(Loc.T(tweak.TitleKey), 10f, true, Theme.Text);
                title.Dock = DockStyle.Fill;
                title.TextAlign = ContentAlignment.MiddleLeft;

                Label statusLbl = Theme.Label(applied ? Loc.T("telemetry.applied") : Loc.T("telemetry.notApplied"),
                    8.5f, true, applied ? Theme.Green : Theme.Muted);
                statusLbl.Dock = DockStyle.Fill;
                statusLbl.TextAlign = ContentAlignment.MiddleRight;
                tweakStatusLabels.Add(statusLbl);

                Label desc = Theme.Label(Loc.T(tweak.DescKey), 8.5f, false, Theme.Muted);
                desc.Dock = DockStyle.Fill;
                desc.TextAlign = ContentAlignment.TopLeft;

                // Per-tweak toggle button
                TelemetryTweak capturedTweak = tweak;
                Label capturedStatus = statusLbl;
                FlowLayoutPanel btnRow = new FlowLayoutPanel();
                btnRow.Dock = DockStyle.Fill;
                btnRow.BackColor = Theme.Panel;
                btnRow.WrapContents = false;
                Button toggle = Theme.Flat(applied ? Loc.T("telemetry.revert") : Loc.T("telemetry.apply"), applied ? Theme.Accent2 : Theme.Red);
                toggle.Width = 100;
                toggle.Height = 28;
                Button capturedToggle = toggle;
                toggle.Click += delegate
                {
                    bool isNowApplied = false;
                    try { isNowApplied = capturedTweak.IsApplied(); } catch { }
                    try
                    {
                        if (isNowApplied) capturedTweak.Revert();
                        else capturedTweak.Apply();
                        bool nowApplied = false;
                        try { nowApplied = capturedTweak.IsApplied(); } catch { }
                        capturedStatus.Text = nowApplied ? Loc.T("telemetry.applied") : Loc.T("telemetry.notApplied");
                        capturedStatus.ForeColor = nowApplied ? Theme.Green : Theme.Muted;
                        capturedToggle.Text = nowApplied ? Loc.T("telemetry.revert") : Loc.T("telemetry.apply");
                        SetStatus(nowApplied ? Loc.T("telemetry.applyOk") : Loc.T("telemetry.revertOk"));
                    }
                    catch { SetStatus(Loc.T("telemetry.fail")); }
                };
                btnRow.Controls.Add(toggle);

                inner.Controls.Add(title, 0, 0);
                inner.Controls.Add(statusLbl, 1, 0);
                inner.Controls.Add(desc, 0, 1);
                inner.SetColumnSpan(desc, 2);
                inner.Controls.Add(btnRow, 0, 2);
                inner.SetColumnSpan(btnRow, 2);
                card.Controls.Add(inner);
                outer.Controls.Add(card);
            }

            body.Controls.Add(outer);
            Theme.MakeResponsive(outer, 860);
            Theme.AttachScroll(body, outer);
            return page;
        }

        private async Task ApplyAllTweaks()
        {
            if (busy) { MessageBox.Show(Loc.T("tools.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show(Loc.T("telemetry.applyConfirm"), Loc.T("telemetry.title"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            SetBusy(true);
            try
            {
                await Task.Run((Action)delegate
                {
                    foreach (TelemetryTweak t in tweaks) { try { t.Apply(); } catch { } }
                });
                SetStatus(Loc.T("telemetry.applyOk"));
                MessageBox.Show(Loc.T("telemetry.applyOk"), Loc.T("telemetry.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowView(ViewTelemetry); // refresh status labels
            }
            finally { SetBusy(false); }
        }

        private async Task RevertAllTweaks()
        {
            if (busy) { MessageBox.Show(Loc.T("tools.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show(Loc.T("telemetry.revertConfirm"), Loc.T("telemetry.title"), MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes) return;
            SetBusy(true);
            try
            {
                await Task.Run((Action)delegate
                {
                    foreach (TelemetryTweak t in tweaks) { try { t.Revert(); } catch { } }
                });
                SetStatus(Loc.T("telemetry.revertOk"));
                MessageBox.Show(Loc.T("telemetry.revertOk"), Loc.T("telemetry.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowView(ViewTelemetry);
            }
            finally { SetBusy(false); }
        }

        private static List<TelemetryTweak> BuildTweakList()
        {
            return new List<TelemetryTweak>
            {
                new TelemetryTweak
                {
                    TitleKey = "telemetry.diagtrack",
                    DescKey = "telemetry.diagtrackDesc",
                    Apply = delegate {
                        RunSc("stop", "DiagTrack");
                        RunSc("config", "DiagTrack start= disabled");
                    },
                    Revert = delegate {
                        RunSc("config", "DiagTrack start= demand");
                        RunSc("start", "DiagTrack");
                    },
                    IsApplied = delegate {
                        return GetServiceStartType("DiagTrack") == 4; // disabled
                    }
                },
                new TelemetryTweak
                {
                    TitleKey = "telemetry.level",
                    DescKey = "telemetry.levelDesc",
                    Apply = delegate {
                        SetRegDword(Registry.LocalMachine,
                            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\DataCollection",
                            "AllowTelemetry", 0);
                        SetRegDword(Registry.LocalMachine,
                            @"SOFTWARE\Policies\Microsoft\Windows\DataCollection",
                            "AllowTelemetry", 0);
                    },
                    Revert = delegate {
                        DeleteRegValue(Registry.LocalMachine,
                            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\DataCollection",
                            "AllowTelemetry");
                        DeleteRegValue(Registry.LocalMachine,
                            @"SOFTWARE\Policies\Microsoft\Windows\DataCollection",
                            "AllowTelemetry");
                    },
                    IsApplied = delegate {
                        return GetRegDword(Registry.LocalMachine,
                            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\DataCollection",
                            "AllowTelemetry", -1) == 0;
                    }
                },
                new TelemetryTweak
                {
                    TitleKey = "telemetry.cortana",
                    DescKey = "telemetry.cortanaDesc",
                    Apply = delegate {
                        SetRegDword(Registry.LocalMachine,
                            @"SOFTWARE\Policies\Microsoft\Windows\Windows Search",
                            "AllowCortana", 0);
                    },
                    Revert = delegate {
                        DeleteRegValue(Registry.LocalMachine,
                            @"SOFTWARE\Policies\Microsoft\Windows\Windows Search",
                            "AllowCortana");
                    },
                    IsApplied = delegate {
                        return GetRegDword(Registry.LocalMachine,
                            @"SOFTWARE\Policies\Microsoft\Windows\Windows Search",
                            "AllowCortana", -1) == 0;
                    }
                },
                new TelemetryTweak
                {
                    TitleKey = "telemetry.feedback",
                    DescKey = "telemetry.feedbackDesc",
                    Apply = delegate {
                        SetRegDword(Registry.CurrentUser,
                            @"SOFTWARE\Microsoft\Siuf\Rules",
                            "NumberOfSIUFInPeriod", 0);
                    },
                    Revert = delegate {
                        DeleteRegValue(Registry.CurrentUser,
                            @"SOFTWARE\Microsoft\Siuf\Rules",
                            "NumberOfSIUFInPeriod");
                    },
                    IsApplied = delegate {
                        return GetRegDword(Registry.CurrentUser,
                            @"SOFTWARE\Microsoft\Siuf\Rules",
                            "NumberOfSIUFInPeriod", -1) == 0;
                    }
                },
                new TelemetryTweak
                {
                    TitleKey = "telemetry.advertising",
                    DescKey = "telemetry.advertisingDesc",
                    Apply = delegate {
                        SetRegDword(Registry.CurrentUser,
                            @"SOFTWARE\Microsoft\Windows\CurrentVersion\AdvertisingInfo",
                            "Enabled", 0);
                    },
                    Revert = delegate {
                        SetRegDword(Registry.CurrentUser,
                            @"SOFTWARE\Microsoft\Windows\CurrentVersion\AdvertisingInfo",
                            "Enabled", 1);
                    },
                    IsApplied = delegate {
                        return GetRegDword(Registry.CurrentUser,
                            @"SOFTWARE\Microsoft\Windows\CurrentVersion\AdvertisingInfo",
                            "Enabled", 1) == 0;
                    }
                },
                new TelemetryTweak
                {
                    TitleKey = "telemetry.activityFeed",
                    DescKey = "telemetry.activityFeedDesc",
                    Apply = delegate {
                        SetRegDword(Registry.LocalMachine,
                            @"SOFTWARE\Policies\Microsoft\Windows\System",
                            "EnableActivityFeed", 0);
                    },
                    Revert = delegate {
                        DeleteRegValue(Registry.LocalMachine,
                            @"SOFTWARE\Policies\Microsoft\Windows\System",
                            "EnableActivityFeed");
                    },
                    IsApplied = delegate {
                        return GetRegDword(Registry.LocalMachine,
                            @"SOFTWARE\Policies\Microsoft\Windows\System",
                            "EnableActivityFeed", -1) == 0;
                    }
                },
            };
        }

        private static void RunSc(string verb, string args)
        {
            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo("sc.exe", verb + " " + args);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                var p = System.Diagnostics.Process.Start(psi);
                if (p != null) p.WaitForExit(5000);
            }
            catch { }
        }

        private static int GetServiceStartType(string serviceName)
        {
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\" + serviceName, false))
                {
                    if (key == null) return -1;
                    object val = key.GetValue("Start");
                    return val != null ? Convert.ToInt32(val) : -1;
                }
            }
            catch { return -1; }
        }

        private static void SetRegDword(RegistryKey hive, string path, string name, int value)
        {
            using (RegistryKey key = hive.OpenSubKey(path, true) ?? hive.CreateSubKey(path))
            {
                if (key != null) key.SetValue(name, value, RegistryValueKind.DWord);
            }
        }

        private static void DeleteRegValue(RegistryKey hive, string path, string name)
        {
            try
            {
                using (RegistryKey key = hive.OpenSubKey(path, true))
                {
                    if (key != null) key.DeleteValue(name, false);
                }
            }
            catch { }
        }

        private static int GetRegDword(RegistryKey hive, string path, string name, int defaultValue)
        {
            try
            {
                using (RegistryKey key = hive.OpenSubKey(path, false))
                {
                    if (key == null) return defaultValue;
                    object val = key.GetValue(name);
                    return val != null ? Convert.ToInt32(val) : defaultValue;
                }
            }
            catch { return defaultValue; }
        }
    }
}
