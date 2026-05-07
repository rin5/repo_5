namespace PersonalFinanceApp.DTOs;

// ── Financial Health Score breakdown ──────────────────────────────────
public class HealthScoreResult
{
    public int    Score              { get; init; }   // 0–100
    public string Grade              { get; init; } = string.Empty; // A/B/C/D/F
    public string GradeLabel         { get; init; } = string.Empty; // Xuất sắc / Tốt / …

    // Component scores (each 0–25 internally, scaled to 100)
    public decimal SavingsRatio      { get; init; }   // 0–1
    public int     BudgetViolations  { get; init; }   // count, last 6 months
    public decimal ExpenseVolatility { get; init; }   // coefficient of variation
    public decimal DebtRatio         { get; init; }   // liabilities / total

    // Points per component (for display)
    public int SavingsPoints    { get; init; }
    public int BudgetPoints     { get; init; }
    public int StabilityPoints  { get; init; }
    public int DebtPoints       { get; init; }

    public List<string> Suggestions { get; init; } = [];
}

// ── Cash flow forecast ────────────────────────────────────────────────
public class ForecastResult
{
    public decimal   CurrentBalance    { get; init; }
    public decimal   AvgDailyExpense   { get; init; }
    public int       EstimatedDaysLeft { get; init; }   // -1 = infinite
    public DateTime? DepletionDate     { get; init; }
    public string    Summary           { get; init; } = string.Empty;
}

// ── Net worth data point for timeline chart ───────────────────────────
public class NetWorthPoint
{
    public int     Month    { get; init; }
    public int     Year     { get; init; }
    public decimal NetWorth { get; init; }
    public string  Label    => $"{Month:D2}/{Year}";
}

// ── Net worth forecast result ─────────────────────────────────────────
public class NetWorthForecastResult
{
    public bool HasForecast    { get; init; }
    public int  HistoryUsed    { get; init; }   // number of historical points used
    public int  ForecastMonths { get; init; }   // number of months projected
    public List<NetWorthPoint> ForecastPoints { get; init; } = [];
    public string Message      { get; init; } = string.Empty;
}

// ── Full monthly review ───────────────────────────────────────────────
public class MonthlyReviewDto
{
    public int     Month              { get; init; }
    public int     Year               { get; init; }
    public decimal TotalIncome        { get; init; }
    public decimal TotalExpense       { get; init; }
    public decimal NetSavings         => TotalIncome - TotalExpense;
    public decimal SavingsRate        { get; init; }   // 0–1
    public string  TopCategory        { get; init; } = string.Empty;
    public decimal TopCategoryAmount  { get; init; }
    public int     TransactionCount   { get; init; }
    public string  HealthGrade        { get; init; } = string.Empty;
    public List<string> Highlights    { get; init; } = [];
    public bool    HasData            { get; init; }
}
