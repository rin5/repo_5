using System.Drawing.Imaging;

// Fix ambiguous
using Color = System.Drawing.Color;
using Bitmap = System.Drawing.Bitmap;

namespace PersonalFinanceApp.Helpers;

public static class GlassBlur
{
    // ── Gaussian blur kernel ───────────────────────────────────────────
    private static readonly float[,] Kernel5 =
    {
        { 1, 4,  6,  4,  1 },
        { 4, 16, 24, 16, 4 },
        { 6, 24, 36, 24, 6 },
        { 4, 16, 24, 16, 4 },
        { 1, 4,  6,  4,  1 }
    };
    private const float KernelSum5 = 256f;

    public static Bitmap CaptureAndBlur(Control ctrl, int radius = 8)
    {
        try
        {
            // Vị trí ctrl trên màn hình
            var screenPt = ctrl.PointToScreen(Point.Empty);
            var rect = new Rectangle(screenPt, ctrl.Size);

            // Clamp trong màn hình
            rect.Intersect(Screen.GetBounds(ctrl));
            if (rect.Width <= 0 || rect.Height <= 0)
                return new Bitmap(1, 1);

            // Capture màn hình
            var capture = new Bitmap(rect.Width, rect.Height,
                PixelFormat.Format32bppArgb);
            using var g = Graphics.FromImage(capture);
            g.CopyFromScreen(rect.Location, Point.Empty, rect.Size);

            return ApplyGaussianBlur(capture, radius);
        }
        catch
        {
            return new Bitmap(1, 1);
        }
    }

    public static Bitmap CaptureRegionAndBlur(
        Control parent, Rectangle regionInParent, int radius = 10)
    {
        try
        {
            if (regionInParent.Width <= 0 || regionInParent.Height <= 0)
                return new Bitmap(1, 1);

            var bmp = new Bitmap(regionInParent.Width, regionInParent.Height,
                PixelFormat.Format32bppArgb);
            using var g = Graphics.FromImage(bmp);

            // Vẽ parent content vào bitmap tại offset
            g.TranslateTransform(-regionInParent.X, -regionInParent.Y);
            parent.DrawToBitmap(bmp, new Rectangle(
                -regionInParent.X, -regionInParent.Y,
                parent.Width, parent.Height));

            return ApplyGaussianBlur(bmp, radius);
        }
        catch
        {
            return new Bitmap(1, 1);
        }
    }

    public static Bitmap ApplyGaussianBlur(Bitmap src, int passes = 2)
    {
        // Box blur nhiều lần ≈ Gaussian blur (Central Limit Theorem)
        var result = new Bitmap(src);
        for (int p = 0; p < passes; p++)
            result = BoxBlur(result);
        return result;
    }

    private static Bitmap BoxBlur(Bitmap src)
    {
        int w = src.Width, h = src.Height;
        var dst = new Bitmap(w, h, PixelFormat.Format32bppArgb);

        var srcData = src.LockBits(
            new Rectangle(0, 0, w, h),
            ImageLockMode.ReadOnly,
            PixelFormat.Format32bppArgb);
        var dstData = dst.LockBits(
            new Rectangle(0, 0, w, h),
            ImageLockMode.WriteOnly,
            PixelFormat.Format32bppArgb);

        unsafe
        {
            byte* s = (byte*)srcData.Scan0;
            byte* d = (byte*)dstData.Scan0;
            int stride = srcData.Stride;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int r = 0, g = 0, b = 0, count = 0;
                    for (int dy = -2; dy <= 2; dy++)
                    {
                        int ny = Math.Clamp(y + dy, 0, h - 1);
                        for (int dx = -2; dx <= 2; dx++)
                        {
                            int nx = Math.Clamp(x + dx, 0, w - 1);
                            int idx = ny * stride + nx * 4;
                            b += s[idx]; g += s[idx + 1]; r += s[idx + 2];
                            count++;
                        }
                    }
                    int outIdx = y * stride + x * 4;
                    d[outIdx] = (byte)(b / count);
                    d[outIdx + 1] = (byte)(g / count);
                    d[outIdx + 2] = (byte)(r / count);
                    d[outIdx + 3] = 255;
                }
            }
        }

        src.UnlockBits(srcData);
        dst.UnlockBits(dstData);
        src.Dispose();
        return dst;
    }

    public static void DrawGlassPanel(
        Graphics g,
        Rectangle rect,
        Bitmap? blurredBg,
        Color tint,
        float tintAlpha,
        Color borderColor,
        float cornerRadius = 12f)
    {
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        using var path = GetRoundedPath(
            new System.Drawing.RectangleF(rect.X, rect.Y, rect.Width, rect.Height),
            cornerRadius);

        // 1. Clip và vẽ blurred background
        if (blurredBg != null && blurredBg.Width > 1)
        {
            g.SetClip(path);
            g.DrawImage(blurredBg, rect);
            g.ResetClip();
        }

        // 2. Tint overlay (glass tint)
        using var tintBrush = new System.Drawing.SolidBrush(
            Color.FromArgb((int)(tintAlpha * 255), tint));
        g.FillPath(tintBrush, path);

        // 3. Noise texture simulation (fine dots)
        DrawNoiseOverlay(path, g, rect);

        // 4. Top edge sheen (1px gradient line)
        using var sheenPath = GetRoundedPath(
            new System.Drawing.RectangleF(rect.X + 1, rect.Y + 1,
                rect.Width - 2, rect.Height * 0.45f), cornerRadius - 1);
        using var sheenBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
            new System.Drawing.RectangleF(rect.X, rect.Y, rect.Width, rect.Height * 0.45f),
            Color.FromArgb(45, Color.White),
            Color.FromArgb(0, Color.White),
            System.Drawing.Drawing2D.LinearGradientMode.Vertical);
        g.FillPath(sheenBrush, sheenPath);

        // 5. Border
        using var borderPen = new System.Drawing.Pen(borderColor, 1f);
        g.DrawPath(borderPen, path);

        // 6. Inner top highlight line
        using var highlightPen = new System.Drawing.Pen(
            Color.FromArgb(30, Color.White), 1f);
        g.DrawLine(highlightPen,
            rect.X + cornerRadius, rect.Y + 1,
            rect.X + rect.Width - cornerRadius, rect.Y + 1);
    }

    private static void DrawNoiseOverlay(
        System.Drawing.Drawing2D.GraphicsPath path,
        Graphics g, Rectangle rect)
    {
        // Simulate glass noise — fine semi-transparent dots
        var rng = new Random(42); // fixed seed = consistent pattern
        g.SetClip(path);
        using var noiseBrush = new System.Drawing.SolidBrush(Color.FromArgb(3, 255, 255, 255));
        for (int i = 0; i < rect.Width * rect.Height / 40; i++)
        {
            int nx = rect.X + rng.Next(rect.Width);
            int ny = rect.Y + rng.Next(rect.Height);
            g.FillRectangle(noiseBrush, nx, ny, 1, 1);
        }
        g.ResetClip();
    }

    public static System.Drawing.Drawing2D.GraphicsPath GetRoundedPath(
        System.Drawing.RectangleF r, float radius)
    {
        float d = radius * 2;
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.X + r.Width - d, r.Y, d, d, 270, 90);
        path.AddArc(r.X + r.Width - d, r.Y + r.Height - d, d, d, 0, 90);
        path.AddArc(r.X, r.Y + r.Height - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}