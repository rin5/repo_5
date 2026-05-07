using PersonalFinanceApp.Core;

namespace PersonalFinanceApp.Models;

public class RecurringTransaction
{
    public int RecurringID { get; set; }
    public int UserID { get; set; }
    public byte TransactionType { get; set; }
    public int? AccountID { get; set; }
    public int? ToAccountID { get; set; }
    public int? CategoryID { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = AppConstants.Currency.VND;
    public string? Note { get; set; }
    public byte Frequency { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime NextRunDate { get; set; }
    public DateTime? LastRunDate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public string AccountName { get; set; } = string.Empty;
    public string ToAccountName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;

    // ── Computed display helpers ────────────────────────────────────────
    public string FrequencyLabel => AppConstants.RecurringFrequency.GetLabel(Frequency);

    public string TypeName => TransactionType switch
    {
        AppConstants.TransactionType.Income   => "Thu nhập",
        AppConstants.TransactionType.Expense  => "Chi tiêu",
        AppConstants.TransactionType.Transfer => "Chuyển khoản",
        _                                     => "Không xác định"
    };

    public string StatusLabel => IsActive ? "Đang chạy" : "Tạm dừng";
}
