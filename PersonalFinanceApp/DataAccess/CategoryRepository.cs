using Microsoft.Data.SqlClient;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.DataAccess;

public class CategoryRepository
{
    public async Task<List<Category>> GetSystemCategoriesAsync()
    {
        const string sql = """
            SELECT CategoryID, UserID, CategoryName, CategoryType, IsDefault, CreatedAt
            FROM Categories
            WHERE UserID IS NULL
            ORDER BY CategoryType, CategoryName
            """;

        return await QueryCategoriesAsync(sql);
    }

    public async Task<List<Category>> GetUserCategoriesAsync(int userId)
    {
        const string sql = """
            SELECT CategoryID, UserID, CategoryName, CategoryType, IsDefault, CreatedAt
            FROM Categories
            WHERE UserID = @UserID
            ORDER BY CategoryType, CategoryName
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        return await ReadCategoriesAsync(cmd);
    }

    public async Task<List<Category>> GetAllForUserAsync(int userId)
    {
        const string sql = """
            SELECT CategoryID, UserID, CategoryName, CategoryType, IsDefault, CreatedAt
            FROM Categories
            WHERE UserID IS NULL OR UserID = @UserID
            ORDER BY CategoryType, IsDefault DESC, CategoryName
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        return await ReadCategoriesAsync(cmd);
    }

    public async Task<List<Category>> GetByTypeAsync(int userId, int categoryType)
    {
        const string sql = """
            SELECT CategoryID, UserID, CategoryName, CategoryType, IsDefault, CreatedAt
            FROM Categories
            WHERE (UserID IS NULL OR UserID = @UserID)
              AND CategoryType = @CategoryType
            ORDER BY IsDefault DESC, CategoryName
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@CategoryType", categoryType);
        return await ReadCategoriesAsync(cmd);
    }

    public async Task<int> InsertAsync(Category category)
    {
        const string sql = """
        INSERT INTO Categories (UserID, CategoryName, CategoryType, IsDefault)
        VALUES (@UserID, @CategoryName, @CategoryType, 0);
        SELECT CAST(SCOPE_IDENTITY() AS INT);
        """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID",
            (object?)category.UserID ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@CategoryName", category.CategoryName);
        cmd.Parameters.AddWithValue("@CategoryType", category.CategoryType);

        var result = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task UpdateAsync(Category category)
    {
        const string sql = """
            UPDATE Categories
            SET CategoryName = @CategoryName
            WHERE CategoryID = @CategoryID
              AND UserID     = @UserID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@CategoryName", category.CategoryName);
        cmd.Parameters.AddWithValue("@CategoryID", category.CategoryID);
        cmd.Parameters.AddWithValue("@UserID", category.UserID);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(int categoryId, int userId)
    {
        const string sql = """
            DELETE FROM Categories
            WHERE CategoryID = @CategoryID AND UserID = @UserID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@CategoryID", categoryId);
        cmd.Parameters.AddWithValue("@UserID", userId);
        await cmd.ExecuteNonQueryAsync();
    }

    private async Task<List<Category>> QueryCategoriesAsync(string sql)
    {
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        return await ReadCategoriesAsync(cmd);
    }

    private static async Task<List<Category>> ReadCategoriesAsync(SqlCommand cmd)
    {
        var list = new List<Category>();
        await using var rdr = await cmd.ExecuteReaderAsync();

        while (await rdr.ReadAsync())
        {
            list.Add(new Category
            {
                CategoryID = rdr.GetInt32(0),
                UserID = rdr.IsDBNull(1) ? null : rdr.GetInt32(1),
                CategoryName = rdr.GetString(2),
                CategoryType = rdr.GetByte(3),
                IsDefault = rdr.GetBoolean(4),
                CreatedAt = rdr.GetDateTime(5)
            });
        }

        return list;
    }
}