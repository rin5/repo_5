using ClosedXML.Excel;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.DTOs;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Helpers.UIEffects;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.Services;
using XLColor = ClosedXML.Excel.XLColor;

namespace PersonalFinanceApp.UI.Forms;

public partial class BudgetExportForm : Form
{
    private readonly BudgetService _budgetService = new();
    private readonly int _defaultYear;

    public BudgetExportForm(int defaultYear)
    {
        _defaultYear = defaultYear;
        InitializeComponent();
        ApplyStyles();
        WireEvents();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        bool isDark = Colors.IsDark(Session.Theme);
        WindowEffects.EnableDarkMode(this, isDark);
        WindowEffects.EnableRoundedCorners(this, small: true);
        WindowEffects.EnableShadow(this);
    }

    private void WireEvents()
    {
        Load += (_, _) =>
        {
            cmbYear.SelectedItem = _defaultYear.ToString();
            if (cmbYear.SelectedIndex < 0 && cmbYear.Items.Count > 0)
                cmbYear.SelectedIndex = cmbYear.Items.Count - 1;
        };
        btnExportNow.Click += BtnExportNow_Click;
        btnCancel.Click    += (_, _) => Close();
    }

    private async void BtnExportNow_Click(object? sender, EventArgs e)
    {
        if (!chkBudgetList.Checked && !chkAlerts.Checked && !chkHistory.Checked)
        {
            MessageHelper.ShowError("Vui lòng chọn ít nhất một nội dung để xuất.");
            return;
        }

        int year = int.TryParse(cmbYear.SelectedItem?.ToString(), out int y) ? y : DateTime.Today.Year;

        using var sfd = new SaveFileDialog
        {
            Title      = "Lưu dữ liệu ngân sách",
            Filter     = "Excel Files (*.xlsx)|*.xlsx",
            DefaultExt = "xlsx",
            FileName   = $"NganSach_{year}.xlsx"
        };
        if (sfd.ShowDialog() != DialogResult.OK) return;

        btnExportNow.Enabled = false;
        btnExportNow.Text    = "Đang xuất…";

        await MessageHelper.TryExecuteAsync(async () =>
        {
            var budgets = await _budgetService.GetBudgetListAsync(year);
            using var wb = new XLWorkbook();

            WriteSummarySheet(wb, budgets, year);           // always: monthly overview + stats

            if (chkBudgetList.Checked)
            {
                WriteBudgetSheet(wb, budgets);
                WriteCategoryAnalysisSheet(wb, budgets, year);
            }

            if (chkAlerts.Checked)
                WriteAlertsSheet(wb, budgets);

            if (chkHistory.Checked)
                WriteHistorySheet(wb, budgets);

            if (wb.Worksheets.Count == 0)
                wb.Worksheets.Add("Ngân sách");

            wb.SaveAs(sfd.FileName);
            MessageHelper.ShowSuccess($"Đã xuất dữ liệu:\n{sfd.FileName}", "Xuất thành công");
            Close();
        }, "Xuất ngân sách");

        if (!IsDisposed)
        {
            btnExportNow.Enabled = true;
            btnExportNow.Text    = "📥 Xuất";
        }
    }

    // ── Sheet 1: Monthly overview + statistics ───────────────────────────
    private static void WriteSummarySheet(XLWorkbook wb, List<BudgetListItemDto> budgets, int year)
    {
        var ws = wb.Worksheets.Add("Tóm tắt năm");

        // Title
        ws.Cell(1, 1).Value = $"BÁO CÁO NGÂN SÁCH NĂM {year}";
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Cell(1, 1).Style.Font.FontColor = XLColor.FromArgb(99, 102, 241);
        ws.Cell(2, 1).Value = $"Xuất ngày: {DateTime.Now:dd/MM/yyyy HH:mm}";
        ws.Cell(2, 1).Style.Font.Italic = true;

        // Monthly table headers (row 4)
        string[] h = ["Tháng", "Ngân sách", "Đã chi", "Còn lại", "% Sử dụng",
                      "Số mục", "Mục vượt", "Tình trạng", "Xu hướng"];
        for (int i = 0; i < h.Length; i++)
        {
            var c = ws.Cell(4, i + 1);
            c.Value = h[i];
            c.Style.Font.Bold            = true;
            c.Style.Fill.BackgroundColor = XLColor.FromArgb(99, 102, 241);
            c.Style.Font.FontColor       = XLColor.White;
            c.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        var byMonth = budgets.GroupBy(b => b.Month).OrderBy(g => g.Key).ToList();
        decimal? prevSpent = null;

        for (int i = 0; i < byMonth.Count; i++)
        {
            var grp      = byMonth[i];
            int row      = i + 5;
            decimal tb   = grp.Sum(b => b.BudgetAmount);
            decimal ts   = grp.Sum(b => b.TotalSpent);
            decimal rm   = Math.Max(0, tb - ts);
            int pct      = tb > 0 ? (int)Math.Min(200, Math.Round(ts / tb * 100)) : 0;
            bool over    = ts > tb;
            int overCount = grp.Count(b => b.ProgressPercent > 100);
            string trend = prevSpent.HasValue
                ? (ts > prevSpent.Value * 1.05m ? "▲ Tăng" : ts < prevSpent.Value * 0.95m ? "▼ Giảm" : "→ Ổn")
                : "—";

            ws.Cell(row, 1).Value = $"Tháng {grp.Key:D2}/{year}";
            ws.Cell(row, 2).Value = tb;         ws.Cell(row, 2).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, 3).Value = ts;         ws.Cell(row, 3).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, 4).Value = rm;         ws.Cell(row, 4).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, 5).Value = $"{pct}%";
            ws.Cell(row, 6).Value = grp.Count();
            ws.Cell(row, 7).Value = overCount;
            ws.Cell(row, 8).Value = over ? "Vượt ngân sách" : pct >= 80 ? "Cảnh báo" : "Bình thường";
            ws.Cell(row, 9).Value = trend;

            ws.Cell(row, 3).Style.Font.FontColor = XLColor.FromArgb(239, 68, 68);
            ws.Cell(row, 4).Style.Font.FontColor = over ? XLColor.FromArgb(239, 68, 68) : XLColor.FromArgb(16, 185, 129);
            ws.Cell(row, 7).Style.Font.FontColor = overCount > 0 ? XLColor.FromArgb(239, 68, 68) : XLColor.NoColor;
            ws.Cell(row, 8).Style.Font.FontColor = over ? XLColor.FromArgb(239, 68, 68)
                : pct >= 80 ? XLColor.FromArgb(245, 158, 11) : XLColor.FromArgb(16, 185, 129);
            ws.Cell(row, 9).Style.Font.FontColor = trend.StartsWith("▲") ? XLColor.FromArgb(239, 68, 68)
                : trend.StartsWith("▼") ? XLColor.FromArgb(16, 185, 129) : XLColor.FromArgb(107, 114, 128);

            if (i % 2 == 1) ws.Row(row).Style.Fill.BackgroundColor = XLColor.FromArgb(248, 250, 252);
            prevSpent = ts;
        }

        // Annual totals row
        if (byMonth.Count > 0)
        {
            int totalRow = byMonth.Count + 5;
            decimal annualBudget = budgets.Sum(b => b.BudgetAmount);
            decimal annualSpent  = budgets.Sum(b => b.TotalSpent);
            decimal annualLeft   = Math.Max(0, annualBudget - annualSpent);
            int annualPct        = annualBudget > 0 ? (int)Math.Round(annualSpent / annualBudget * 100) : 0;

            ws.Cell(totalRow, 1).Value = "TỔNG NĂM";
            ws.Cell(totalRow, 1).Style.Font.Bold = true;
            ws.Cell(totalRow, 2).Value = annualBudget; ws.Cell(totalRow, 2).Style.NumberFormat.Format = "#,##0";
            ws.Cell(totalRow, 3).Value = annualSpent;  ws.Cell(totalRow, 3).Style.NumberFormat.Format = "#,##0";
            ws.Cell(totalRow, 4).Value = annualLeft;   ws.Cell(totalRow, 4).Style.NumberFormat.Format = "#,##0";
            ws.Cell(totalRow, 5).Value = $"{annualPct}%";
            for (int c = 1; c <= 9; c++)
            {
                ws.Cell(totalRow, c).Style.Font.Bold            = true;
                ws.Cell(totalRow, c).Style.Fill.BackgroundColor = XLColor.FromArgb(229, 231, 235);
            }
        }

        // Statistics block (offset to right)
        int sr = 4;
        ws.Cell(sr++, 11).Value = "THỐNG KÊ TỔNG QUAN"; ws.Cell(sr - 1, 11).Style.Font.Bold = true;
        ws.Cell(sr - 1, 11).Style.Font.FontColor = XLColor.FromArgb(99, 102, 241);

        if (byMonth.Count > 0)
        {
            var monthlySpents = byMonth.Select(g => g.Sum(b => b.TotalSpent)).ToList();
            decimal avgSpend  = monthlySpents.Average();
            decimal maxSpend  = monthlySpents.Max();
            decimal minSpend  = monthlySpents.Where(x => x > 0).DefaultIfEmpty(0).Min();
            int     overMonths = byMonth.Count(g => g.Sum(b => b.TotalSpent) > g.Sum(b => b.BudgetAmount));
            decimal compliance = byMonth.Count > 0 ? (1m - (decimal)overMonths / byMonth.Count) * 100m : 100m;

            void Stat(string lbl, string val)
            {
                ws.Cell(sr, 11).Value = lbl;
                ws.Cell(sr, 12).Value = val;
                ws.Cell(sr, 12).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                sr++;
            }

            Stat("Tháng có dữ liệu:", $"{byMonth.Count}");
            Stat("Chi tiêu TB/tháng:", $"{avgSpend:#,##0} ₫");
            Stat("Chi tiêu cao nhất:", $"{maxSpend:#,##0} ₫");
            Stat("Chi tiêu thấp nhất:", $"{minSpend:#,##0} ₫");
            Stat("Số tháng vượt ngân sách:", $"{overMonths}");
            Stat("Tỷ lệ tuân thủ ngân sách:", $"{compliance:0.0}%");

            ws.Cell(sr, 11).Value = compliance >= 80 ? "✅ Kiểm soát tốt" : "⚠ Cần cải thiện";
            ws.Cell(sr, 11).Style.Font.Bold = true;
            ws.Cell(sr, 11).Style.Font.FontColor = compliance >= 80
                ? XLColor.FromArgb(16, 185, 129) : XLColor.FromArgb(245, 158, 11);
        }

        ws.Columns().AdjustToContents();
        ws.SheetView.FreezeRows(4);
        ws.Range(ws.Cell(4, 1), ws.Cell(4, 9)).SetAutoFilter();
    }

    // ── Sheet 2: Detailed budget list ─────────────────────────────────────
    private static void WriteBudgetSheet(XLWorkbook wb, List<BudgetListItemDto> budgets)
    {
        var ws = wb.Worksheets.Add("Chi tiết ngân sách");
        string[] headers =
        [
            "Tên / Kỳ", "Danh mục", "Tháng", "Năm", "Loại kỳ", "Ngân sách",
            "Đã chi", "Còn lại", "% Sử dụng", "Trạng thái", "Hành động cần thiết",
            "Cảnh báo 50%", "Cảnh báo 80%", "Cảnh báo 100%",
            "Lặp lại", "Tự động gia hạn", "Cộng dồn"
        ];

        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold            = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromArgb(99, 102, 241);
            cell.Style.Font.FontColor       = XLColor.White;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        foreach (var (b, i) in budgets.OrderBy(b => b.Year).ThenBy(b => b.Month).Select((b, i) => (b, i)))
        {
            int row = i + 2;
            decimal remaining = b.BudgetAmount - b.TotalSpent;
            bool over = b.TotalSpent > b.BudgetAmount;
            string action = b.ProgressPercent > 100 ? "Giảm chi tiêu ngay"
                          : b.ProgressPercent >= 80 ? "Kiểm soát chi tiêu"
                          : b.ProgressPercent >= 50 ? "Theo dõi thêm"
                          : "Ổn định";

            ws.Cell(row,  1).Value = b.DisplayName;
            ws.Cell(row,  2).Value = b.CategoryName ?? "Tổng tháng";
            ws.Cell(row,  3).Value = b.Month;
            ws.Cell(row,  4).Value = b.Year;
            ws.Cell(row,  5).Value = b.PeriodType;
            ws.Cell(row,  6).Value = b.BudgetAmount;  ws.Cell(row,  6).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row,  7).Value = b.TotalSpent;    ws.Cell(row,  7).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row,  8).Value = Math.Abs(remaining); ws.Cell(row, 8).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row,  9).Value = $"{b.ProgressPercent}%";
            ws.Cell(row, 10).Value = b.Status;
            ws.Cell(row, 11).Value = action;
            ws.Cell(row, 12).Value = b.Alert50  ? "Có" : "—";
            ws.Cell(row, 13).Value = b.Alert80  ? "Có" : "—";
            ws.Cell(row, 14).Value = b.Alert100 ? "Có" : "—";
            ws.Cell(row, 15).Value = b.RepeatMonthly ? "Có" : "—";
            ws.Cell(row, 16).Value = b.AutoRenew     ? "Có" : "—";
            ws.Cell(row, 17).Value = b.CarryOver     ? "Có" : "—";

            ws.Cell(row, 7).Style.Font.FontColor = XLColor.FromArgb(239, 68, 68);
            ws.Cell(row, 8).Style.Font.FontColor = over ? XLColor.FromArgb(239, 68, 68) : XLColor.FromArgb(16, 185, 129);
            // Negative remaining = overage (show in red)
            if (over) ws.Cell(row, 8).Value = $"-{Math.Abs(remaining):#,##0}";

            ws.Cell(row, 10).Style.Font.FontColor = b.Status switch
            {
                "Vượt ngân sách" => XLColor.FromArgb(239, 68, 68),
                "Cảnh báo"       => XLColor.FromArgb(245, 158, 11),
                _                => XLColor.FromArgb(16, 185, 129)
            };
            ws.Cell(row, 11).Style.Font.FontColor = action == "Giảm chi tiêu ngay"
                ? XLColor.FromArgb(239, 68, 68) : XLColor.FromArgb(107, 114, 128);

            if (i % 2 == 1) ws.Row(row).Style.Fill.BackgroundColor = XLColor.FromArgb(248, 250, 252);
        }

        ws.Columns().AdjustToContents();
        ws.SheetView.FreezeRows(1);
        ws.RangeUsed()?.SetAutoFilter();
    }

    // ── Sheet 3: Category analysis ────────────────────────────────────────
    private static void WriteCategoryAnalysisSheet(XLWorkbook wb, List<BudgetListItemDto> budgets, int year)
    {
        var ws = wb.Worksheets.Add("Phân tích danh mục");

        ws.Cell(1, 1).Value = $"PHÂN TÍCH NGÂN SÁCH THEO DANH MỤC — {year}";
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 12;
        ws.Cell(1, 1).Style.Font.FontColor = XLColor.FromArgb(99, 102, 241);

        string[] h = ["Danh mục", "Số tháng", "Tổng ngân sách", "Tổng đã chi",
                      "Tổng còn lại", "% TB sử dụng", "Tháng vượt NS",
                      "Chi tiêu cao nhất", "Chi tiêu thấp nhất", "Đánh giá"];
        for (int i = 0; i < h.Length; i++)
        {
            var c = ws.Cell(3, i + 1);
            c.Value = h[i];
            c.Style.Font.Bold            = true;
            c.Style.Fill.BackgroundColor = XLColor.FromArgb(79, 70, 229);
            c.Style.Font.FontColor       = XLColor.White;
            c.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        var byCategory = budgets
            .GroupBy(b => b.CategoryName ?? "Tổng tháng")
            .OrderByDescending(g => g.Sum(b => b.TotalSpent))
            .ToList();

        for (int i = 0; i < byCategory.Count; i++)
        {
            var g    = byCategory[i];
            int row  = i + 4;
            decimal tb  = g.Sum(b => b.BudgetAmount);
            decimal ts  = g.Sum(b => b.TotalSpent);
            decimal rm  = Math.Max(0, tb - ts);
            int months  = g.Count();
            int overM   = g.Count(b => b.ProgressPercent > 100);
            int avgPct  = months > 0 ? (int)(g.Average(b => b.ProgressPercent)) : 0;
            decimal maxSpend = g.Max(b => b.TotalSpent);
            decimal minSpend = g.Where(b => b.TotalSpent > 0).Select(b => b.TotalSpent).DefaultIfEmpty(0).Min();
            string eval = overM > 0     ? $"⚠ Vượt {overM} tháng"
                        : avgPct >= 80  ? "Cần kiểm soát"
                        : avgPct >= 50  ? "Ổn định"
                        : "Sử dụng thấp";

            ws.Cell(row, 1).Value = g.Key;
            ws.Cell(row, 2).Value = months;
            ws.Cell(row, 3).Value = tb;        ws.Cell(row, 3).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, 4).Value = ts;        ws.Cell(row, 4).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, 5).Value = rm;        ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, 6).Value = $"{avgPct}%";
            ws.Cell(row, 7).Value = overM;
            ws.Cell(row, 8).Value = maxSpend;  ws.Cell(row, 8).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, 9).Value = minSpend;  ws.Cell(row, 9).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, 10).Value = eval;

            ws.Cell(row, 4).Style.Font.FontColor = XLColor.FromArgb(239, 68, 68);
            ws.Cell(row, 5).Style.Font.FontColor = ts > tb ? XLColor.FromArgb(239, 68, 68) : XLColor.FromArgb(16, 185, 129);
            ws.Cell(row, 7).Style.Font.FontColor = overM > 0 ? XLColor.FromArgb(239, 68, 68) : XLColor.NoColor;
            ws.Cell(row, 10).Style.Font.FontColor = overM > 0 ? XLColor.FromArgb(239, 68, 68)
                : avgPct >= 80 ? XLColor.FromArgb(245, 158, 11) : XLColor.FromArgb(16, 185, 129);

            if (i % 2 == 1) ws.Row(row).Style.Fill.BackgroundColor = XLColor.FromArgb(248, 250, 252);
        }

        ws.Columns().AdjustToContents();
        ws.SheetView.FreezeRows(3);
        ws.Range(ws.Cell(3, 1), ws.Cell(3, 10)).SetAutoFilter();
    }

    // ── Sheet 4: Alerts with priority tiers ──────────────────────────────
    private static void WriteAlertsSheet(XLWorkbook wb, List<BudgetListItemDto> budgets)
    {
        var alerts = budgets.Where(b => b.ProgressPercent >= 80)
                            .OrderByDescending(b => b.ProgressPercent).ToList();
        var ws = wb.Worksheets.Add("Cảnh báo ngân sách");

        ws.Cell(1, 1).Value = $"CẢNH BÁO NGÂN SÁCH — {alerts.Count} mục cần chú ý";
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontColor = XLColor.FromArgb(239, 68, 68);

        string[] headers = ["Ưu tiên", "Tên / Kỳ", "Danh mục", "Tháng/Năm",
                            "Ngân sách", "Đã chi", "Vượt quá", "% Sử dụng",
                            "Mức độ", "Số tiền cần tiết kiệm", "Gợi ý hành động"];
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(3, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold            = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromArgb(239, 68, 68);
            cell.Style.Font.FontColor       = XLColor.White;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        for (int i = 0; i < alerts.Count; i++)
        {
            var b   = alerts[i];
            int row = i + 4;
            bool over    = b.TotalSpent > b.BudgetAmount;
            decimal excess = over ? b.TotalSpent - b.BudgetAmount : 0;
            decimal needSave = over ? excess : b.BudgetAmount - b.TotalSpent;  // how much to save to get back
            int priority = over ? 1 : b.ProgressPercent >= 90 ? 2 : 3;
            string action = over
                ? $"Cắt giảm ít nhất {excess:#,##0} ₫"
                : b.ProgressPercent >= 90 ? "Hạn chế chi tiêu ngay"
                : "Theo dõi chặt chẽ hơn";

            ws.Cell(row,  1).Value = $"P{priority}";
            ws.Cell(row,  2).Value = b.DisplayName;
            ws.Cell(row,  3).Value = b.CategoryName ?? "Tổng tháng";
            ws.Cell(row,  4).Value = $"{b.Month:D2}/{b.Year}";
            ws.Cell(row,  5).Value = b.BudgetAmount;  ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row,  6).Value = b.TotalSpent;    ws.Cell(row, 6).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row,  7).Value = excess;           ws.Cell(row, 7).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row,  8).Value = $"{b.ProgressPercent}%";
            ws.Cell(row,  9).Value = over ? "🚨 Nguy hiểm" : b.ProgressPercent >= 90 ? "⚠ Rủi ro cao" : "⚠ Cảnh báo";
            ws.Cell(row, 10).Value = needSave;         ws.Cell(row, 10).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, 11).Value = action;

            var levelColor = priority == 1 ? XLColor.FromArgb(239, 68, 68)
                           : priority == 2 ? XLColor.FromArgb(245, 158, 11)
                           : XLColor.FromArgb(250, 204, 21);
            ws.Cell(row, 1).Style.Font.FontColor  = levelColor;
            ws.Cell(row, 1).Style.Font.Bold       = true;
            ws.Cell(row, 9).Style.Font.FontColor  = levelColor;
            ws.Cell(row, 7).Style.Font.FontColor  = over ? XLColor.FromArgb(239, 68, 68) : XLColor.NoColor;
            ws.Cell(row, 10).Style.Font.FontColor = over ? XLColor.FromArgb(239, 68, 68) : XLColor.FromArgb(16, 185, 129);

            if (i % 2 == 1) ws.Row(row).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 248, 248);
        }

        ws.Columns().AdjustToContents();
        ws.SheetView.FreezeRows(3);
        ws.Range(ws.Cell(3, 1), ws.Cell(3, 11)).SetAutoFilter();
    }

    // ── Sheet 4: History ─────────────────────────────────────────────────
    private static void WriteHistorySheet(XLWorkbook wb, List<BudgetListItemDto> budgets)
    {
        var ws = wb.Worksheets.Add("Lịch sử ngân sách");
        string[] headers =
        [
            "Tháng/Năm", "Danh mục", "Ngân sách", "Đã chi", "Còn lại",
            "% Sử dụng", "Trạng thái", "Lặp lại", "Tự động gia hạn", "Người dùng"
        ];

        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold            = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromArgb(99, 102, 241);
            cell.Style.Font.FontColor       = XLColor.White;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        var data = budgets.OrderByDescending(b => b.Year * 100 + b.Month).ToList();
        for (int i = 0; i < data.Count; i++)
        {
            var b    = data[i];
            int row  = i + 2;
            decimal remaining = Math.Max(0, b.BudgetAmount - b.TotalSpent);

            ws.Cell(row, 1).Value = $"Tháng {b.Month:D2}/{b.Year}";
            ws.Cell(row, 2).Value = b.CategoryName ?? "Tổng tháng";
            ws.Cell(row, 3).Value = b.BudgetAmount; ws.Cell(row, 3).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, 4).Value = b.TotalSpent;   ws.Cell(row, 4).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, 5).Value = remaining;       ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, 6).Value = b.ProgressPercent;
            ws.Cell(row, 7).Value = b.Status;
            ws.Cell(row, 8).Value = b.RepeatMonthly ? "Có" : "Không";
            ws.Cell(row, 9).Value = b.AutoRenew     ? "Có" : "Không";
            ws.Cell(row, 10).Value = Session.Username;

            ws.Cell(row, 4).Style.Font.FontColor = XLColor.FromArgb(239, 68, 68);
            ws.Cell(row, 5).Style.Font.FontColor = b.TotalSpent > b.BudgetAmount
                ? XLColor.FromArgb(239, 68, 68) : XLColor.FromArgb(16, 185, 129);
            ws.Cell(row, 7).Style.Font.FontColor = b.Status switch
            {
                "Vượt ngân sách" => XLColor.FromArgb(239, 68, 68),
                "Cảnh báo"       => XLColor.FromArgb(245, 158, 11),
                _                => XLColor.FromArgb(16, 185, 129)
            };

            if (i % 2 == 1)
                ws.Row(row).Style.Fill.BackgroundColor = XLColor.FromArgb(248, 250, 252);
        }

        ws.Columns().AdjustToContents();
        ws.SheetView.FreezeRows(1);
        ws.RangeUsed()?.SetAutoFilter();
    }

    private void ApplyStyles()
    {
        var  t    = Session.Theme;
        bool dark = Colors.IsDark(t);
        var  accent = Colors.GetAccentPrimary(t);

        BackColor = Colors.GetBackground(t);

        pnlHeader.BackColor    = dark ? Colors.Dark.Surface : Colors.Light.SidebarBack;
        lblTitle.ForeColor     = Color.White;

        pnlBody.BackColor    = Colors.GetBackground(t);
        lblYear.ForeColor    = Colors.GetTextPrimary(t);
        cmbYear.BackColor    = Colors.GetInputBack(t);
        cmbYear.ForeColor    = Colors.GetTextPrimary(t);
        lblContent.ForeColor = Colors.GetTextPrimary(t);

        foreach (var chk in new[] { chkBudgetList, chkAlerts, chkHistory })
        {
            chk.BackColor = Colors.GetBackground(t);
            chk.ForeColor = Colors.GetTextPrimary(t);
        }

        pnlButtons.BackColor = Colors.GetCardBack(t);

        btnExportNow.BackColor              = accent;
        btnExportNow.ForeColor              = Color.White;
        btnExportNow.FlatAppearance.BorderSize = 0;

        btnCancel.BackColor                = Colors.GetInputBack(t);
        btnCancel.ForeColor                = Colors.GetTextPrimary(t);
        btnCancel.FlatAppearance.BorderSize = 0;
    }
}
