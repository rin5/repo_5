using Microsoft.Data.SqlClient;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.DTOs;

namespace PersonalFinanceApp.DataAccess;

public class ReportRepository
{
    public async Task<List<CategoryReportDto>> GetCategoryReportAsync(
        int userId, DateTime startDate, DateTime endDate)
    {
        const string sql = """
            SELECT c.CategoryID,
                   c.CategoryName,
                   COUNT(t.TransactionID)        AS TxCount,
                   ISNULL(SUM(t.Amount), 0)      AS Total,
                   CASE
                       WHEN SUM(SUM(t.Amount)) OVER() = 0 THEN 0
                       ELSE ROUND(SUM(t.Amount) * 100.0
                            / SUM(SUM(t.Amount)) OVER(), 2)
                   END AS Percentage
            FROM Transactions t
            JOIN Categories c ON t.CategoryID = c.CategoryID
            WHERE t.UserID          = @UserID
              AND t.TransactionType = 2
              AND t.TransactionDate BETWEEN @StartDate AND @EndDate
            GROUP BY c.CategoryID, c.CategoryName
            ORDER BY Total DESC
            """;

        var list = new List<CategoryReportDto>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
        cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
        await using var rdr = await cmd.ExecuteReaderAsync();

        while (await rdr.ReadAsync())
        {
            list.Add(new CategoryReportDto
            {
                CategoryID = rdr.GetInt32(0),
                CategoryName = rdr.GetString(1),
                Count = rdr.GetInt32(2),
                Total = rdr.GetDecimal(3),
                Percentage = rdr.GetDecimal(4)
            });
        }

        return list;
    }

    public async Task<List<MonthlyReportDto>> GetMonthlyReportAsync(int userId, int year)
    {
        const string sql = """
            SELECT TxYear, TxMonth,
                   ISNULL(SUM(CASE WHEN TransactionType = 1 THEN Amount ELSE 0 END), 0) AS Income,
                   ISNULL(SUM(CASE WHEN TransactionType = 2 THEN Amount ELSE 0 END), 0) AS Expense
            FROM Transactions
            WHERE UserID = @UserID AND TxYear = @Year
            GROUP BY TxYear, TxMonth
            ORDER BY TxMonth
            """;

        var list = new List<MonthlyReportDto>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@Year", year);
        await using var rdr = await cmd.ExecuteReaderAsync();

        while (await rdr.ReadAsync())
        {
            list.Add(new MonthlyReportDto
            {
                Year = rdr.GetInt16(0),
                Month = rdr.GetByte(1),
                TotalIncome = rdr.GetDecimal(2),
                TotalExpense = rdr.GetDecimal(3)
            });
        }

        return list;
    }

    // ── Analytics queries for InsightService ──────────────────────────

    public async Task<List<MonthlyReportDto>> GetLastNMonthsAsync(int userId, int months)
    {
        // Build a start date N months ago (first day of that month)
        var start = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
                        .AddMonths(-months + 1);

        const string sql = """
            SELECT TxYear, TxMonth,
                   ISNULL(SUM(CASE WHEN TransactionType = 1 THEN Amount ELSE 0 END), 0) AS Income,
                   ISNULL(SUM(CASE WHEN TransactionType = 2 THEN Amount ELSE 0 END), 0) AS Expense
            FROM Transactions
            WHERE UserID = @UserID
              AND TransactionDate >= @StartDate
            GROUP BY TxYear, TxMonth
            ORDER BY TxYear, TxMonth
            """;

        var list = new List<MonthlyReportDto>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID",    userId);
        cmd.Parameters.AddWithValue("@StartDate", start);
        await using var rdr = await cmd.ExecuteReaderAsync();

        while (await rdr.ReadAsync())
            list.Add(new MonthlyReportDto
            {
                Year         = rdr.GetInt16(0),
                Month        = rdr.GetByte(1),
                TotalIncome  = rdr.GetDecimal(2),
                TotalExpense = rdr.GetDecimal(3)
            });

        return list;
    }

    public async Task<Dictionary<int, decimal>> GetExpenseByDayOfWeekAsync(
        int userId, DateTime from, DateTime to)
    {
        const string sql = """
            SELECT DATEPART(weekday, TransactionDate) - 1 AS DayIndex,
                   ISNULL(SUM(Amount), 0)                 AS Total
            FROM Transactions
            WHERE UserID          = @UserID
              AND TransactionType = 2
              AND TransactionDate BETWEEN @From AND @To
            GROUP BY DATEPART(weekday, TransactionDate)
            ORDER BY DayIndex
            """;

        var dict = new Dictionary<int, decimal>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@From",   from.Date);
        cmd.Parameters.AddWithValue("@To",     to.Date);
        await using var rdr = await cmd.ExecuteReaderAsync();

        while (await rdr.ReadAsync())
            dict[rdr.GetInt32(0)] = rdr.GetDecimal(1);

        return dict;
    }

    /// <summary>Top expense category for a given month/year.</summary>
    public async Task<(string CategoryName, decimal Amount, decimal Percentage)>
        GetTopExpenseCategoryAsync(int userId, int month, int year)
    {
        const string sql = """
            SELECT TOP 1
                   ISNULL(c.CategoryName, N'Không danh mục'),
                   ISNULL(SUM(t.Amount), 0) AS Total,
                   CASE
                       WHEN SUM(SUM(t.Amount)) OVER() = 0 THEN 0
                       ELSE ROUND(SUM(t.Amount) * 100.0 / SUM(SUM(t.Amount)) OVER(), 1)
                   END AS Pct
            FROM Transactions t
            LEFT JOIN Categories c ON t.CategoryID = c.CategoryID
            WHERE t.UserID          = @UserID
              AND t.TransactionType = 2
              AND t.TxMonth         = @Month
              AND t.TxYear          = @Year
            GROUP BY c.CategoryName
            ORDER BY Total DESC
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@Month",  month);
        cmd.Parameters.AddWithValue("@Year",   year);
        await using var rdr = await cmd.ExecuteReaderAsync();

        if (await rdr.ReadAsync())
            return (rdr.GetString(0), rdr.GetDecimal(1), rdr.GetDecimal(2));

        return (string.Empty, 0, 0);
    }
    public async Task<int> GetBudgetViolationsAsync(int userId, int months)
    {
        const string sql = """
            SELECT COUNT(*)
            FROM VW_BudgetAlert
            WHERE UserID     = @UserID
              AND IsOverBudget = 1
              AND (Year * 12 + Month) >= (@CurrentYear * 12 + @CurrentMonth - @Months + 1)
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID",       userId);
        cmd.Parameters.AddWithValue("@CurrentYear",  DateTime.Today.Year);
        cmd.Parameters.AddWithValue("@CurrentMonth", DateTime.Today.Month);
        cmd.Parameters.AddWithValue("@Months",       months);
        return (int)(await cmd.ExecuteScalarAsync() ?? 0);
    }

    /// <summary>Count transactions in a given month.</summary>
    public async Task<int> GetTransactionCountAsync(int userId, int month, int year)
    {
        const string sql = """
            SELECT COUNT(1) FROM Transactions
            WHERE UserID = @UserID AND TxMonth = @Month AND TxYear = @Year
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@Month",  month);
        cmd.Parameters.AddWithValue("@Year",   year);
        return (int)(await cmd.ExecuteScalarAsync() ?? 0);
    }

    public async Task<List<TrendDto>> GetTrendDataAsync(
        int userId, DateTime startDate, DateTime endDate)
    {
        const string sql = """
            SELECT FORMAT(TransactionDate, 'MM/yyyy')   AS PeriodLabel,
                   ISNULL(SUM(CASE WHEN TransactionType = 1 THEN Amount ELSE 0 END), 0) AS Income,
                   ISNULL(SUM(CASE WHEN TransactionType = 2 THEN Amount ELSE 0 END), 0) AS Expense
            FROM Transactions
            WHERE UserID = @UserID
              AND TransactionDate BETWEEN @StartDate AND @EndDate
            GROUP BY FORMAT(TransactionDate, 'MM/yyyy'),
                     TxYear, TxMonth
            ORDER BY TxYear, TxMonth
            """;

        var list = new List<TrendDto>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
        cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
        await using var rdr = await cmd.ExecuteReaderAsync();

        while (await rdr.ReadAsync())
        {
            list.Add(new TrendDto
            {
                PeriodLabel = rdr.GetString(0),
                Income = rdr.GetDecimal(1),
                Expense = rdr.GetDecimal(2)
            });
        }

        return list;
    }

    public async Task<List<TransactionReportDto>> GetDetailedTransactionsAsync(
        int userId, DateTime startDate, DateTime endDate)
    {
        const string sql = """
            SELECT t.TransactionDate,
                   t.TransactionType,
                   ISNULL(c.CategoryName, N'') AS CategoryName,
                   ISNULL(a.AccountName,  N'') AS AccountName,
                   t.Amount,
                   ISNULL(t.Note, N'')         AS Note
            FROM Transactions t
            LEFT JOIN Categories c ON t.CategoryID = c.CategoryID
            LEFT JOIN Accounts   a ON t.AccountID  = a.AccountID
            WHERE t.UserID = @UserID
              AND t.TransactionDate BETWEEN @StartDate AND @EndDate
              AND t.TransactionType IN (1, 2)
            ORDER BY t.TransactionDate DESC, t.TransactionID DESC
            """;

        var list = new List<TransactionReportDto>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID",    userId);
        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
        cmd.Parameters.AddWithValue("@EndDate",   endDate.Date);
        await using var rdr = await cmd.ExecuteReaderAsync();

        while (await rdr.ReadAsync())
        {
            list.Add(new TransactionReportDto
            {
                TransactionDate = rdr.GetDateTime(0),
                TransactionType = Convert.ToInt32(rdr[1]),
                CategoryName    = rdr.GetString(2),
                AccountName     = rdr.GetString(3),
                Amount          = rdr.GetDecimal(4),
                Note            = rdr.GetString(5)
            });
        }

        return list;
    }

    public async Task<int> GetTransactionCountInRangeAsync(
        int userId, DateTime startDate, DateTime endDate)
    {
        const string sql = """
            SELECT COUNT(1) FROM Transactions
            WHERE UserID = @UserID
              AND TransactionDate BETWEEN @StartDate AND @EndDate
              AND TransactionType IN (1, 2)
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID",    userId);
        cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
        cmd.Parameters.AddWithValue("@EndDate",   endDate.Date);
        return (int)(await cmd.ExecuteScalarAsync() ?? 0);
    }
}