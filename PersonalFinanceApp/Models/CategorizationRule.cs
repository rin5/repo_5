namespace PersonalFinanceApp.Models;

public class CategorizationRule
{
    public int    RuleID     { get; set; }
    public int?   UserID     { get; set; }
    public string Keyword    { get; set; } = string.Empty;
    public int    CategoryID { get; set; }
    public int    Priority   { get; set; }
    public bool   IsActive   { get; set; } = true;

    public bool IsSystemRule => UserID is null;
}
