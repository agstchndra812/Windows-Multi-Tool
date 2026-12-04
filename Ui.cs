using System;
using System.Drawing;
using System.Windows.Forms;

namespace Wmt
{
    internal static class Theme
    {
        public static readonly Color Bg = Color.FromArgb(11, 18, 32);
        public static readonly Color Side = Color.FromArgb(15, 23, 42);
        public static readonly Color Panel = Color.FromArgb(21, 31, 50);
        public static readonly Color PanelHover = Color.FromArgb(32, 45, 70);
        public static readonly Color Accent = Color.FromArgb(34, 211, 238);
        public static readonly Color Green = Color.FromArgb(52, 211, 153);
        public static readonly Color Yellow = Color.FromArgb(251, 191, 36);
        public static readonly Color Red = Color.FromArgb(248, 113, 113);
        public static readonly Color Text = Color.FromArgb(229, 231, 235);
        public static readonly Color Muted = Color.FromArgb(148, 163, 184);
        public static readonly Color Line = Color.FromArgb(45, 60, 85);

        public static Font Font(float size, bool bold)
        {
            return new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point);
        }

        public static Button Flat(string text, Color accent)
        {
            Button b = new Button();
            b.Text = text;
            b.Font = Font(9.5f, true);
            b.ForeColor = Theme.Text;
            b.BackColor = Theme.Panel;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = Theme.Line;
            b.FlatAppearance.MouseOverBackColor = Theme.PanelHover;
            b.FlatAppearance.MouseDownBackColor = accent;
            b.Height = 40;
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
            return b;
        }

        public static Label Label(string text, float size, bool bold, Color color)
        {
            Label l = new Label();
            l.Text = text;
            l.Font = Font(size, bold);
            l.ForeColor = color;
            l.AutoSize = false;
            l.BackColor = Color.Transparent;
            return l;
        }
    }

    internal sealed class Card : Panel
    {
        private readonly Color stripe;
        private readonly Panel inner;
        private readonly Label title;
        private readonly Label desc;
        private readonly Panel bar;

        public Card(string text, string description, Color accent, EventHandler onClick)
        {
            stripe = accent;
            Width = 300;
            Height = 118;
            Margin = new Padding(0, 0, 16, 16);
            BackColor = Theme.Panel;
            Cursor = Cursors.Hand;
            Padding = new Padding(0);

            bar = new Panel();
            bar.Dock = DockStyle.Left;
            bar.Width = 4;
            bar.BackColor = accent;

            inner = new Panel();
            inner.Dock = DockStyle.Fill;
            inner.Padding = new Padding(18, 14, 14, 10);
            inner.BackColor = Theme.Panel;
            inner.Cursor = Cursors.Hand;

            title = Theme.Label(text, 11.5f, true, Theme.Text);
            title.Dock = DockStyle.Top;
            title.Height = 28;
            title.Cursor = Cursors.Hand;

            desc = Theme.Label(description, 9f, false, Theme.Muted);
            desc.Dock = DockStyle.Fill;
            desc.Cursor = Cursors.Hand;

            inner.Controls.Add(desc);
            inner.Controls.Add(title);
            Controls.Add(inner);
            Controls.Add(bar);

            Attach(this, onClick);
            Attach(inner, onClick);
            Attach(title, onClick);
            Attach(desc, onClick);
        }

        private void Attach(Control c, EventHandler onClick)
        {
            c.Click += onClick;
            c.MouseEnter += delegate { SetHover(true); };
            c.MouseLeave += delegate { SetHover(false); };
        }

        private void SetHover(bool on)
        {
            Color color = on ? Theme.PanelHover : Theme.Panel;
            inner.BackColor = color;
            BackColor = color;
            bar.BackColor = on ? Theme.Accent : stripe;
        }
    }

    internal sealed class InfoCard : Panel
    {
        public readonly Panel Body;

        public InfoCard(string title, Color accent, int height)
        {
            Width = 354;
            Height = height;
            BackColor = Theme.Panel;
            Margin = new Padding(0, 0, 12, 16);

            Panel stripe = new Panel();
            stripe.Dock = DockStyle.Left;
            stripe.Width = 4;
            stripe.BackColor = accent;

            Panel inner = new Panel();
            inner.Dock = DockStyle.Fill;
            inner.BackColor = Theme.Panel;
            inner.Padding = new Padding(16, 12, 14, 12);

            Label heading = Theme.Label(title, 10.5f, true, accent);
            heading.Dock = DockStyle.Top;
            heading.Height = 26;
            heading.TextAlign = ContentAlignment.MiddleLeft;

            Body = new Panel();
            Body.Dock = DockStyle.Fill;
            Body.BackColor = Theme.Panel;

            inner.Controls.Add(Body);
            inner.Controls.Add(heading);
            Controls.Add(inner);
            Controls.Add(stripe);
        }
    }

    internal sealed class UsageBar : Control
    {
        private int value;

        public Color BarColor = Theme.Green;

        public int Value
        {
            get { return value; }
            set
            {
                int v = value;
                if (v < 0) v = 0;
                if (v > 100) v = 100;
                this.value = v;
                Invalidate();
            }
        }

        public UsageBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Height = 8;
            BackColor = Theme.PanelHover;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(BackColor);
            int width = (int)(Width * (value / 100.0));
            if (width > 0)
            {
                using (SolidBrush brush = new SolidBrush(BarColor))
                {
                    e.Graphics.FillRectangle(brush, 0, 0, width, Height);
                }
            }
        }
    }
}
