using System.Drawing.Drawing2D;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;

namespace PersonalFinanceApp.Helpers;

public static class ButtonStyler
{
    public static void ApplyPrimary(Button btn, Color accentColor, int cornerRadius = 8)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Cursor = Cursors.Hand;

        RippleEffect.Attach(btn, Color.FromArgb(180, 255, 255, 255));
        InteractionEffects.Attach(btn, liftPx: 2f, pressScale: 0.97f);
        GlowAnimator.ApplyGlow(btn, accentColor, radius: 8, cornerRadius: cornerRadius);
        ApplyRoundedRegion(btn, cornerRadius);

        int cr = cornerRadius;
        btn.Paint += (_, pe) =>
        {
            var g = pe.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var b = new Rectangle(0, 0, btn.Width, btn.Height);
            GlowAnimator.DrawGlow(g, btn, b);
            using var path  = MakeRoundedPath(b, cr);
            using var brush = new SolidBrush(btn.BackColor);
            g.FillPath(brush, path);
            TextRenderer.DrawText(g, btn.Text, btn.Font, b,
                btn.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            RippleEffect.DrawRipples(g, btn, b, cornerRadius: cr);
        };
    }

    public static void ApplySecondary(Button btn, int cornerRadius = 8)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Cursor = Cursors.Hand;

        RippleEffect.Attach(btn, Color.FromArgb(80, 100, 100, 100));
        InteractionEffects.Attach(btn, liftPx: 1f, pressScale: 0.98f);
        ApplyRoundedRegion(btn, cornerRadius);

        int cr = cornerRadius;
        btn.Paint += (_, pe) =>
        {
            var g = pe.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var b = new Rectangle(0, 0, btn.Width, btn.Height);
            using var path  = MakeRoundedPath(b, cr);
            using var brush = new SolidBrush(btn.BackColor);
            g.FillPath(brush, path);
            TextRenderer.DrawText(g, btn.Text, btn.Font, b,
                btn.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            RippleEffect.DrawRipples(g, btn, b, cornerRadius: cr);
        };
    }

    private static void ApplyRoundedRegion(Button btn, int cornerRadius)
    {
        void Update()
        {
            if (btn.Width <= 0 || btn.Height <= 0) return;
            using var p = MakeRoundedPath(new Rectangle(0, 0, btn.Width, btn.Height), cornerRadius);
            btn.Region = new Region(p);
        }
        Update();
        btn.Resize += (_, _) => Update();
    }

    private static GraphicsPath MakeRoundedPath(Rectangle rect, int radius)
    {
        int d    = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(rect.X,          rect.Y,          d, d, 180, 90);
        path.AddArc(rect.Right - d,  rect.Y,          d, d, 270, 90);
        path.AddArc(rect.Right - d,  rect.Bottom - d, d, d,   0, 90);
        path.AddArc(rect.X,          rect.Bottom - d, d, d,  90, 90);
        path.CloseFigure();
        return path;
    }
}
