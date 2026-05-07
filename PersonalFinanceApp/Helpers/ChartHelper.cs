using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using PersonalFinanceApp.DTOs;
using PersonalFinanceApp.Resources;

using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
using PointF = System.Drawing.PointF;
using RectangleF = System.Drawing.RectangleF;

namespace PersonalFinanceApp.Helpers;

// ════════════════════════════════════════════════════════════════════════
//  HIT DATA — mỗi điểm dữ liệu trên biểu đồ
// ════════════════════════════════════════════════════════════════════════
public record ChartHitPoint(
    float PixelX,
    float PixelY,
    string Label,
    decimal Value,
    Color SeriesColor,
    string SeriesName);

// ════════════════════════════════════════════════════════════════════════
//  CHART HELPER — vẽ GDI+ với hover + pan + glass
// ════════════════════════════════════════════════════════════════════════
public static class ChartHelper
{
    // ── Palette ────────────────────────────────────────────────────────
    public static readonly Color[] Palette =
    [
        Color.FromArgb(108, 99,  241),
        Color.FromArgb(16,  217, 140),
        Color.FromArgb(244, 63,  94),
        Color.FromArgb(249, 115, 22),
        Color.FromArgb(34,  211, 238),
        Color.FromArgb(236, 72,  153),
        Color.FromArgb(251, 191, 36),
        Color.FromArgb(167, 139, 250),
    ];

    // ════════════════════════════════════════════════════════════════════
    //  PIE / DONUT
    // ════════════════════════════════════════════════════════════════════
    public static void DrawPieChart(
        Graphics g, int width, int height,
        List<CategoryReportDto> data, string theme,
        int hoveredIndex = -1,
        string? overrideCenterPct = null,
        string? overrideCenterLabel = null,
        string? periodLabel = null,
        string? chartTitle = null)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        bool isDark = Colors.IsDark(theme);
        var bgColor = isDark ? Colors.Dark.Surface : Colors.Light.CardBack;
        var textColor = isDark ? Colors.Dark.TextPrimary : Colors.Light.TextPrimary;
        var mutedColor = isDark ? Colors.Dark.TextSecondary : Colors.Light.TextSecondary;

        g.Clear(bgColor);
        DrawChartTitle(g, width, 0, chartTitle, textColor);

        if (data.Count == 0 || data.Sum(d => d.Total) <= 0)
        { DrawEmptyState(g, width, height, "Không có dữ liệu", mutedColor); return; }

        double total = (double)data.Sum(d => d.Total);
        int legendW = Math.Min(width / 2, 200);
        int pieSize = Math.Clamp(Math.Min(height - 40, width - legendW - 40), 80, 400);
        int pieX = (width - legendW - pieSize) / 2;
        int pieY = (height - pieSize) / 2;
        var pieRect = new Rectangle(pieX, pieY, pieSize, pieSize);

        // Outer glow ring
        DrawPieGlow(g, pieRect, isDark);

        // Slices
        float startAngle = -90f;
        int count = Math.Min(data.Count, Palette.Length);

        for (int i = 0; i < count; i++)
        {
            float sweep = (float)(data[i].Total / (decimal)total * 360m);
            var color = Palette[i];
            bool hov = (i == hoveredIndex);

            // Hovered slice: explode outward
            var drawRect = pieRect;
            if (hov)
            {
                int explode = 8;
                float midA = (startAngle + sweep / 2f) * (float)Math.PI / 180f;
                drawRect = new Rectangle(
                    pieRect.X + (int)(Math.Cos(midA) * explode),
                    pieRect.Y + (int)(Math.Sin(midA) * explode),
                    pieRect.Width, pieRect.Height);
            }

            using var brush = new SolidBrush(color);
            g.FillPie(brush, drawRect, startAngle, sweep);

            // Glow on hovered
            if (hov)
            {
                using var glowPen = new Pen(Color.FromArgb(80, color), 4f);
                g.DrawPie(glowPen, drawRect, startAngle, sweep);
            }

            using var borderPen = new Pen(bgColor, 2f);
            g.DrawPie(borderPen, drawRect, startAngle, sweep);

            startAngle += sweep;
        }

        // Donut hole with glass effect
        int holeSize = (int)(pieSize * 0.45f);
        int holeX = pieX + (pieSize - holeSize) / 2;
        int holeY = pieY + (pieSize - holeSize) / 2;

        DrawGlassCircle(g, holeX, holeY, holeSize, bgColor, isDark);

        // Center text — scale fonts with pie size to avoid clipping when small
        int cx = pieX + pieSize / 2;
        int cy = pieY + pieSize / 2;

        static string FmtPct(decimal p) =>
            p > 0 && p < 0.1m ? "< 0.1%" : $"{p:0.0}%";

        string? centerPct, centerName;
        if (hoveredIndex >= 0 && hoveredIndex < data.Count)
        {
            centerPct  = FmtPct(data[hoveredIndex].Percentage);
            centerName = data[hoveredIndex].CategoryName;
        }
        else
        {
            centerPct  = overrideCenterPct  ?? (data.Count > 0 ? FmtPct(data[0].Percentage) : null);
            centerName = overrideCenterLabel ?? (data.Count > 0 ? data[0].CategoryName      : null);
        }

        float bigFontPt = Math.Max(8f,  Math.Min(11f,  pieSize * 0.09f));
        float smFontPt  = Math.Max(6.5f, Math.Min(7.5f, pieSize * 0.065f));
        using var bigFont = new Font("Segoe UI", bigFontPt, FontStyle.Bold);
        using var smFont  = new Font("Segoe UI", smFontPt);

        if (centerPct != null)
        {
            bool hasLabel = !string.IsNullOrEmpty(centerName);
            DrawCenteredString(g, centerPct, bigFont, textColor, cx, cy - (hasLabel ? 8 : 0));
            if (hasLabel)
            {
                string displayName = centerName!.Length > 10
                    ? centerName[..9] + "…" : centerName;
                DrawCenteredString(g, displayName, smFont, mutedColor, cx, cy + 10);
            }
        }

        DrawPieLegend(g, data, legendW, width, height, textColor, mutedColor, hoveredIndex);

        if (!string.IsNullOrEmpty(periodLabel))
        {
            using var periodFont = new Font("Segoe UI Semibold", 11f, FontStyle.Bold);
            var pSz = g.MeasureString(periodLabel, periodFont);
            // pill background
            using var pillBrush = new SolidBrush(Color.FromArgb(isDark ? 70 : 50, 108, 99, 241));
            FillRoundedRectF(g, pillBrush, new RectangleF(6f, 6f, pSz.Width + 14f, pSz.Height + 4f), 6f);
            using var pBrush = new SolidBrush(textColor);
            g.DrawString(periodLabel, periodFont, pBrush, 12f, 8f);
        }
    }

    /// <summary>Tìm slice index tại điểm chuột — dùng trong MouseMove.</summary>
    public static int HitTestPie(
        int mx, int my, int width, int height,
        List<CategoryReportDto> data)
    {
        if (data.Count == 0) return -1;
        double total = (double)data.Sum(d => d.Total);
        int legendW = Math.Min(width / 2, 200);
        int pieSize = Math.Clamp(Math.Min(height - 40, width - legendW - 40), 80, 400);
        int cx = (width - legendW - pieSize) / 2 + pieSize / 2;
        int cy = (height - pieSize) / 2 + pieSize / 2;

        double dx = mx - cx, dy = my - cy;
        double dist = Math.Sqrt(dx * dx + dy * dy);
        double inner = pieSize * 0.225;
        double outer = pieSize / 2.0;

        if (dist < inner || dist > outer) return -1;

        double angle = Math.Atan2(dy, dx) * 180.0 / Math.PI + 90.0;
        if (angle < 0) angle += 360.0;

        double startA = 0;
        for (int i = 0; i < Math.Min(data.Count, Palette.Length); i++)
        {
            double sweep = (double)data[i].Total / total * 360.0;
            if (angle >= startA && angle < startA + sweep) return i;
            startA += sweep;
        }
        return -1;
    }

    private static void DrawPieGlow(Graphics g, Rectangle rect, bool isDark)
    {
        if (!isDark) return;
        // Outer soft ring
        using var pen = new Pen(Color.FromArgb(20, 108, 99, 241), 8f);
        g.DrawEllipse(pen, rect.X - 4, rect.Y - 4, rect.Width + 8, rect.Height + 8);
    }

    private static void DrawGlassCircle(
        Graphics g, int x, int y, int size, Color bg, bool isDark)
    {
        // Base fill
        using var bgBrush = new SolidBrush(bg);
        g.FillEllipse(bgBrush, x, y, size, size);

        // Glass sheen — top-left highlight
        var topRect = new RectangleF(x + size * 0.15f, y + size * 0.08f,
                                      size * 0.5f, size * 0.3f);
        using var shineBrush = new LinearGradientBrush(
            topRect,
            Color.FromArgb(isDark ? 25 : 40, Color.White),
            Color.FromArgb(0, Color.White),
            LinearGradientMode.Vertical);
        g.FillEllipse(shineBrush, topRect);
    }

    private static void DrawPieLegend(
        Graphics g, List<CategoryReportDto> data,
        int legendW, int width, int height,
        Color textColor, Color mutedColor, int hoveredIndex)
    {
        int x = width - legendW + 8;
        int y = 20;
        int itemH = 32;
        int maxItems = Math.Min(data.Count, (height - 40) / Math.Max(itemH, 1));

        using var nameFont = new Font("Segoe UI", 12f);
        using var pctFont = new Font("Segoe UI", 10.5f, FontStyle.Bold);

        for (int i = 0; i < maxItems; i++)
        {
            var item = data[i];
            var color = Palette[i % Palette.Length];
            int iy = y + i * itemH;
            bool hov = (i == hoveredIndex);
            float alpha = hov ? 1f : 0.7f;

            // Highlight row background
            if (hov)
            {
                using var rowBrush = new SolidBrush(Color.FromArgb(20, color));
                g.FillRectangle(rowBrush, x - 4, iy - 1, legendW - 6, itemH);
            }

            using var glowBrush = new SolidBrush(Color.FromArgb(50, color));
            using var dotBrush = new SolidBrush(color);
            g.FillEllipse(glowBrush, x - 2, iy + 5, 16, 16);
            g.FillEllipse(dotBrush, x, iy + 7, 12, 12);

            string name = item.CategoryName.Length > 12
                ? item.CategoryName[..11] + "…" : item.CategoryName;
            var nameColor = hov ? textColor
                : Color.FromArgb((int)(alpha * 255), mutedColor.R, mutedColor.G, mutedColor.B);

            g.DrawString(name, nameFont, new SolidBrush(nameColor), x + 18, iy + 4);

            string pctStr = item.Percentage > 0 && item.Percentage < 0.1m
                ? "< 0.1%" : $"{item.Percentage:0.0}%";
            var pctSz = g.MeasureString(pctStr, pctFont);
            g.DrawString(pctStr, pctFont,
                new SolidBrush(color),
                x + legendW - pctSz.Width - 10, iy + 4);
        }
    }

    // ════════════════════════════════════════════════════════════════════
    //  COLUMN CHART — với hover highlight + crosshair + pan
    // ════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Trả về list HitPoint để ChartControl tự vẽ tooltip.
    /// panOffset: số cột bị scroll sang trái (0 = đầu).
    /// visibleCount: số cột hiển thị cùng lúc (0 = tất cả).
    /// </summary>
    public static List<ChartHitPoint> DrawColumnChart(
        Graphics g, int width, int height,
        List<MonthlyReportDto> data, string theme,
        int hoveredGroupIndex = -1,
        int panOffset = 0,
        int visibleCount = 0,
        string? chartTitle = null)
    {
        var hits = new List<ChartHitPoint>();

        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        bool isDark = Colors.IsDark(theme);
        var bgColor = isDark ? Colors.Dark.Surface : Colors.Light.CardBack;
        var textColor = isDark ? Colors.Dark.TextPrimary : Colors.Light.TextPrimary;
        var mutedColor = isDark ? Colors.Dark.TextSecondary : Colors.Light.TextSecondary;
        var gridColor = Color.FromArgb(isDark ? 35 : 25,
                              mutedColor.R, mutedColor.G, mutedColor.B);

        // Glass background
        DrawGlassBackground(g, width, height, bgColor, isDark);
        DrawChartTitle(g, width, 64, chartTitle, textColor);

        if (data.Count == 0)
        { DrawEmptyState(g, width, height, "Không có dữ liệu", mutedColor); return hits; }

        int padLeft = 64, padRight = 20, padTop = 36, padBottom = 48;
        int chartW = width - padLeft - padRight;
        int chartH = height - padTop - padBottom;
        if (chartW <= 0 || chartH <= 0) return hits;

        // Visible window
        if (visibleCount <= 0 || visibleCount > data.Count) visibleCount = data.Count;
        panOffset = Math.Clamp(panOffset, 0, Math.Max(0, data.Count - visibleCount));
        var visible = data.Skip(panOffset).Take(visibleCount).ToList();

        double maxVal = visible.Count > 0
            ? (double)Math.Max(visible.Max(d => d.TotalIncome), visible.Max(d => d.TotalExpense))
            : 1;
        if (maxVal <= 0) maxVal = 1;
        maxVal *= 1.08; // headroom

        using var axisFont = new Font("Segoe UI", 7.5f);
        using var gridPen = new Pen(gridColor, 1f);

        // Y grid lines + labels
        for (int i = 0; i <= 4; i++)
        {
            int gy = padTop + (int)(chartH * (1.0 - i / 4.0));
            gridPen.DashStyle = i == 0 ? DashStyle.Solid : DashStyle.Dash;
            g.DrawLine(gridPen, padLeft, gy, padLeft + chartW, gy);

            string lbl = FormatMoney((decimal)(maxVal * i / 4.0));
            var sz = g.MeasureString(lbl, axisFont);
            g.DrawString(lbl, axisFont, new SolidBrush(mutedColor),
                padLeft - sz.Width - 4, gy - sz.Height / 2);
        }

        var incomeColor = isDark ? Colors.Dark.Income : Colors.Light.Income;
        var expenseColor = isDark ? Colors.Dark.Expense : Colors.Light.Expense;

        int groupCount = visible.Count;
        int groupWidth = chartW / Math.Max(groupCount, 1);
        int barWidth = Math.Max(6, Math.Min(22, (int)(groupWidth * 0.28)));
        int barGap = 3;

        for (int i = 0; i < groupCount; i++)
        {
            var d = visible[i];
            int gx = padLeft + i * groupWidth + groupWidth / 2;
            bool hov = (i + panOffset == hoveredGroupIndex);

            // Hover column background
            if (hov)
            {
                using var colBrush = new SolidBrush(Color.FromArgb(18, incomeColor));
                int colX = padLeft + i * groupWidth + 2;
                g.FillRectangle(colBrush, colX, padTop, groupWidth - 4, chartH);
            }

            // Income bar
            int incH = Math.Max(2, (int)((double)d.TotalIncome / maxVal * chartH));
            int incX = gx - barWidth - barGap;
            int incY = padTop + chartH - incH;
            DrawGlassBar(g, incX, incY, barWidth, incH, incomeColor, hov, isDark);

            // Expense bar
            int expH = Math.Max(2, (int)((double)d.TotalExpense / maxVal * chartH));
            int expX = gx + barGap;
            int expY = padTop + chartH - expH;
            DrawGlassBar(g, expX, expY, barWidth, expH, expenseColor, hov, isDark);

            // X label
            string lbl = $"T{d.Month:D2}/{d.Year % 100:D2}";
            var sz = g.MeasureString(lbl, axisFont);
            var lblColor = hov ? textColor : mutedColor;
            g.DrawString(lbl, axisFont, new SolidBrush(lblColor),
                gx - sz.Width / 2, padTop + chartH + 6);

            // Crosshair vertical line on hover
            if (hov)
            {
                using var crossPen = new Pen(Color.FromArgb(60, incomeColor), 1f)
                { DashStyle = DashStyle.Dash };
                g.DrawLine(crossPen, gx, padTop, gx, padTop + chartH);
            }

            // Collect hit points
            hits.Add(new ChartHitPoint(
                incX + barWidth / 2f, incY,
                lbl, d.TotalIncome, incomeColor, "Thu nhập"));
            hits.Add(new ChartHitPoint(
                expX + barWidth / 2f, expY,
                lbl, d.TotalExpense, expenseColor, "Chi tiêu"));
        }

        // Pan indicator
        DrawPanIndicator(g, width, height, padBottom, panOffset, data.Count, visibleCount, mutedColor);

        DrawLegend(g, width, 10, incomeColor, expenseColor, mutedColor);
        return hits;
    }

    private static void DrawGlassBar(
        Graphics g, int x, int y, int w, int h,
        Color color, bool highlighted, bool isDark)
    {
        if (h <= 1 || w <= 0) return;

        var rect = new Rectangle(x, y, w, h);

        // Main gradient
        int alpha1 = highlighted ? 230 : 190;
        int alpha2 = highlighted ? 160 : 110;
        using var brush = new LinearGradientBrush(rect,
            Color.FromArgb(alpha1, color),
            Color.FromArgb(alpha2, color),
            LinearGradientMode.Vertical);

        int r = Math.Min(5, w / 2);
        using var path = RoundedTopRect(x, y, w, h, r);
        g.FillPath(brush, path);

        // Glass sheen (left highlight strip)
        int sheenW = Math.Max(2, w / 4);
        using var sheenBrush = new LinearGradientBrush(
            new Rectangle(x, y, sheenW, h),
            Color.FromArgb(isDark ? 50 : 70, Color.White),
            Color.FromArgb(0, Color.White),
            LinearGradientMode.Horizontal);
        using var sheenPath = RoundedTopRect(x, y, sheenW, h, r);
        g.FillPath(sheenBrush, sheenPath);

        // Top glow dot when highlighted
        if (highlighted)
        {
            using var topGlow = new SolidBrush(Color.FromArgb(90, color));
            g.FillEllipse(topGlow, x - 3, y - 3, w + 6, 10);
            using var topBright = new SolidBrush(Color.FromArgb(200, color));
            g.FillRectangle(topBright, x, y, w, 2);
        }
    }

    // ════════════════════════════════════════════════════════════════════
    //  LINE CHART — Bezier + hover crosshair + pan
    // ════════════════════════════════════════════════════════════════════
    public static List<ChartHitPoint> DrawLineChart(
        Graphics g, int width, int height,
        List<TrendDto> data, string theme,
        float hoverX = -1,
        int panOffset = 0,
        int visibleCount = 0,
        string? chartTitle = null)
    {
        var hits = new List<ChartHitPoint>();

        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        bool isDark = Colors.IsDark(theme);
        var bgColor = isDark ? Colors.Dark.Surface : Colors.Light.CardBack;
        var textColor = isDark ? Colors.Dark.TextPrimary : Colors.Light.TextPrimary;
        var mutedColor = isDark ? Colors.Dark.TextSecondary : Colors.Light.TextSecondary;
        var gridColor = Color.FromArgb(isDark ? 35 : 25,
                              mutedColor.R, mutedColor.G, mutedColor.B);

        DrawGlassBackground(g, width, height, bgColor, isDark);
        DrawChartTitle(g, width, 64, chartTitle, textColor);

        if (data.Count < 2)
        {
            DrawEmptyState(g, width, height,
                data.Count == 0 ? "Không có dữ liệu" : "Cần ít nhất 2 kỳ", mutedColor);
            return hits;
        }

        int padLeft = 64, padRight = 20, padTop = 36, padBottom = 48;
        int chartW = width - padLeft - padRight;
        int chartH = height - padTop - padBottom;
        if (chartW <= 0 || chartH <= 0) return hits;

        if (visibleCount <= 0 || visibleCount > data.Count) visibleCount = data.Count;
        panOffset = Math.Clamp(panOffset, 0, Math.Max(0, data.Count - visibleCount));
        var visible = data.Skip(panOffset).Take(visibleCount).ToList();

        double maxVal = visible.Count > 0
            ? (double)Math.Max(visible.Max(d => d.Income), visible.Max(d => d.Expense)) * 1.12
            : 1;
        if (maxVal <= 0) maxVal = 1;

        using var axisFont = new Font("Segoe UI", 7.5f);
        using var gridPen = new Pen(gridColor, 1f);

        for (int i = 0; i <= 4; i++)
        {
            int gy = padTop + (int)(chartH * (1.0 - i / 4.0));
            gridPen.DashStyle = i == 0 ? DashStyle.Solid : DashStyle.Dash;
            g.DrawLine(gridPen, padLeft, gy, padLeft + chartW, gy);

            string lbl = FormatMoney((decimal)(maxVal * i / 4.0));
            var sz = g.MeasureString(lbl, axisFont);
            g.DrawString(lbl, axisFont, new SolidBrush(mutedColor),
                padLeft - sz.Width - 4, gy - sz.Height / 2);
        }

        // Compute points
        var incPts = new PointF[visible.Count];
        var expPts = new PointF[visible.Count];

        for (int i = 0; i < visible.Count; i++)
        {
            float px = visible.Count > 1
                ? padLeft + (float)((double)i / (visible.Count - 1) * chartW)
                : padLeft + chartW / 2f;

            incPts[i] = new PointF(px,
                padTop + chartH - (float)((double)visible[i].Income / maxVal * chartH));
            expPts[i] = new PointF(px,
                padTop + chartH - (float)((double)visible[i].Expense / maxVal * chartH));
        }

        var incomeColor = isDark ? Colors.Dark.Income : Colors.Light.Income;
        var expenseColor = isDark ? Colors.Dark.Expense : Colors.Light.Expense;

        // Area fill
        DrawLineArea(g, incPts, incomeColor, padTop + chartH, 55);
        DrawLineArea(g, expPts, expenseColor, padTop + chartH, 40);

        // Bezier curves
        DrawBezierLine(g, incPts, incomeColor, 2.5f);
        DrawBezierLine(g, expPts, expenseColor, 2.5f);

        // Find nearest X for crosshair
        int nearestIdx = -1;
        if (hoverX >= padLeft && hoverX <= padLeft + chartW && visible.Count > 1)
        {
            float minDist = float.MaxValue;
            for (int i = 0; i < incPts.Length; i++)
            {
                float d = Math.Abs(incPts[i].X - hoverX);
                if (d < minDist) { minDist = d; nearestIdx = i; }
            }
        }

        // Crosshair + hover highlight
        if (nearestIdx >= 0)
        {
            float hx = incPts[nearestIdx].X;

            // Vertical crosshair line
            using var crossPen = new Pen(Color.FromArgb(60, incomeColor), 1f)
            { DashStyle = DashStyle.Dash };
            g.DrawLine(crossPen, hx, padTop, hx, padTop + chartH);

            // Horizontal lines to each series
            using var hLinePen = new Pen(Color.FromArgb(30, mutedColor), 1f)
            { DashStyle = DashStyle.Dot };
            g.DrawLine(hLinePen, padLeft, incPts[nearestIdx].Y, hx, incPts[nearestIdx].Y);
            g.DrawLine(hLinePen, padLeft, expPts[nearestIdx].Y, hx, expPts[nearestIdx].Y);
        }

        // Dots (only near cursor, all if small dataset)
        bool drawAllDots = visible.Count <= 12;
        for (int i = 0; i < incPts.Length; i++)
        {
            bool emphasized = (i == nearestIdx);
            if (drawAllDots || emphasized)
            {
                DrawLineDot(g, incPts[i], incomeColor, emphasized);
                DrawLineDot(g, expPts[i], expenseColor, emphasized);
            }
        }

        // X labels
        int labelStep = Math.Max(1, visible.Count / 8);
        for (int i = 0; i < visible.Count; i += labelStep)
        {
            string lbl = visible[i].PeriodLabel;
            var sz = g.MeasureString(lbl, axisFont);
            bool hov = (i == nearestIdx);
            g.DrawString(lbl, axisFont,
                new SolidBrush(hov ? textColor : mutedColor),
                incPts[i].X - sz.Width / 2, padTop + chartH + 6);
        }

        // Collect hit points
        for (int i = 0; i < visible.Count; i++)
        {
            hits.Add(new ChartHitPoint(
                incPts[i].X, incPts[i].Y,
                visible[i].PeriodLabel, visible[i].Income,
                incomeColor, "Thu nhập"));
            hits.Add(new ChartHitPoint(
                expPts[i].X, expPts[i].Y,
                visible[i].PeriodLabel, visible[i].Expense,
                expenseColor, "Chi tiêu"));
        }

        DrawPanIndicator(g, width, height, padBottom, panOffset, data.Count, visibleCount, mutedColor);
        DrawLegend(g, width, 10, incomeColor, expenseColor, mutedColor);
        return hits;
    }

    // ════════════════════════════════════════════════════════════════════
    //  TOOLTIP — vẽ glass tooltip nổi
    // ════════════════════════════════════════════════════════════════════
    public static void DrawTooltip(
        Graphics g, int mouseX, int mouseY,
        int canvasWidth, int canvasHeight,
        List<ChartHitPoint> nearPoints,
        string theme)
    {
        if (nearPoints.Count == 0) return;

        bool isDark = Colors.IsDark(theme);
        var label = nearPoints[0].Label;

        using var titleFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        using var valFont = new Font("Segoe UI", 9f, FontStyle.Bold);
        using var lblFont = new Font("Segoe UI", 8f);

        // Measure content
        float lineH = 20f;
        float tW = 140f;
        float tH = 14f + nearPoints.Count * lineH + 8f;

        // Measure title width
        var titleSz = g.MeasureString(label, titleFont);
        tW = Math.Max(tW, titleSz.Width + 24f);

        // Position: prefer right of cursor, flip if near edge
        float tx = mouseX + 14;
        float ty = mouseY - tH / 2;
        if (tx + tW > canvasWidth - 8) tx = mouseX - tW - 14;
        if (ty < 8) ty = 8;
        if (ty + tH > canvasHeight - 8) ty = canvasHeight - tH - 8;

        var tooltipRect = new RectangleF(tx, ty, tW, tH);

        // Shadow
        using var shadowBrush = new SolidBrush(Color.FromArgb(40, 0, 0, 0));
        FillRoundedRectF(g, shadowBrush,
            new RectangleF(tx + 4, ty + 4, tW, tH), 10f);

        // Glass background
        Color glassBack = isDark
            ? Color.FromArgb(200, 15, 20, 38)
            : Color.FromArgb(235, 255, 255, 255);
        using var bgBrush = new SolidBrush(glassBack);
        FillRoundedRectF(g, bgBrush, tooltipRect, 10f);

        // Border
        Color borderColor = isDark
            ? Color.FromArgb(60, 108, 99, 241)
            : Color.FromArgb(40, 108, 99, 241);
        using var borderPen = new Pen(borderColor, 1.2f);
        DrawRoundedRectF(g, borderPen, tooltipRect, 10f);

        // Top sheen
        var sheenRect = new RectangleF(tx + 1, ty + 1, tW - 2, tH * 0.4f);
        using var sheenBrush = new LinearGradientBrush(
            sheenRect,
            Color.FromArgb(isDark ? 20 : 40, Color.White),
            Color.FromArgb(0, Color.White),
            LinearGradientMode.Vertical);
        FillRoundedRectF(g, sheenBrush, sheenRect, 9f);

        // Title
        var textColor = isDark ? Color.FromArgb(200, 220, 230) : Color.FromArgb(30, 30, 50);
        g.DrawString(label, titleFont, new SolidBrush(textColor), tx + 10, ty + 6);

        // Separator line
        float sepY = ty + 18;
        using var sepPen = new Pen(Color.FromArgb(isDark ? 40 : 30, textColor), 1f);
        g.DrawLine(sepPen, tx + 8, sepY, tx + tW - 8, sepY);

        // Series rows
        for (int i = 0; i < nearPoints.Count; i++)
        {
            var pt = nearPoints[i];
            float ry = ty + 22 + i * lineH;

            // Color dot
            using var dotGlow = new SolidBrush(Color.FromArgb(50, pt.SeriesColor));
            using var dotFill = new SolidBrush(pt.SeriesColor);
            g.FillEllipse(dotGlow, tx + 8, ry + 4, 11, 11);
            g.FillEllipse(dotFill, tx + 10, ry + 6, 7, 7);

            // Series name
            g.DrawString(pt.SeriesName, lblFont,
                new SolidBrush(Color.FromArgb(160, textColor.R, textColor.G, textColor.B)),
                tx + 24, ry + 2);

            // Value right-aligned
            string valStr = FormatHelper.FormatCurrency(pt.Value);
            var valSz = g.MeasureString(valStr, valFont);
            g.DrawString(valStr, valFont,
                new SolidBrush(pt.SeriesColor),
                tx + tW - valSz.Width - 8, ry + 1);
        }
    }

    // ════════════════════════════════════════════════════════════════════
    //  SHARED HELPERS
    // ════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Vẽ tên biểu đồ căn giữa trong vùng padTop.
    /// padLeft dùng để tránh đè lên nhãn trục Y; 0 = căn giữa toàn chiều rộng (dùng cho Pie).
    /// </summary>
    private static void DrawChartTitle(
        Graphics g, int width, int padLeft, string? title, Color textColor)
    {
        if (string.IsNullOrEmpty(title)) return;
        using var font = new Font("Segoe UI Semibold", 12.5f, FontStyle.Bold);
        using var brush = new SolidBrush(Color.FromArgb(220, textColor));
        var sz = g.MeasureString(title, font);
        g.DrawString(title, font, brush, (width - sz.Width) / 2f, 7f);
    }

    private static void DrawGlassBackground(
        Graphics g, int w, int h, Color bg, bool isDark)
    {
        g.Clear(bg);

        // Subtle top-left radial glow
        if (isDark)
        {
            using var glowBrush = new PathGradientBrush(new[]
            {
                new PointF(0, 0),
                new PointF(w * 0.6f, 0),
                new PointF(0, h * 0.5f)
            });
            glowBrush.CenterColor = Color.FromArgb(12, 108, 99, 241);
            glowBrush.SurroundColors = [Color.Transparent, Color.Transparent, Color.Transparent];
            g.FillRectangle(glowBrush, 0, 0, w, h);
        }
    }

    private static void DrawPanIndicator(
        Graphics g, int width, int height, int padBottom,
        int panOffset, int totalCount, int visibleCount,
        Color mutedColor)
    {
        if (visibleCount >= totalCount) return;

        // Scrollbar track
        int trackW = width - 80;
        int trackH = 3;
        int trackX = 40;
        int trackY = height - padBottom + 20;

        using var trackBrush = new SolidBrush(Color.FromArgb(40, mutedColor));
        g.FillRectangle(trackBrush, trackX, trackY, trackW, trackH);

        // Thumb
        float thumbW = (float)visibleCount / totalCount * trackW;
        float thumbX = trackX + (float)panOffset / totalCount * trackW;

        using var thumbBrush = new SolidBrush(Color.FromArgb(120, 108, 99, 241));
        g.FillRectangle(thumbBrush,
            thumbX, trackY - 1, thumbW, trackH + 2);
    }

    private static void DrawLineArea(
        Graphics g, PointF[] pts, Color color, int bottomY, int topAlpha)
    {
        if (pts.Length < 2) return;

        var areaPoints = new List<PointF>(pts)
        {
            new PointF(pts[^1].X, bottomY),
            new PointF(pts[0].X,  bottomY)
        };

        float minY = pts.Min(p => p.Y);
        if (minY >= bottomY) return;

        using var brush = new LinearGradientBrush(
            new RectangleF(0, minY, 1, Math.Max(bottomY - minY, 1)),
            Color.FromArgb(topAlpha, color),
            Color.FromArgb(4, color),
            LinearGradientMode.Vertical);
        g.FillPolygon(brush, areaPoints.ToArray());
    }

    private static void DrawBezierLine(
        Graphics g, PointF[] pts, Color color, float strokeW)
    {
        if (pts.Length < 2) return;

        using var pen = new Pen(color, strokeW)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };

        var bezier = new List<PointF> { pts[0] };
        for (int i = 0; i < pts.Length - 1; i++)
        {
            float cpX = (pts[i].X + pts[i + 1].X) / 2f;
            bezier.Add(new PointF(cpX, pts[i].Y));
            bezier.Add(new PointF(cpX, pts[i + 1].Y));
            bezier.Add(pts[i + 1]);
        }

        if (bezier.Count >= 4)
            g.DrawBeziers(pen, bezier.ToArray());
        else
            g.DrawLines(pen, pts);
    }

    private static void DrawLineDot(
        Graphics g, PointF pt, Color color, bool emphasized)
    {
        float outer = emphasized ? 8f : 5f;
        float inner = emphasized ? 5f : 3f;

        using var glow = new SolidBrush(Color.FromArgb(emphasized ? 70 : 40,
            color.R, color.G, color.B));
        using var ring = new SolidBrush(Color.White);
        using var dot = new SolidBrush(color);

        g.FillEllipse(glow, pt.X - outer, pt.Y - outer, outer * 2, outer * 2);
        g.FillEllipse(ring, pt.X - inner + 1, pt.Y - inner + 1, (inner - 1) * 2, (inner - 1) * 2);
        g.FillEllipse(dot, pt.X - inner + 2, pt.Y - inner + 2, (inner - 2) * 2, (inner - 2) * 2);
    }

    private static void DrawLegend(
        Graphics g, int width, int top,
        Color incomeColor, Color expenseColor, Color mutedColor)
    {
        using var font = new Font("Segoe UI Semibold", 11.5f, FontStyle.Bold);
        int lx = width - 220;

        using var ib = new SolidBrush(incomeColor);
        g.FillEllipse(ib, lx, top + 5, 14, 14);
        g.DrawString("Thu nhập", font, new SolidBrush(mutedColor), lx + 20, top);

        using var eb = new SolidBrush(expenseColor);
        g.FillEllipse(eb, lx + 115, top + 5, 14, 14);
        g.DrawString("Chi tiêu", font, new SolidBrush(mutedColor), lx + 135, top);
    }

    private static GraphicsPath RoundedTopRect(int x, int y, int w, int h, int r)
    {
        r = Math.Max(1, Math.Min(r, Math.Min(w / 2, h)));
        var path = new GraphicsPath();
        path.AddArc(x, y, r * 2, r * 2, 180, 90);
        path.AddArc(x + w - r * 2, y, r * 2, r * 2, 270, 90);
        path.AddLine(x + w, y + r, x + w, y + h);
        path.AddLine(x + w, y + h, x, y + h);
        path.AddLine(x, y + h, x, y + r);
        path.CloseFigure();
        return path;
    }

    private static void FillRoundedRectF(
        Graphics g, Brush brush, RectangleF rect, float radius)
    {
        using var path = GetRoundedPath(rect, radius);
        g.FillPath(brush, path);
    }

    private static void DrawRoundedRectF(
        Graphics g, Pen pen, RectangleF rect, float radius)
    {
        using var path = GetRoundedPath(rect, radius);
        g.DrawPath(pen, path);
    }

    private static GraphicsPath GetRoundedPath(RectangleF r, float radius)
    {
        float d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.X + r.Width - d, r.Y, d, d, 270, 90);
        path.AddArc(r.X + r.Width - d, r.Y + r.Height - d, d, d, 0, 90);
        path.AddArc(r.X, r.Y + r.Height - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static void DrawEmptyState(
        Graphics g, int w, int h, string msg, Color color)
    {
        using var font = new Font("Segoe UI", 10f);
        var sz = g.MeasureString(msg, font);
        g.DrawString(msg, font, new SolidBrush(color),
            (w - sz.Width) / 2, (h - sz.Height) / 2);
    }

    private static void DrawCenteredString(
        Graphics g, string text, Font font, Color color, int cx, int cy)
    {
        var sz = g.MeasureString(text, font);
        g.DrawString(text, font, new SolidBrush(color),
            cx - sz.Width / 2, cy - sz.Height / 2);
    }

    public static string FormatMoney(decimal value)
    {
        if (value >= 1_000_000_000m) return $"{value / 1_000_000_000m:0.#}T";
        if (value >= 1_000_000m) return $"{value / 1_000_000m:0.#}M";
        if (value >= 1_000m) return $"{value / 1_000m:0.#}K";
        return value.ToString("N0");
    }

    // DTO builders
    public static ChartDataSet BuildPieData(List<CategoryReportDto> c, string t)
        => new() { PieData = c, Theme = t };
    public static ChartDataSet BuildColumnData(List<MonthlyReportDto> m, string t)
        => new() { ColumnData = m, Theme = t };
    public static ChartDataSet BuildLineData(List<TrendDto> tr, string t)
        => new() { LineData = tr, Theme = t };

    // ════════════════════════════════════════════════════════════════════
    //  NET WORTH TIMELINE — single series, zero baseline, green/red area
    // ════════════════════════════════════════════════════════════════════
    public static List<ChartHitPoint> DrawNetWorthChart(
        Graphics g, int width, int height,
        List<NetWorthPoint> data, List<NetWorthPoint>? forecast, string theme,
        float hoverX = -1,
        int panOffset = 0,
        int visibleCount = 0,
        string? chartTitle = null)
    {
        var hits = new List<ChartHitPoint>();

        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        bool isDark = Colors.IsDark(theme);
        var bgColor    = isDark ? Colors.Dark.Surface    : Colors.Light.CardBack;
        var textColor  = isDark ? Colors.Dark.TextPrimary  : Colors.Light.TextPrimary;
        var mutedColor = isDark ? Colors.Dark.TextSecondary : Colors.Light.TextSecondary;
        var gridColor  = Color.FromArgb(isDark ? 35 : 25,
                             mutedColor.R, mutedColor.G, mutedColor.B);

        DrawGlassBackground(g, width, height, bgColor, isDark);
        DrawChartTitle(g, width, 72, chartTitle, textColor);

        if (data.Count < 2)
        {
            DrawEmptyState(g, width, height,
                data.Count == 0 ? "Chưa có dữ liệu tài sản ròng" : "Cần ít nhất 2 tháng",
                mutedColor);
            return hits;
        }

        int padLeft = 72, padRight = 20, padTop = 36, padBottom = 48;
        int chartW = width  - padLeft - padRight;
        int chartH = height - padTop  - padBottom;
        if (chartW <= 0 || chartH <= 0) return hits;

        if (visibleCount <= 0 || visibleCount > data.Count) visibleCount = data.Count;
        panOffset = Math.Clamp(panOffset, 0, Math.Max(0, data.Count - visibleCount));
        var visible = data.Skip(panOffset).Take(visibleCount).ToList();

        // Forecast is shown only when the rightmost actual data is in view
        bool showForecast = forecast is { Count: > 0 } &&
                            panOffset + visibleCount >= data.Count;
        var forecastVisible = showForecast ? forecast!.Take(3).ToList() : (List<NetWorthPoint>)[];
        var combined        = showForecast ? [..visible, ..forecastVisible] : visible;
        int actualCount     = visible.Count;

        // Y-axis range — always include zero; include forecast values too
        double maxVal = combined.Count > 0 ? (double)combined.Max(d => d.NetWorth) : 0;
        double minVal = combined.Count > 0 ? (double)combined.Min(d => d.NetWorth) : 0;
        maxVal = Math.Max(maxVal, 0);
        minVal = Math.Min(minVal, 0);
        double range = maxVal - minVal;
        if (range <= 0) range = 1;
        maxVal += range * 0.12;
        minVal -= range * 0.06;
        range = maxVal - minVal;

        // Pixel Y for value=0
        float zeroY = padTop + (float)(maxVal / range * chartH);
        zeroY = Math.Clamp(zeroY, padTop, padTop + chartH);

        using var axisFont = new Font("Segoe UI", 7.5f);
        using var gridPen  = new Pen(gridColor, 1f);

        // Y grid + labels (5 ticks)
        for (int i = 0; i <= 4; i++)
        {
            double val = maxVal - (i / 4.0) * range;
            int gy = padTop + (int)(i / 4.0 * chartH);
            gridPen.DashStyle = DashStyle.Dash;
            g.DrawLine(gridPen, padLeft, gy, padLeft + chartW, gy);
            string lbl = FormatMoney((decimal)val);
            var sz = g.MeasureString(lbl, axisFont);
            g.DrawString(lbl, axisFont, new SolidBrush(mutedColor),
                padLeft - sz.Width - 4, gy - sz.Height / 2);
        }

        // Prominent zero line
        using var zeroPen = new Pen(Color.FromArgb(90, mutedColor), 1.5f);
        g.DrawLine(zeroPen, padLeft, zeroY, padLeft + chartW, zeroY);

        // Pixel points (combined: actuals + forecast)
        int totalPts = combined.Count;
        var pts = new PointF[totalPts];
        for (int i = 0; i < totalPts; i++)
        {
            float px = totalPts > 1
                ? padLeft + (float)((double)i / (totalPts - 1) * chartW)
                : padLeft + chartW / 2f;
            float py = padTop + (float)((maxVal - (double)combined[i].NetWorth) / range * chartH);
            pts[i] = new PointF(px, py);
        }

        var lineColor  = Color.FromArgb(108, 99, 241); // accent purple
        var aboveColor = isDark ? Colors.Dark.Income  : Colors.Light.Income;
        var belowColor = isDark ? Colors.Dark.Expense : Colors.Light.Expense;

        // Area fill + bezier line — actual segment only
        var actualPts = pts[..actualCount];
        DrawNetWorthArea(g, actualPts, zeroY, aboveColor, belowColor);
        DrawBezierLine(g, actualPts, lineColor, 2.5f);

        // Forecast dashed overlay
        if (showForecast && actualCount > 0 && pts.Length > actualCount)
            DrawForecastOverlay(g, pts, actualCount, lineColor, mutedColor, isDark);

        // Find nearest point for crosshair (search all — actual + forecast)
        int nearestIdx = -1;
        if (hoverX >= padLeft && hoverX <= padLeft + chartW && combined.Count > 1)
        {
            float minDist = float.MaxValue;
            for (int i = 0; i < pts.Length; i++)
            {
                float dist = Math.Abs(pts[i].X - hoverX);
                if (dist < minDist) { minDist = dist; nearestIdx = i; }
            }
        }

        if (nearestIdx >= 0)
        {
            float hx = pts[nearestIdx].X;
            using var crossPen = new Pen(Color.FromArgb(60, lineColor), 1f)
                { DashStyle = DashStyle.Dash };
            g.DrawLine(crossPen, hx, padTop, hx, padTop + chartH);
            using var hLinePen = new Pen(Color.FromArgb(30, mutedColor), 1f)
                { DashStyle = DashStyle.Dot };
            g.DrawLine(hLinePen, padLeft, pts[nearestIdx].Y, hx, pts[nearestIdx].Y);
        }

        // Actual dots
        bool drawAllDots = actualCount <= 14;
        for (int i = 0; i < actualCount; i++)
        {
            bool emp = (i == nearestIdx);
            if (!drawAllDots && !emp) continue;
            var dotColor = visible[i].NetWorth >= 0 ? aboveColor : belowColor;
            DrawLineDot(g, pts[i], dotColor, emp);
        }

        // Forecast dots (hollow circles)
        for (int i = actualCount; i < pts.Length; i++)
            DrawForecastDot(g, pts[i], lineColor, i == nearestIdx);

        // X labels (actual + forecast, forecast in muted style)
        int labelStep = Math.Max(1, combined.Count / 8);
        for (int i = 0; i < combined.Count; i += labelStep)
        {
            string lbl = combined[i].Label;
            var sz = g.MeasureString(lbl, axisFont);
            bool hov = (i == nearestIdx);
            bool isForecast = i >= actualCount;
            var labelBrush = new SolidBrush(
                hov          ? textColor :
                isForecast   ? Color.FromArgb(110, mutedColor) :
                               mutedColor);
            g.DrawString(lbl, axisFont, labelBrush, pts[i].X - sz.Width / 2, padTop + chartH + 6);
        }

        // Actual hit points
        for (int i = 0; i < actualCount; i++)
        {
            var dotColor = visible[i].NetWorth >= 0 ? aboveColor : belowColor;
            hits.Add(new ChartHitPoint(
                pts[i].X, pts[i].Y,
                visible[i].Label, visible[i].NetWorth,
                dotColor, "Tài sản ròng"));
        }

        // Forecast hit points
        for (int i = actualCount; i < pts.Length; i++)
        {
            hits.Add(new ChartHitPoint(
                pts[i].X, pts[i].Y,
                forecastVisible[i - actualCount].Label,
                forecastVisible[i - actualCount].NetWorth,
                Color.FromArgb(160, lineColor), "Dự báo"));
        }

        DrawPanIndicator(g, width, height, padBottom,
            panOffset, data.Count, visibleCount, mutedColor);
        return hits;
    }

    /// <summary>
    /// Draws a dashed line from the last actual point through each forecast point,
    /// with a "Dự báo" badge and a vertical separator at the junction.
    /// </summary>
    private static void DrawForecastOverlay(
        Graphics g, PointF[] pts, int actualCount,
        Color lineColor, Color mutedColor, bool isDark)
    {
        // Vertical separator at the actual/forecast junction
        float junctionX = pts[actualCount - 1].X;
        using var sepPen = new Pen(Color.FromArgb(60, mutedColor), 1f)
            { DashStyle = DashStyle.Dot };
        // Junction separator drawn in calling code via crosshair; skip here to avoid duplicate

        // Dashed forecast line (includes last actual point as starting anchor)
        var forecastPts = pts[(actualCount - 1)..]; // one overlap with last actual
        using var dashPen = new Pen(Color.FromArgb(170, lineColor), 1.8f)
            { DashStyle = DashStyle.Dash, DashPattern = [6f, 4f] };
        g.DrawLines(dashPen, forecastPts);

        // "Dự báo" badge in top-right corner
        using var badgeFont = new Font("Segoe UI", 7.5f, FontStyle.Regular);
        string badge = "— Dự báo";
        var sz = g.MeasureString(badge, badgeFont);
        float bx = pts[^1].X - sz.Width - 4f;
        float by = pts.Select(p => p.Y).Min() - sz.Height - 4f;
        by = Math.Max(by, 4f);
        using var badgeBrush = new SolidBrush(Color.FromArgb(150, lineColor));
        g.DrawString(badge, badgeFont, badgeBrush, bx, by);
    }

    /// <summary>Draws a hollow circle (open ring) for a forecast data point.</summary>
    private static void DrawForecastDot(
        Graphics g, PointF pt, Color lineColor, bool emphasized)
    {
        float r = emphasized ? 5f : 3.5f;
        using var outerPen = new Pen(Color.FromArgb(200, lineColor), 1.5f);
        using var innerBrush = new SolidBrush(Color.FromArgb(emphasized ? 60 : 30, lineColor));
        g.FillEllipse(innerBrush, pt.X - r, pt.Y - r, r * 2, r * 2);
        g.DrawEllipse(outerPen,  pt.X - r, pt.Y - r, r * 2, r * 2);
    }

    private static void DrawNetWorthArea(
        Graphics g, PointF[] pts, float zeroY,
        Color aboveColor, Color belowColor)
    {
        if (pts.Length < 2) return;

        // Above-zero fill (positive net worth, green)
        float minAboveY = pts.Min(p => p.Y);
        if (minAboveY < zeroY)
        {
            var above = new PointF[pts.Length + 2];
            for (int i = 0; i < pts.Length; i++)
                above[i] = new PointF(pts[i].X, Math.Min(pts[i].Y, zeroY));
            above[pts.Length]     = new PointF(pts[^1].X, zeroY);
            above[pts.Length + 1] = new PointF(pts[0].X,  zeroY);

            float gradH = Math.Max(zeroY - minAboveY, 1f);
            using var brush = new LinearGradientBrush(
                new RectangleF(0, minAboveY, 1, gradH),
                Color.FromArgb(55, aboveColor),
                Color.FromArgb(5,  aboveColor),
                LinearGradientMode.Vertical);
            g.FillPolygon(brush, above);
        }

        // Below-zero fill (negative net worth, red)
        float maxBelowY = pts.Max(p => p.Y);
        if (maxBelowY > zeroY)
        {
            var below = new PointF[pts.Length + 2];
            for (int i = 0; i < pts.Length; i++)
                below[i] = new PointF(pts[i].X, Math.Max(pts[i].Y, zeroY));
            below[pts.Length]     = new PointF(pts[^1].X, zeroY);
            below[pts.Length + 1] = new PointF(pts[0].X,  zeroY);

            float gradH = Math.Max(maxBelowY - zeroY, 1f);
            using var brush = new LinearGradientBrush(
                new RectangleF(0, zeroY, 1, gradH),
                Color.FromArgb(5,  belowColor),
                Color.FromArgb(55, belowColor),
                LinearGradientMode.Vertical);
            g.FillPolygon(brush, below);
        }
    }
}

public class ChartDataSet
{
    public List<CategoryReportDto>? PieData { get; set; }
    public List<MonthlyReportDto>? ColumnData { get; set; }
    public List<TrendDto>? LineData { get; set; }
    public string Theme { get; set; } = "Light";
}