using PersonalFinanceApp.Core;
using PersonalFinanceApp.DataAccess;
using PersonalFinanceApp.DTOs;
using PersonalFinanceApp.Helpers;

namespace PersonalFinanceApp.Services;

public class ReportService
{
    private readonly ReportRepository _reportRepo;
    private readonly DashboardRepository _dashRepo;

    public ReportService()
    {
        _reportRepo = new ReportRepository();
        _dashRepo = new DashboardRepository();
    }

    // ── Unified summary ────────────────────────────────────────────────

    public async Task<ReportSummaryDto> GetSummaryDataAsync(DateTime startDate, DateTime endDate)
    {
        var trends = await _reportRepo.GetTrendDataAsync(Session.UserID, startDate, endDate);
        var txCount = await _reportRepo.GetTransactionCountInRangeAsync(Session.UserID, startDate, endDate);

        decimal income  = trends.Sum(t => t.Income);
        decimal expense = trends.Sum(t => t.Expense);
        decimal saving  = income > 0 ? Math.Round((income - expense) / income * 100, 1) : 0;

        return new ReportSummaryDto
        {
            TotalIncome      = income,
            TotalExpense     = expense,
            SavingRate       = saving,
            TransactionCount = txCount
        };
    }

    // ── Category expense breakdown ─────────────────────────────────────

    public async Task<List<CategoryReportDto>> GetCategoryReportAsync(
        DateTime startDate, DateTime endDate)
        => await _reportRepo.GetCategoryReportAsync(
               Session.UserID, startDate, endDate);

    public async Task<List<CategoryReportDto>> GetCategoryBreakdownAsync(
        DateTime startDate, DateTime endDate)
        => await _reportRepo.GetCategoryReportAsync(Session.UserID, startDate, endDate);

    public async Task<List<CategoryReportDto>> GetCategoryExpensePieAsync(
        int month, int year)
    {
        var start = new DateTime(year, month, 1);
        var end = start.AddMonths(1).AddDays(-1);
        return await _reportRepo.GetCategoryReportAsync(
            Session.UserID, start, end);
    }

    // ── Monthly breakdown ──────────────────────────────────────────────

    public async Task<List<MonthlyReportDto>> GetMonthlyReportAsync(int year)
        => await _reportRepo.GetMonthlyReportAsync(Session.UserID, year);

    public async Task<List<MonthlyReportDto>> GetMonthlyColumnDataAsync(int year)
        => await _reportRepo.GetMonthlyReportAsync(Session.UserID, year);

    public async Task<List<MonthlyReportDto>> GetMonthlyDataAsync(int year)
        => await _reportRepo.GetMonthlyReportAsync(Session.UserID, year);

    // ── Trend ──────────────────────────────────────────────────────────

    public async Task<List<TrendDto>> GetTrendDataAsync(
        DateTime startDate, DateTime endDate)
        => await _reportRepo.GetTrendDataAsync(
               Session.UserID, startDate, endDate);

    public async Task<List<TrendDto>> GetTrendByPeriodAsync(string period, int year)
    {
        var (start, end) = DateRangeHelper.ResolvePeriod(period, year);
        return await _reportRepo.GetTrendDataAsync(Session.UserID, start, end);
    }

    // ── Detailed transactions ──────────────────────────────────────────

    public async Task<List<TransactionReportDto>> GetDetailedTransactionsAsync(
        DateTime startDate, DateTime endDate)
        => await _reportRepo.GetDetailedTransactionsAsync(Session.UserID, startDate, endDate);

    // ── Warnings ──────────────────────────────────────────────────────

    public async Task<List<WarningDto>> GetWarningsAsync(DateTime startDate, DateTime endDate)
    {
        var warnings = new List<WarningDto>();

        var categories = await _reportRepo.GetCategoryReportAsync(Session.UserID, startDate, endDate);
        var monthly    = await _reportRepo.GetLastNMonthsAsync(Session.UserID, 6);
        var summary    = await GetSummaryDataAsync(startDate, endDate);

        // Warning: low saving rate
        if (summary.TotalIncome > 0 && summary.SavingRate < 10)
            warnings.Add(new WarningDto
            {
                Title       = "Tỷ lệ tiết kiệm thấp",
                Description = $"Tỷ lệ tiết kiệm của bạn chỉ {summary.SavingRate:0.0}%. Nên đặt mục tiêu ≥ 20%.",
                Severity    = "Nguy hiểm"
            });

        // Warning: expense exceeds income
        if (summary.TotalExpense > summary.TotalIncome && summary.TotalIncome > 0)
            warnings.Add(new WarningDto
            {
                Title       = "Chi tiêu vượt thu nhập",
                Description = $"Bạn đang chi tiêu nhiều hơn thu nhập {FormatHelper.FormatCurrency(summary.TotalExpense - summary.TotalIncome)}.",
                Severity    = "Nguy hiểm"
            });

        // Warning: single category over 40% of total expense
        foreach (var cat in categories.Where(c => c.Percentage > 40))
            warnings.Add(new WarningDto
            {
                Title       = $"Danh mục '{cat.CategoryName}' chiếm tỷ lệ cao",
                Description = $"Chiếm {cat.Percentage:0.0}% tổng chi tiêu ({FormatHelper.FormatCurrency(cat.Total)}).",
                Severity    = "Cảnh báo"
            });

        // Warning: expense spike (month > 2× average)
        if (monthly.Count >= 3)
        {
            decimal avgExp = monthly.Average(m => m.TotalExpense);
            foreach (var m in monthly.Where(m => m.TotalExpense > avgExp * 2))
                warnings.Add(new WarningDto
                {
                    Title       = $"Chi tiêu đột biến T{m.Month:D2}/{m.Year}",
                    Description = $"Chi tiêu {FormatHelper.FormatCurrency(m.TotalExpense)} — gấp đôi mức trung bình {FormatHelper.FormatCurrency(avgExp)}.",
                    Severity    = "Cảnh báo"
                });
        }

        return warnings;
    }

    // ── Dashboard helpers ──────────────────────────────────────────────

    public async Task<Models.DashboardSummary> GetDashboardSummaryAsync()
        => await _dashRepo.GetSummaryAsync(Session.UserID);

    public async Task<Models.NetWorthSummary> GetNetWorthAsync()
        => await _dashRepo.GetNetWorthAsync(Session.UserID);

}