namespace PersonalFinanceApp.Models;

public class Transaction
{
    public long TransactionID { get; set; }
    public int UserID { get; set; }
    public int TransactionType { get; set; }
    public decimal? AdjustmentDelta { get; set; }
    public int? AccountID { get; set; }
    public int? ToAccountID { get; set; }
    public int? CategoryID { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "VND";
    public DateTime TransactionDate { get; set; }

    public int TxMonth { get; set; }
    public int TxYear { get; set; }

    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }

    public string CategoryName { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string ToAccountName { get; set; } = string.Empty;
    public string TypeName { get; set; } = string.Empty;
}