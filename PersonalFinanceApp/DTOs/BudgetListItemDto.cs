namespace PersonalFinanceApp.DTOs;

public class BudgetListItemDto
{
    public int     BudgetID     { get; set; }
    public int     Month        { get; set; }
    public int     Year         { get; set; }
    public decimal BudgetAmount { get; set; }
    public decimal TotalSpent   { get; set; }
    public bool    IsOverBudget { get; set; }

    // Extended fields (BudgetMigrationV2)
    public string?   Name         { get; set; }
    public int?      CategoryID   { get; set; }
    public string?   CategoryName { get; set; }
    public string    PeriodType   { get; set; } = "Monthly";
    public DateTime? FromDate     { get; set; }
    public DateTime? ToDate       { get; set; }

    // Alert / repeat settings (BudgetMigrationV2)
    public bool AlertEnabled  { get; set; } = true;
    public bool Alert50       { get; set; } = false;
    public bool Alert80       { get; set; } = true;
    public bool Alert100      { get; set; } = true;
    public bool RepeatMonthly { get; set; } = false;
    public bool AutoRenew     { get; set; } = false;
    public bool CarryOver     { get; set; } = false;

    public decimal Remaining       => BudgetAmount - TotalSpent;
    public int     ProgressPercent =>
        BudgetAmount <= 0 ? 0
        : (int)Math.Min(100, Math.Round(TotalSpent / BudgetAmount * 100));

    public string Status =>
        IsOverBudget            ? "Vượt ngân sách"
        : ProgressPercent >= 80 ? "Cảnh báo"
        : "Bình thường";

    public string DisplayName =>
        !string.IsNullOrWhiteSpace(Name) ? Name
        : !string.IsNullOrWhiteSpace(CategoryName) ? CategoryName
        : $"Tổng tháng {Month:D2}/{Year}";

    public string TimeRange =>
        FromDate.HasValue && ToDate.HasValue
            ? $"{FromDate:dd/MM/yyyy} – {ToDate:dd/MM/yyyy}"
            : $"01/{Month:D2}/{Year} – {DateTime.DaysInMonth(Year, Month):D2}/{Month:D2}/{Year}";
}
