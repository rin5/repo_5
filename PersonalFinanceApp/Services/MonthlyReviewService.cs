using PersonalFinanceApp.Core;
using PersonalFinanceApp.DataAccess;
using PersonalFinanceApp.DTOs;

namespace PersonalFinanceApp.Services;

public class MonthlyReviewService
{
    private readonly ReportRepository    _reportRepo = new();
    private readonly BudgetRepository    _budgetRepo = new();
    private readonly DashboardRepository _dashRepo   = new();

    public async Task<MonthlyReviewDto> GenerateAsync(int month, int year)
    {
        var userId = Session.UserID;

        // ── Core numbers ──
        var monthData = await _reportRepo.GetLastNMonthsAsync(userId, 1);
        // GetLastNMonthsAsync returns months from start-of-range, so query directly
        var all = await _reportRepo.GetMonthlyReportAsync(userId, year);
        var row = all.FirstOrDefault(r => r.Month == month && r.Year == year);

        if (row is null)
            return new MonthlyReviewDto { Month = month, Year = year, HasData = false };

        decimal income  = row.TotalIncome;
        decimal expense = row.TotalExpense;
        decimal savings = income - expense;
        decimal rate    = income > 0 ? savings / income : 0m;

        // ── Top category ──
        var (topCat, topAmt, topPct) = await _reportRepo.GetTopExpenseCategoryAsync(
            userId, month, year);

        // ── Transaction count ──
        int txCount = await _reportRepo.GetTransactionCountAsync(userId, month, year);

        // ── Budget check ──
        var alertTask    = _budgetRepo.GetMonthlyAlertAsync(userId, month, year);
        var netWorthTask = _dashRepo.GetNetWorthAsync(userId);
        await Task.WhenAll(alertTask, netWorthTask);
        var alert    = await alertTask;
        var netWorth = await netWorthTask;

        // ── Grade (simple savings-based) ──
        string grade = rate switch
        {
            >= 0.30m => "A",
            >= 0.20m => "B",
            >= 0.10m => "C",
            >= 0     => "D",
            _        => "F"
        };

        // ── Auto-generated highlights ──
        var highlights = new List<string>();

        if (income > 0)
            highlights.Add($"Thu nhập: {Format(income)} | Chi tiêu: {Format(expense)}");

        if (savings >= 0)
            highlights.Add($"Tiết kiệm được {Format(savings)} ({rate:P0} thu nhập).");
        else
            highlights.Add($"Chi vượt thu {Format(Math.Abs(savings))}. Cần kiểm soát chi tiêu.");

        if (!string.IsNullOrEmpty(topCat) && topAmt > 0)
            highlights.Add($"Danh mục tốn nhiều nhất: {topCat} ({Format(topAmt)}, {topPct:F0}% tổng chi).");

        if (alert is { HasBudget: true })
        {
            highlights.Add(alert.IsOverBudget
                ? $"Đã vượt ngân sách {Format(alert.TotalSpent - alert.BudgetAmount)}."
                : $"Chi tiêu trong ngân sách ({alert.ProgressPercent}% ngân sách đã dùng).");
        }

        if (txCount > 0)
            highlights.Add($"Tổng cộng {txCount} giao dịch trong tháng.");

        // ── Net worth & debt (current snapshot) ──
        if (netWorth.Liabilities > 0)
            highlights.Add($"Tổng nợ hiện tại: {Format(netWorth.Liabilities)} " +
                           $"(tài sản: {Format(netWorth.Assets)}).");
        if (netWorth.NetWorth < 0)
            highlights.Add($"⚠ Tài sản ròng đang âm: {Format(Math.Abs(netWorth.NetWorth))} — " +
                           "tổng nợ vượt tổng tài sản. Cân nhắc giảm nợ.");

        return new MonthlyReviewDto
        {
            Month             = month,
            Year              = year,
            TotalIncome       = income,
            TotalExpense      = expense,
            SavingsRate       = rate,
            TopCategory       = topCat,
            TopCategoryAmount = topAmt,
            TransactionCount  = txCount,
            HealthGrade       = grade,
            Highlights        = highlights,
            HasData           = true
        };
    }

    private static string Format(decimal v) => $"{v:N0} ₫";
}
