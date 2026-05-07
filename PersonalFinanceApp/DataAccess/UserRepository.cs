using Microsoft.Data.SqlClient;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.DataAccess;

public class UserRepository
{
    public async Task<User?> GetByUsernameAsync(string username)
    {
        const string sql = """
            SELECT UserID, Username, PasswordHash, Email, AvatarImage, CreatedAt, IsActive
            FROM Users
            WHERE Username = @Username AND IsActive = 1
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Username", username);
        await using var rdr = await cmd.ExecuteReaderAsync();

        if (await rdr.ReadAsync())
            return MapUser(rdr);

        return null;
    }

    public async Task<User?> GetByIdAsync(int userId)
    {
        const string sql = """
            SELECT UserID, Username, PasswordHash, Email, AvatarImage, CreatedAt, IsActive
            FROM Users
            WHERE UserID = @UserID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        await using var rdr = await cmd.ExecuteReaderAsync();

        if (await rdr.ReadAsync())
            return MapUser(rdr);

        return null;
    }

    public async Task<bool> UsernameExistsAsync(string username)
    {
        const string sql = "SELECT COUNT(1) FROM Users WHERE Username = @Username";

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Username", username);
        var count = (int)(await cmd.ExecuteScalarAsync() ?? 0);
        return count > 0;
    }

    public async Task<int> InsertAsync(User user)
    {
        const string sql = """
        INSERT INTO Users (Username, PasswordHash, Email)
        VALUES (@Username, @PasswordHash, @Email);
        SELECT CAST(SCOPE_IDENTITY() AS INT);
        """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Username", user.Username);
        cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
        cmd.Parameters.AddWithValue("@Email",
            (object?)user.Email ?? DBNull.Value);

        var result = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task UpdateProfileAsync(int userId, string? email)
    {
        const string sql = """
            UPDATE Users
            SET Email = @Email
            WHERE UserID = @UserID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Email", (object?)email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@UserID", userId);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task UpdatePasswordAsync(int userId, string newHash)
    {
        const string sql = """
            UPDATE Users
            SET PasswordHash = @PasswordHash
            WHERE UserID = @UserID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@PasswordHash", newHash);
        cmd.Parameters.AddWithValue("@UserID", userId);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task SoftDeleteAsync(int userId)
    {
        const string sql = """
            UPDATE Users SET IsActive = 0 WHERE UserID = @UserID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task UpdateAvatarAsync(int userId, byte[] data)
    {
        const string sql = "UPDATE Users SET AvatarImage = @AvatarImage WHERE UserID = @UserID";
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@AvatarImage", data);
        cmd.Parameters.AddWithValue("@UserID",      userId);
        await cmd.ExecuteNonQueryAsync();
    }

    private static User MapUser(SqlDataReader rdr) => new()
    {
        UserID       = rdr.GetInt32(0),
        Username     = rdr.GetString(1),
        PasswordHash = rdr.GetString(2),
        Email        = rdr.IsDBNull(3) ? null : rdr.GetString(3),
        AvatarData   = rdr.IsDBNull(4) ? null : (byte[])rdr.GetValue(4),
        CreatedAt    = rdr.GetDateTime(5),
        IsActive     = rdr.GetBoolean(6)
    };
}