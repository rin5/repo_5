using ClosedXML.Excel;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.DataAccess;
using PersonalFinanceApp.DTOs;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Models;

using DrawingColor = System.Drawing.Color;
using XLColor = ClosedXML.Excel.XLColor;

namespace PersonalFinanceApp.Services;

public class ExportService
{
    private readonly TransactionRepository _txRepo;
    private readonly ReportService         _reportService;
    private readonly InsightService        _insightService;

    public ExportService()
    {
        _txRepo         = new TransactionRepository();
        _reportService  = new ReportService();
        _insightService = new InsightService();
    }

    public async Task<(bool Success, string Message)> ExportToExcelAsync(
        ExportOptionsDto options)
    {
        if (string.IsNullOrWhiteSpace(options.FilePath))
            return (false, "Chưa chọn đường dẫn lưu file.");

        var filter = BuildFilter(options);
        var paged = await _txRepo.GetPagedAsync(filter);

        var all = new List<Transaction>(paged.Items);
        for (int page = 2; page <= paged.TotalPages; page++)
        {
            filter.Page = page;
            var next = await _txRepo.GetPagedAsync(filter);
            all.AddRange(next.Items);
        }

        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Giao dịch");

        WriteHeaders(sheet);
        WriteRows(sheet, all);
        FormatSheet(sheet);

        if (options.IncludeChart)
            await WriteSummarySheetAsync(workbook, all);

        workbook.SaveAs(options.FilePath);
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Message)> ExportFullReportAsync(
        FullReportExportOptionsDto options)
    {
        if (string.IsNullOrWhiteSpace(options.FilePath))
            return (false, "Chưa chọn đường dẫn lưu file.");

        var from = options.DateFrom ?? DateTime.Today.AddMonths(-1);
        var to   = options.DateTo   ?? DateTime.Today;

        using var workbook = new XLWorkbook();

        if (options.IncludeSummary)
        {
            var summary = await _reportService.GetSummaryDataAsync(from, to);
            WriteSummarySheet(workbook, summary, from, to);
        }

        if (options.IncludeDetailedReport)
        {
            var txFilter = new TransactionFilterDto
            {
                UserID    = Session.UserID,
                PageSize  = int.MaxValue,
                Page      = 1,
                StartDate = from,
                EndDate   = to
            };
            var paged = await _txRepo.GetPagedAsync(txFilter);
            var all = new List<Transaction>(paged.Items);
            for (int pg = 2; pg <= paged.TotalPages; pg++)
            {
                txFilter.Page = pg;
                var next = await _txRepo.GetPagedAsync(txFilter);
                all.AddRange(next.Items);
            }
            WriteTransactionSheet(workbook, all, options.IncomeFilter, options.ExpenseFilter);
        }

        if (options.IncludeCharts)
        {
            var categories = await _reportService.GetCategoryBreakdownAsync(from, to);
            var trend      = await _reportService.GetTrendDataAsync(from, to);
            WriteChartDataSheet(workbook, categories, trend);
        }

        if (options.IncludeAnalytics)
        {
            int year     = from.Year;
            var monthly  = await _reportService.GetMonthlyDataAsync(year);
            var warnings = await _reportService.GetWarningsAsync(from, to);
            var health   = await _insightService.GetHealthScoreAsync();
            var cats     = await _reportService.GetCategoryBreakdownAsync(from, to);
            WriteAnalyticsSheet(workbook, monthly, warnings, health, cats);
        }

        if (workbook.Worksheets.Count == 0)
            workbook.Worksheets.Add("Báo cáo");

        workbook.SaveAs(options.FilePath);
        return (true, string.Empty);
    }

    // ── Private helpers ────────────────────────────────────────────────

    private static TransactionFilterDto BuildFilter(ExportOptionsDto options)
    {
        var filter = new TransactionFilterDto
        {
            UserID = Session.UserID,
            PageSize = int.MaxValue,
            Page = 1
        };

        switch (options.ExportType)
        {
            case ExportType.ByMonth:
                if (options.Month.HasValue && options.Year.HasValue)
                {
                    filter.StartDate = new DateTime(
                        options.Year.Value, options.Month.Value, 1);
                    filter.EndDate = filter.StartDate.Value
                        .AddMonths(1).AddDays(-1);
                }
                break;

            case ExportType.ByDateRange:
                filter.StartDate = options.DateFrom;
                filter.EndDate = options.DateTo;
                break;

            case ExportType.ByTransactionType:
                filter.TransactionType = options.TransactionType;
                break;
        }

        return filter;
    }

    private static void WriteHeaders(IXLWorksheet sheet)
    {
        var headers = new[]
        {
            "Ngày", "Loại giao dịch", "Danh mục",
            "Tài khoản", "Tài khoản đích", "Số tiền",
            "Tiền tệ", "Ghi chú", "Ngày tạo"
        };

        for (int i = 0; i < headers.Length; i++)
        {
            var cell = sheet.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromArgb(99, 102, 241);
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;
        }
    }

    private static void WriteRows(IXLWorksheet sheet, List<Transaction> transactions)
    {
        for (int i = 0; i < transactions.Count; i++)
        {
            var tx = transactions[i];
            int row = i + 2;

            sheet.Cell(row, 1).Value = tx.TransactionDate.ToString(AppConstants.DateFormat);
            sheet.Cell(row, 2).Value = FormatHelper.FormatTransactionType(tx.TransactionType);
            sheet.Cell(row, 3).Value = tx.CategoryName;
            sheet.Cell(row, 4).Value = tx.AccountName;
            sheet.Cell(row, 5).Value = tx.ToAccountName;
            sheet.Cell(row, 6).Value = tx.Amount;
            sheet.Cell(row, 7).Value = tx.Currency;
            sheet.Cell(row, 8).Value = tx.Note ?? string.Empty;
            sheet.Cell(row, 9).Value = tx.CreatedAt.ToString(AppConstants.DateTimeFormat);

            sheet.Cell(row, 6).Style.NumberFormat.Format = "#,##0";
            sheet.Cell(row, 6).Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Right;

            var amountColor = tx.TransactionType switch
            {
                AppConstants.TransactionType.Income => XLColor.FromArgb(16, 185, 129),
                AppConstants.TransactionType.Expense => XLColor.FromArgb(239, 68, 68),
                _ => XLColor.FromArgb(99, 102, 241)
            };
            sheet.Cell(row, 6).Style.Font.FontColor = amountColor;

            if (i % 2 == 1)
                sheet.Row(row).Style.Fill.BackgroundColor =
                    XLColor.FromArgb(248, 250, 252);
        }
    }

    private static void FormatSheet(IXLWorksheet sheet)
    {
        sheet.Columns().AdjustToContents();
        sheet.Column(1).Width = 14;
        sheet.Column(6).Width = 18;
        sheet.Column(8).Width = 30;
        sheet.SheetView.FreezeRows(1);
        sheet.RangeUsed()?.SetAutoFilter();
    }

    private static async Task WriteSummarySheetAsync(
        XLWorkbook workbook, List<Transaction> transactions)
    {
        var summary = workbook.Worksheets.Add("Tóm tắt");

        decimal totalIncome = transactions
            .Where(t => t.TransactionType == AppConstants.TransactionType.Income)
            .Sum(t => t.Amount);

        decimal totalExpense = transactions
            .Where(t => t.TransactionType == AppConstants.TransactionType.Expense)
            .Sum(t => t.Amount);

        // Headers
        summary.Cell(1, 1).Value = "Chỉ số";
        summary.Cell(1, 2).Value = "Giá trị";
        summary.Cell(1, 1).Style.Font.Bold = true;
        summary.Cell(1, 2).Style.Font.Bold = true;

        // Data rows
        summary.Cell(2, 1).Value = "Tổng thu nhập";
        summary.Cell(2, 2).Value = totalIncome;
        summary.Cell(2, 2).Style.Font.FontColor = XLColor.FromArgb(16, 185, 129);

        summary.Cell(3, 1).Value = "Tổng chi tiêu";
        summary.Cell(3, 2).Value = totalExpense;
        summary.Cell(3, 2).Style.Font.FontColor = XLColor.FromArgb(239, 68, 68);

        summary.Cell(4, 1).Value = "Số dư";
        summary.Cell(4, 2).Value = totalIncome - totalExpense;

        summary.Columns().AdjustToContents();

        await Task.CompletedTask;
    }

    // ── New multi-sheet helpers ────────────────────────────────────────

    private static void WriteSummarySheet(XLWorkbook wb, ReportSummaryDto s, DateTime from, DateTime to)
    {
        var ws = wb.Worksheets.Add("Tổng quan");
        ws.Cell(1, 1).Value = "Báo cáo tài chính";
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;

        ws.Cell(2, 1).Value = $"Kỳ: {from:dd/MM/yyyy} – {to:dd/MM/yyyy}";
        ws.Cell(2, 1).Style.Font.Italic = true;

        int r = 4;
        WriteKv(ws, r++, "Tổng thu nhập",       s.TotalIncome,   XLColor.FromArgb(16,  185, 129));
        WriteKv(ws, r++, "Tổng chi tiêu",       s.TotalExpense,  XLColor.FromArgb(239, 68,  68));
        WriteKv(ws, r++, "Số dư",               s.Balance,       XLColor.FromArgb(99,  102, 241));
        WriteKv(ws, r++, "Tỷ lệ tiết kiệm (%)", s.SavingRate,    XLColor.Black);
        WriteKv(ws, r,   "Số giao dịch",        s.TransactionCount, XLColor.Black);

        ws.Columns().AdjustToContents();
    }

    private static void WriteKv(IXLWorksheet ws, int row, string key, decimal value, XLColor color)
    {
        ws.Cell(row, 1).Value = key;
        ws.Cell(row, 2).Value = value;
        ws.Cell(row, 2).Style.Font.FontColor = color;
        ws.Cell(row, 2).Style.NumberFormat.Format = "#,##0.##";
    }

    private static void WriteKv(IXLWorksheet ws, int row, string key, int value, XLColor color)
    {
        ws.Cell(row, 1).Value = key;
        ws.Cell(row, 2).Value = value;
        ws.Cell(row, 2).Style.Font.FontColor = color;
    }

    private static void WriteTransactionSheet(XLWorkbook wb, List<Transaction> txs,
        bool income, bool expense)
    {
        var ws = wb.Worksheets.Add("Giao dịch");
        string[] headers = ["Ngày", "Loại", "Danh mục", "Tài khoản", "Số tiền", "Ghi chú"];
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
            ws.Cell(1, i + 1).Style.Font.Bold = true;
            ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.FromArgb(99, 102, 241);
            ws.Cell(1, i + 1).Style.Font.FontColor = XLColor.White;
        }

        var filtered = txs.Where(t =>
            (income  && t.TransactionType == AppConstants.TransactionType.Income) ||
            (expense && t.TransactionType == AppConstants.TransactionType.Expense) ||
            (!income && !expense)).ToList();

        for (int i = 0; i < filtered.Count; i++)
        {
            var tx = filtered[i]; int row = i + 2;
            ws.Cell(row, 1).Value = tx.TransactionDate.ToString(AppConstants.DateFormat);
            ws.Cell(row, 2).Value = FormatHelper.FormatTransactionType(tx.TransactionType);
            ws.Cell(row, 3).Value = tx.CategoryName;
            ws.Cell(row, 4).Value = tx.AccountName;
            ws.Cell(row, 5).Value = tx.Amount;
            ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, 5).Style.Font.FontColor = tx.TransactionType == AppConstants.TransactionType.Income
                ? XLColor.FromArgb(16, 185, 129) : XLColor.FromArgb(239, 68, 68);
            ws.Cell(row, 6).Value = tx.Note ?? string.Empty;
            if (i % 2 == 1) ws.Row(row).Style.Fill.BackgroundColor = XLColor.FromArgb(248, 250, 252);
        }

        ws.Columns().AdjustToContents();
        ws.Column(5).Width = 18;
        ws.Column(6).Width = 30;
        ws.SheetView.FreezeRows(1);
        ws.RangeUsed()?.SetAutoFilter();
    }

    private static void WriteChartDataSheet(XLWorkbook wb,
        List<CategoryReportDto> categories, List<TrendDto> trend)
    {
        var ws = wb.Worksheets.Add("Dữ liệu biểu đồ");

        // Category pie data
        ws.Cell(1, 1).Value = "Danh mục chi tiêu";
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(2, 1).Value = "Danh mục"; ws.Cell(2, 2).Value = "Số tiền"; ws.Cell(2, 3).Value = "Tỷ lệ (%)";
        for (int i = 0; i < categories.Count; i++)
        {
            ws.Cell(i + 3, 1).Value = categories[i].CategoryName;
            ws.Cell(i + 3, 2).Value = categories[i].Total;
            ws.Cell(i + 3, 2).Style.NumberFormat.Format = "#,##0";
            ws.Cell(i + 3, 3).Value = categories[i].Percentage;
        }

        // Trend data — offset to column 5
        int trendStartCol = 5;
        ws.Cell(1, trendStartCol).Value = "Xu hướng thu chi";
        ws.Cell(1, trendStartCol).Style.Font.Bold = true;
        ws.Cell(2, trendStartCol).Value = "Kỳ";
        ws.Cell(2, trendStartCol + 1).Value = "Thu nhập";
        ws.Cell(2, trendStartCol + 2).Value = "Chi tiêu";
        for (int i = 0; i < trend.Count; i++)
        {
            ws.Cell(i + 3, trendStartCol).Value = trend[i].PeriodLabel;
            ws.Cell(i + 3, trendStartCol + 1).Value = trend[i].Income;
            ws.Cell(i + 3, trendStartCol + 1).Style.NumberFormat.Format = "#,##0";
            ws.Cell(i + 3, trendStartCol + 2).Value = trend[i].Expense;
            ws.Cell(i + 3, trendStartCol + 2).Style.NumberFormat.Format = "#,##0";
        }

        ws.Columns().AdjustToContents();
    }

    private static void WriteAnalyticsSheet(XLWorkbook wb,
        List<MonthlyReportDto> monthly, List<WarningDto> warnings,
        HealthScoreResult health, List<CategoryReportDto> categories)
    {
        var ws = wb.Worksheets.Add("Phân tích");

        // ── Section 1: Health score ──
        ws.Cell(1, 1).Value = "Sức khỏe tài chính";
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 12;
        ws.Cell(2, 1).Value = "Điểm tổng";      ws.Cell(2, 2).Value = health.Score;
        ws.Cell(3, 1).Value = "Xếp loại";        ws.Cell(3, 2).Value = $"{health.Grade} – {health.GradeLabel}";
        ws.Cell(4, 1).Value = "Tiết kiệm";       ws.Cell(4, 2).Value = $"{health.SavingsPoints}/40 pt ({health.SavingsRatio:P0})";
        ws.Cell(5, 1).Value = "Ngân sách";       ws.Cell(5, 2).Value = $"{health.BudgetPoints}/20 pt";
        ws.Cell(6, 1).Value = "Ổn định chi tiêu"; ws.Cell(6, 2).Value = $"{health.StabilityPoints}/20 pt";
        ws.Cell(7, 1).Value = "Tỷ lệ nợ";        ws.Cell(7, 2).Value = $"{health.DebtPoints}/20 pt ({health.DebtRatio:P0})";
        ws.Cell(2, 2).Style.Font.FontColor = health.Score >= 70
            ? XLColor.FromArgb(16, 185, 129) : XLColor.FromArgb(239, 68, 68);

        // ── Section 2: Monthly comparison (col 4) ──
        int mc = 4;
        ws.Cell(1, mc).Value = "So sánh hàng tháng";
        ws.Cell(1, mc).Style.Font.Bold = true;
        ws.Cell(2, mc).Value = "Tháng/Năm"; ws.Cell(2, mc + 1).Value = "Thu nhập";
        ws.Cell(2, mc + 2).Value = "Chi tiêu"; ws.Cell(2, mc + 3).Value = "Số dư";
        for (int i = 0; i < monthly.Count; i++)
        {
            var m = monthly[i]; int row = i + 3;
            ws.Cell(row, mc).Value     = $"T{m.Month:D2}/{m.Year}";
            ws.Cell(row, mc + 1).Value = m.TotalIncome;  ws.Cell(row, mc + 1).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, mc + 2).Value = m.TotalExpense; ws.Cell(row, mc + 2).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, mc + 3).Value = m.Balance;      ws.Cell(row, mc + 3).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, mc + 1).Style.Font.FontColor = XLColor.FromArgb(16, 185, 129);
            ws.Cell(row, mc + 2).Style.Font.FontColor = XLColor.FromArgb(239, 68, 68);
        }

        // ── Section 3: Category breakdown (col 9) ──
        int cc = 9;
        ws.Cell(1, cc).Value = "Phân tích danh mục chi tiêu";
        ws.Cell(1, cc).Style.Font.Bold = true;
        ws.Cell(2, cc).Value = "Danh mục"; ws.Cell(2, cc + 1).Value = "Số GD";
        ws.Cell(2, cc + 2).Value = "Tổng tiền"; ws.Cell(2, cc + 3).Value = "Tỷ lệ (%)";
        for (int i = 0; i < categories.Count; i++)
        {
            var c = categories[i]; int row = i + 3;
            ws.Cell(row, cc).Value     = c.CategoryName;
            ws.Cell(row, cc + 1).Value = c.Count;
            ws.Cell(row, cc + 2).Value = c.Total; ws.Cell(row, cc + 2).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, cc + 3).Value = c.Percentage; ws.Cell(row, cc + 3).Style.NumberFormat.Format = "0.0";
            ws.Cell(row, cc + 2).Style.Font.FontColor = XLColor.FromArgb(239, 68, 68);
        }

        // ── Section 4: Warnings (col 14) ──
        int wc = 14;
        ws.Cell(1, wc).Value = "Cảnh báo tài chính";
        ws.Cell(1, wc).Style.Font.Bold = true;
        ws.Cell(2, wc).Value = "Mức độ"; ws.Cell(2, wc + 1).Value = "Tiêu đề"; ws.Cell(2, wc + 2).Value = "Mô tả";
        for (int i = 0; i < warnings.Count; i++)
        {
            var w = warnings[i]; int row = i + 3;
            ws.Cell(row, wc).Value     = w.Severity;
            ws.Cell(row, wc + 1).Value = w.Title;
            ws.Cell(row, wc + 2).Value = w.Description;
            ws.Cell(row, wc).Style.Font.FontColor = w.Severity == "Nguy hiểm"
                ? XLColor.FromArgb(239, 68, 68) : XLColor.FromArgb(245, 158, 11);
        }

        ws.Columns().AdjustToContents();
    }
}