namespace PersonalFinanceApp.DTOs;

public class BudgetAlertDto
{
    public int UserID { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal BudgetAmount { get; set; }
    public decimal TotalSpent { get; set; }
    public decimal Remaining => BudgetAmount - TotalSpent;
    public bool IsOverBudget { get; set; }
    public bool HasBudget => BudgetAmount > 0;

    public int ProgressPercent =>
        BudgetAmount <= 0 ? 0
        : (int)Math.Min(100, Math.Round(TotalSpent / BudgetAmount * 100));
}