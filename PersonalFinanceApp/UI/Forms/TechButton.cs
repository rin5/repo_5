using System.Drawing.Drawing2D;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;

namespace PersonalFinanceApp.UI.Forms
{
    internal sealed class TechButton : Button
    {
        // Catppuccin Mocha — matches AuthForm palette
        private static readonly Color GradA = Color.FromArgb(0x89, 0xB4, 0xFA);
        private static readonly Color GradB = Color.FromArgb(0xF3, 0x8B, 0xA8);


        private const int Radius = 10;
        private bool _hovered;

        public TechButton()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint             |
                ControlStyles.SupportsTransparentBackColor,
                true);

            FlatStyle                 = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor                 = Color.Transparent;
            ForeColor                 = Color.White;
            Cursor                    = Cursors.Hand;
            UseVisualStyleBackColor   = false;
        }
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            UpdateRegion();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRegion();
        }

        private void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            // Use ClientRectangle (0,0,W,H) — integer coordinates, matches PixelOffsetMode.None.
            using var path = MakeRoundedPath(ClientRectangle, Radius);
            Region = new Region(path);
        }

        // ── Hover tracking ─────────────────────────────────────────────────
        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true;  Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; Invalidate(); }

        protected override void OnPaintBackground(PaintEventArgs e)
            => base.OnPaintBackground(e);

        // ── Full custom paint ──────────────────────────────────────────────
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode     = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.None;

            var bounds = ClientRectangle;
            using var path = MakeRoundedPath(bounds, Radius);

            g.SetClip(path, System.Drawing.Drawing2D.CombineMode.Replace);

            // 1. Gradient fill — inside the clip = inside the rounded path
            using var br = new LinearGradientBrush(bounds, GradA, GradB,
                                                    LinearGradientMode.Horizontal);
            g.FillRectangle(br, bounds);

            g.ResetClip(); // restore full clip for text, accents, ripple

            // 2. Centred button text
            TextRenderer.DrawText(g, Text, Font, bounds, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis);

            // 3. Corner accent marks — only while hovered
            if (_hovered)
                DrawCornerAccents(g, bounds);

            // 4. Ripple overlay (RippleEffect.Attach in AuthForm manages the timer)
            RippleEffect.DrawRipples(g, this, bounds, cornerRadius: Radius);
        }

        // ── Corner accents: 3-layer glow at each corner ────────────────────
        private static void DrawCornerAccents(Graphics g, Rectangle b)
        {
            const int Len    = 10; // arm length of each L-mark
            const int Margin = 3;  // inset from edge

            // Layer 1 — outer halo (α=50): wide, barely-visible warm bloom
            using var outer = new Pen(Color.FromArgb(50, 255, 255, 255), 8f)
                { LineJoin = LineJoin.Miter };
            DrawAllCorners(g, outer, b, Len, Margin);

            // Layer 2 — mid glow (α=150): tighter, clearly visible
            using var mid = new Pen(Color.FromArgb(150, 255, 255, 255), 3.5f)
                { LineJoin = LineJoin.Miter };
            DrawAllCorners(g, mid, b, Len, Margin);

            // Layer 3 — crisp white core (α=255): the sharp visible mark
            using var core = new Pen(Color.FromArgb(255, 255, 255, 255), 1.5f)
                { LineJoin = LineJoin.Miter };
            DrawAllCorners(g, core, b, Len, Margin);
        }

        private static void DrawAllCorners(Graphics g, Pen pen, Rectangle b, int len, int m)
        {
            int x0 = b.Left   + m;
            int x1 = b.Right  - m - 1;
            int y0 = b.Top    + m;
            int y1 = b.Bottom - m - 1;

            // ┌ Top-left
            g.DrawLine(pen, x0, y0, x0 + len, y0);
            g.DrawLine(pen, x0, y0, x0, y0 + len);
            // ┐ Top-right
            g.DrawLine(pen, x1, y0, x1 - len, y0);
            g.DrawLine(pen, x1, y0, x1, y0 + len);
            // └ Bottom-left
            g.DrawLine(pen, x0, y1, x0 + len, y1);
            g.DrawLine(pen, x0, y1, x0, y1 - len);
            // ┘ Bottom-right
            g.DrawLine(pen, x1, y1, x1 - len, y1);
            g.DrawLine(pen, x1, y1, x1, y1 - len);
        }

        // ── Shared helper ──────────────────────────────────────────────────
        private static GraphicsPath MakeRoundedPath(Rectangle rect, int radius)
        {
            int d    = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(rect.X,         rect.Y,          d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y,          d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d,   0, 90);
            path.AddArc(rect.X,         rect.Bottom - d, d, d,  90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
