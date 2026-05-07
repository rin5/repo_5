using Microsoft.Data.SqlClient;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.DataAccess;

public class SettingRepository
{
    public async Task<UserSetting?> GetByUserAsync(int userId)
    {
        const string sql = """
            SELECT UserID, Theme, DefaultCurrency, EnableNotifications
            FROM UserSettings
            WHERE UserID = @UserID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        await using var rdr = await cmd.ExecuteReaderAsync();

        if (await rdr.ReadAsync())
        {
            return new UserSetting
            {
                UserID               = rdr.GetInt32(0),
                Theme                = rdr.GetString(1),
                DefaultCurrency      = rdr.GetString(2),
                EnableNotifications  = rdr.GetBoolean(3)
            };
        }

        return null;
    }

    public async Task SaveAsync(UserSetting setting)
    {
        const string sql = """
            MERGE UserSettings AS target
            USING (SELECT @UserID AS UserID) AS source
            ON target.UserID = source.UserID
            WHEN MATCHED THEN
                UPDATE SET Theme = @Theme,
                           DefaultCurrency     = @DefaultCurrency,
                           EnableNotifications = @EnableNotifications
            WHEN NOT MATCHED THEN
                INSERT (UserID, Theme, DefaultCurrency, EnableNotifications)
                VALUES (@UserID, @Theme, @DefaultCurrency, @EnableNotifications);
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID",              setting.UserID);
        cmd.Parameters.AddWithValue("@Theme",               setting.Theme);
        cmd.Parameters.AddWithValue("@DefaultCurrency",     setting.DefaultCurrency);
        cmd.Parameters.AddWithValue("@EnableNotifications", setting.EnableNotifications);
        await cmd.ExecuteNonQueryAsync();
    }
}