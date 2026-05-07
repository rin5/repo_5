namespace PersonalFinanceApp.DTOs;

public class BudgetCategoryDto
{
    public int     CategoryID   { get; set; }
    public string  CategoryName { get; set; } = string.Empty;
    public decimal BudgetAmount { get; set; }   // Per-category budget (0 = not set)
    public decimal TotalSpent   { get; set; }

    public bool    HasBudget       => BudgetAmount > 0;
    public decimal Remaining       => BudgetAmount - TotalSpent;
    public int     ProgressPercent =>
        BudgetAmount <= 0 ? 0
        : (int)Math.Min(100, Math.Round(TotalSpent / BudgetAmount * 100));
}
