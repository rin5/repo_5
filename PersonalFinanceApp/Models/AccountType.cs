namespace PersonalFinanceApp.Models;

public class AccountType
{
    public int AccountTypeID { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public bool IsAsset { get; set; }
    public bool AllowNegativeBalance { get; set; }

    public override string ToString() => TypeName;
}