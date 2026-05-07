using Microsoft.Data.SqlClient;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.DTOs;

namespace PersonalFinanceApp.DataAccess;

public class NetWorthSnapshotRepository
{
    public async Task<List<NetWorthPoint>> GetTimelineAsync(int userId, int months = 12)
    {
        const string sql = """
            SELECT TOP (@Months) SnapshotMonth, SnapshotYear, NetWorth
            FROM NetWorthSnapshots
            WHERE UserID = @UserID
            ORDER BY SnapshotYear DESC, SnapshotMonth DESC
            """;

        var list = new List<NetWorthPoint>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@Months", months);
        await using var rdr = await cmd.ExecuteReaderAsync();

        while (await rdr.ReadAsync())
            list.Add(new NetWorthPoint
            {
                Month    = Convert.ToInt32(rdr[0]),
                Year     = Convert.ToInt32(rdr[1]),
                NetWorth = rdr.GetDecimal(2)
            });

        // Return chronological order (oldest first) for charting
        list.Reverse();
        return list;
    }

    public async Task<bool> ExistsAsync(int userId, int month, int year)
    {
        const string sql = """
            SELECT COUNT(1) FROM NetWorthSnapshots
            WHERE UserID = @UserID AND SnapshotMonth = @Month AND SnapshotYear = @Year
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@Month",  month);
        cmd.Parameters.AddWithValue("@Year",   year);
        return (int)(await cmd.ExecuteScalarAsync() ?? 0) > 0;
    }

    public async Task UpsertAsync(int userId, int month, int year,
        decimal totalAssets, decimal totalLiabilities)
    {
        const string sql = """
            MERGE NetWorthSnapshots AS target
            USING (SELECT @UserID AS UserID, @Month AS Month, @Year AS Year) AS src
                ON target.UserID = src.UserID
                AND target.SnapshotMonth = src.Month
                AND target.SnapshotYear  = src.Year
            WHEN MATCHED THEN
                UPDATE SET TotalAssets      = @Assets,
                           TotalLiabilities = @Liabilities,
                           CapturedAt       = GETDATE()
            WHEN NOT MATCHED THEN
                INSERT (UserID, SnapshotMonth, SnapshotYear, TotalAssets, TotalLiabilities)
                VALUES (@UserID, @Month, @Year, @Assets, @Liabilities);
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID",      userId);
        cmd.Parameters.AddWithValue("@Month",        month);
        cmd.Parameters.AddWithValue("@Year",         year);
        cmd.Parameters.AddWithValue("@Assets",       totalAssets);
        cmd.Parameters.AddWithValue("@Liabilities",  totalLiabilities);
        await cmd.ExecuteNonQueryAsync();
    }
}
