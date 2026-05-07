using Microsoft.Data.SqlClient;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.DTOs;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.DataAccess;

public class BudgetRepository
{
    private static bool? _schemaReady;

    private static async Task<bool> HasExtendedColumnsAsync()
    {
        if (_schemaReady.HasValue) return _schemaReady.Value;
        try
        {
            await EnsureV2SchemaAsync();
            _schemaReady = true;
        }
        catch
        {
            await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
            await using var cmd  = new SqlCommand(
                "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Budgets' AND COLUMN_NAME='CategoryID'",
                conn);
            _schemaReady = Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;
        }
        return _schemaReady.Value;
    }

    private static async Task EnsureV2SchemaAsync()
    {
        if (!await ColExistsAsync("CategoryID"))
        {
            await ExecSqlAsync("""
                ALTER TABLE Budgets ADD
                    Name          NVARCHAR(100) NULL,
                    CategoryID    INT           NULL,
                    PeriodType    NVARCHAR(20)  NOT NULL DEFAULT 'Monthly',
                    FromDate      DATE          NULL,
                    ToDate        DATE          NULL,
                    AlertEnabled  BIT           NOT NULL DEFAULT 1,
                    Alert50       BIT           NOT NULL DEFAULT 0,
                    Alert80       BIT           NOT NULL DEFAULT 1,
                    Alert100      BIT           NOT NULL DEFAULT 1,
                    RepeatMonthly BIT           NOT NULL DEFAULT 0,
                    AutoRenew     BIT           NOT NULL DEFAULT 0,
                    CarryOver     BIT           NOT NULL DEFAULT 0
                """);

            await ExecSqlAsync("""
                UPDATE Budgets
                SET FromDate = DATEFROMPARTS(Year, Month, 1),
                    ToDate   = EOMONTH(DATEFROMPARTS(Year, Month, 1))
                WHERE FromDate IS NULL
                """);
        }

        if (!await ColExistsAsync("CategoryIDKey"))
            await ExecSqlAsync(
                "ALTER TABLE Budgets ADD CategoryIDKey AS ISNULL(CategoryID, 0) PERSISTED");

        await ExecSqlAsync("""
            DECLARE @n NVARCHAR(256)
            SELECT TOP 1 @n = i.name
            FROM sys.indexes i JOIN sys.tables t ON i.object_id = t.object_id
            WHERE t.name = 'Budgets' AND i.is_unique = 1 AND i.is_primary_key = 0
              AND NOT EXISTS (
                  SELECT 1 FROM sys.index_columns ic
                  JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
                  WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id
                    AND c.name = 'CategoryIDKey')
            IF @n IS NOT NULL
            BEGIN
                IF EXISTS (SELECT 1 FROM sys.key_constraints
                           WHERE name = @n AND parent_object_id = OBJECT_ID('Budgets'))
                    EXEC('ALTER TABLE Budgets DROP CONSTRAINT [' + @n + ']')
                ELSE
                    EXEC('DROP INDEX [' + @n + '] ON [Budgets]')
            END
            IF NOT EXISTS (SELECT 1 FROM sys.key_constraints
                           WHERE name = 'UQ_User_Budget'
                             AND parent_object_id = OBJECT_ID('Budgets'))
                ALTER TABLE Budgets ADD CONSTRAINT UQ_User_Budget
                    UNIQUE (UserID, Month, Year, CategoryIDKey)
            """);

        await ExecSqlAsync("""
            IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys
                           WHERE name = 'FK_Budgets_Category'
                             AND parent_object_id = OBJECT_ID('Budgets'))
                ALTER TABLE Budgets ADD CONSTRAINT FK_Budgets_Category
                    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
                    ON DELETE SET NULL
            """);
    }

    private static async Task<bool> ColExistsAsync(string column)
    {
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(
            "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Budgets' AND COLUMN_NAME=@C",
            conn);
        cmd.Parameters.AddWithValue("@C", column);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;
    }

    private static async Task ExecSqlAsync(string sql)
    {
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        await cmd.ExecuteNonQueryAsync();
    }

    public Task<bool> IsMigrationDoneAsync() => HasExtendedColumnsAsync();

    // ── GetByMonthYear / GetById / GetAllByYear ────────────────────────

    public async Task<Budget?> GetByMonthYearAsync(int userId, int month, int year)
    {
        bool ext = await HasExtendedColumnsAsync();
        string sql = ext
            ? "SELECT BudgetID,UserID,Month,Year,Amount,Name,CategoryID,PeriodType,FromDate,ToDate,AlertEnabled,Alert50,Alert80,Alert100,RepeatMonthly,AutoRenew,CarryOver FROM Budgets WHERE UserID=@UserID AND Month=@Month AND Year=@Year AND CategoryID IS NULL"
            : "SELECT BudgetID,UserID,Month,Year,Amount FROM Budgets WHERE UserID=@UserID AND Month=@Month AND Year=@Year";

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@Month",  month);
        cmd.Parameters.AddWithValue("@Year",   year);
        await using var rdr = await cmd.ExecuteReaderAsync();
        return await rdr.ReadAsync() ? MapBudget(rdr, ext) : null;
    }

    public async Task<Budget?> GetByIdAsync(int budgetId, int userId)
    {
        bool ext = await HasExtendedColumnsAsync();
        string sql = ext
            ? "SELECT BudgetID,UserID,Month,Year,Amount,Name,CategoryID,PeriodType,FromDate,ToDate,AlertEnabled,Alert50,Alert80,Alert100,RepeatMonthly,AutoRenew,CarryOver FROM Budgets WHERE BudgetID=@BudgetID AND UserID=@UserID"
            : "SELECT BudgetID,UserID,Month,Year,Amount FROM Budgets WHERE BudgetID=@BudgetID AND UserID=@UserID";

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@BudgetID", budgetId);
        cmd.Parameters.AddWithValue("@UserID",   userId);
        await using var rdr = await cmd.ExecuteReaderAsync();
        return await rdr.ReadAsync() ? MapBudget(rdr, ext) : null;
    }

    public async Task<List<Budget>> GetAllByYearAsync(int userId, int year)
    {
        bool ext = await HasExtendedColumnsAsync();
        string sql = ext
            ? "SELECT BudgetID,UserID,Month,Year,Amount,Name,CategoryID,PeriodType,FromDate,ToDate,AlertEnabled,Alert50,Alert80,Alert100,RepeatMonthly,AutoRenew,CarryOver FROM Budgets WHERE UserID=@UserID AND Year=@Year ORDER BY Month,ISNULL(CategoryID,0)"
            : "SELECT BudgetID,UserID,Month,Year,Amount FROM Budgets WHERE UserID=@UserID AND Year=@Year ORDER BY Month";

        var list = new List<Budget>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@Year",   year);
        await using var rdr = await cmd.ExecuteReaderAsync();
        while (await rdr.ReadAsync()) list.Add(MapBudget(rdr, ext));
        return list;
    }

    // ── GetBudgetListAsync (main list with spending) ───────────────────

    public async Task<List<BudgetListItemDto>> GetBudgetListAsync(int userId, int year)
    {
        bool ext = await HasExtendedColumnsAsync();

        string sql = ext
            ? """
              SELECT b.BudgetID, b.Month, b.Year, b.Amount,
                     CASE WHEN b.CategoryID IS NULL
                          THEN ISNULL(ms.MonthTotal, 0)
                          ELSE ISNULL(cs.CatTotal, 0)
                     END AS TotalSpent,
                     CASE WHEN b.CategoryID IS NULL
                          THEN CASE WHEN ISNULL(ms.MonthTotal,0) >= b.Amount THEN 1 ELSE 0 END
                          ELSE CASE WHEN ISNULL(cs.CatTotal,0)  >= b.Amount THEN 1 ELSE 0 END
                     END AS IsOverBudget,
                     b.Name, b.CategoryID, c.CategoryName,
                     b.PeriodType, b.FromDate, b.ToDate,
                     b.AlertEnabled, b.Alert50, b.Alert80, b.Alert100,
                     b.RepeatMonthly, b.AutoRenew, b.CarryOver
              FROM Budgets b
              LEFT JOIN Categories c ON c.CategoryID = b.CategoryID
              OUTER APPLY (
                  SELECT ISNULL(SUM(Amount),0) AS MonthTotal
                  FROM Transactions
                  WHERE UserID = @UserID AND TransactionType = 2
                    AND MONTH(TransactionDate) = b.Month
                    AND YEAR(TransactionDate)  = b.Year
              ) ms
              OUTER APPLY (
                  SELECT ISNULL(SUM(Amount),0) AS CatTotal
                  FROM Transactions
                  WHERE UserID = @UserID AND CategoryID = b.CategoryID
                    AND TransactionType = 2
                    AND MONTH(TransactionDate) = b.Month
                    AND YEAR(TransactionDate)  = b.Year
              ) cs
              WHERE b.UserID = @UserID AND b.Year = @Year
              ORDER BY b.Month, ISNULL(b.CategoryID, 0)
              """
            : """
              SELECT b.BudgetID, b.Month, b.Year, b.Amount,
                     ISNULL(a.TotalSpent, 0)   AS TotalSpent,
                     ISNULL(a.IsOverBudget, 0) AS IsOverBudget
              FROM Budgets b
              LEFT JOIN VW_BudgetAlert a
                  ON a.UserID = b.UserID AND a.Month = b.Month AND a.Year = b.Year
              WHERE b.UserID = @UserID AND b.Year = @Year
              ORDER BY b.Month
              """;

        var list = new List<BudgetListItemDto>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@Year",   year);
        await using var rdr = await cmd.ExecuteReaderAsync();

        while (await rdr.ReadAsync())
        {
            var dto = new BudgetListItemDto
            {
                BudgetID     = rdr.GetInt32(0),
                Month        = rdr.GetByte(1),
                Year         = rdr.GetInt16(2),
                BudgetAmount = rdr.GetDecimal(3),
                TotalSpent   = rdr.GetDecimal(4),
                IsOverBudget = rdr.GetInt32(5) == 1
            };
            if (ext)
            {
                dto.Name          = rdr.IsDBNull(6)  ? null : rdr.GetString(6);
                dto.CategoryID    = rdr.IsDBNull(7)  ? null : rdr.GetInt32(7);
                dto.CategoryName  = rdr.IsDBNull(8)  ? null : rdr.GetString(8);
                dto.PeriodType    = rdr.IsDBNull(9)  ? "Monthly" : rdr.GetString(9);
                dto.FromDate      = rdr.IsDBNull(10) ? null : rdr.GetDateTime(10);
                dto.ToDate        = rdr.IsDBNull(11) ? null : rdr.GetDateTime(11);
                dto.AlertEnabled  = !rdr.IsDBNull(12) && rdr.GetBoolean(12);
                dto.Alert50       = !rdr.IsDBNull(13) && rdr.GetBoolean(13);
                dto.Alert80       = !rdr.IsDBNull(14) && rdr.GetBoolean(14);
                dto.Alert100      = !rdr.IsDBNull(15) && rdr.GetBoolean(15);
                dto.RepeatMonthly = !rdr.IsDBNull(16) && rdr.GetBoolean(16);
                dto.AutoRenew     = !rdr.IsDBNull(17) && rdr.GetBoolean(17);
                dto.CarryOver     = !rdr.IsDBNull(18) && rdr.GetBoolean(18);
            }
            list.Add(dto);
        }
        return list;
    }

    // ── GetCategoryBudgetsAsync (for category overview) ────────────────

    public async Task<List<BudgetCategoryDto>> GetCategoryBudgetsAsync(
        int userId, int month, int year)
    {
        bool ext = await HasExtendedColumnsAsync();

        if (ext)
        {
            const string sql = """
                SELECT c.CategoryID, c.CategoryName,
                       ISNULL(b.Amount, 0) AS BudgetAmount,
                       ISNULL(SUM(t.Amount), 0) AS TotalSpent
                FROM Categories c
                LEFT JOIN Budgets b
                    ON  b.CategoryID = c.CategoryID
                    AND b.UserID     = @UserID
                    AND b.Month      = @Month
                    AND b.Year       = @Year
                LEFT JOIN Transactions t
                    ON  t.CategoryID             = c.CategoryID
                    AND t.UserID                 = @UserID
                    AND MONTH(t.TransactionDate) = @Month
                    AND YEAR(t.TransactionDate)  = @Year
                    AND t.TransactionType        = 2
                WHERE (c.UserID = @UserID OR c.UserID IS NULL)
                  AND c.CategoryType = 2
                GROUP BY c.CategoryID, c.CategoryName, b.Amount
                HAVING ISNULL(b.Amount, 0) > 0 OR ISNULL(SUM(t.Amount), 0) > 0
                ORDER BY ISNULL(b.Amount, 0) DESC, TotalSpent DESC
                """;

            var list = new List<BudgetCategoryDto>();
            await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
            await using var cmd  = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserID", userId);
            cmd.Parameters.AddWithValue("@Month",  month);
            cmd.Parameters.AddWithValue("@Year",   year);
            await using var rdr = await cmd.ExecuteReaderAsync();
            while (await rdr.ReadAsync())
                list.Add(new BudgetCategoryDto
                {
                    CategoryID   = rdr.GetInt32(0),
                    CategoryName = rdr.GetString(1),
                    BudgetAmount = rdr.GetDecimal(2),
                    TotalSpent   = rdr.GetDecimal(3)
                });
            return list;
        }
        else
        {
            var raw = await GetCategorySpendingAsync(userId, month, year);
            return raw
                .Where(r => r.TotalSpent > 0)
                .Select(r => new BudgetCategoryDto
                {
                    CategoryName = r.CategoryName,
                    TotalSpent   = r.TotalSpent,
                    BudgetAmount = 0
                }).ToList();
        }
    }

    // ── GetMonthlySummaryAsync (summary cards) ─────────────────────────

    public async Task<BudgetAlertDto?> GetMonthlySummaryAsync(int userId, int month, int year)
    {
        bool ext = await HasExtendedColumnsAsync();

        const string spendingSql = """
            SELECT ISNULL(SUM(Amount), 0)
            FROM Transactions
            WHERE UserID = @UserID AND TransactionType = 2
              AND MONTH(TransactionDate) = @Month AND YEAR(TransactionDate) = @Year
            """;

        if (ext)
        {
            const string sql = """
                SELECT
                    ISNULL(SUM(b.Amount), 0) AS BudgetAmount,
                    ISNULL(
                        (SELECT SUM(t.Amount)
                         FROM Transactions t
                         WHERE t.UserID = @UserID AND t.TransactionType = 2
                           AND MONTH(t.TransactionDate) = @Month
                           AND YEAR(t.TransactionDate)  = @Year
                           AND (
                               EXISTS(SELECT 1 FROM Budgets bAll
                                      WHERE bAll.UserID = @UserID
                                        AND bAll.Month  = @Month
                                        AND bAll.Year   = @Year
                                        AND bAll.CategoryID IS NULL)
                               OR t.CategoryID IN (
                                   SELECT CategoryID FROM Budgets bCat
                                   WHERE bCat.UserID = @UserID
                                     AND bCat.Month  = @Month
                                     AND bCat.Year   = @Year
                                     AND bCat.CategoryID IS NOT NULL)
                           )),
                        0) AS TotalSpent
                FROM Budgets b
                WHERE b.UserID = @UserID AND b.Month = @Month AND b.Year = @Year
                """;

            await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
            await using var cmd  = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserID", userId);
            cmd.Parameters.AddWithValue("@Month",  month);
            cmd.Parameters.AddWithValue("@Year",   year);
            await using var rdr = await cmd.ExecuteReaderAsync();
            if (await rdr.ReadAsync())
            {
                decimal budget = rdr.GetDecimal(0);
                decimal spent  = rdr.GetDecimal(1);
                // Always return a DTO so caller gets TotalSpent even when no budget
                return new BudgetAlertDto
                {
                    UserID       = userId,
                    Year         = year,
                    Month        = month,
                    BudgetAmount = budget,
                    TotalSpent   = spent,
                    IsOverBudget = budget > 0 && spent >= budget
                };
            }
            // Query returned no rows: still get spending
            await using var conn2 = await DatabaseConnection.GetOpenConnectionAsync();
            await using var cmd2  = new SqlCommand(spendingSql, conn2);
            cmd2.Parameters.AddWithValue("@UserID", userId);
            cmd2.Parameters.AddWithValue("@Month",  month);
            cmd2.Parameters.AddWithValue("@Year",   year);
            decimal s = Convert.ToDecimal(await cmd2.ExecuteScalarAsync() ?? 0m);
            return new BudgetAlertDto { UserID=userId, Year=year, Month=month, BudgetAmount=0, TotalSpent=s };
        }
        else
        {
            // v1: try VW_BudgetAlert first, fall back to spending-only
            var alert = await GetMonthlyAlertAsync(userId, month, year);
            if (alert != null) return alert;

            await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
            await using var cmd  = new SqlCommand(spendingSql, conn);
            cmd.Parameters.AddWithValue("@UserID", userId);
            cmd.Parameters.AddWithValue("@Month",  month);
            cmd.Parameters.AddWithValue("@Year",   year);
            decimal spent = Convert.ToDecimal(await cmd.ExecuteScalarAsync() ?? 0m);
            return new BudgetAlertDto { UserID=userId, Year=year, Month=month, BudgetAmount=0, TotalSpent=spent };
        }
    }

    // ── GetCategorySpendingAsync ───────────────────────────────────────

    public async Task<List<(string CategoryName, decimal TotalSpent)>>
        GetCategorySpendingAsync(int userId, int month, int year)
    {
        const string sql = """
            SELECT c.CategoryName,
                   ISNULL(SUM(t.Amount), 0) AS TotalSpent
            FROM Categories c
            LEFT JOIN Transactions t
                ON  t.CategoryID             = c.CategoryID
                AND t.UserID                 = @UserID
                AND MONTH(t.TransactionDate) = @Month
                AND YEAR(t.TransactionDate)  = @Year
                AND t.TransactionType        = 2
            WHERE (c.UserID = @UserID OR c.UserID IS NULL) AND c.CategoryType = 2
            GROUP BY c.CategoryID, c.CategoryName
            ORDER BY TotalSpent DESC
            """;

        var list = new List<(string, decimal)>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@Month",  month);
        cmd.Parameters.AddWithValue("@Year",   year);
        await using var rdr = await cmd.ExecuteReaderAsync();
        while (await rdr.ReadAsync())
            list.Add((rdr.GetString(0), rdr.GetDecimal(1)));
        return list;
    }

    // ── GetCategoryAvgSpending / GetPreviousBudget ─────────────────────

    public async Task<decimal> GetCategoryAvgSpendingAsync(int userId, int categoryId)
    {
        const string sql = """
            SELECT ISNULL(AVG(monthly_total), 0)
            FROM (
                SELECT SUM(t.Amount) AS monthly_total
                FROM Transactions t
                WHERE t.UserID = @UserID AND t.CategoryID = @CategoryID
                  AND t.TransactionType = 2
                  AND t.TransactionDate >= DATEADD(MONTH, -3, GETDATE())
                GROUP BY MONTH(t.TransactionDate), YEAR(t.TransactionDate)
            ) AS sub
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID",     userId);
        cmd.Parameters.AddWithValue("@CategoryID", categoryId);
        var result = await cmd.ExecuteScalarAsync();
        return result is decimal d ? d : 0;
    }

    public async Task<decimal?> GetPreviousBudgetAmountAsync(
        int userId, int categoryId, int month, int year)
    {
        if (!await HasExtendedColumnsAsync()) return null;
        int prevMonth = month == 1 ? 12 : month - 1;
        int prevYear  = month == 1 ? year - 1 : year;

        const string sql = """
            SELECT Amount FROM Budgets
            WHERE UserID = @UserID AND Month = @Month AND Year = @Year
              AND ISNULL(CategoryID, 0) = @CategoryIDKey
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID",       userId);
        cmd.Parameters.AddWithValue("@Month",        prevMonth);
        cmd.Parameters.AddWithValue("@Year",         prevYear);
        cmd.Parameters.AddWithValue("@CategoryIDKey", categoryId);
        var result = await cmd.ExecuteScalarAsync();
        return result is decimal d ? d : null;
    }

    // Returns spending for a specific category+month/year (for CarryOver)
    public async Task<decimal> GetCategoryMonthSpendingAsync(
        int userId, int? categoryId, int month, int year)
    {
        const string sql = """
            SELECT ISNULL(SUM(Amount), 0)
            FROM Transactions
            WHERE UserID = @UserID AND TransactionType = 2
              AND MONTH(TransactionDate) = @Month AND YEAR(TransactionDate) = @Year
              AND (@CategoryID IS NULL OR CategoryID = @CategoryID)
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID",     userId);
        cmd.Parameters.AddWithValue("@Month",      month);
        cmd.Parameters.AddWithValue("@Year",       year);
        cmd.Parameters.AddWithValue("@CategoryID", (object?)categoryId ?? DBNull.Value);
        var result = await cmd.ExecuteScalarAsync();
        return result is decimal d ? d : 0;
    }

    // ── Upsert / Delete ────────────────────────────────────────────────

    public async Task UpsertAsync(Budget budget)
    {
        if (await HasExtendedColumnsAsync())
        {
            const string sql = """
                MERGE Budgets AS target
                USING (SELECT @UserID AS UserID, @Month AS Month, @Year AS Year,
                              ISNULL(@CategoryID,0) AS CategoryIDKey) AS source
                ON  target.UserID = source.UserID
                AND target.Month  = source.Month
                AND target.Year   = source.Year
                AND ISNULL(target.CategoryID,0) = source.CategoryIDKey
                WHEN MATCHED THEN
                    UPDATE SET Amount=@Amount, Name=@Name, CategoryID=@CategoryID,
                               PeriodType=@PeriodType, FromDate=@FromDate, ToDate=@ToDate,
                               AlertEnabled=@AlertEnabled, Alert50=@Alert50,
                               Alert80=@Alert80, Alert100=@Alert100,
                               RepeatMonthly=@RepeatMonthly, AutoRenew=@AutoRenew, CarryOver=@CarryOver
                WHEN NOT MATCHED THEN
                    INSERT (UserID,Month,Year,Amount,Name,CategoryID,PeriodType,
                            FromDate,ToDate,AlertEnabled,Alert50,Alert80,Alert100,
                            RepeatMonthly,AutoRenew,CarryOver)
                    VALUES (@UserID,@Month,@Year,@Amount,@Name,@CategoryID,@PeriodType,
                            @FromDate,@ToDate,@AlertEnabled,@Alert50,@Alert80,@Alert100,
                            @RepeatMonthly,@AutoRenew,@CarryOver);
                """;

            await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
            await using var cmd  = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserID",        budget.UserID);
            cmd.Parameters.AddWithValue("@Month",         budget.Month);
            cmd.Parameters.AddWithValue("@Year",          budget.Year);
            cmd.Parameters.AddWithValue("@Amount",        budget.Amount);
            cmd.Parameters.AddWithValue("@Name",          (object?)budget.Name ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CategoryID",    (object?)budget.CategoryID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PeriodType",    budget.PeriodType);
            cmd.Parameters.AddWithValue("@FromDate",      (object?)budget.FromDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ToDate",        (object?)budget.ToDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AlertEnabled",  budget.AlertEnabled);
            cmd.Parameters.AddWithValue("@Alert50",       budget.Alert50);
            cmd.Parameters.AddWithValue("@Alert80",       budget.Alert80);
            cmd.Parameters.AddWithValue("@Alert100",      budget.Alert100);
            cmd.Parameters.AddWithValue("@RepeatMonthly", budget.RepeatMonthly);
            cmd.Parameters.AddWithValue("@AutoRenew",     budget.AutoRenew);
            cmd.Parameters.AddWithValue("@CarryOver",     budget.CarryOver);
            await cmd.ExecuteNonQueryAsync();
        }
        else
        {
            const string sql = """
                MERGE Budgets AS target
                USING (SELECT @UserID AS UserID, @Month AS Month, @Year AS Year) AS source
                ON target.UserID=source.UserID AND target.Month=source.Month AND target.Year=source.Year
                WHEN MATCHED THEN UPDATE SET Amount=@Amount
                WHEN NOT MATCHED THEN INSERT (UserID,Month,Year,Amount) VALUES (@UserID,@Month,@Year,@Amount);
                """;

            await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
            await using var cmd  = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserID", budget.UserID);
            cmd.Parameters.AddWithValue("@Month",  budget.Month);
            cmd.Parameters.AddWithValue("@Year",   budget.Year);
            cmd.Parameters.AddWithValue("@Amount", budget.Amount);
            await cmd.ExecuteNonQueryAsync();
        }
    }

    public async Task DeleteAsync(int budgetId, int userId)
    {
        const string sql = "DELETE FROM Budgets WHERE BudgetID=@BudgetID AND UserID=@UserID";
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@BudgetID", budgetId);
        cmd.Parameters.AddWithValue("@UserID",   userId);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<BudgetAlertDto?> GetMonthlyAlertAsync(int userId, int month, int year)
    {
        const string sql = """
            SELECT UserID, Year, Month, BudgetAmount, TotalSpent, Remaining, IsOverBudget
            FROM VW_BudgetAlert WHERE UserID=@UserID AND Month=@Month AND Year=@Year
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@Month",  month);
        cmd.Parameters.AddWithValue("@Year",   year);
        await using var rdr = await cmd.ExecuteReaderAsync();
        if (await rdr.ReadAsync())
            return new BudgetAlertDto
            {
                UserID       = rdr.GetInt32(0),
                Year         = rdr.GetInt16(1),
                Month        = rdr.GetByte(2),
                BudgetAmount = rdr.GetDecimal(3),
                TotalSpent   = rdr.GetDecimal(4),
                IsOverBudget = rdr.GetInt32(6) == 1
            };
        return null;
    }

    // ── Mapping ────────────────────────────────────────────────────────

    private static Budget MapBudget(SqlDataReader rdr, bool extended)
    {
        var b = new Budget
        {
            BudgetID = rdr.GetInt32(0),
            UserID   = rdr.GetInt32(1),
            Month    = rdr.GetByte(2),
            Year     = rdr.GetInt16(3),
            Amount   = rdr.GetDecimal(4)
        };
        if (!extended) return b;

        b.Name          = rdr.IsDBNull(5)  ? null : rdr.GetString(5);
        b.CategoryID    = rdr.IsDBNull(6)  ? null : rdr.GetInt32(6);
        b.PeriodType    = rdr.IsDBNull(7)  ? "Monthly" : rdr.GetString(7);
        b.FromDate      = rdr.IsDBNull(8)  ? null : rdr.GetDateTime(8);
        b.ToDate        = rdr.IsDBNull(9)  ? null : rdr.GetDateTime(9);
        b.AlertEnabled  = !rdr.IsDBNull(10) && rdr.GetBoolean(10);
        b.Alert50       = !rdr.IsDBNull(11) && rdr.GetBoolean(11);
        b.Alert80       = !rdr.IsDBNull(12) && rdr.GetBoolean(12);
        b.Alert100      = !rdr.IsDBNull(13) && rdr.GetBoolean(13);
        b.RepeatMonthly = !rdr.IsDBNull(14) && rdr.GetBoolean(14);
        b.AutoRenew     = !rdr.IsDBNull(15) && rdr.GetBoolean(15);
        b.CarryOver     = !rdr.IsDBNull(16) && rdr.GetBoolean(16);
        return b;
    }
}
