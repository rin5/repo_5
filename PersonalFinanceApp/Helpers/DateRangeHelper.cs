namespace PersonalFinanceApp.Helpers;

public static class DateRangeHelper
{
    public static (DateTime Start, DateTime End) ResolvePeriod(string period, int year)
    {
        var today = DateTime.Today;
        return period switch
        {
            "Tháng này" => (new DateTime(today.Year, today.Month, 1), today),
            "3 tháng"   => (StartOfMonth(today.AddMonths(-2)), today),
            "6 tháng"   => (StartOfMonth(today.AddMonths(-5)), today),
            "Năm nay"   => (new DateTime(today.Year, 1, 1), today),
            _           => (new DateTime(year, 1, 1), new DateTime(year, 12, 31))
        };
    }

    private static DateTime StartOfMonth(DateTime d)
        => new DateTime(d.Year, d.Month, 1);
}
