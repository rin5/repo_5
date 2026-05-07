using Microsoft.Data.SqlClient;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.DataAccess;

public class RecurringTransactionRepository
{
    // ── Read ───────────────────────────────────────────────────────────

    public async Task<List<RecurringTransaction>> GetAllForUserAsync(int userId)
    {
        const string sql = """
            SELECT r.RecurringID, r.UserID, r.TransactionType,
                   r.AccountID, r.ToAccountID, r.CategoryID,
                   r.Amount, r.Currency, r.Note, r.Frequency,
                   r.StartDate, r.EndDate, r.NextRunDate, r.LastRunDate,
                   r.IsActive, r.CreatedAt,
                   ISNULL(a.AccountName,  ''),
                   ISNULL(ta.AccountName, ''),
                   ISNULL(c.CategoryName, '')
            FROM RecurringTransactions r
            LEFT JOIN Accounts    a  ON r.AccountID   = a.AccountID
            LEFT JOIN Accounts    ta ON r.ToAccountID = ta.AccountID
            LEFT JOIN Categories  c  ON r.CategoryID  = c.CategoryID
            WHERE r.UserID = @UserID
            ORDER BY r.CreatedAt DESC
            """;

        var list = new List<RecurringTransaction>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        await using var rdr = await cmd.ExecuteReaderAsync();

        while (await rdr.ReadAsync())
            list.Add(MapRow(rdr));

        return list;
    }

    public async Task<List<RecurringTransaction>> GetDueAsync(int userId, DateTime asOf)
    {
        const string sql = """
            SELECT r.RecurringID, r.UserID, r.TransactionType,
                   r.AccountID, r.ToAccountID, r.CategoryID,
                   r.Amount, r.Currency, r.Note, r.Frequency,
                   r.StartDate, r.EndDate, r.NextRunDate, r.LastRunDate,
                   r.IsActive, r.CreatedAt,
                   ISNULL(a.AccountName,  ''),
                   ISNULL(ta.AccountName, ''),
                   ISNULL(c.CategoryName, '')
            FROM RecurringTransactions r
            LEFT JOIN Accounts    a  ON r.AccountID   = a.AccountID
            LEFT JOIN Accounts    ta ON r.ToAccountID = ta.AccountID
            LEFT JOIN Categories  c  ON r.CategoryID  = c.CategoryID
            WHERE r.UserID     = @UserID
              AND r.IsActive   = 1
              AND r.NextRunDate <= @AsOf
              AND (r.EndDate IS NULL OR r.EndDate >= @AsOf)
            ORDER BY r.NextRunDate
            """;

        var list = new List<RecurringTransaction>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@AsOf",   asOf.Date);
        await using var rdr = await cmd.ExecuteReaderAsync();

        while (await rdr.ReadAsync())
            list.Add(MapRow(rdr));

        return list;
    }

    // ── Write ──────────────────────────────────────────────────────────

    public async Task<int> InsertAsync(RecurringTransaction r)
    {
        const string sql = """
            INSERT INTO RecurringTransactions
                (UserID, TransactionType, AccountID, ToAccountID, CategoryID,
                 Amount, Currency, Note, Frequency,
                 StartDate, EndDate, NextRunDate, IsActive)
            VALUES
                (@UserID, @TransactionType, @AccountID, @ToAccountID, @CategoryID,
                 @Amount, @Currency, @Note, @Frequency,
                 @StartDate, @EndDate, @NextRunDate, @IsActive);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        AddWriteParameters(cmd, r);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task UpdateAsync(RecurringTransaction r)
    {
        const string sql = """
            UPDATE RecurringTransactions
            SET TransactionType = @TransactionType,
                AccountID       = @AccountID,
                ToAccountID     = @ToAccountID,
                CategoryID      = @CategoryID,
                Amount          = @Amount,
                Currency        = @Currency,
                Note            = @Note,
                Frequency       = @Frequency,
                StartDate       = @StartDate,
                EndDate         = @EndDate,
                NextRunDate     = @NextRunDate,
                IsActive        = @IsActive
            WHERE RecurringID = @RecurringID
              AND UserID      = @UserID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        AddWriteParameters(cmd, r);
        cmd.Parameters.AddWithValue("@RecurringID", r.RecurringID);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task UpdateNextRunDateAsync(
        int recurringId, DateTime nextRunDate, DateTime lastRunDate)
    {
        const string sql = """
            UPDATE RecurringTransactions
            SET NextRunDate = @NextRunDate,
                LastRunDate = @LastRunDate
            WHERE RecurringID = @RecurringID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@RecurringID", recurringId);
        cmd.Parameters.AddWithValue("@NextRunDate", nextRunDate.Date);
        cmd.Parameters.AddWithValue("@LastRunDate", lastRunDate.Date);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task SetActiveAsync(int recurringId, int userId, bool isActive)
    {
        const string sql = """
            UPDATE RecurringTransactions
            SET IsActive = @IsActive
            WHERE RecurringID = @RecurringID AND UserID = @UserID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@RecurringID", recurringId);
        cmd.Parameters.AddWithValue("@UserID",      userId);
        cmd.Parameters.AddWithValue("@IsActive",    isActive);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(int recurringId, int userId)
    {
        const string sql = """
            DELETE FROM RecurringTransactions
            WHERE RecurringID = @RecurringID AND UserID = @UserID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@RecurringID", recurringId);
        cmd.Parameters.AddWithValue("@UserID",      userId);
        await cmd.ExecuteNonQueryAsync();
    }

    // ── Private helpers ────────────────────────────────────────────────

    private static void AddWriteParameters(SqlCommand cmd, RecurringTransaction r)
    {
        cmd.Parameters.AddWithValue("@UserID",          r.UserID);
        cmd.Parameters.AddWithValue("@TransactionType", r.TransactionType);
        cmd.Parameters.AddWithValue("@AccountID",       (object?)r.AccountID   ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ToAccountID",     (object?)r.ToAccountID ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@CategoryID",      (object?)r.CategoryID  ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Amount",          r.Amount);
        cmd.Parameters.AddWithValue("@Currency",        r.Currency);
        cmd.Parameters.AddWithValue("@Note",            (object?)r.Note        ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Frequency",       r.Frequency);
        cmd.Parameters.AddWithValue("@StartDate",       r.StartDate.Date);
        cmd.Parameters.AddWithValue("@EndDate",         (object?)r.EndDate?.Date ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@NextRunDate",     r.NextRunDate.Date);
        cmd.Parameters.AddWithValue("@IsActive",        r.IsActive);
    }

    private static RecurringTransaction MapRow(SqlDataReader rdr) => new()
    {
        RecurringID     = rdr.GetInt32(0),
        UserID          = rdr.GetInt32(1),
        TransactionType = rdr.GetByte(2),
        AccountID       = rdr.IsDBNull(3)  ? null : rdr.GetInt32(3),
        ToAccountID     = rdr.IsDBNull(4)  ? null : rdr.GetInt32(4),
        CategoryID      = rdr.IsDBNull(5)  ? null : rdr.GetInt32(5),
        Amount          = rdr.GetDecimal(6),
        Currency        = rdr.GetString(7),
        Note            = rdr.IsDBNull(8)  ? null : rdr.GetString(8),
        Frequency       = rdr.GetByte(9),
        StartDate       = rdr.GetDateTime(10),
        EndDate         = rdr.IsDBNull(11) ? null : rdr.GetDateTime(11),
        NextRunDate     = rdr.GetDateTime(12),
        LastRunDate     = rdr.IsDBNull(13) ? null : rdr.GetDateTime(13),
        IsActive        = rdr.GetBoolean(14),
        CreatedAt       = rdr.GetDateTime(15),
        AccountName     = rdr.GetString(16),
        ToAccountName   = rdr.GetString(17),
        CategoryName    = rdr.GetString(18)
    };
}
