namespace PersonalFinanceApp.Models;

public class NetWorthSummary
{
    public decimal Assets { get; set; }
    public decimal Liabilities { get; set; }
    public decimal NetWorth => Assets - Liabilities;
}