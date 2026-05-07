using PersonalFinanceApp.Core;
using PersonalFinanceApp.DTOs;
using PersonalFinanceApp.Helpers;

namespace PersonalFinanceApp.Services;

public class FinancialAnalysisService
{
    private readonly ReportService  _reportSvc  = new();
    private readonly InsightService _insightSvc = new();
    private readonly BudgetService  _budgetSvc  = new();

    public async Task<InsightResultDto> AnalyzeAsync(int month, int year)
    {
        var start    = new DateTime(year, month, 1);
        var end      = start.AddMonths(1).AddDays(-1);
        var prevStart = start.AddMonths(-1);
        var prevEnd   = start.AddDays(-1);
        var trendStart = start.AddMonths(-5);

        var summaryTask    = _reportSvc.GetSummaryDataAsync(start, end);
        var categoriesTask = _reportSvc.GetCategoryBreakdownAsync(start, end);
        var prevSummaryTask = _reportSvc.GetSummaryDataAsync(prevStart, prevEnd);
        var healthTask     = _insightSvc.GetHealthScoreAsync();
        var budgetTask     = _budgetSvc.GetBudgetSummaryAsync(month, year);
        var trendTask      = _reportSvc.GetTrendDataAsync(trendStart, end);

        await Task.WhenAll(summaryTask, categoriesTask, prevSummaryTask,
                           healthTask, budgetTask, trendTask);

        var summary    = await summaryTask;
        var categories = await categoriesTask;
        var prev       = await prevSummaryTask;
        var health     = await healthTask;
        var budget     = await budgetTask;
        var trendData  = await trendTask;

        bool hasData = summary.TotalIncome > 0 || summary.TotalExpense > 0;

        decimal trendChange = prev.TotalExpense > 0
            ? (summary.TotalExpense - prev.TotalExpense) / prev.TotalExpense * 100m
            : 0m;

        var insights = BuildInsights(summary, categories, prev, budget, health, trendChange);

        return new InsightResultDto
        {
            Month              = month,
            Year               = year,
            HealthScore        = health.Score,
            HealthGrade        = health.Grade,
            HealthGradeLabel   = health.GradeLabel,
            SavingsPoints      = health.SavingsPoints,
            BudgetPoints       = health.BudgetPoints,
            StabilityPoints    = health.StabilityPoints,
            DebtPoints         = health.DebtPoints,
            SavingsRatio       = health.SavingsRatio,
            DebtRatio          = health.DebtRatio,
            TotalIncome        = summary.TotalIncome,
            TotalExpense       = summary.TotalExpense,
            TransactionCount   = summary.TransactionCount,
            PreviousMonthExpense = prev.TotalExpense,
            TrendChangePercent  = trendChange,
            IsTrendBad          = trendChange > 15m,
            CategoryBreakdown   = categories,
            TrendData           = trendData,
            Insights            = insights,
            HasData             = hasData
        };
    }

    private static List<InsightItemDto> BuildInsights(
        ReportSummaryDto   summary,
        List<CategoryReportDto> categories,
        ReportSummaryDto   prev,
        BudgetAlertDto?    budget,
        HealthScoreResult  health,
        decimal            trendChange)
    {
        var list = new List<InsightItemDto>();

        // 1. Income vs Expense
        if (summary.TotalIncome > 0)
        {
            if (summary.TotalExpense > summary.TotalIncome)
                list.Add(new InsightItemDto
                {
                    Icon        = "🔴",
                    Title       = "Chi tiêu vượt thu nhập",
                    Description = $"Vượt {FormatHelper.FormatCurrency(summary.TotalExpense - summary.TotalIncome)}. Cần kiểm soát chi tiêu ngay.",
                    Severity    = InsightSeverity.Warning
                });
            else if (summary.SavingRate >= 20m)
                list.Add(new InsightItemDto
                {
                    Icon        = "✅",
                    Title       = "Tỷ lệ tiết kiệm tốt",
                    Description = $"Tiết kiệm {summary.SavingRate:0.0}% thu nhập tháng này. Tiếp tục duy trì!",
                    Severity    = InsightSeverity.Good
                });
            else if (summary.SavingRate < 10m)
                list.Add(new InsightItemDto
                {
                    Icon        = "⚠",
                    Title       = "Tỷ lệ tiết kiệm thấp",
                    Description = $"Chỉ tiết kiệm {summary.SavingRate:0.0}% thu nhập. Mục tiêu nên đạt ≥ 20%.",
                    Severity    = InsightSeverity.Warning
                });
        }

        // 2. Expense trend vs. previous month
        if (prev.TotalExpense > 0)
        {
            if (trendChange > 20m)
                list.Add(new InsightItemDto
                {
                    Icon        = "📈",
                    Title       = "Chi tiêu tăng đột biến",
                    Description = $"Tăng {trendChange:0.0}% so với tháng trước. Nên xem lại khoản chi lớn.",
                    Severity    = InsightSeverity.Warning
                });
            else if (trendChange > 0m && trendChange <= 10m)
                list.Add(new InsightItemDto
                {
                    Icon        = "ℹ",
                    Title       = "Chi tiêu tăng nhẹ",
                    Description = $"Tăng {trendChange:0.0}% so với tháng trước. Mức độ ổn định.",
                    Severity    = InsightSeverity.Neutral
                });
            else if (trendChange < -10m)
                list.Add(new InsightItemDto
                {
                    Icon        = "📉",
                    Title       = "Chi tiêu giảm tích cực",
                    Description = $"Giảm {Math.Abs(trendChange):0.0}% so với tháng trước. Rất tốt!",
                    Severity    = InsightSeverity.Good
                });
        }

        // 3. Danh mục chi tiêu cao bất thường
        var topCat = categories.FirstOrDefault();
        if (topCat != null && topCat.Percentage > 40m)
            list.Add(new InsightItemDto
            {
                Icon        = "⚡",
                Title       = $"'{topCat.CategoryName}' chiếm tỷ lệ cao",
                Description = $"Chiếm {topCat.Percentage:0.0}% tổng chi ({FormatHelper.FormatCurrency(topCat.Total)}). Nên đa dạng hóa.",
                Severity    = InsightSeverity.Warning
            });

        // 4. Ngân sách
        if (budget?.HasBudget == true)
        {
            if (budget.IsOverBudget)
                list.Add(new InsightItemDto
                {
                    Icon        = "🚨",
                    Title       = "Vượt ngân sách tháng",
                    Description = $"Chi {FormatHelper.FormatCurrency(budget.TotalSpent)}, ngân sách {FormatHelper.FormatCurrency(budget.BudgetAmount)}.",
                    Severity    = InsightSeverity.Warning
                });
            else
            {
                decimal used = budget.BudgetAmount > 0
                    ? budget.TotalSpent / budget.BudgetAmount * 100m : 0m;
                if (used >= 80m)
                    list.Add(new InsightItemDto
                    {
                        Icon        = "⚠",
                        Title       = "Sắp đạt ngân sách",
                        Description = $"Đã dùng {used:0.0}% ngân sách tháng. Hãy thận trọng.",
                        Severity    = InsightSeverity.Warning
                    });
                else
                    list.Add(new InsightItemDto
                    {
                        Icon        = "💰",
                        Title       = "Ngân sách kiểm soát tốt",
                        Description = $"Đã dùng {used:0.0}% ngân sách. Đang kiểm soát tốt.",
                        Severity    = InsightSeverity.Good
                    });
            }
        }

        // 5. Điểm sức khỏe tài chính
        if (health.Score >= 85)
            list.Add(new InsightItemDto
            {
                Icon        = "🏆",
                Title       = "Sức khỏe tài chính xuất sắc",
                Description = $"Điểm {health.Score}/100 – {health.GradeLabel}. Tiếp tục duy trì!",
                Severity    = InsightSeverity.Good
            });
        else if (health.Score < 55 && health.Suggestions.Count > 0)
            list.Add(new InsightItemDto
            {
                Icon        = "❗",
                Title       = "Cần cải thiện sức khỏe tài chính",
                Description = string.Join("; ", health.Suggestions.Take(2)),
                Severity    = InsightSeverity.Warning
            });

        if (list.Count == 0)
            list.Add(new InsightItemDto
            {
                Icon        = "✔",
                Title       = "Tài chính ổn định",
                Description = "Không phát hiện vấn đề tài chính đáng kể. Tiếp tục duy trì!",
                Severity    = InsightSeverity.Good
            });

        return list;
    }
}
