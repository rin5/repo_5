using Microsoft.Data.SqlClient;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.DataAccess;

public class DashboardRepository
{
    public async Task<DashboardSummary> GetSummaryAsync(int userId)
    {
        const string sql = """
            SELECT UserID, TotalIncome, TotalExpense, CurrentBalance
            FROM VW_DashboardSummary
            WHERE UserID = @UserID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        await using var rdr = await cmd.ExecuteReaderAsync();

        if (await rdr.ReadAsync())
        {
            return new DashboardSummary
            {
                UserID = rdr.GetInt32(0),
                TotalIncome = rdr.GetDecimal(1),
                TotalExpense = rdr.GetDecimal(2),
                CurrentBalance = rdr.GetDecimal(3)
            };
        }

        return new DashboardSummary { UserID = userId };
    }

    public async Task<NetWorthSummary> GetNetWorthAsync(int userId)
    {
        const string sql = """
            SELECT
                ISNULL(SUM(CASE WHEN at.IsAsset = 1 THEN a.Balance ELSE 0 END), 0) AS Assets,
                ISNULL(SUM(CASE WHEN at.IsAsset = 0 THEN a.Balance ELSE 0 END), 0) AS Liabilities
            FROM Accounts a
            JOIN AccountTypes at ON a.AccountTypeID = at.AccountTypeID
            WHERE a.UserID = @UserID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        await using var rdr = await cmd.ExecuteReaderAsync();

        if (await rdr.ReadAsync())
        {
            return new NetWorthSummary
            {
                Assets = rdr.GetDecimal(0),
                Liabilities = rdr.GetDecimal(1)
            };
        }

        return new NetWorthSummary();
    }
}