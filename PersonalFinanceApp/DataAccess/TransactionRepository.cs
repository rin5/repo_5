using System.Text;
using Microsoft.Data.SqlClient;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.DTOs;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.DataAccess;

public class TransactionRepository
{
    public async Task<PagedResult<Transaction>> GetPagedAsync(TransactionFilterDto filter)
    {
        var where = BuildWhereClause(filter, out var parameters);
        var offset = (filter.Page - 1) * filter.PageSize;

        var countSql = $"""
            SELECT COUNT(1)
            FROM Transactions t
            LEFT JOIN Categories c ON t.CategoryID = c.CategoryID
            LEFT JOIN Accounts   a ON t.AccountID  = a.AccountID
            {where}
            """;

        var dataSql = $"""
            SELECT t.TransactionID, t.UserID, t.TransactionType, t.AdjustmentDelta,
                   t.AccountID, t.ToAccountID, t.CategoryID,
                   t.Amount, t.Currency, t.TransactionDate,
                   t.TxMonth, t.TxYear, t.Note, t.CreatedAt,
                   ISNULL(c.CategoryName, ''),
                   ISNULL(a.AccountName,  ''),
                   ISNULL(ta.AccountName, ''),
                   ISNULL(tt.TypeName,    '')
            FROM Transactions t
            LEFT JOIN Categories    c  ON t.CategoryID   = c.CategoryID
            LEFT JOIN Accounts      a  ON t.AccountID    = a.AccountID
            LEFT JOIN Accounts      ta ON t.ToAccountID  = ta.AccountID
            LEFT JOIN TransactionTypes tt ON t.TransactionType = tt.TypeID
            {where}
            ORDER BY t.TransactionDate DESC, t.TransactionID DESC
            OFFSET {offset} ROWS FETCH NEXT {filter.PageSize} ROWS ONLY
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();

        int totalCount;
        await using (var countCmd = new SqlCommand(countSql, conn))
        {
            AddParameters(countCmd, parameters);
            totalCount = (int)(await countCmd.ExecuteScalarAsync() ?? 0);
        }

        var items = new List<Transaction>();
        await using (var dataCmd = new SqlCommand(dataSql, conn))
        {
            AddParameters(dataCmd, parameters);
            await using var rdr = await dataCmd.ExecuteReaderAsync();

            while (await rdr.ReadAsync())
                items.Add(MapTransaction(rdr));
        }

        return new PagedResult<Transaction>
        {
            Items = items,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<List<Transaction>> GetRecentAsync(int userId, int top = 5)
    {
        const string sql = """
            SELECT TOP (@Top)
                   t.TransactionID, t.UserID, t.TransactionType, t.AdjustmentDelta,
                   t.AccountID, t.ToAccountID, t.CategoryID,
                   t.Amount, t.Currency, t.TransactionDate,
                   t.TxMonth, t.TxYear, t.Note, t.CreatedAt,
                   ISNULL(c.CategoryName, ''),
                   ISNULL(a.AccountName,  ''),
                   ISNULL(ta.AccountName, ''),
                   ISNULL(tt.TypeName,    '')
            FROM Transactions t
            LEFT JOIN Categories    c  ON t.CategoryID  = c.CategoryID
            LEFT JOIN Accounts      a  ON t.AccountID   = a.AccountID
            LEFT JOIN Accounts      ta ON t.ToAccountID = ta.AccountID
            LEFT JOIN TransactionTypes tt ON t.TransactionType = tt.TypeID
            WHERE t.UserID = @UserID
            ORDER BY t.TransactionDate DESC, t.TransactionID DESC
            """;

        var list = new List<Transaction>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@Top", top);
        await using var rdr = await cmd.ExecuteReaderAsync();

        while (await rdr.ReadAsync())
            list.Add(MapTransaction(rdr));

        return list;
    }

    public async Task<long> InsertAsync(Transaction tx)
    {
        const string sql = """
        INSERT INTO Transactions
            (UserID, TransactionType, AdjustmentDelta,
             AccountID, ToAccountID, CategoryID,
             Amount, Currency, TransactionDate, Note)
        VALUES
            (@UserID, @TransactionType, @AdjustmentDelta,
             @AccountID, @ToAccountID, @CategoryID,
             @Amount, @Currency, @TransactionDate, @Note);
        SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
        """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        AddTransactionParameters(cmd, tx);

        var result = await cmd.ExecuteScalarAsync();
        return Convert.ToInt64(result);
    }

    public async Task UpdateAsync(Transaction tx)
    {
        const string sql = """
        UPDATE Transactions
        SET TransactionType  = @TransactionType,
            AdjustmentDelta  = @AdjustmentDelta,
            AccountID        = @AccountID,
            ToAccountID      = @ToAccountID,
            CategoryID       = @CategoryID,
            Amount           = @Amount,
            Currency         = @Currency,
            TransactionDate  = @TransactionDate,
            Note             = @Note
        WHERE TransactionID = @TransactionID
          AND UserID        = @UserID
        """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        AddTransactionParameters(cmd, tx);
        cmd.Parameters.AddWithValue("@TransactionID", tx.TransactionID);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(long transactionId, int userId)
    {
        const string sql = """
            DELETE FROM Transactions
            WHERE TransactionID = @TransactionID AND UserID = @UserID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@TransactionID", transactionId);
        cmd.Parameters.AddWithValue("@UserID", userId);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<bool> RecurringTransactionExistsAsync(
        int userId, int? accountId, decimal amount, byte txType, DateTime date, int recurringId)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM   Transactions
            WHERE  UserID          = @UserID
              AND  AccountID       = @AccountID
              AND  Amount          = @Amount
              AND  TransactionType = @TxType
              AND  TransactionDate = @Date
              AND  Note LIKE @NotePrefix + N'%'
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID",      userId);
        cmd.Parameters.AddWithValue("@AccountID",   (object?)accountId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Amount",      amount);
        cmd.Parameters.AddWithValue("@TxType",      txType);
        cmd.Parameters.AddWithValue("@Date",        date.Date);
        cmd.Parameters.AddWithValue("@NotePrefix",  $"[Định kỳ#{recurringId}]");
        var count = (int)(await cmd.ExecuteScalarAsync() ?? 0);
        return count > 0;
    }

    public async Task<Transaction?> GetByIdAsync(long transactionId, int userId)
    {
        const string sql = """
            SELECT t.TransactionID, t.UserID, t.TransactionType, t.AdjustmentDelta,
                   t.AccountID, t.ToAccountID, t.CategoryID,
                   t.Amount, t.Currency, t.TransactionDate,
                   t.TxMonth, t.TxYear, t.Note, t.CreatedAt,
                   ISNULL(c.CategoryName, ''),
                   ISNULL(a.AccountName,  ''),
                   ISNULL(ta.AccountName, ''),
                   ISNULL(tt.TypeName,    '')
            FROM Transactions t
            LEFT JOIN Categories    c  ON t.CategoryID   = c.CategoryID
            LEFT JOIN Accounts      a  ON t.AccountID    = a.AccountID
            LEFT JOIN Accounts      ta ON t.ToAccountID  = ta.AccountID
            LEFT JOIN TransactionTypes tt ON t.TransactionType = tt.TypeID
            WHERE t.TransactionID = @TransactionID
              AND t.UserID        = @UserID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@TransactionID", transactionId);
        cmd.Parameters.AddWithValue("@UserID", userId);
        await using var rdr = await cmd.ExecuteReaderAsync();
        return await rdr.ReadAsync() ? MapTransaction(rdr) : null;
    }

    public async Task<bool> HasTransactionsByCategoryAsync(int categoryId)
    {
        const string sql = """
            SELECT COUNT(1) FROM Transactions WHERE CategoryID = @CategoryID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@CategoryID", categoryId);
        var count = (int)(await cmd.ExecuteScalarAsync() ?? 0);
        return count > 0;
    }

    public async Task<decimal> SumExpenseByMonthAsync(int userId, int month, int year)
    {
        const string sql = """
            SELECT ISNULL(SUM(Amount), 0)
            FROM Transactions
            WHERE UserID          = @UserID
              AND TransactionType = 2
              AND TxMonth         = @Month
              AND TxYear          = @Year
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@Month", month);
        cmd.Parameters.AddWithValue("@Year", year);
        return (decimal)(await cmd.ExecuteScalarAsync() ?? 0m);
    }

    // ── Private helpers ────────────────────────────────────────────────

    private static string BuildWhereClause(
        TransactionFilterDto filter,
        out List<(string Name, object Value)> parameters)
    {
        var sb = new StringBuilder("WHERE t.UserID = @UserID ");
        parameters = [("@UserID", filter.UserID)];

        if (filter.StartDate.HasValue)
        {
            sb.Append("AND t.TransactionDate >= @StartDate ");
            parameters.Add(("@StartDate", filter.StartDate.Value.Date));
        }

        if (filter.EndDate.HasValue)
        {
            sb.Append("AND t.TransactionDate <= @EndDate ");
            parameters.Add(("@EndDate", filter.EndDate.Value.Date));
        }

        if (filter.TransactionType.HasValue)
        {
            sb.Append("AND t.TransactionType = @TxType ");
            parameters.Add(("@TxType", filter.TransactionType.Value));
        }

        if (filter.CategoryID.HasValue)
        {
            sb.Append("AND t.CategoryID = @CategoryID ");
            parameters.Add(("@CategoryID", filter.CategoryID.Value));
        }

        if (filter.AccountID.HasValue)
        {
            sb.Append("AND (t.AccountID = @AccountID OR t.ToAccountID = @AccountID) ");
            parameters.Add(("@AccountID", filter.AccountID.Value));
        }

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            sb.Append("AND (t.Note LIKE @Search OR c.CategoryName LIKE @Search) ");
            parameters.Add(("@Search", $"%{filter.SearchText.Trim()}%"));
        }

        return sb.ToString();
    }

    private static void AddParameters(
        SqlCommand cmd,
        List<(string Name, object Value)> parameters)
    {
        foreach (var (name, value) in parameters)
            cmd.Parameters.AddWithValue(name, value);
    }

    private static void AddTransactionParameters(SqlCommand cmd, Transaction tx)
    {
        cmd.Parameters.AddWithValue("@UserID", tx.UserID);
        cmd.Parameters.AddWithValue("@TransactionType", tx.TransactionType);
        cmd.Parameters.AddWithValue("@AdjustmentDelta",
            (object?)tx.AdjustmentDelta ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@AccountID",
            (object?)tx.AccountID ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ToAccountID",
            (object?)tx.ToAccountID ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@CategoryID",
            (object?)tx.CategoryID ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Amount", tx.Amount);
        cmd.Parameters.AddWithValue("@Currency", tx.Currency);
        cmd.Parameters.AddWithValue("@TransactionDate", tx.TransactionDate.Date);
        cmd.Parameters.AddWithValue("@Note",
            (object?)tx.Note ?? DBNull.Value);
    }

    private static Transaction MapTransaction(SqlDataReader rdr) => new()
    {
        TransactionID = rdr.GetInt64(0),
        UserID = rdr.GetInt32(1),
        TransactionType = rdr.GetByte(2),
        AdjustmentDelta = rdr.IsDBNull(3) ? null : rdr.GetDecimal(3),
        AccountID = rdr.IsDBNull(4) ? null : rdr.GetInt32(4),
        ToAccountID = rdr.IsDBNull(5) ? null : rdr.GetInt32(5),
        CategoryID = rdr.IsDBNull(6) ? null : rdr.GetInt32(6),
        Amount = rdr.GetDecimal(7),
        Currency = rdr.GetString(8),
        TransactionDate = rdr.GetDateTime(9),
        TxMonth = rdr.IsDBNull(10) ? 0 : rdr.GetByte(10),
        TxYear = rdr.IsDBNull(11) ? 0 : rdr.GetInt16(11),
        Note = rdr.IsDBNull(12) ? null : rdr.GetString(12),
        CreatedAt = rdr.GetDateTime(13),
        CategoryName = rdr.IsDBNull(14) ? string.Empty : rdr.GetString(14),
        AccountName = rdr.IsDBNull(15) ? string.Empty : rdr.GetString(15),
        ToAccountName = rdr.IsDBNull(16) ? string.Empty : rdr.GetString(16),
        TypeName = rdr.IsDBNull(17) ? string.Empty : rdr.GetString(17)
    };
}