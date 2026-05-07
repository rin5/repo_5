using Microsoft.ML;
using Microsoft.ML.Transforms.TimeSeries;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.DataAccess;

namespace PersonalFinanceApp.Services;

/// <summary>Dự báo chi tiêu tháng tiếp theo bằng Ensemble (SSA + Linear Regression + WMA).</summary>
public class MLForecastService
{
    private readonly ReportRepository _reportRepo = new();

    private sealed class ExpenseData  { public float Expense { get; set; } }
    private sealed class ExpenseForecast
    {
        [Microsoft.ML.Data.ColumnName("ForecastedExpense")]
        public float[] ForecastedExpense { get; set; } = [];
        [Microsoft.ML.Data.ColumnName("LowerBound")]
        public float[] LowerBound { get; set; } = [];
        [Microsoft.ML.Data.ColumnName("UpperBound")]
        public float[] UpperBound { get; set; } = [];
    }

    public record ForecastDetail(
        decimal Predicted,
        decimal LowerBound,
        decimal UpperBound,
        string  Method,
        string  Note,
        int     DataPoints,
        bool    IsReliable);

    // ── Main entry ────────────────────────────────────────────────────
    public async Task<ForecastDetail> ForecastDetailAsync()
    {
        var today = DateTime.Today;

        // Lấy 3 năm để có đủ dữ liệu huấn luyện
        var t1 = _reportRepo.GetMonthlyReportAsync(Session.UserID, today.Year - 2);
        var t2 = _reportRepo.GetMonthlyReportAsync(Session.UserID, today.Year - 1);
        var t3 = _reportRepo.GetMonthlyReportAsync(Session.UserID, today.Year);
        await Task.WhenAll(t1, t2, t3);

        var allMonths = (await t1).Concat(await t2).Concat(await t3)
            .OrderBy(m => m.Year).ThenBy(m => m.Month)
            .ToList();

        // Xây dựng chuỗi 36 tháng liên tiếp
        var rawSeries = new List<decimal>();
        for (int offset = 35; offset >= 0; offset--)
        {
            var d   = today.AddMonths(-offset);
            var row = allMonths.FirstOrDefault(m => m.Year == d.Year && m.Month == d.Month);
            rawSeries.Add(row?.TotalExpense ?? 0m);
        }

        // Cắt các tháng 0 đầu chuỗi (trước khi user bắt đầu dùng app)
        int firstActive = rawSeries.FindIndex(x => x > 0);
        var series = firstActive >= 0 ? rawSeries.Skip(firstActive).ToList() : rawSeries;

        int nonZero = series.Count(x => x > 0);

        if (nonZero < 3)
            return new ForecastDetail(0m, 0m, 0m, "Không đủ dữ liệu",
                "Cần ít nhất 3 tháng có chi tiêu để dự báo.", nonZero, false);

        // Loại bỏ outliers trước khi đưa vào model (thay bằng median)
        var cleaned = RemoveOutliers(series);

        return await Task.Run(() => BuildEnsemble(cleaned, nonZero));
    }

    /// <summary>Backward-compatible for existing callers.</summary>
    public async Task<(decimal Predicted, string Note)> ForecastNextMonthExpenseAsync()
    {
        var d = await ForecastDetailAsync();
        return (d.Predicted, d.Note);
    }

    // ── Outlier removal ───────────────────────────────────────────────
    private static List<decimal> RemoveOutliers(List<decimal> series)
    {
        var active = series.Where(x => x > 0).ToList();
        if (active.Count < 4) return series;

        decimal mean   = active.Average();
        decimal stdDev = (decimal)Math.Sqrt((double)active
            .Select(v => (v - mean) * (v - mean)).Average());

        decimal median = Median(active);
        decimal threshold = 2.5m * stdDev;

        return series.Select(v =>
            v > 0 && Math.Abs(v - mean) > threshold ? median : v
        ).ToList();
    }

    private static decimal Median(List<decimal> sorted)
    {
        var s = sorted.OrderBy(x => x).ToList();
        int n = s.Count;
        return n % 2 == 0 ? (s[n / 2 - 1] + s[n / 2]) / 2 : s[n / 2];
    }

    // ── Ensemble prediction ───────────────────────────────────────────
    private static ForecastDetail BuildEnsemble(List<decimal> series, int nonZeroCount)
    {
        // Chạy từng model và kết hợp có trọng số
        decimal ssaPred = 0, ssaLow = 0, ssaHigh = 0;
        bool    ssaOk   = false;
        string  ssaNote = string.Empty;

        decimal linPred = SimpleLinearForecast(series);
        decimal wmaPred = WeightedMovingAverage(series, windowSize: 4);

        if (series.Count >= 8 && nonZeroCount >= 6)
        {
            try
            {
                var (p, lo, hi, note) = RunSsa(series);
                ssaPred = p; ssaLow = lo; ssaHigh = hi;
                ssaNote = note;
                ssaOk   = p > 0;
            }
            catch { /* SSA failed — use simpler methods only */ }
        }

        decimal predicted, lower, upper;
        string  method, note2;

        if (ssaOk)
        {
            // Ensemble: 60% SSA + 25% Linear + 15% WMA
            predicted = 0.60m * ssaPred + 0.25m * linPred + 0.15m * wmaPred;
            predicted = Math.Max(0, predicted);

            // Confidence interval từ SSA, điều chỉnh theo ensemble
            decimal halfRange = (ssaHigh - ssaLow) / 2m * 1.1m;
            lower  = Math.Max(0, predicted - halfRange);
            upper  = predicted + halfRange;
            method = "Ensemble SSA + Hồi quy + WMA";
            note2  = $"SSA={ssaPred:#,##0}  Hồi quy={linPred:#,##0}  WMA={wmaPred:#,##0}  |  {ssaNote}";
        }
        else if (nonZeroCount >= 4)
        {
            // Ensemble: 60% Linear + 40% WMA
            predicted = 0.60m * linPred + 0.40m * wmaPred;
            predicted = Math.Max(0, predicted);

            decimal halfRange = predicted * 0.18m;  // ±18% dự phòng
            lower  = Math.Max(0, predicted - halfRange);
            upper  = predicted + halfRange;
            method = "Hồi quy tuyến tính + WMA";
            note2  = $"Hồi quy={linPred:#,##0}  WMA={wmaPred:#,##0}  (không đủ dữ liệu cho SSA)";
        }
        else
        {
            predicted = wmaPred;
            decimal halfRange = predicted * 0.25m;
            lower  = Math.Max(0, predicted - halfRange);
            upper  = predicted + halfRange;
            method = "Trung bình có trọng số (WMA)";
            note2  = $"WMA từ {nonZeroCount} tháng gần nhất (dữ liệu còn ít).";
        }

        bool reliable = ssaOk && nonZeroCount >= 10;
        return new ForecastDetail(predicted, lower, upper, method, note2, nonZeroCount, reliable);
    }

    // ── SSA (Singular Spectrum Analysis) ─────────────────────────────
    private static (decimal Pred, decimal Low, decimal High, string Note) RunSsa(List<decimal> series)
    {
        var mlContext = new MLContext(seed: 42);

        // Impute zeros với median để không bóp méo SSA
        decimal nonZeroMedian = Median(series.Where(x => x > 0).ToList());
        var imputed  = series.Select(v => v > 0 ? v : nonZeroMedian).ToList();
        var data     = imputed.Select(v => new ExpenseData { Expense = (float)v }).ToList();
        var dataView = mlContext.Data.LoadFromEnumerable(data);

        int seriesLen  = data.Count;
        // SSA constraint: 2 <= windowSize < seriesLen/2
        // Dùng seriesLen/3 cho SSA tốt hơn với tài chính (chu kỳ quý)
        int windowSize = Math.Max(2, Math.Min(seriesLen / 3, seriesLen / 2 - 1));

        var pipeline = mlContext.Forecasting.ForecastBySsa(
            outputColumnName:           "ForecastedExpense",
            inputColumnName:            nameof(ExpenseData.Expense),
            windowSize:                 windowSize,
            seriesLength:               seriesLen,
            trainSize:                  seriesLen,
            horizon:                    1,
            confidenceLowerBoundColumn: "LowerBound",
            confidenceUpperBoundColumn: "UpperBound",
            confidenceLevel:            0.95f);

        var model   = pipeline.Fit(dataView);
        var engine  = model.CreateTimeSeriesEngine<ExpenseData, ExpenseForecast>(mlContext);
        var result  = engine.Predict();

        float raw   = result.ForecastedExpense.Length > 0 ? result.ForecastedExpense[0] : 0f;
        float lower = result.LowerBound.Length > 0       ? result.LowerBound[0]         : raw * 0.8f;
        float upper = result.UpperBound.Length > 0       ? result.UpperBound[0]         : raw * 1.2f;

        decimal pred = (decimal)Math.Max(0f, raw);
        decimal lo   = (decimal)Math.Max(0f, lower);
        decimal hi   = (decimal)Math.Max(0f, upper);
        string  note = $"SSA từ {seriesLen} tháng (windowSize={windowSize}, 95% CI)";

        return (pred, lo, hi, note);
    }

    // ── Weighted Moving Average ───────────────────────────────────────
    private static decimal WeightedMovingAverage(List<decimal> series, int windowSize)
    {
        var window = series.TakeLast(windowSize * 2)
                           .Where(x => x > 0)
                           .TakeLast(windowSize)
                           .ToList();

        if (window.Count == 0) return 0m;

        decimal weightSum   = 0, valueSum = 0;
        for (int i = 0; i < window.Count; i++)
        {
            decimal w  = i + 1;    // trọng số tăng dần (tháng gần nhất = cao nhất)
            valueSum  += window[i] * w;
            weightSum += w;
        }
        return weightSum > 0 ? valueSum / weightSum : 0m;
    }

    // ── Simple linear regression forecast ─────────────────────────────
    private static decimal SimpleLinearForecast(List<decimal> series)
    {
        var pts = series
            .Select((v, i) => (x: (double)i, y: (double)v))
            .Where(p => p.y > 0)
            .ToList();

        if (pts.Count < 2)
            return series.Where(x => x > 0).DefaultIfEmpty(0m).Average();

        double n    = pts.Count;
        double xBar = pts.Average(p => p.x);
        double yBar = pts.Average(p => p.y);
        double sxy  = pts.Sum(p => (p.x - xBar) * (p.y - yBar));
        double sxx  = pts.Sum(p => (p.x - xBar) * (p.x - xBar));

        if (Math.Abs(sxx) < 1e-10) return (decimal)yBar;

        double slope     = sxy / sxx;
        double intercept = yBar - slope * xBar;
        double nextX     = series.Count;

        // Giới hạn slope: không cho phép dự báo tăng/giảm quá 30%/tháng
        decimal yBarDec = (decimal)yBar;
        double  maxStep = (double)yBarDec * 0.30;
        slope = Math.Clamp(slope, -maxStep / (nextX - xBar + 1), maxStep / (nextX - xBar + 1));

        double predicted = intercept + slope * nextX;
        return (decimal)Math.Max(0, predicted);
    }
}
