namespace PersonalFinanceApp.Core;

public static class AppConstants
{
    public const int PageSize = 50;
    public const string DefaultCurrency = "VND";
    public const string DateFormat = "dd/MM/yyyy";
    public const string DateTimeFormat = "dd/MM/yyyy HH:mm";

    public static class TransactionType
    {
        public const int Income = 1;
        public const int Expense = 2;
        public const int Transfer = 3;
        public const int Adjustment = 4;
    }

    public static class CategoryType
    {
        public const int Income = 1;
        public const int Expense = 2;
    }

    public static class AccountTypeId
    {
        public const int Cash = 1;
        public const int Bank = 2;
        public const int EWallet = 3;
        public const int Savings = 4;
        public const int CreditCard = 5;
        public const int Debt = 6;
    }

    public static class Theme
    {
        public const string Light = "Light";
        public const string Dark = "Dark";
    }

    public static class Currency
    {
        public const string VND = "VND";
        public const string USD = "USD";
    }

    public static class RecurringFrequency
    {
        public const byte Daily   = 1;
        public const byte Weekly  = 2;
        public const byte Monthly = 3;

        public static string GetLabel(byte frequency) => frequency switch
        {
            Daily   => "Hàng ngày",
            Weekly  => "Hàng tuần",
            Monthly => "Hàng tháng",
            _       => "Không xác định"
        };
    }
}