using PersonalFinanceApp.DTOs;

namespace PersonalFinanceApp.Services;

public interface IForecastStrategy
{
    IReadOnlyList<NetWorthPoint> Forecast(
        IReadOnlyList<NetWorthPoint> history, int months);
}
