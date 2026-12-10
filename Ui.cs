using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Wmt
{
    internal static class Theme
    {
        public static bool IsDark = true;

        public static Color Bg = Color.FromArgb(24, 24, 27);
        public static Color Side = Color.FromArgb(18, 18, 21);
        public static Color Panel = Color.FromArgb(32, 32, 36);
        public static Color PanelHover = Color.FromArgb(42, 42, 48);
        public static Color PanelSoft = Color.FromArgb(28, 28, 32);
        public static Color Accent = Color.FromArgb(59, 130, 246);
        public static Color Accent2 = Color.FromArgb(99, 102, 241);
        public static Color Green = Color.FromArgb(34, 197, 94);
        public static Color Yellow = Color.FromArgb(234, 179, 8);
        public static Color Red = Color.FromArgb(239, 68, 68);
        public static Color Pink = Color.FromArgb(236, 72, 153);
        public static Color Text = Color.FromArgb(244, 244, 245);
        public static Color Muted = Color.FromArgb(161, 161, 170);
        public static Color Line = Color.FromArgb(52, 52, 58);

        public static void Apply(bool isDark)
        {
            IsDark = isDark;
            if (isDark)
            {
                Bg = Color.FromArgb(24, 24, 27);
                Side = Color.FromArgb(18, 18, 21);
                Panel = Color.FromArgb(32, 32, 36);
                PanelHover = Color.FromArgb(42, 42, 48);
                PanelSoft = Color.FromArgb(28, 28, 32);
                Accent = Color.FromArgb(59, 130, 246);
                Accent2 = Color.FromArgb(99, 102, 241);
                Green = Color.FromArgb(34, 197, 94);
                Yellow = Color.FromArgb(234, 179, 8);
                Red = Color.FromArgb(239, 68, 68);
                Pink = Color.FromArgb(236, 72, 153);
                Text = Color.FromArgb(244, 244, 245);
                Muted = Color.FromArgb(161, 161, 170);
                Line = Color.FromArgb(52, 52, 58);
            }
            else
            {
                Bg = Color.FromArgb(248, 249, 250);
                Side = Color.FromArgb(241, 243, 245);
                Panel = Color.FromArgb(255, 255, 255);
                PanelHover = Color.FromArgb(243, 244, 246);
                PanelSoft = Color.FromArgb(244, 245, 247);
                Accent = Color.FromArgb(37, 99, 235);
                Accent2 = Color.FromArgb(79, 70, 229);
                Green = Color.FromArgb(22, 163, 74);
                Yellow = Color.FromArgb(202, 138, 4);
                Red = Color.FromArgb(220, 38, 38);
                Pink = Color.FromArgb(219, 39, 119);
                Text = Color.FromArgb(24, 24, 27);
                Muted = Color.FromArgb(113, 113, 122);
                Line = Color.FromArgb(228, 228, 231);
            }
        }

        public const string IconDashboard = "\uE80F";
        public const string IconActivate = "\uE72E";
        public const string IconCtt = "\uE71D";
        public const string IconRepair = "\uE90F";
        public const string IconCleaner = "\uE74D";
        public const string IconInfo = "\uE946";
        public const string IconTools = "\uE713";
        public const string IconOptimizer = "\uE9F5";
        public const string IconSecurity = "\uE8D7";
        public const string IconChevron = "\uE76C";

        public static Color Blend(Color from, Color to, double amount)
        {
            if (amount < 0) amount = 0;
            if (amount > 1) amount = 1;
            return Color.FromArgb(
                (int)Math.Round(from.R + (to.R - from.R) * amount),
                (int)Math.Round(from.G + (to.G - from.G) * amount),
                (int)Math.Round(from.B + (to.B - from.B) * amount));
        }

        public static Color WithAlpha(Color color, int alpha)
        {
            if (alpha < 0) alpha = 0;
            if (alpha > 255) alpha = 255;
            return Color.FromArgb(alpha, color);
        }

        public static GraphicsPath Round(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (rect.Width <= 0 || rect.Height <= 0) return path;
            int d = Math.Min(Math.Min(radius * 2, rect.Width), rect.Height);
            if (d <= 1)
            {
                path.AddRectangle(rect);
                return path;
            }
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Font Font(float size, bool bold)
        {
            return new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point);
        }

        public static Font IconFont(float size)
        {
            return new Font("Segoe MDL2 Assets", size, FontStyle.Regular, GraphicsUnit.Point);
        }

        public static FlatButton Flat(string text, Color accent)
        {
            return new FlatButton(text, accent);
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

        public static void AttachScroll(Control host, ScrollableControl view)
        {
            if (host == null || view == null) return;
            ModernScrollBar bar = new ModernScrollBar(view);
            host.Controls.Add(bar);
            bar.Bind();
            bar.Reposition();
            bar.BringToFront();
            bar.Sync();
        }

        public static void AttachScroll(ScrollableControl view)
        {
            if (view == null || view.Parent == null) return;
            AttachScroll(view.Parent, view);
        }

        /// <summary>Makes a TopDown FlowLayoutPanel's children track the available width.</summary>
        public static void MakeResponsive(FlowLayoutPanel flow, int maxContentWidth)
        {
            if (flow == null) return;
            EventHandler resize = delegate
            {
                int w = flow.ClientSize.Width - flow.Padding.Horizontal;
                // leave room for vertical scrollbar when it appears
                if (flow.VerticalScroll.Visible) w -= SystemInformation.VerticalScrollBarWidth;
                w -= 4;
                if (maxContentWidth > 0 && w > maxContentWidth) w = maxContentWidth;
                if (w < 320) w = 320;
                foreach (Control c in flow.Controls)
                {
                    if (c is Panel || c is Surface || c is TableLayoutPanel)
                    {
                        int target = w - c.Margin.Horizontal;
                        if (target < 200) target = 200;
                        if (c.Width != target) c.Width = target;
                        if (c.MaximumSize.Width != 0) c.MaximumSize = new Size(target, c.MaximumSize.Height);
                    }
                }
            };
            flow.Layout += delegate { resize(flow, EventArgs.Empty); };
            flow.SizeChanged += resize;
            resize(flow, EventArgs.Empty);
        }

        public static string OsName()
        {
            try
            {
                Version v = Environment.OSVersion.Version;
                return v.Build >= 22000 ? "Windows 11" : "Windows 10";
            }
            catch
            {
                return "Windows";
            }
        }
    }

    /// <summary>Slim rounded scrollbar that replaces the native scrollbar on dark surfaces.</summary>
    internal sealed class ModernScrollBar : Control
    {
        [DllImport("user32.dll")]
        private static extern int ShowScrollBar(IntPtr hWnd, int wBar, bool bShow);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);
        private const int SB_VERT = 1;

        private readonly ScrollableControl view;
        private bool hover;
        private bool dragging;
        private int grabOffset;
        private bool bound;

        public ModernScrollBar(ScrollableControl view)
        {
            this.view = view;
            Width = 8;
            Color bg = view.BackColor;
            if (bg.A < 255) bg = Theme.Bg;
            BackColor = bg;
            Cursor = Cursors.Default;
            TabStop = false;
            Tag = view;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
        }

        internal void Bind()
        {
            if (bound || view == null) return;
            bound = true;
            view.Scroll += delegate { HideNative(); Invalidate(); };
            view.MouseWheel += delegate { HideNative(); Invalidate(); };
            view.Layout += delegate { Sync(); };
            view.ControlAdded += delegate { Sync(); };
            view.ControlRemoved += delegate { Sync(); };
            view.SizeChanged += delegate { Reposition(); Sync(); };
            view.LocationChanged += delegate { Reposition(); };
            if (view.Parent != null)
            {
                view.Parent.Layout += delegate { Reposition(); HideNative(); };
                view.Parent.Resize += delegate { Reposition(); HideNative(); };
                view.Parent.LocationChanged += delegate { Reposition(); };
            }
            if (Parent != null) Parent.Resize += delegate { Reposition(); };
        }

        internal void Reposition()
        {
            if (view == null || Parent == null || view.Parent == null) return;
            try
            {
                Rectangle screen = view.Parent.RectangleToScreen(view.Bounds);
                Point p = Parent.PointToClient(screen.Location);
                Rectangle b = new Rectangle(p.X + view.Width - Width, p.Y, Width, view.Height);
                if (Bounds != b) Bounds = b;
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        private void HideNative()
        {
            if (view != null && view.IsHandleCreated)
            {
                try
                {
                    ShowScrollBar(view.Handle, SB_VERT, false);
                    SetWindowTheme(view.Handle, string.Empty, string.Empty);
                }
                catch { }
            }
        }

        private int ContentHeight()
        {
            int bottom = 0;
            foreach (Control c in view.Controls)
            {
                if (c.Visible && c.Height > 0 && c.Bottom > bottom) bottom = c.Bottom;
            }
            if (bottom == 0) return view.ClientSize.Height;
            return bottom + (-view.AutoScrollPosition.Y) + view.Padding.Bottom;
        }

        private int MaxValue()
        {
            return Math.Max(0, ContentHeight() - Math.Max(1, view.ClientSize.Height));
        }

        internal void Sync()
        {
            if (view == null) return;
            HideNative();
            bool need = MaxValue() > 0;
            if (Visible != need)
            {
                Visible = need;
                if (need)
                {
                    Reposition();
                    BringToFront();
                }
            }
            if (need) Invalidate();
        }

        private int ThumbHeight()
        {
            int trackH = Math.Max(1, Height - 8);
            int clientH = Math.Max(1, view.ClientSize.Height);
            int contentH = Math.Max(clientH, ContentHeight());
            int h = Math.Max(28, (int)((long)trackH * clientH / contentH));
            return Math.Min(trackH, h);
        }

        private Rectangle Thumb()
        {
            int thumbH = ThumbHeight();
            int travel = Math.Max(1, Height - 8 - thumbH);
            int maxVal = Math.Max(1, MaxValue());
            int val = Math.Min(maxVal, Math.Max(0, -view.AutoScrollPosition.Y));
            int top = 4 + (int)((long)travel * val / maxVal);
            int w = dragging ? 8 : (hover ? 7 : 6);
            return new Rectangle((Width - w) / 2, top, w, thumbH);
        }

        private void ScrollTo(int y, int thumbHeight)
        {
            int travel = Math.Max(1, Height - 8 - thumbHeight);
            int pos = Math.Max(0, Math.Min(travel, y - 4));
            int maxVal = MaxValue();
            int val = (int)((long)pos * maxVal / travel);
            view.AutoScrollPosition = new Point(0, val);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            if (MaxValue() <= 0) return;

            Rectangle track = new Rectangle(Width / 2 - 1, 4, 3, Math.Max(1, Height - 8));
            using (GraphicsPath path = Theme.Round(track, 2))
            {
                using (SolidBrush brush = new SolidBrush(Theme.WithAlpha(Theme.Text, 28)))
                    g.FillPath(brush, path);
            }

            Rectangle thumb = Thumb();
            Color color = Theme.Blend(Theme.Line, Theme.Text, dragging ? 0.85 : (hover ? 0.65 : 0.4));
            using (GraphicsPath path = Theme.Round(thumb, 4))
            {
                using (SolidBrush brush = new SolidBrush(color))
                    g.FillPath(brush, path);
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hover = false;
            if (!dragging) Cursor = Cursors.Default;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                base.OnMouseDown(e);
                return;
            }
            Rectangle thumb = Thumb();
            dragging = true;
            if (thumb.Contains(e.Location))
            {
                grabOffset = e.Y - thumb.Top;
            }
            else
            {
                int thumbH = ThumbHeight();
                grabOffset = thumbH / 2;
                ScrollTo(e.Y - grabOffset, thumbH);
            }
            Capture = true;
            Cursor = Cursors.SizeNS;
            Invalidate();
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            hover = ClientRectangle.Contains(e.Location);
            if (dragging)
            {
                int thumbH = ThumbHeight();
                ScrollTo(e.Y - grabOffset, thumbH);
            }
            else
            {
                Cursor = hover ? Cursors.Hand : Cursors.Default;
            }
            Invalidate();
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            dragging = false;
            Capture = false;
            Cursor = hover ? Cursors.Hand : Cursors.Default;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (view != null)
            {
                int notches = e.Delta / 120;
                int step = Math.Max(48, Height / 4);
                int maxVal = MaxValue();
                int val = Math.Min(maxVal, Math.Max(0, -view.AutoScrollPosition.Y - notches * step));
                view.AutoScrollPosition = new Point(0, val);
                Invalidate();
            }
            base.OnMouseWheel(e);
        }
    }

    /// <summary>Rounded, tinted action button.</summary>
    internal sealed class FlatButton : Button
    {
        public Color AccentColor;
        private bool hover;
        private bool down;

        public FlatButton(string text, Color accent)
        {
            AccentColor = accent;
            Text = text;
            Font = Theme.Font(9.5f, true);
            Height = 40;
            Cursor = Cursors.Hand;
            TabStop = false;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Theme.Panel;
            ForeColor = Theme.Text;
            UseVisualStyleBackColor = false;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hover = false;
            down = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            down = true;
            Invalidate();
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            down = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Color parent = Parent != null ? Parent.BackColor : Theme.Bg;
            if (parent.A < 255) parent = Theme.Bg;
            g.Clear(parent);

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            double tint = !Enabled ? 0.05 : (down ? 0.40 : (hover ? 0.28 : 0.16));
            Color fill = Theme.Blend(Theme.Panel, AccentColor, tint);
            if (down) fill = Theme.Blend(Theme.Panel, AccentColor, 0.45);
            Color border = Theme.Blend(Theme.Line, AccentColor, Enabled ? (hover ? 0.75 : 0.40) : 0.15);

            using (GraphicsPath path = Theme.Round(rect, 11))
            {
                using (SolidBrush brush = new SolidBrush(fill)) g.FillPath(brush, path);
                using (Pen pen = new Pen(border)) g.DrawPath(pen, path);
            }

            Color text = Enabled ? Theme.Text : Theme.Blend(Theme.Muted, Theme.Panel, 0.35);
            TextRenderer.DrawText(g, Text, Font, rect, text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    /// <summary>Sidebar navigation row with a Segoe MDL2 icon and active pill.</summary>
    internal sealed class NavItem : Control
    {
        public string Glyph;
        public bool Active;
        private bool hover;

        public NavItem(string text, string glyph, bool active)
        {
            Text = text;
            Glyph = glyph;
            Active = active;
            Width = 200;
            Height = 34;
            Margin = new Padding(0, 1, 0, 0);
            Cursor = Cursors.Hand;
            TabStop = false;
            Font = Theme.Font(9.75f, active);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Color parent = Parent != null ? Parent.BackColor : Theme.Side;
            g.Clear(parent);

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (Active || hover)
            {
                Color fill;
                if (Active)
                {
                    using (LinearGradientBrush brush = new LinearGradientBrush(rect,
                        Theme.Blend(Theme.Side, Theme.Accent2, 0.30),
                        Theme.Blend(Theme.Side, Theme.Accent, 0.16), 0f))
                    {
                        using (GraphicsPath path = Theme.Round(rect, 11)) g.FillPath(brush, path);
                    }
                    fill = Theme.Blend(Theme.Line, Theme.Accent, 0.55);
                }
                else
                {
                    fill = Theme.Blend(Theme.Line, Theme.Accent, 0.15);
                    using (SolidBrush brush = new SolidBrush(Theme.Blend(Theme.Side, Theme.Accent, 0.07)))
                    using (GraphicsPath path = Theme.Round(rect, 11)) g.FillPath(brush, path);
                }
                using (Pen pen = new Pen(fill))
                using (GraphicsPath path = Theme.Round(rect, 11)) g.DrawPath(pen, path);
            }

            if (Active)
            {
                Rectangle bar = new Rectangle(0, (Height - 18) / 2, 3, 18);
                using (SolidBrush brush = new SolidBrush(Theme.Accent))
                using (GraphicsPath path = Theme.Round(bar, 2)) g.FillPath(brush, path);
            }

            Rectangle iconRect = new Rectangle(15, 0, 24, Height);
            using (Font icon = Theme.IconFont(12f))
            {
                TextRenderer.DrawText(g, Glyph, icon, iconRect,
                    Active ? Theme.Accent : Theme.Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPrefix);
            }

            Rectangle textRect = new Rectangle(46, 0, Width - 56, Height);
            TextRenderer.DrawText(g, Text, Font, textRect,
                Active ? Theme.Text : (hover ? Theme.Text : Theme.Muted),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    /// <summary>Sidebar brand card with a gradient, logo mark, version, and repo link.</summary>
    internal sealed class BrandCard : Control
    {
        private readonly EventHandler onRepo;
        private bool repoHover;
        private Rectangle repoRect;

        public BrandCard(EventHandler onRepo)
        {
            this.onRepo = onRepo;
            Height = 166;
            TabStop = false;
            Cursor = Cursors.Default;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            bool inside = repoRect.Contains(e.Location);
            if (inside != repoHover)
            {
                repoHover = inside;
                Cursor = inside ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            repoHover = false;
            Cursor = Cursors.Default;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnClick(EventArgs e)
        {
            if (repoHover && onRepo != null) onRepo(this, e);
            base.OnClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            g.Clear(Parent != null ? Parent.BackColor : Theme.Side);
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Theme.Round(rect, 18))
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(rect,
                    Theme.Blend(Theme.Side, Theme.Accent2, 0.55),
                    Theme.Blend(Theme.Side, Theme.Accent, 0.30), 25f))
                {
                    g.FillPath(brush, path);
                }
                using (Pen pen = new Pen(Theme.Blend(Theme.Line, Theme.Accent, 0.30))) g.DrawPath(pen, path);
            }

            using (SolidBrush glow = new SolidBrush(Theme.WithAlpha(Color.White, 14)))
            {
                g.FillEllipse(glow, Width - 86, -40, 150, 150);
                g.FillEllipse(glow, Width - 52, 58, 96, 96);
            }

            Rectangle logo = new Rectangle(18, 18, 46, 46);
            using (GraphicsPath path = Theme.Round(logo, 14))
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(logo, Theme.Accent, Theme.Accent2, 45f))
                    g.FillPath(brush, path);
            }
            using (Font mark = Theme.Font(18f, true))
            {
                TextRenderer.DrawText(g, "W", mark, logo, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }

            using (Font eyebrow = Theme.Font(7.5f, true))
                TextRenderer.DrawText(g, "WINDOWS", eyebrow, new Point(76, 20), Theme.WithAlpha(Color.White, 175));
            using (Font title = Theme.Font(15f, true))
                TextRenderer.DrawText(g, "MULTI TOOL", title, new Point(74, 34), Color.White);
            using (Font by = Theme.Font(8f, false))
                TextRenderer.DrawText(g, Loc.T("app.by"), by, new Point(76, 60), Theme.WithAlpha(Color.White, 170));

            string version = Loc.T("app.version");
            int versionWidth;
            using (Font ver = Theme.Font(8f, true))
            {
                versionWidth = TextRenderer.MeasureText(g, version, ver).Width + 22;
                Rectangle pill = new Rectangle(18, 82, versionWidth, 23);
                using (GraphicsPath path = Theme.Round(pill, 11))
                {
                    using (SolidBrush brush = new SolidBrush(Theme.WithAlpha(Color.White, 22))) g.FillPath(brush, path);
                    using (Pen pen = new Pen(Theme.WithAlpha(Color.White, 34))) g.DrawPath(pen, path);
                }
                TextRenderer.DrawText(g, version, ver, pill, Theme.WithAlpha(Color.White, 230),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }

            repoRect = new Rectangle(14, 114, Width - 28, 30);
            string repoText = Loc.T("app.repo") + "  \u2197";
            int repoTextWidth;
            using (Font link = Theme.Font(8.5f, true))
            {
                Color color = repoHover ? Color.White : Theme.WithAlpha(Color.White, 195);
                TextRenderer.DrawText(g, repoText, link, repoRect, color,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                repoTextWidth = TextRenderer.MeasureText(g, repoText, link).Width;
            }
            if (repoHover)
            {
                using (Pen pen = new Pen(Theme.WithAlpha(Color.White, 90)))
                    g.DrawLine(pen, repoRect.Left, repoRect.Bottom - 6, repoRect.Left + Math.Min(repoRect.Width, repoTextWidth), repoRect.Bottom - 6);
            }
        }
    }

    /// <summary>Dashboard hero banner with gradient, title, subtitle, and chips.</summary>
    internal sealed class HeroBanner : Control
    {
        private readonly string[] chips;

        public HeroBanner(params string[] chips)
        {
            this.chips = chips ?? new string[0];
            Height = 166;
            TabStop = false;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            g.Clear(Parent != null ? Parent.BackColor : Theme.Bg);
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Theme.Round(rect, 20))
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(rect,
                    Color.FromArgb(61, 68, 156), Color.FromArgb(14, 96, 126), 15f))
                {
                    g.FillPath(brush, path);
                }
            }

            using (SolidBrush glow = new SolidBrush(Theme.WithAlpha(Color.White, 18)))
            {
                g.FillEllipse(glow, Width - 190, -70, 260, 260);
                g.FillEllipse(glow, Width - 120, 74, 180, 180);
            }
            using (Font mark = Theme.Font(46f, true))
            {
                TextRenderer.DrawText(g, "WMT", mark, new Rectangle(Width - 190, 42, 170, 70),
                    Theme.WithAlpha(Color.White, 26),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }

            using (Font eyebrow = Theme.Font(7.5f, true))
                TextRenderer.DrawText(g, "W I N D O W S   M U L T I   T O O L", eyebrow,
                    new Rectangle(28, 20, Width - 56, 18), Theme.WithAlpha(Color.White, 185),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            using (Font title = Theme.Font(23f, true))
                TextRenderer.DrawText(g, Loc.T("dash.hero.title"), title,
                    new Rectangle(26, 38, Width - 60, 40), Color.White,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            using (Font sub = Theme.Font(9.75f, false))
                TextRenderer.DrawText(g, Loc.T("dash.hero.sub"), sub,
                    new Rectangle(28, 78, Width - 80, 24), Theme.WithAlpha(Color.White, 205),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            int x = 28;
            int y = Height - 42;
            using (Font chipFont = Theme.Font(8.5f, false))
            {
                foreach (string chip in chips)
                {
                    if (string.IsNullOrEmpty(chip)) continue;
                    int w = TextRenderer.MeasureText(g, chip, chipFont).Width + 24;
                    Rectangle pill = new Rectangle(x, y, w, 25);
                    using (GraphicsPath path = Theme.Round(pill, 12))
                    {
                        using (SolidBrush brush = new SolidBrush(Theme.WithAlpha(Color.White, 26))) g.FillPath(brush, path);
                        using (Pen pen = new Pen(Theme.WithAlpha(Color.White, 40))) g.DrawPath(pen, path);
                    }
                    TextRenderer.DrawText(g, chip, chipFont, pill, Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                    x += w + 8;
                }
            }
        }
    }

    /// <summary>Dashboard feature card with icon badge and hover state.</summary>
    internal sealed class Card : Panel
    {
        private readonly Color accent;
        private readonly string glyph;
        private readonly string title;
        private readonly string description;
        private bool hover;

        public Card(string text, string desc, Color accent, EventHandler onClick, string glyph)
        {
            title = text;
            description = desc;
            this.accent = accent;
            this.glyph = glyph;
            Width = 344;
            Height = 96;
            Margin = new Padding(0, 0, 14, 6);
            Cursor = Cursors.Hand;
            TabStop = false;
            BackColor = Theme.Bg;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            if (onClick != null) Click += onClick;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            g.Clear(Parent != null ? Parent.BackColor : Theme.Bg);
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            Color fill = hover ? Theme.Blend(Theme.PanelHover, accent, 0.10) : Theme.Panel;
            Color border = hover ? Theme.Blend(Theme.Line, accent, 0.75) : Theme.Blend(Theme.Line, accent, 0.16);
            using (GraphicsPath path = Theme.Round(rect, 16))
            {
                using (SolidBrush brush = new SolidBrush(fill)) g.FillPath(brush, path);
                using (Pen pen = new Pen(border)) g.DrawPath(pen, path);
            }

            Rectangle badge = new Rectangle(20, 22, 46, 46);
            using (GraphicsPath path = Theme.Round(badge, 14))
            {
                using (SolidBrush brush = new SolidBrush(Theme.Blend(Theme.Panel, accent, hover ? 0.30 : 0.20)))
                    g.FillPath(brush, path);
                using (Pen pen = new Pen(Theme.Blend(Theme.Line, accent, 0.45))) g.DrawPath(pen, path);
            }
            if (!string.IsNullOrEmpty(glyph))
            {
                using (Font icon = Theme.IconFont(16f))
                {
                    TextRenderer.DrawText(g, glyph, icon, badge, accent,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }
            }

            using (Font bold = Theme.Font(10.5f, true))
            {
                TextRenderer.DrawText(g, title, bold, new Rectangle(78, 22, Width - 104, 22), Theme.Text,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
            using (Font body = Theme.Font(8.75f, false))
            {
                TextRenderer.DrawText(g, description, body, new Rectangle(80, 50, Width - 104, 52), Theme.Muted,
                    TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            }

            if (hover)
            {
                using (Font chevron = Theme.IconFont(10f))
                {
                    TextRenderer.DrawText(g, Theme.IconChevron, chevron, new Rectangle(Width - 42, 20, 22, 22), accent,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }
            }
        }
    }

    /// <summary>Rounded surface used for grouped content and progress areas.</summary>
    internal sealed class Surface : Panel
    {
        public int Radius = 14;
        public Color FillColor = Theme.Panel;
        public Color AccentStripe = Color.Empty;

        public Surface()
        {
            BackColor = Theme.Bg;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Bg);

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            Color border = AccentStripe.IsEmpty
                ? Theme.Line
                : Theme.Blend(Theme.Line, AccentStripe, 0.28);
            using (GraphicsPath path = Theme.Round(rect, Radius))
            {
                using (SolidBrush brush = new SolidBrush(FillColor)) g.FillPath(brush, path);
                using (Pen pen = new Pen(border)) g.DrawPath(pen, path);
            }

            if (!AccentStripe.IsEmpty && Height > 36)
            {
                Rectangle bar = new Rectangle(1, 16, 3, Height - 32);
                using (GraphicsPath path = Theme.Round(bar, 2))
                using (SolidBrush brush = new SolidBrush(AccentStripe))
                    g.FillPath(brush, path);
            }
        }
    }

    /// <summary>Information card with a painted heading and a scrollable body.</summary>
    internal sealed class InfoCard : Panel
    {
        public readonly Panel Body;
        private readonly string heading;
        private readonly Color accent;

        public InfoCard(string title, Color accent, int height)
        {
            heading = title;
            this.accent = accent;
            Width = 354;
            Height = height;
            Margin = new Padding(0, 0, 12, 16);
            BackColor = Theme.Bg;
            Padding = new Padding(18, 42, 16, 14);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            Body = new Panel();
            Body.Dock = DockStyle.Fill;
            Body.BackColor = Theme.Panel;
            Controls.Add(Body);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            g.Clear(Parent != null ? Parent.BackColor : Theme.Bg);
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Theme.Round(rect, 14))
            {
                using (SolidBrush brush = new SolidBrush(Theme.Panel)) g.FillPath(brush, path);
                using (Pen pen = new Pen(Theme.Blend(Theme.Line, accent, 0.24))) g.DrawPath(pen, path);
            }

            Rectangle dot = new Rectangle(18, 18, 8, 8);
            using (SolidBrush brush = new SolidBrush(accent))
            using (GraphicsPath path = Theme.Round(dot, 4)) g.FillPath(brush, path);

            using (Font font = Theme.Font(10.5f, true))
            {
                TextRenderer.DrawText(g, heading, font, new Rectangle(34, 11, Width - 52, 24), accent,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
        }
    }

    /// <summary>Small rounded label used for the version tag.</summary>
    internal sealed class Pill : Control
    {
        private readonly Color accent;

        public Pill(string text, Color accent)
        {
            Text = text;
            this.accent = accent;
            Height = 24;
            Width = 112;
            TabStop = false;
            Font = Theme.Font(8f, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Bg);

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Theme.Round(rect, Height / 2))
            {
                using (SolidBrush brush = new SolidBrush(Theme.Blend(Theme.Bg, accent, 0.14))) g.FillPath(brush, path);
                using (Pen pen = new Pen(Theme.Blend(Theme.Line, accent, 0.35))) g.DrawPath(pen, path);
            }
            TextRenderer.DrawText(g, Text, Font, rect, accent,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }
    }

    /// <summary>Custom progress bar with rounded track and gradient fill.</summary>
    internal sealed class SlimBar : Control
    {
        private readonly Timer timer;
        private int minimum;
        private int maximum = 100;
        private int value;
        private ProgressBarStyle style = ProgressBarStyle.Continuous;
        private int marqueeSpeed = 25;
        private int marqueePos;

        public SlimBar()
        {
            Height = 10;
            TabStop = false;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            timer = new Timer();
            timer.Interval = 28;
            timer.Tick += delegate
            {
                marqueePos += 5;
                if (marqueePos > Width + 80) marqueePos = -Width / 3;
                Invalidate();
            };
        }

        public int Minimum
        {
            get { return minimum; }
            set { minimum = value; if (this.value < minimum) this.value = minimum; Invalidate(); }
        }

        public int Maximum
        {
            get { return maximum; }
            set { maximum = value <= minimum ? minimum + 1 : value; Invalidate(); }
        }

        public int Value
        {
            get { return value; }
            set
            {
                int v = value;
                if (v < minimum) v = minimum;
                if (v > maximum) v = maximum;
                this.value = v;
                Invalidate();
            }
        }

        public ProgressBarStyle Style
        {
            get { return style; }
            set
            {
                style = value;
                if (style == ProgressBarStyle.Marquee)
                {
                    timer.Interval = Math.Max(12, 60 - marqueeSpeed);
                    timer.Start();
                }
                else
                {
                    timer.Stop();
                }
                Invalidate();
            }
        }

        public int MarqueeAnimationSpeed
        {
            get { return marqueeSpeed; }
            set { marqueeSpeed = value; }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Panel);

            Rectangle track = new Rectangle(0, 0, Width, Height);
            if (track.Width <= 0 || track.Height <= 0) return;
            using (GraphicsPath path = Theme.Round(track, Height / 2))
            using (SolidBrush brush = new SolidBrush(Theme.Blend(Theme.Panel, Theme.Line, 0.55)))
                g.FillPath(brush, path);

            if (style == ProgressBarStyle.Marquee)
            {
                int segment = Math.Max(48, Width / 4);
                int x = marqueePos;
                Rectangle part = new Rectangle(x, 0, segment, Height);
                Rectangle clipped = Rectangle.Intersect(part, track);
                if (clipped.Width > 2)
                {
                    using (GraphicsPath clip = Theme.Round(track, Height / 2))
                    {
                        Region old = g.Clip;
                        g.SetClip(clip);
                        using (LinearGradientBrush brush = new LinearGradientBrush(part, Theme.Accent2, Theme.Accent, 0f))
                            g.FillRectangle(brush, clipped);
                        g.Clip = old;
                    }
                }
                return;
            }

            double ratio = (maximum <= minimum) ? 0 : (value - minimum) / (double)(maximum - minimum);
            int filled = (int)Math.Round(Width * ratio);
            if (filled < Height && filled > 0) filled = Height;
            if (filled > 0)
            {
                Rectangle fill = new Rectangle(0, 0, filled, Height);
                using (GraphicsPath path = Theme.Round(fill, Height / 2))
                using (LinearGradientBrush brush = new LinearGradientBrush(fill, Theme.Accent2, Theme.Accent, 0f))
                    g.FillPath(brush, path);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timer.Stop();
                timer.Dispose();
            }
            base.Dispose(disposing);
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
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Height = 8;
            BackColor = Theme.Panel;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Panel);

            Rectangle track = new Rectangle(0, 0, Width, Height);
            if (track.Width <= 0 || track.Height <= 0) return;
            using (GraphicsPath path = Theme.Round(track, Height / 2))
            using (SolidBrush brush = new SolidBrush(Theme.Blend(Theme.Panel, Theme.Line, 0.7)))
                g.FillPath(brush, path);

            int filled = (int)Math.Round(Width * (value / 100.0));
            if (filled < Height && filled > 0) filled = Height;
            if (filled > 0)
            {
                Rectangle fill = new Rectangle(0, 0, filled, Height);
                using (GraphicsPath path = Theme.Round(fill, Height / 2))
                using (LinearGradientBrush brush = new LinearGradientBrush(fill,
                    Theme.Blend(BarColor, Color.White, 0.25), BarColor, 0f))
                    g.FillPath(brush, path);
            }
        }
    }

    /// <summary>Glowing status indicator for the status bar.</summary>
    internal sealed class StatusDot : Control
    {
        private Color dotColor = Theme.Green;

        public Color DotColor
        {
            get { return dotColor; }
            set { dotColor = value; Invalidate(); }
        }

        public StatusDot()
        {
            Width = 30;
            Height = 30;
            TabStop = false;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Bg);

            using (SolidBrush glow = new SolidBrush(Theme.WithAlpha(dotColor, 45)))
                g.FillEllipse(glow, Width / 2 - 8, Height / 2 - 8, 16, 16);
            using (SolidBrush core = new SolidBrush(dotColor))
                g.FillEllipse(core, Width / 2 - 4, Height / 2 - 4, 8, 8);
        }
    }
}


