using Microsoft.Data.SqlClient;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.DataAccess;

public class CategorizationRuleRepository
{
    public async Task<List<CategorizationRule>> GetActiveRulesAsync(int userId)
    {
        const string sql = """
            SELECT RuleID, UserID, Keyword, CategoryID, Priority
            FROM CategorizationRules
            WHERE IsActive = 1
              AND (UserID IS NULL OR UserID = @UserID)
            ORDER BY
                CASE WHEN UserID IS NOT NULL THEN 0 ELSE 1 END,  -- user rules first
                Priority DESC
            """;

        var list = new List<CategorizationRule>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        await using var rdr = await cmd.ExecuteReaderAsync();

        while (await rdr.ReadAsync())
            list.Add(new CategorizationRule
            {
                RuleID     = rdr.GetInt32(0),
                UserID     = rdr.IsDBNull(1) ? null : rdr.GetInt32(1),
                Keyword    = rdr.GetString(2),
                CategoryID = rdr.GetInt32(3),
                Priority   = rdr.GetInt32(4),
                IsActive   = true
            });

        return list;
    }

    public async Task<int> InsertAsync(CategorizationRule r)
    {
        const string sql = """
            INSERT INTO CategorizationRules (UserID, Keyword, CategoryID, Priority, IsActive)
            VALUES (@UserID, @Keyword, @CategoryID, @Priority, 1);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID",     (object?)r.UserID ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Keyword",    r.Keyword);
        cmd.Parameters.AddWithValue("@CategoryID", r.CategoryID);
        cmd.Parameters.AddWithValue("@Priority",   r.Priority);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task UpdateAsync(int ruleId, int userId, string keyword, int categoryId, int priority)
    {
        // Users can only update their own rules, not system rules
        const string sql = """
            UPDATE CategorizationRules
            SET Keyword = @Keyword, CategoryID = @CategoryID, Priority = @Priority
            WHERE RuleID = @RuleID AND UserID = @UserID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Keyword",    keyword);
        cmd.Parameters.AddWithValue("@CategoryID", categoryId);
        cmd.Parameters.AddWithValue("@Priority",   priority);
        cmd.Parameters.AddWithValue("@RuleID",     ruleId);
        cmd.Parameters.AddWithValue("@UserID",     userId);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(int ruleId, int userId)
    {
        // Users can only delete their own rules (UserID = userId), not system rules
        const string sql = """
            DELETE FROM CategorizationRules
            WHERE RuleID = @RuleID AND UserID = @UserID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@RuleID",  ruleId);
        cmd.Parameters.AddWithValue("@UserID",  userId);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<List<(int RuleID, string Keyword, int CategoryID, string CategoryName, int Priority, bool IsSystem)>>
        GetUserRulesWithCategoryAsync(int userId)
    {
        const string sql = """
            SELECT r.RuleID, r.Keyword, r.CategoryID,
                   ISNULL(c.CategoryName, N'Không xác định'),
                   r.Priority,
                   CASE WHEN r.UserID IS NULL THEN 1 ELSE 0 END
            FROM CategorizationRules r
            LEFT JOIN Categories c ON r.CategoryID = c.CategoryID
            WHERE (r.UserID = @UserID OR r.UserID IS NULL) AND r.IsActive = 1
            ORDER BY
                CASE WHEN r.UserID IS NOT NULL THEN 0 ELSE 1 END,
                r.Priority DESC, r.RuleID
            """;

        var list = new List<(int, string, int, string, int, bool)>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        await using var rdr = await cmd.ExecuteReaderAsync();

        while (await rdr.ReadAsync())
            list.Add((rdr.GetInt32(0), rdr.GetString(1),
                      rdr.GetInt32(2), rdr.GetString(3), rdr.GetInt32(4),
                      rdr.GetInt32(5) == 1));

        return list;
    }
}
