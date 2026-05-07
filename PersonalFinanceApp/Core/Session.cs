namespace PersonalFinanceApp.Core;

public static class Session
{
    public static int UserID { get; set; }
    public static string Username { get; set; } = string.Empty;
    public static string DefaultCurrency { get; set; } = AppConstants.DefaultCurrency;
    public static string Theme { get; set; } = AppConstants.Theme.Light;
    public static bool EnableNotifications { get; set; } = true;
    public static bool IsLoggedIn { get; set; }

    public static int BudgetAlertMonth { get; set; } = DateTime.Today.Month;
    public static int BudgetAlertYear  { get; set; } = DateTime.Today.Year;

    public static void Clear()
    {
        UserID = 0;
        Username = string.Empty;
        DefaultCurrency = AppConstants.DefaultCurrency;
        Theme = AppConstants.Theme.Light;
        EnableNotifications = true;
        IsLoggedIn = false;
        BudgetAlertMonth = DateTime.Today.Month;
        BudgetAlertYear  = DateTime.Today.Year;
    }
}