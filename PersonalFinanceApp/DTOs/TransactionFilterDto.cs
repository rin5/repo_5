using PersonalFinanceApp.Core;

namespace PersonalFinanceApp.DTOs;

public class TransactionFilterDto
{
    public int UserID { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? TransactionType { get; set; }
    public int? CategoryID { get; set; }
    public int? AccountID { get; set; }
    public string? SearchText { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = AppConstants.PageSize;
}