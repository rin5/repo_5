namespace PersonalFinanceApp.Models;

public class Category
{
    public int CategoryID { get; set; }
    public int? UserID { get; set; }   // null = system category
    public string CategoryName { get; set; } = string.Empty;
    public int CategoryType { get; set; }   // 1 = Income, 2 = Expense
    public bool IsDefault { get; set; }
    public DateTime CreatedAt { get; set; }

    public bool IsSystemCategory => UserID is null;

    public override string ToString() => CategoryName;
}