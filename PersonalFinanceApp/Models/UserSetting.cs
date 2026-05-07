namespace PersonalFinanceApp.Models;

public class UserSetting
{
    public int UserID { get; set; }
    public string Theme { get; set; } = "Light";
    public string DefaultCurrency { get; set; } = "VND";
    public bool EnableNotifications { get; set; } = true;
}