namespace PersonalFinanceApp.Models;

public class Account
{
    public int AccountID { get; set; }
    public int UserID { get; set; }
    public int AccountTypeID { get; set; }
    public string AccountName { get; set; } = string.Empty;
    public decimal InitialBalance { get; set; }
    public decimal Balance { get; set; }
    public string Currency { get; set; } = "VND";
    public DateTime CreatedAt { get; set; }

    // Populated via JOIN when needed
    public string AccountTypeName { get; set; } = string.Empty;

    public override string ToString() => AccountName;
}