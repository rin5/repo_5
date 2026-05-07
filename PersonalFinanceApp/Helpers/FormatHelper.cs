using PersonalFinanceApp.Core;

namespace PersonalFinanceApp.Helpers;

public static class FormatHelper
{
    public static string FormatCurrency(decimal amount, string? currency = null)
    {
        var cur = currency ?? Session.DefaultCurrency;

        return cur == AppConstants.Currency.USD
            ? $"${amount:N2}"
            : $"{amount:N0} ₫";
    }

    public static string FormatCurrencyColored(decimal amount, string? currency = null)
    {
        return FormatCurrency(Math.Abs(amount), currency);
    }

    public static string FormatDate(DateTime date)
        => date.ToString(AppConstants.DateFormat);

    public static string FormatDateTime(DateTime dt)
        => dt.ToString(AppConstants.DateTimeFormat);

    public static string FormatPercent(decimal value, int decimals = 1)
        => $"{Math.Round(value, decimals)}%";

    public static string FormatTransactionType(int type) => type switch
    {
        AppConstants.TransactionType.Income => "Thu nhập",
        AppConstants.TransactionType.Expense => "Chi tiêu",
        AppConstants.TransactionType.Transfer => "Chuyển khoản",
        AppConstants.TransactionType.Adjustment => "Điều chỉnh",
        _ => "Không xác định"
    };

    public static string FormatMonthYear(int month, int year)
        => $"Tháng {month:D2}/{year}";

    public static string ShortenText(string text, int maxLength)
    {
        if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
            return text;

        return text[..maxLength] + "…";
    }
}