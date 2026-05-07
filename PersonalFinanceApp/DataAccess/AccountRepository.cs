using Microsoft.Data.SqlClient;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.DataAccess;

public class AccountRepository
{
    public async Task<List<Account>> GetAllByUserAsync(int userId)
    {
        const string sql = """
            SELECT a.AccountID, a.UserID, a.AccountTypeID, a.AccountName,
                   a.InitialBalance, a.Balance, a.Currency, a.CreatedAt,
                   at.TypeName
            FROM Accounts a
            JOIN AccountTypes at ON a.AccountTypeID = at.AccountTypeID
            WHERE a.UserID = @UserID
            ORDER BY a.AccountName
            """;

        var list = new List<Account>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        await using var rdr = await cmd.ExecuteReaderAsync();

        while (await rdr.ReadAsync())
            list.Add(MapAccount(rdr));

        return list;
    }

    public async Task<Account?> GetByIdAsync(int accountId)
    {
        const string sql = """
            SELECT a.AccountID, a.UserID, a.AccountTypeID, a.AccountName,
                   a.InitialBalance, a.Balance, a.Currency, a.CreatedAt,
                   at.TypeName
            FROM Accounts a
            JOIN AccountTypes at ON a.AccountTypeID = at.AccountTypeID
            WHERE a.AccountID = @AccountID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@AccountID", accountId);
        await using var rdr = await cmd.ExecuteReaderAsync();

        if (await rdr.ReadAsync())
            return MapAccount(rdr);

        return null;
    }

    public async Task<int> InsertAsync(Account account)
    {
        const string sql = """
        INSERT INTO Accounts (UserID, AccountTypeID, AccountName,
                              InitialBalance, Balance, Currency)
        VALUES (@UserID, @AccountTypeID, @AccountName,
                @InitialBalance, @InitialBalance, @Currency);
        SELECT CAST(SCOPE_IDENTITY() AS INT);
        """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", account.UserID);
        cmd.Parameters.AddWithValue("@AccountTypeID", account.AccountTypeID);
        cmd.Parameters.AddWithValue("@AccountName", account.AccountName);
        cmd.Parameters.AddWithValue("@InitialBalance", account.InitialBalance);
        cmd.Parameters.AddWithValue("@Currency", account.Currency);

        var result = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task UpdateAsync(Account account)
    {
        const string sql = """
            UPDATE Accounts
            SET AccountName   = @AccountName,
                AccountTypeID = @AccountTypeID,
                Currency      = @Currency
            WHERE AccountID = @AccountID
              AND UserID    = @UserID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@AccountName", account.AccountName);
        cmd.Parameters.AddWithValue("@AccountTypeID", account.AccountTypeID);
        cmd.Parameters.AddWithValue("@Currency", account.Currency);
        cmd.Parameters.AddWithValue("@AccountID", account.AccountID);
        cmd.Parameters.AddWithValue("@UserID", account.UserID);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(int accountId, int userId)
    {
        const string sql = """
            DELETE FROM Accounts
            WHERE AccountID = @AccountID AND UserID = @UserID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@AccountID", accountId);
        cmd.Parameters.AddWithValue("@UserID", userId);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<bool> HasTransactionsAsync(int accountId)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM Transactions
            WHERE AccountID = @AccountID OR ToAccountID = @AccountID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@AccountID", accountId);
        var count = (int)(await cmd.ExecuteScalarAsync() ?? 0);
        return count > 0;
    }

    public async Task<List<AccountType>> GetAllTypesAsync()
    {
        const string sql = """
            SELECT AccountTypeID, TypeName, IsAsset, AllowNegativeBalance
            FROM AccountTypes
            ORDER BY AccountTypeID
            """;

        var list = new List<AccountType>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        await using var rdr = await cmd.ExecuteReaderAsync();

        while (await rdr.ReadAsync())
        {
            list.Add(new AccountType
            {
                AccountTypeID = rdr.GetByte(0),
                TypeName = rdr.GetString(1),
                IsAsset = rdr.GetBoolean(2),
                AllowNegativeBalance = rdr.GetBoolean(3)
            });
        }

        return list;
    }

    public async Task RebuildBalanceAsync(int accountId)
    {
        const string sql = """
            UPDATE Accounts
            SET Balance = InitialBalance + ISNULL((
                SELECT
                    SUM(CASE
                        WHEN t.TransactionType = 1 THEN  t.Amount
                        WHEN t.TransactionType = 2 THEN -t.Amount
                        WHEN t.TransactionType = 3 AND t.AccountID   = @AccountID THEN -t.Amount
                        WHEN t.TransactionType = 3 AND t.ToAccountID = @AccountID THEN  t.Amount
                        WHEN t.TransactionType = 4 THEN  t.AdjustmentDelta
                        ELSE 0
                    END)
                FROM Transactions t
                WHERE t.AccountID = @AccountID OR t.ToAccountID = @AccountID
            ), 0)
            WHERE AccountID = @AccountID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@AccountID", accountId);
        await cmd.ExecuteNonQueryAsync();
    }

    private static Account MapAccount(SqlDataReader rdr) => new()
    {
        AccountID = rdr.GetInt32(0),
        UserID = rdr.GetInt32(1),
        AccountTypeID = rdr.GetByte(2),
        AccountName = rdr.GetString(3),
        InitialBalance = rdr.GetDecimal(4),
        Balance = rdr.GetDecimal(5),
        Currency = rdr.GetString(6),
        CreatedAt = rdr.GetDateTime(7),
        AccountTypeName = rdr.GetString(8)
    };
}