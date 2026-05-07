using PersonalFinanceApp.Core;
using PersonalFinanceApp.DataAccess;
using PersonalFinanceApp.DTOs;

namespace PersonalFinanceApp.Services;

public class InsightService
{
    private readonly ReportRepository       _reportRepo   = new();
    private readonly DashboardRepository    _dashRepo     = new();
    private readonly AccountRepository      _accountRepo  = new();
    private readonly NetWorthSnapshotRepository _snapRepo = new();

    // ── Financial Health Score ─────────────────────────────────────────

    public async Task<HealthScoreResult> GetHealthScoreAsync()
    {
        var today = DateTime.Today;
        var suggestions = new List<string>();

        var last6   = await _reportRepo.GetLastNMonthsAsync(Session.UserID, 6);
        var current = last6.FirstOrDefault(m =>
            m.Month == today.Month && m.Year == today.Year);

        // No transaction data at all → return neutral "no data" result
        if (!last6.Any(m => m.TotalIncome > 0 || m.TotalExpense > 0))
            return new HealthScoreResult
            {
                Score        = 0,
                Grade        = "—",
                GradeLabel   = "Chưa có dữ liệu",
                Suggestions  = ["Bắt đầu ghi chép thu chi để đánh giá sức khỏe tài chính."]
            };

        // ── Component 1: Savings ratio (0–40 pts) ──
        decimal savingsRatio = 0m;
        if (current is { TotalIncome: > 0 })
            savingsRatio = Math.Max(0, (current.TotalIncome - current.TotalExpense) / current.TotalIncome);

        int savingsPoints = savingsRatio switch
        {
            >= 0.30m => 40,
            >= 0.20m => 30,
            >= 0.10m => 20,
            > 0      => 10,
            _        => 0
        };

        if (savingsPoints < 20)
            suggestions.Add("Tăng tỷ lệ tiết kiệm lên ít nhất 20% thu nhập mỗi tháng.");

        // ── Component 2: Budget discipline (0–20 pts) ──
        int violations  = await _reportRepo.GetBudgetViolationsAsync(Session.UserID, 6);
        int budgetPoints = violations switch
        {
            0    => 20,
            1    => 14,
            2    => 8,
            3    => 3,
            _    => 0
        };

        if (violations > 1)
            suggestions.Add($"Đã vượt ngân sách {violations} tháng trong 6 tháng qua. Hãy xem lại chi tiêu.");

        // ── Component 3: Expense stability (0–20 pts) ──
        // last6 already fetched above — no second DB call needed.
        decimal volatility   = 0m;
        int     stabilityPoints = 20;

        if (last6.Count >= 3)
        {
            var expenses  = last6.Select(m => (double)m.TotalExpense).ToList();
            double mean   = expenses.Average();
            if (mean > 0)
            {
                double stddev = Math.Sqrt(expenses.Select(e => Math.Pow(e - mean, 2)).Average());
                volatility    = (decimal)(stddev / mean);
                stabilityPoints = volatility switch
                {
                    <= 0.15m => 20,
                    <= 0.30m => 14,
                    <= 0.50m => 8,
                    _        => 0
                };
            }
        }

        if (stabilityPoints < 14)
            suggestions.Add("Chi tiêu của bạn không ổn định. Hãy lập kế hoạch chi tiêu hàng tháng.");

        // ── Component 4: Debt ratio (0–20 pts) ──
        var netWorth = await _dashRepo.GetNetWorthAsync(Session.UserID);
        decimal total     = netWorth.Assets + netWorth.Liabilities;
        decimal debtRatio = total > 0 ? netWorth.Liabilities / total : 0m;

        int debtPoints = debtRatio switch
        {
            <= 0.10m => 20,
            <= 0.20m => 14,
            <= 0.40m => 8,
            _        => 0
        };

        if (debtPoints < 14)
            suggestions.Add($"Tỷ lệ nợ {debtRatio:P0} khá cao. Ưu tiên trả nợ trước khi chi tiêu không cần thiết.");

        int score = savingsPoints + budgetPoints + stabilityPoints + debtPoints;

        string grade = score switch
        {
            >= 85 => "A",
            >= 70 => "B",
            >= 55 => "C",
            >= 40 => "D",
            _     => "F"
        };

        string gradeLabel = grade switch
        {
            "A" => "Xuất sắc",
            "B" => "Tốt",
            "C" => "Trung bình",
            "D" => "Cần cải thiện",
            _   => "Kém"
        };

        if (suggestions.Count == 0)
            suggestions.Add("Tuyệt vời! Tài chính của bạn đang rất tốt. Tiếp tục duy trì nhé.");

        return new HealthScoreResult
        {
            Score             = score,
            Grade             = grade,
            GradeLabel        = gradeLabel,
            SavingsRatio      = savingsRatio,
            BudgetViolations  = violations,
            ExpenseVolatility = volatility,
            DebtRatio         = debtRatio,
            SavingsPoints     = savingsPoints,
            BudgetPoints      = budgetPoints,
            StabilityPoints   = stabilityPoints,
            DebtPoints        = debtPoints,
            Suggestions       = suggestions
        };
    }

    // ── Cash Flow Forecast ─────────────────────────────────────────────

    public async Task<ForecastResult> GetForecastAsync()
    {
        var today = DateTime.Today;

        // Current total balance across all accounts
        var accounts      = await _accountRepo.GetAllByUserAsync(Session.UserID);
        decimal balance   = accounts.Sum(a => a.Balance);

        // Average daily expense over last 30 days
        var dowData       = await _reportRepo.GetExpenseByDayOfWeekAsync(
            Session.UserID, today.AddDays(-29), today);
        decimal total30   = dowData.Values.Sum();
        decimal avgDaily  = total30 / 30m;

        if (avgDaily <= 0)
            return new ForecastResult
            {
                CurrentBalance  = balance,
                AvgDailyExpense = 0,
                EstimatedDaysLeft = -1,
                DepletionDate   = null,
                Summary         = "Không đủ dữ liệu chi tiêu để dự báo."
            };

        // Cap at 36 500 days (~100 years) to prevent DateTime.AddDays overflow
        // when balance is very large relative to daily spend.
        decimal rawDays  = Math.Floor(balance / avgDaily);
        bool    veryLong = rawDays > 36_500m;
        int     daysLeft = veryLong ? 36_500 : (int)rawDays;

        DateTime? depletion = daysLeft >= 0 ? today.AddDays(daysLeft) : null;

        string summary = veryLong
            ? "Số dư đủ dùng trong nhiều năm tới."
            : daysLeft switch
            {
                < 0  => "Số dư hiện tại đang âm.",
                < 7  => $"⚠️ Cảnh báo: Số dư chỉ còn đủ dùng trong {daysLeft} ngày.",
                < 30 => $"Số dư đủ dùng khoảng {daysLeft} ngày (đến {depletion:dd/MM/yyyy}).",
                < 90 => $"Số dư đủ dùng khoảng {daysLeft} ngày (~{daysLeft / 30} tháng).",
                _    => $"Số dư đủ dùng hơn {daysLeft / 30} tháng nữa."
            };

        return new ForecastResult
        {
            CurrentBalance    = balance,
            AvgDailyExpense   = avgDaily,
            EstimatedDaysLeft = daysLeft,
            DepletionDate     = depletion,
            Summary           = summary
        };
    }

    // ── Net Worth Timeline ─────────────────────────────────────────────

    public async Task CaptureMonthlySnapshotAsync()
    {
        var today = DateTime.Today;
        var nw    = await _dashRepo.GetNetWorthAsync(Session.UserID);
        await _snapRepo.UpsertAsync(
            Session.UserID, today.Month, today.Year,
            nw.Assets, nw.Liabilities);
    }

    public async Task<List<NetWorthPoint>> GetNetWorthTimelineAsync(int months = 12)
    {
        var snapshots = await _snapRepo.GetTimelineAsync(Session.UserID, months);
        if (snapshots.Count >= 2) return snapshots;

        // Not enough snapshots yet — reconstruct from transaction history
        return await BuildHistoricalNetWorthAsync(months);
    }

    private async Task<List<NetWorthPoint>> BuildHistoricalNetWorthAsync(int months)
    {
        var today = DateTime.Today;
        var nw = await _dashRepo.GetNetWorthAsync(Session.UserID);
        decimal currentNetWorth = nw.NetWorth;

        var monthlyData = await _reportRepo.GetLastNMonthsAsync(Session.UserID, months);
        if (monthlyData.Count == 0)
            return [new NetWorthPoint { Month = today.Month, Year = today.Year, NetWorth = currentNetWorth }];

        var result = new List<NetWorthPoint>();
        decimal runningNW = currentNetWorth;

        // Anchor: current month's net worth
        result.Add(new NetWorthPoint { Month = today.Month, Year = today.Year, NetWorth = runningNW });

        // Walk backwards through history: reverse income/expense to get prior balances
        var past = monthlyData
            .Where(m => !(m.Year == today.Year && m.Month == today.Month))
            .OrderByDescending(m => m.Year).ThenByDescending(m => m.Month)
            .ToList();

        foreach (var m in past)
        {
            runningNW = runningNW - m.TotalIncome + m.TotalExpense;
            result.Add(new NetWorthPoint { Month = m.Month, Year = m.Year, NetWorth = runningNW });
        }

        result.Reverse(); // oldest first for charting
        return result;
    }
}

