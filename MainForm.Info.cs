using System;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Wmt
{
    public partial class MainForm
    {
        private TableLayoutPanel infoGrid;
        private SpecData specData;
        private int infoLayoutMode = -1;

        private Control BuildInfo()
        {
            Panel body;
            TableLayoutPanel page = Page(Loc.T("info.title"), Loc.T("info.sub"), out body);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 2;
            layout.BackColor = Theme.Bg;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.BackColor = Theme.Bg;
            buttons.WrapContents = true;

            Button refresh = Theme.Flat(Loc.T("info.refresh"), Theme.Accent);
            refresh.Width = 150;
            refresh.Margin = new Padding(0, 0, 10, 8);
            refresh.Click += delegate { LoadSpecs(); };

            Button export = Theme.Flat(Loc.T("info.export"), Theme.Green);
            export.Width = 180;
            export.Margin = new Padding(0, 0, 10, 8);
            export.Click += delegate { ExportSpecs(); };

            buttons.Controls.Add(refresh);
            buttons.Controls.Add(export);

            infoGrid = new TableLayoutPanel();
            infoGrid.Dock = DockStyle.Fill;
            infoGrid.ColumnCount = 2;
            infoGrid.RowCount = 0;
            infoGrid.BackColor = Theme.Bg;
            infoGrid.AutoScroll = true;
            infoGrid.Padding = new Padding(0, 6, 14, 0);
            infoGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            infoGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            layout.Controls.Add(buttons, 0, 0);
            layout.Controls.Add(infoGrid, 0, 1);
            body.Controls.Add(layout);
            Theme.AttachScroll(body, infoGrid);
            infoGrid.SizeChanged += delegate { AdjustInfoColumns(); };

            ShowLoading();
            LoadSpecs();
            return page;
        }

        private void ShowLoading()
        {
            if (infoGrid == null || infoGrid.IsDisposed) return;
            infoGrid.SuspendLayout();
            infoGrid.Controls.Clear();
            infoGrid.RowStyles.Clear();
            infoGrid.RowCount = 1;
            infoGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));

            Panel loading = new Panel();
            loading.Dock = DockStyle.Fill;
            loading.BackColor = Theme.Bg;

            Label text = Theme.Label(Loc.T("info.detecting"), 10f, false, Theme.Muted);
            text.Dock = DockStyle.Top;
            text.Height = 30;
            text.TextAlign = ContentAlignment.MiddleLeft;

            SlimBar bar = new SlimBar();
            bar.Dock = DockStyle.Top;
            bar.Height = 8;
            bar.Style = ProgressBarStyle.Marquee;
            bar.MarqueeAnimationSpeed = 25;

            loading.Controls.Add(bar);
            loading.Controls.Add(text);
            infoGrid.Controls.Add(loading, 0, 0);
            infoGrid.SetColumnSpan(loading, 2);
            infoGrid.ResumeLayout();
        }

        private async Task LoadSpecs()
        {
            if (busy)
            {
                MessageBox.Show(Loc.T("common.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SetBusy(true);
            CancellationTokenSource source = BeginCancel();
            CancellationToken token = source.Token;
            try
            {
                SetStatus(Loc.T("info.detecting"));
                ShowLoading();
                SpecData data = await Task.Run<SpecData>(delegate { return Specs.Get(token); });

                if (token.IsCancellationRequested)
                {
                    SetStatus(Loc.T("common.cancelled"));
                    ShowCancelled();
                    return;
                }

                specData = data;
                RenderInfo(data);
                SetStatus(Loc.T("info.loaded"));
            }
            catch (Exception ex)
            {
                SetStatus(Loc.T("common.error") + ": " + ex.Message);
            }
            finally
            {
                EndCancel(source);
                SetBusy(false);
            }
        }

        private void ShowCancelled()
        {
            if (infoGrid == null || infoGrid.IsDisposed) return;
            infoGrid.SuspendLayout();
            infoGrid.Controls.Clear();
            infoGrid.RowStyles.Clear();
            infoGrid.RowCount = 1;
            infoGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));

            Label text = Theme.Label(Loc.T("common.cancelled"), 10f, false, Theme.Muted);
            text.Dock = DockStyle.Fill;
            text.TextAlign = ContentAlignment.MiddleLeft;

            infoGrid.Controls.Add(text, 0, 0);
            infoGrid.SetColumnSpan(text, 2);
            infoGrid.ResumeLayout();
        }

        private void RenderInfo(SpecData data)
        {
            if (infoGrid == null || infoGrid.IsDisposed) return;
            infoLayoutMode = -1;
            AdjustInfoColumns(true);
        }
        private InfoCard StatCard(string title, string big, string sub, Color accent, int percent)
        {
            InfoCard card = new InfoCard(title, accent, 150);

            TableLayoutPanel inner = new TableLayoutPanel();
            inner.Dock = DockStyle.Fill;
            inner.ColumnCount = 1;
            inner.RowCount = percent >= 0 ? 3 : 2;
            inner.BackColor = Theme.Panel;
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            inner.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            if (percent >= 0) inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 14));

            Label value = Theme.Label(big, 13f, true, Theme.Text);
            value.Dock = DockStyle.Fill;
            value.TextAlign = ContentAlignment.MiddleLeft;
            value.AutoEllipsis = true;

            Label detail = Theme.Label(sub, 8.5f, false, Theme.Muted);
            detail.Dock = DockStyle.Fill;
            detail.TextAlign = ContentAlignment.TopLeft;
            detail.AutoEllipsis = true;

            inner.Controls.Add(value, 0, 0);
            inner.Controls.Add(detail, 0, 1);

            if (percent >= 0)
            {
                UsageBar bar = new UsageBar();
                bar.Dock = DockStyle.Bottom;
                bar.Height = 8;
                bar.Value = percent;
                bar.BarColor = percent > 85 ? Theme.Red : (percent > 65 ? Theme.Yellow : Theme.Green);
                inner.Controls.Add(bar, 0, 2);
            }

            card.Body.Controls.Add(inner);
            tips.SetToolTip(value, big);
            tips.SetToolTip(detail, sub);
            return card;
        }

        private InfoCard SystemCard(SpecData data)
        {
            InfoCard card = new InfoCard(Loc.T("info.card.system"), Theme.Accent, 270);
            TableLayoutPanel rows = NewRows();
            AddRow(rows, Loc.T("spec.os"), data.Os);
            AddRow(rows, Loc.T("spec.computer"), data.Computer);
            AddRow(rows, Loc.T("spec.motherboard"), data.Motherboard);
            AddRow(rows, Loc.T("spec.bios"), data.Bios);
            AddRow(rows, Loc.T("spec.uptime"), UptimeText(data));
            card.Body.Controls.Add(rows);
            return card;
        }

        private InfoCard CpuCard(SpecData data)
        {
            InfoCard card = new InfoCard(Loc.T("info.card.cpu"), Theme.Accent, 170);
            TableLayoutPanel rows = NewRows();
            AddRow(rows, Loc.T("spec.cpu"), data.Cpu);
            AddRow(rows, Loc.T("spec.cores"), data.Cores + " cores / " + data.Threads + " threads");
            AddRow(rows, Loc.T("info.clock"), Num(data.Ghz) + " GHz");
            card.Body.Controls.Add(rows);
            return card;
        }

        private InfoCard RamCard(SpecData data)
        {
            int count = Math.Max(1, data.Rams.Count);
            InfoCard card = new InfoCard(Loc.T("info.card.memory"), Theme.Green, 96 + count * 84);

            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Fill;
            table.ColumnCount = 1;
            table.RowCount = 0;
            table.BackColor = Theme.Panel;

            string head = Loc.F("info.ramLine", data.MemoryType, data.MemorySpeed > 0 ? data.MemorySpeed.ToString() : Loc.T("spec.na"), data.MemoryChannel);
            head += "  \u2022  " + Loc.F("info.slotsUsed", data.SlotsUsed, data.SlotsTotal);
            Label header = Theme.Label(head, 8.5f, false, Theme.Muted);
            header.Dock = DockStyle.Fill;
            header.Height = 28;
            header.AutoEllipsis = true;
            table.RowCount = 1;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            table.Controls.Add(header, 0, 0);
            tips.SetToolTip(header, head);

            if (data.Rams.Count == 0)
            {
                Label none = Theme.Label(Loc.T("info.noRam"), 9f, false, Theme.Muted);
                none.Dock = DockStyle.Fill;
                table.RowCount = 2;
                table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                table.Controls.Add(none, 0, 1);
            }
            else
            {
                foreach (SpecRam r in data.Rams)
                {
                    Panel slot = RamSlot(r);
                    table.RowCount++;
                    table.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
                    table.Controls.Add(slot, 0, table.RowCount - 1);
                }
                // Spacer row to absorb extra height so all RAM slots stay 82px tall
                table.RowCount++;
                table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            }

            card.Body.Controls.Add(table);
            return card;
        }

        private Panel RamSlot(SpecRam r)
        {
            Panel slot = new Panel();
            slot.Dock = DockStyle.Fill;
            slot.BackColor = Theme.PanelSoft;
            slot.Margin = new Padding(0, 0, 0, 8);
            slot.Padding = new Padding(10, 7, 10, 7);

            TableLayoutPanel inner = new TableLayoutPanel();
            inner.Dock = DockStyle.Fill;
            inner.ColumnCount = 2;
            inner.RowCount = 3;
            inner.BackColor = Theme.PanelSoft;
            inner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            inner.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72));
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));

            string brand = r.Brand.Length > 0 ? r.Brand : Loc.T("spec.na");
            Label name = Theme.Label(Loc.F("info.slotLabel", r.Index) + "  \u2022  " + brand, 9.5f, true, Theme.Text);
            name.Dock = DockStyle.Fill;
            name.TextAlign = ContentAlignment.MiddleLeft;
            name.AutoEllipsis = true;

            Label size = Theme.Label(Num(r.CapacityGb) + " GB", 10f, true, Theme.Green);
            size.Dock = DockStyle.Fill;
            size.TextAlign = ContentAlignment.MiddleRight;

            Label part = Theme.Label(r.PartNumber.Length > 0 ? r.PartNumber : Loc.T("spec.na"), 8.5f, false, Theme.Muted);
            part.Dock = DockStyle.Fill;
            part.TextAlign = ContentAlignment.MiddleLeft;
            part.AutoEllipsis = true;

            string serial = r.Serial.Length > 0 ? r.Serial : Loc.T("spec.na");
            string speed = r.SpeedMhz > 0 ? r.SpeedMhz + " MHz" : Loc.T("spec.na");
            Label serialLine = Theme.Label("SN " + serial + "   \u2022   " + speed, 8.5f, false, Theme.Muted);
            serialLine.Font = new Font("Consolas", 8.5f);
            serialLine.Dock = DockStyle.Fill;
            serialLine.TextAlign = ContentAlignment.MiddleLeft;
            serialLine.AutoEllipsis = true;

            inner.Controls.Add(name, 0, 0);
            inner.Controls.Add(size, 1, 0);
            inner.Controls.Add(part, 0, 1);
            inner.SetColumnSpan(part, 2);
            inner.Controls.Add(serialLine, 0, 2);
            inner.SetColumnSpan(serialLine, 2);
            slot.Controls.Add(inner);

            tips.SetToolTip(name, r.Slot);
            tips.SetToolTip(part, r.PartNumber);
            tips.SetToolTip(serialLine, "SN " + serial + "  |  " + speed);
            return slot;
        }

        private InfoCard GpuCard(SpecData data)
        {
            int count = Math.Max(1, data.Gpus.Count);
            InfoCard card = new InfoCard(Loc.T("info.card.gpu"), Theme.Text, 112 + count * 46);

            if (data.Gpus.Count == 0)
            {
                Label none = Theme.Label(Loc.T("info.noGpu"), 9f, false, Theme.Muted);
                none.Dock = DockStyle.Fill;
                card.Body.Controls.Add(none);
                return card;
            }

            TableLayoutPanel rows = NewRows();
            for (int i = 0; i < data.Gpus.Count; i++)
            {
                SpecGpu gpu = data.Gpus[i];
                string label = i == 0 ? Loc.T("spec.gpu") : Loc.T("spec.gpu2");
                string vram = gpu.VramGb > 0 ? Loc.F("spec.vram", Num(gpu.VramGb)) : Loc.T("spec.vramNa");
                AddRow(rows, label, gpu.Name + " (" + vram + ")");
            }
            card.Body.Controls.Add(rows);
            return card;
        }

        private InfoCard StorageCard(SpecData data)
        {
            int count = Math.Max(1, data.Disks.Count);
            InfoCard card = new InfoCard(Loc.T("info.card.storage"), Theme.Yellow, 86 + count * 84);

            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Fill;
            table.ColumnCount = 1;
            table.RowCount = 1;
            table.BackColor = Theme.Panel;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));

            string head = Loc.F("info.freeOf", Num(data.StorageFreeGb), Num(data.StorageTotalGb));
            Label header = Theme.Label(head, 8.5f, false, Theme.Muted);
            header.Dock = DockStyle.Fill;
            header.TextAlign = ContentAlignment.MiddleLeft;
            table.Controls.Add(header, 0, 0);

            if (data.Disks.Count == 0)
            {
                Label none = Theme.Label(Loc.T("info.noDisk"), 9f, false, Theme.Muted);
                none.Dock = DockStyle.Fill;
                table.RowCount = 2;
                table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                table.Controls.Add(none, 0, 1);
            }
            else
            {
                foreach (SpecDisk disk in data.Disks)
                {
                    Panel row = DiskRow(disk);
                    table.RowCount++;
                    table.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
                    table.Controls.Add(row, 0, table.RowCount - 1);
                }
                // Spacer row to absorb extra height so all disk rows stay 82px tall
                table.RowCount++;
                table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            }

            card.Body.Controls.Add(table);
            return card;
        }

        private Panel DiskRow(SpecDisk disk)
        {
            Panel row = new Panel();
            row.Dock = DockStyle.Fill;
            row.BackColor = Theme.PanelSoft;
            row.Margin = new Padding(0, 0, 0, 8);
            row.Padding = new Padding(10, 7, 10, 7);

            TableLayoutPanel inner = new TableLayoutPanel();
            inner.Dock = DockStyle.Fill;
            inner.ColumnCount = 1;
            inner.RowCount = 3;
            inner.BackColor = Theme.PanelSoft;
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 14));

            string title = disk.Name;
            if (disk.Model.Length > 0) title += "  \u2022  " + disk.Model;
            Label name = Theme.Label(title, 9.5f, true, Theme.Text);
            name.Dock = DockStyle.Fill;
            name.TextAlign = ContentAlignment.MiddleLeft;
            name.AutoEllipsis = true;

            int used = 100 - disk.Percent;
            if (used < 0) used = 0;
            if (used > 100) used = 100;
            string line = Loc.F("info.diskLine", Num(disk.FreeGb), Num(disk.TotalGb), disk.Percent);
            Label detail = Theme.Label(line, 8.5f, false, Theme.Muted);
            detail.Dock = DockStyle.Fill;
            detail.TextAlign = ContentAlignment.MiddleLeft;

            UsageBar bar = new UsageBar();
            bar.Dock = DockStyle.Fill;
            bar.Value = used;
            bar.BarColor = disk.Percent < 10 ? Theme.Red : (disk.Percent < 25 ? Theme.Yellow : Theme.Green);

            inner.Controls.Add(name, 0, 0);
            inner.Controls.Add(detail, 0, 1);
            inner.Controls.Add(bar, 0, 2);
            row.Controls.Add(inner);

            tips.SetToolTip(name, title);
            return row;
        }

        private static TableLayoutPanel NewRows()
        {
            TableLayoutPanel rows = new TableLayoutPanel();
            rows.Dock = DockStyle.Top;
            rows.AutoSize = true;
            rows.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            rows.ColumnCount = 2;
            rows.RowCount = 0;
            rows.BackColor = Theme.Panel;
            rows.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104));
            rows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            return rows;
        }

        private static void AddRow(TableLayoutPanel rows, string label, string value)
        {
            int index = rows.RowCount;
            rows.RowCount = index + 1;
            rows.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label l = Theme.Label(label, 8.5f, false, Theme.Muted);
            l.Dock = DockStyle.Top;
            l.AutoSize = true;
            l.Margin = new Padding(0, 0, 8, 8);

            Label v = Theme.Label(value, 9f, true, Theme.Text);
            v.Dock = DockStyle.Fill;
            v.AutoSize = true;
            v.Margin = new Padding(0, 0, 0, 8);

            rows.Controls.Add(l, 0, index);
            rows.Controls.Add(v, 1, index);
        }

        private void AddPair(Control left, Control right)
        {
            int row = infoGrid.RowCount;
            infoGrid.RowCount = row + 1;
            infoGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            left.Dock = DockStyle.Fill;
            left.Margin = new Padding(0, 0, 12, 16);
            infoGrid.Controls.Add(left, 0, row);

            if (right != null)
            {
                right.Dock = DockStyle.Fill;
                right.Margin = new Padding(0, 0, 0, 16);
                infoGrid.Controls.Add(right, 1, row);
            }
            else
            {
                infoGrid.SetColumnSpan(left, 2);
            }
        }

        private void AddFull(Control card)
        {
            int row = infoGrid.RowCount;
            infoGrid.RowCount = row + 1;
            infoGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(0, 0, 0, 16);
            infoGrid.Controls.Add(card, 0, row);
            if (infoGrid.ColumnCount > 1) infoGrid.SetColumnSpan(card, 2);
        }

        private static string Num(double value)
        {
            string format = Math.Abs(value - Math.Round(value)) < 0.05 ? "0" : "0.#";
            return value.ToString(format, CultureInfo.InvariantCulture);
        }

        private static string ShortUptime(SpecData data)
        {
            if (data.UptimeDays > 0) return data.UptimeDays + "d " + data.UptimeHours + "h";
            if (data.UptimeHours > 0) return data.UptimeHours + "h " + data.UptimeMinutes + "m";
            return data.UptimeMinutes + "m";
        }

        private static string UptimeText(SpecData data)
        {
            return Loc.F("spec.uptimeLine", data.UptimeDays, data.UptimeHours, data.UptimeMinutes);
        }

        private void AdjustInfoColumns()
        {
            AdjustInfoColumns(false);
        }

        /// <summary>Rebuilds the info grid as 1 column (narrow) or 2 columns (wide) when size changes.</summary>
        private void AdjustInfoColumns(bool force)
        {
            if (infoGrid == null || infoGrid.IsDisposed) return;
            // Use available width minus a small scrollbar allowance.
            int width = infoGrid.ClientSize.Width;
            int mode = width < 600 ? 1 : 2;
            if (!force && mode == infoLayoutMode) return;
            infoLayoutMode = mode;

            if (specData == null)
            {
                // No data yet; just set columns for the loading state.
                infoGrid.ColumnStyles.Clear();
                if (mode == 1)
                {
                    infoGrid.ColumnCount = 1;
                    infoGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                }
                else
                {
                    infoGrid.ColumnCount = 2;
                    infoGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                    infoGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                }
                return;
            }

            SpecData data = specData;
            infoGrid.SuspendLayout();
            infoGrid.Controls.Clear();
            infoGrid.RowStyles.Clear();
            infoGrid.RowCount = 0;
            infoGrid.ColumnStyles.Clear();
            if (mode == 1)
            {
                infoGrid.ColumnCount = 1;
                infoGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            }
            else
            {
                infoGrid.ColumnCount = 2;
                infoGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                infoGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            }

            double usedPct = 0;
            if (data.StorageTotalGb > 0)
                usedPct = 100.0 - (100.0 * data.StorageFreeGb / data.StorageTotalGb);

            InfoCard cpu = StatCard(Loc.T("spec.cpu"), data.Cpu, Loc.F("spec.threads", data.Cores, data.Threads, Num(data.Ghz)), Theme.Accent, -1);
            InfoCard ram = StatCard(Loc.T("spec.memory"), Num(data.MemoryGb) + " GB", data.MemoryType + "  |  " + data.MemorySpeed + " MHz  |  " + data.MemoryChannel, Theme.Green, -1);
            InfoCard storage = StatCard(Loc.T("spec.storage"), Num(data.StorageFreeGb) + " GB", Loc.F("info.freeOf", Num(data.StorageFreeGb), Num(data.StorageTotalGb)), Theme.Yellow, (int)Math.Round(usedPct));
            InfoCard uptime = StatCard(Loc.T("info.card.uptime"), ShortUptime(data), Loc.T("info.sinceBoot"), Theme.Text, -1);

            if (mode == 1)
            {
                AddFull(cpu);
                AddFull(ram);
                AddFull(storage);
                AddFull(uptime);
                AddFull(SystemCard(data));
                AddFull(CpuCard(data));
                AddFull(RamCard(data));
                AddFull(GpuCard(data));
                AddFull(StorageCard(data));
            }
            else
            {
                AddPair(cpu, ram);
                AddPair(storage, uptime);
                AddPair(SystemCard(data), CpuCard(data));
                AddPair(RamCard(data), GpuCard(data));
                AddFull(StorageCard(data));
            }

            infoGrid.ResumeLayout();
        }

        private async void ExportSpecs()
        {
            try
            {
                if (busy) { MessageBox.Show(Loc.T("common.busy"), Loc.T("app.title"), MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                if (specData == null) await LoadSpecs();
                if (busy || specData == null) return;
                string path = Specs.Save(specData);
                SetStatus(Loc.F("info.exported", path));
                MessageBox.Show(Loc.F("info.exported", path), Loc.T("info.export"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(Loc.T("info.exportFail") + "\n\n" + ex.Message, Loc.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}







