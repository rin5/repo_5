using PersonalFinanceApp.Core;
using PersonalFinanceApp.DataAccess;
using PersonalFinanceApp.DTOs;

namespace PersonalFinanceApp.Services;

// ── Forecast orchestrator ──────────────────────────────────────────────

public class ForecastService
{
    private readonly NetWorthSnapshotRepository _snapRepo = new();
    private readonly IForecastStrategy          _strategy;

    public ForecastService() : this(new LinearRegressionForecastStrategy()) { }

    public ForecastService(IForecastStrategy strategy)
        => _strategy = strategy;

    public async Task<NetWorthForecastResult> GetNetWorthForecastAsync(int forecastMonths = 3)
    {
        forecastMonths = Math.Clamp(forecastMonths, 1, 6);

        var history = await _snapRepo.GetTimelineAsync(Session.UserID, months: 12);

        if (history.Count < 3)
        {
            AppLogger.Info("ForecastService: insufficient history — " +
                           $"{history.Count} point(s), need at least 3");
            return new NetWorthForecastResult
            {
                HasForecast    = false,
                HistoryUsed    = history.Count,
                ForecastMonths = 0,
                Message        = "Cần ít nhất 3 tháng dữ liệu để dự báo xu hướng."
            };
        }

        var forecastPoints = _strategy.Forecast(history, forecastMonths);

        AppLogger.Info($"ForecastService: generated {forecastPoints.Count} forecast point(s) " +
                       $"from {history.Count} historical months");

        var pointList = forecastPoints as List<NetWorthPoint> ?? forecastPoints.ToList();

        return new NetWorthForecastResult
        {
            HasForecast    = pointList.Count > 0,
            HistoryUsed    = history.Count,
            ForecastMonths = pointList.Count,
            ForecastPoints = pointList,
            Message        = string.Empty
        };
    }
}

// ── OLS linear regression strategy ────────────────────────────────────

public sealed class LinearRegressionForecastStrategy : IForecastStrategy
{
    public IReadOnlyList<NetWorthPoint> Forecast(
        IReadOnlyList<NetWorthPoint> history, int months)
    {
        if (history.Count < 3) return [];

        int n = history.Count;
        double sumX  = 0, sumY  = 0;
        double sumXY = 0, sumX2 = 0;

        for (int i = 0; i < n; i++)
        {
            double x = i;
            double y = (double)history[i].NetWorth;
            sumX  += x;
            sumY  += y;
            sumXY += x * y;
            sumX2 += x * x;
        }

        double denom = n * sumX2 - sumX * sumX;

        // Degenerate case: all X are identical (shouldn't happen with sequential months)
        if (Math.Abs(denom) < 1e-10)
            return [];

        double slope     = (n * sumXY - sumX * sumY) / denom;
        double intercept = (sumY - slope * sumX) / n;

        var last   = history[^1];
        var result = new List<NetWorthPoint>(months);

        for (int i = 1; i <= months; i++)
        {
            double projected = intercept + slope * (n - 1 + i);
            var date = new DateTime(last.Year, last.Month, 1).AddMonths(i);

            result.Add(new NetWorthPoint
            {
                Month    = date.Month,
                Year     = date.Year,
                NetWorth = Math.Round((decimal)projected, 0)
            });
        }

        return result;
    }
}
