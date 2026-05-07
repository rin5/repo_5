namespace PersonalFinanceApp.Models;

public class Budget
{
    public int     BudgetID      { get; set; }
    public int     UserID        { get; set; }
    public int     Month         { get; set; }
    public int     Year          { get; set; }
    public decimal Amount        { get; set; }

    public string?   Name          { get; set; }
    public int?      CategoryID    { get; set; }
    public string    PeriodType    { get; set; } = "Monthly";
    public DateTime? FromDate      { get; set; }
    public DateTime? ToDate        { get; set; }
    public bool      AlertEnabled  { get; set; } = true;
    public bool      Alert50       { get; set; } = false;
    public bool      Alert80       { get; set; } = true;
    public bool      Alert100      { get; set; } = true;
    public bool      RepeatMonthly { get; set; } = false;
    public bool      AutoRenew     { get; set; } = false;
    public bool      CarryOver     { get; set; } = false;
}
