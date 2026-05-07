using System.Drawing.Drawing2D;

namespace PersonalFinanceApp.Helpers.UIEffects
{
    public static class ShadowRenderer
    {
        // Draw a soft multi-layer drop shadow behind a rounded rectangle
        public static void DrawShadow(
            Graphics g,
            Rectangle bounds,
            int radius = 12,
            int depth = 8,
            Color? shadowColor = null,
            int offsetX = 0,
            int offsetY = 2)
        {
            Color baseColor = shadowColor ?? Color.FromArgb(80, 0, 0, 0);

            for (int i = depth; i >= 1; i--)
            {
                float ratio = (float)i / depth;
                int alpha = (int)(baseColor.A * ratio * ratio);
                alpha = Math.Max(0, Math.Min(255, alpha));

                int expand = i;
                var shadowRect = new Rectangle(
                    bounds.X - expand + offsetX,
                    bounds.Y - expand + offsetY,
                    bounds.Width + expand * 2,
                    bounds.Height + expand * 2);

                int r = radius + expand;

                using var path = RoundedRect(shadowRect, r);
                using var brush = new SolidBrush(Color.FromArgb(alpha, baseColor.R, baseColor.G, baseColor.B));
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.FillPath(brush, path);
            }
        }

        // Draw shadow then fill the content rectangle with the given fill color
        public static void DrawShadowedPanel(
            Graphics g,
            Rectangle bounds,
            int cornerRadius,
            Color fillColor,
            int shadowDepth = 6,
            Color? shadowColor = null,
            int offsetX = 0,
            int offsetY = 2)
        {
            DrawShadow(g, bounds, cornerRadius, shadowDepth, shadowColor, offsetX, offsetY);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = RoundedRect(bounds, cornerRadius);
            using var brush = new SolidBrush(fillColor);
            g.FillPath(brush, path);
        }

        // Draw a gradient-filled shadowed panel
        public static void DrawShadowedGradientPanel(
            Graphics g,
            Rectangle bounds,
            int cornerRadius,
            Color colorTop,
            Color colorBottom,
            int shadowDepth = 6,
            Color? shadowColor = null,
            int offsetX = 0,
            int offsetY = 2)
        {
            DrawShadow(g, bounds, cornerRadius, shadowDepth, shadowColor, offsetX, offsetY);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = RoundedRect(bounds, cornerRadius);

            if (bounds.Height <= 0 || bounds.Width <= 0) return;

            using var brush = new LinearGradientBrush(bounds, colorTop, colorBottom, LinearGradientMode.Vertical);
            g.FillPath(brush, path);
        }

        // Build a GraphicsPath for a rounded rectangle
        public static GraphicsPath RoundedRect(Rectangle rect, int radius)
        {
            radius = Math.Max(1, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2));
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Clip a Graphics context to a rounded rectangle region
        public static void ClipToRoundedRect(Graphics g, Rectangle bounds, int radius)
        {
            using var path = RoundedRect(bounds, radius);
            g.SetClip(path);
        }
    }
}
