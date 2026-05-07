using Microsoft.Data.SqlClient;

namespace PersonalFinanceApp.Core;

public static class DatabaseConnection
{
    private const string ConnectionString =
         @"Data Source=.\SQLEXPRESS;
        Initial Catalog=PersonalFinanceDB;
        Integrated Security=True;
        TrustServerCertificate=True";

    public static SqlConnection GetConnection()
        => new SqlConnection(ConnectionString);

    public static async Task<SqlConnection> GetOpenConnectionAsync()
    {
        var conn = new SqlConnection(ConnectionString);
        await conn.OpenAsync();
        return conn;
    }

    public static bool CanConnect()
    {
        try
        {
            using var conn = new SqlConnection(ConnectionString);
            conn.Open();
            return true;
        }
        catch
        {
            return false;
        }
    }
}