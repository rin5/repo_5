namespace PersonalFinanceApp.Models;

public class DashboardSummary
{
    public int UserID { get; set; }
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal CurrentBalance { get; set; }

    public decimal BudgetAmount { get; set; }
    public decimal TotalSpent { get; set; }
    public bool IsOverBudget { get; set; }
}