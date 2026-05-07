namespace PersonalFinanceApp.DTOs;

public class InsightResultDto
{
    public int Month { get; init; }
    public int Year  { get; init; }

    // Health score
    public int    HealthScore      { get; init; }
    public string HealthGrade      { get; init; } = string.Empty;
    public string HealthGradeLabel { get; init; } = string.Empty;
    public int    SavingsPoints    { get; init; }
    public int    BudgetPoints     { get; init; }
    public int    StabilityPoints  { get; init; }
    public int    DebtPoints       { get; init; }
    public decimal SavingsRatio    { get; init; }
    public decimal DebtRatio       { get; init; }

    // Period summary
    public decimal TotalIncome      { get; init; }
    public decimal TotalExpense     { get; init; }
    public int     TransactionCount { get; init; }

    // Trend vs. previous month
    public decimal PreviousMonthExpense { get; init; }
    public decimal TrendChangePercent   { get; init; }
    public bool    IsTrendBad           { get; init; }

    // Pie chart data
    public List<CategoryReportDto> CategoryBreakdown { get; init; } = [];

    // Line chart data (last 6 months trend)
    public List<TrendDto> TrendData { get; init; } = [];

    // Rule-based insight cards
    public List<InsightItemDto> Insights { get; init; } = [];

    public bool HasData { get; init; }
}
