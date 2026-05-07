using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Resources;

using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
using Point = System.Drawing.Point;
using Bitmap = System.Drawing.Bitmap;

namespace PersonalFinanceApp.UI.Controls;

public class TooltipOverlay : Form
{
    // Win32 để làm form click-through
    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hwnd, int nIndex, int dwNewLong);
    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hwnd, int nIndex);

    private const int GWL_EXSTYLE = -20;
    private const int WS_EX_TRANSPARENT = 0x20;
    private const int WS_EX_LAYERED = 0x80000;
    private const int WS_EX_NOACTIVATE = 0x8000000;

    // ── State ──────────────────────────────────────────────────────────
    private List<ChartHitPoint> _points = [];
    private string _theme = "Light";
    private Bitmap? _blurBmp;
    private string _title = "";

    public TooltipOverlay()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        BackColor = Color.Black;         // key color cho transparency
        TransparencyKey = Color.Black;
        StartPosition = FormStartPosition.Manual;
        Size = new Size(180, 80);

        SetStyle(ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint, true);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        // Click-through: WS_EX_TRANSPARENT + WS_EX_LAYERED + WS_EX_NOACTIVATE
        int exStyle = GetWindowLong(Handle, GWL_EXSTYLE);
        SetWindowLong(Handle, GWL_EXSTYLE,
            exStyle | WS_EX_TRANSPARENT | WS_EX_LAYERED | WS_EX_NOACTIVATE);
    }

    // ── Public API ─────────────────────────────────────────────────────
    public void ShowAt(Control owner, Point ownerLocalPt,
                       List<ChartHitPoint> points, string theme)
    {
        if (points.Count == 0) { Hide(); return; }

        _points = points;
        _theme = theme;
        _title = points[0].Label;

        // Measure size needed
        var (w, h) = MeasureTooltip(points);
        Size = new Size(w, h);

        // Position in screen coords, keep inside screen
        var screenPt = owner.PointToScreen(ownerLocalPt);
        int tx = screenPt.X + 16;
        int ty = screenPt.Y - h / 2;
        var screen = Screen.GetWorkingArea(owner);
        if (tx + w > screen.Right) tx = screenPt.X - w - 16;
        if (ty < screen.Top) ty = screen.Top + 4;
        if (ty + h > screen.Bottom) ty = screen.Bottom - h - 4;

        Location = new Point(tx, ty);

        // Capture + blur the area behind this tooltip
        CaptureBackground(screen);

        if (!Visible) Show(owner.FindForm()!);
        Invalidate();
    }

    public new void Hide()
    {
        _blurBmp?.Dispose();
        _blurBmp = null;
        if (Visible) base.Hide();
    }

    // ── Background capture ─────────────────────────────────────────────
    private void CaptureBackground(Rectangle screen)
    {
        _blurBmp?.Dispose();
        try
        {
            var bmp = new Bitmap(Width, Height);
            using var g = Graphics.FromImage(bmp);
            g.CopyFromScreen(Location, Point.Empty, Size);
            _blurBmp = GlassBlur.ApplyGaussianBlur(bmp, passes: 3);
        }
        catch { _blurBmp = null; }
    }

    // ── Paint ──────────────────────────────────────────────────────────
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        bool isDark = Colors.IsDark(_theme);
        var rect = new Rectangle(0, 0, Width - 1, Height - 1);

        // Glass tint color
        Color tint = isDark
            ? Color.FromArgb(15, 20, 38)
            : Color.FromArgb(245, 248, 255);
        Color border = isDark
            ? Color.FromArgb(55, 108, 99, 241)
            : Color.FromArgb(40, 108, 99, 241);

        GlassBlur.DrawGlassPanel(g, rect, _blurBmp, tint,
            isDark ? 0.72f : 0.82f, border, 12f);

        // ── Content ────────────────────────────────────────────────────
        var textColor = isDark
            ? Color.FromArgb(220, 225, 240)
            : Color.FromArgb(20, 25, 50);
        var mutedColor = isDark
            ? Color.FromArgb(120, 130, 160)
            : Color.FromArgb(90, 100, 130);

        using var titleFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        using var lblFont = new Font("Segoe UI", 8f);
        using var valFont = new Font("Segoe UI", 9f, FontStyle.Bold);

        // Title
        g.DrawString(_title, titleFont, new SolidBrush(textColor), 12, 8);

        // Separator
        using var sepPen = new Pen(Color.FromArgb(isDark ? 35 : 25, textColor), 1f);
        g.DrawLine(sepPen, 10, 24, Width - 10, 24);

        // Rows
        float lineH = 20f;
        for (int i = 0; i < _points.Count; i++)
        {
            var pt = _points[i];
            float ry = 28 + i * lineH;

            // Dot glow
            using var glow = new SolidBrush(Color.FromArgb(45, pt.SeriesColor));
            using var dot = new SolidBrush(pt.SeriesColor);
            g.FillEllipse(glow, 10, ry + 4, 11, 11);
            g.FillEllipse(dot, 12, ry + 6, 7, 7);

            // Series name
            g.DrawString(pt.SeriesName, lblFont,
                new SolidBrush(mutedColor), 26, ry + 2);

            // Value right-aligned
            string val = FormatHelper.FormatCurrency(pt.Value);
            var vsz = g.MeasureString(val, valFont);
            g.DrawString(val, valFont,
                new SolidBrush(pt.SeriesColor),
                Width - vsz.Width - 10, ry + 1);
        }
    }

    // ── Measure ────────────────────────────────────────────────────────
    private static (int W, int H) MeasureTooltip(List<ChartHitPoint> pts)
    {
        int h = 30 + pts.Count * 20 + 8;
        int w = 170;

        // Estimate value text width
        using var valFont = new Font("Segoe UI", 9f, FontStyle.Bold);
        using var bmp = new Bitmap(1, 1);
        using var g = Graphics.FromImage(bmp);
        foreach (var pt in pts)
        {
            string val = FormatHelper.FormatCurrency(pt.Value);
            float vw = g.MeasureString(val, valFont).Width;
            w = Math.Max(w, (int)(26 + 60 + vw + 14));
        }

        return (Math.Min(w, 260), h);
    }

    // Không cho alt+f4 đóng overlay
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing)
            e.Cancel = true;
        else base.OnFormClosing(e);
    }
}