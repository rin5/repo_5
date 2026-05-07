using PersonalFinanceApp.Core;
using PersonalFinanceApp.DataAccess;
using PersonalFinanceApp.DTOs;
using PersonalFinanceApp.Helpers;

namespace PersonalFinanceApp.Services;

// ── Extensibility contract ─────────────────────────────────────────────

file interface IInsightRule
{
    Task<IReadOnlyList<EngineInsightDto>> EvaluateAsync(DateTime referenceDate);
}

// ── Orchestrator ───────────────────────────────────────────────────────

public class InsightEngineService
{
    private const int RuleTimeoutSeconds = 10;

    public async Task<List<EngineInsightDto>> GetInsightsAsync(int month = 0, int year = 0)
    {
        if (month <= 0) month = DateTime.Today.Month;
        if (year  <= 0) year  = DateTime.Today.Year;
        var referenceDate = new DateTime(year, month, 1);

        AppLogger.Info($"InsightEngineService: evaluating rules for {month:D2}/{year}");

        // Local so file-local IInsightRule never appears in a member signature
        IInsightRule[] rules =
        [
            new BudgetRiskRule(),
            new SpendingTrendRule(),
            new SavingStreakRule(),
            new TopCategoryRule(),
        ];

        // All rules run in parallel with individual timeouts
        var tasks   = rules.Select(r => SafeEvaluateAsync(
            () => r.EvaluateAsync(referenceDate), r.GetType().Name));
        var results = await Task.WhenAll(tasks);

        var insights = results
            .SelectMany(r => r)
            .OrderBy(i => i.Priority)
            .ToList();

        AppLogger.Info($"InsightEngineService: produced {insights.Count} insight(s)");
        return insights;
    }

    private static async Task<IReadOnlyList<EngineInsightDto>> SafeEvaluateAsync(
        Func<Task<IReadOnlyList<EngineInsightDto>>> evaluate, string ruleName)
    {
        using var cts = new CancellationTokenSource(
            TimeSpan.FromSeconds(RuleTimeoutSeconds));
        try
        {
            var ruleTask    = evaluate();
            var timeoutTask = Task.Delay(Timeout.Infinite, cts.Token);

            var completed = await Task.WhenAny(ruleTask, timeoutTask);

            if (completed == timeoutTask)
            {
                AppLogger.Warn(
                    $"InsightEngineService: rule {ruleName} timed out " +
                    $"after {RuleTimeoutSeconds}s — skipped");
                return [];
            }

            return await ruleTask;   // already completed; re-await to propagate exceptions
        }
        catch (Exception ex)
        {
            AppLogger.Error($"InsightEngineService: rule {ruleName} failed", ex);
            return [];
        }
    }
}

// ── Rule 1: Budget risk ────────────────────────────────────────────────

file sealed class BudgetRiskRule : IInsightRule
{
    private readonly BudgetRepository _budgetRepo  = new();
    private readonly ForecastService  _forecastSvc = new();

    public async Task<IReadOnlyList<EngineInsightDto>> EvaluateAsync(DateTime referenceDate)
    {
        var results = new List<EngineInsightDto>();
        bool isCurrent = referenceDate.Month == DateTime.Today.Month &&
                         referenceDate.Year  == DateTime.Today.Year;

        var budget = await _budgetRepo.GetMonthlyAlertAsync(
            Session.UserID, referenceDate.Month, referenceDate.Year);

        bool   hasBudget    = budget is { BudgetAmount: > 0 };
        decimal progressPct = hasBudget
            ? budget!.TotalSpent / budget.BudgetAmount * 100m : 0m;

        if (hasBudget && budget!.IsOverBudget)
        {
            decimal over = budget.TotalSpent - budget.BudgetAmount;
            string  when = isCurrent ? "tháng này" : $"tháng {referenceDate.Month:D2}/{referenceDate.Year}";
            results.Add(new EngineInsightDto
            {
                Type        = InsightType.Warning,
                Icon        = "🚨",
                Title       = $"Vượt ngân sách {when}",
                Description = $"Đã vượt ngân sách {FormatHelper.FormatCurrency(over)}. " +
                              $"Đã chi: {FormatHelper.FormatCurrency(budget.TotalSpent)} / " +
                              $"{FormatHelper.FormatCurrency(budget.BudgetAmount)}.",
                Priority    = 1
            });
        }
        else if (hasBudget && progressPct >= 85m)
        {
            results.Add(new EngineInsightDto
            {
                Type        = InsightType.Warning,
                Icon        = "⚠️",
                Title       = "Sắp chạm ngưỡng ngân sách",
                Description = $"Đã chi {progressPct:F0}% ngân sách. " +
                              $"Còn lại: {FormatHelper.FormatCurrency(budget!.BudgetAmount - budget.TotalSpent)}.",
                Priority    = 1
            });
        }

        // Net-worth forecast only makes sense for the current month
        if (isCurrent)
        {
            var forecast = await _forecastSvc.GetNetWorthForecastAsync(3);
            if (forecast.HasForecast && forecast.ForecastPoints.Count >= 2)
            {
                bool declining = forecast.ForecastPoints[^1].NetWorth <
                                 forecast.ForecastPoints[0].NetWorth;
                if (declining)
                {
                    decimal drop = forecast.ForecastPoints[0].NetWorth -
                                   forecast.ForecastPoints[^1].NetWorth;
                    results.Add(new EngineInsightDto
                    {
                        Type        = InsightType.Warning,
                        Icon        = "📉",
                        Title       = "Xu hướng tài sản ròng giảm",
                        Description = $"Dự báo tài sản ròng có thể giảm khoảng " +
                                      $"{FormatHelper.FormatCurrency(drop)} trong " +
                                      $"{forecast.ForecastMonths} tháng tới.",
                        Priority    = 2
                    });
                }
            }
        }

        return results;
    }
}

// ── Rule 2: Spending trend ─────────────────────────────────────────────

file sealed class SpendingTrendRule : IInsightRule
{
    private readonly ReportRepository _repo = new();

    public async Task<IReadOnlyList<EngineInsightDto>> EvaluateAsync(DateTime referenceDate)
    {
        var prevDate = referenceDate.AddMonths(-1);

        // Fetch year data; for edge case where prev month is in different year, fetch both
        var refYearTask  = _repo.GetMonthlyReportAsync(Session.UserID, referenceDate.Year);
        var prevYearTask = prevDate.Year != referenceDate.Year
            ? _repo.GetMonthlyReportAsync(Session.UserID, prevDate.Year)
            : Task.FromResult(new List<MonthlyReportDto>());
        await Task.WhenAll(refYearTask, prevYearTask);

        var allMonths = (await refYearTask).Concat(await prevYearTask).ToList();

        var current  = allMonths.FirstOrDefault(m => m.Month == referenceDate.Month && m.Year == referenceDate.Year);
        var previous = allMonths.FirstOrDefault(m => m.Month == prevDate.Month     && m.Year == prevDate.Year);

        if (current is null || previous is null || previous.TotalExpense <= 0)
            return [];

        decimal pct = (current.TotalExpense - previous.TotalExpense)
                      / previous.TotalExpense * 100m;

        if (Math.Abs(pct) < 5m) return [];

        string  refLabel  = $"tháng {referenceDate.Month:D2}/{referenceDate.Year}";
        string  prevLabel = $"tháng {prevDate.Month:D2}/{prevDate.Year}";

        if (pct > 0)
            return [new EngineInsightDto
            {
                Type        = InsightType.Warning,
                Icon        = "📈",
                Title       = $"Chi tiêu {refLabel} tăng",
                Description = $"Chi tiêu {refLabel} tăng {pct:F1}% so với {prevLabel} " +
                              $"(+{FormatHelper.FormatCurrency(current.TotalExpense - previous.TotalExpense)}).",
                Priority    = 2
            }];

        return [new EngineInsightDto
        {
            Type        = InsightType.Positive,
            Icon        = "📉",
            Title       = $"Chi tiêu {refLabel} giảm",
            Description = $"Chi tiêu {refLabel} giảm {Math.Abs(pct):F1}% so với {prevLabel}. Tốt lắm!",
            Priority    = 3
        }];
    }
}

// ── Rule 3: Saving streak ──────────────────────────────────────────────

file sealed class SavingStreakRule : IInsightRule
{
    private readonly ReportRepository _repo = new();

    public async Task<IReadOnlyList<EngineInsightDto>> EvaluateAsync(DateTime referenceDate)
    {
        // Gather up to 6 calendar months ending at referenceDate (may span 2 years)
        var years = Enumerable.Range(0, 7)
            .Select(i => referenceDate.AddMonths(-i).Year)
            .Distinct().ToList();

        var yearTasks = years.Select(y => _repo.GetMonthlyReportAsync(Session.UserID, y));
        var allYears  = await Task.WhenAll(yearTasks);

        var ordered = allYears
            .SelectMany(x => x)
            .Where(m => new DateTime(m.Year, m.Month, 1) <= referenceDate)
            .OrderByDescending(m => m.Year * 100 + m.Month)
            .Take(6)
            .ToList();

        if (ordered.Count < 2) return [];

        int streak = 0;
        foreach (var m in ordered)
        {
            if (m.TotalIncome > m.TotalExpense) streak++;
            else break;
        }

        if (streak >= 3)
            return [new EngineInsightDto
            {
                Type        = InsightType.Positive,
                Icon        = "🏆",
                Title       = $"Chuỗi tiết kiệm {streak} tháng",
                Description = $"Thu nhập > chi tiêu trong {streak} tháng liên tiếp tính đến " +
                              $"tháng {referenceDate.Month:D2}/{referenceDate.Year}. Tiếp tục phát huy!",
                Priority    = 4
            }];

        var last3 = ordered.Take(3).ToList();
        if (last3.Count >= 3 && last3.All(m => m.TotalExpense >= m.TotalIncome))
            return [new EngineInsightDto
            {
                Type        = InsightType.Warning,
                Icon        = "💸",
                Title       = "Chi vượt thu liên tục",
                Description = $"Chi tiêu vượt thu nhập trong {last3.Count} tháng liên tiếp. " +
                              "Hãy xem lại kế hoạch tài chính.",
                Priority    = 2
            }];

        return [];
    }
}

// ── Rule 4: Top spending category ─────────────────────────────────────

file sealed class TopCategoryRule : IInsightRule
{
    private readonly ReportRepository _repo = new();

    public async Task<IReadOnlyList<EngineInsightDto>> EvaluateAsync(DateTime referenceDate)
    {
        var (catName, catAmt, catPct) = await _repo.GetTopExpenseCategoryAsync(
            Session.UserID, referenceDate.Month, referenceDate.Year);

        if (string.IsNullOrEmpty(catName) || catPct <= 0) return [];

        if (catPct > 50m)
            return [new EngineInsightDto
            {
                Type            = InsightType.Warning,
                Icon            = "🏷️",
                Title           = "Danh mục chi quá tập trung",
                Description     = $"'{catName}' chiếm {catPct:F0}% chi tiêu tháng này " +
                                  $"({FormatHelper.FormatCurrency(catAmt)}). Cân nhắc phân bổ lại.",
                Priority        = 3,
                RelatedCategory = catName
            }];

        if (catPct > 35m)
            return [new EngineInsightDto
            {
                Type            = InsightType.Info,
                Icon            = "🏷️",
                Title           = "Danh mục chi nhiều nhất",
                Description     = $"'{catName}' là danh mục tốn nhiều nhất: " +
                                  $"{catPct:F0}% ({FormatHelper.FormatCurrency(catAmt)}).",
                Priority        = 4,
                RelatedCategory = catName
            }];

        return [];
    }
}
