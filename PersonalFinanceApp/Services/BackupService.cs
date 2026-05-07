using Microsoft.Data.SqlClient;
using PersonalFinanceApp.Core;

namespace PersonalFinanceApp.Services;

public class BackupService
{
    // ── Database backup ────────────────────────────────────────────────

    public async Task<(bool Success, string Message)> BackupDatabaseAsync(
        string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return (false, "Chưa chọn đường dẫn lưu file.");

        const string sql = """
            BACKUP DATABASE [PersonalFinanceDB]
            TO DISK = @FilePath
            WITH FORMAT, INIT,
                 NAME = N'PersonalFinanceDB Full Backup';
            """;

        try
        {
            // SQL Server service account cannot write to user folders.
            // Back up to the server's own backup directory first, then copy.
            string serverPath = await GetServerBackupPathAsync(Path.GetFileName(filePath));
            bool needCopy = !string.Equals(serverPath, filePath,
                StringComparison.OrdinalIgnoreCase);

            await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
            await using var cmd = new SqlCommand(sql, conn) { CommandTimeout = 120 };
            cmd.Parameters.AddWithValue("@FilePath", serverPath);
            await cmd.ExecuteNonQueryAsync();

            if (needCopy)
            {
                File.Copy(serverPath, filePath, overwrite: true);
                try { File.Delete(serverPath); } catch { /* cleanup best-effort */ }
            }
            return (true, string.Empty);
        }
        catch (SqlException ex)
        {
            return (false, $"Sao lưu thất bại: {ex.Message}");
        }
        catch (IOException ex)
        {
            return (false, $"Không thể sao chép file sao lưu: {ex.Message}");
        }
    }

    private async Task<string> GetServerBackupPathAsync(string fileName)
    {
        foreach (var prop in new[] { "InstanceDefaultBackupPath", "InstanceDefaultDataPath" })
        {
            try
            {
                string query = $"SELECT CAST(SERVERPROPERTY('{prop}') AS NVARCHAR(512))";
                await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
                await using var cmd  = new SqlCommand(query, conn);
                var dir = (await cmd.ExecuteScalarAsync())?.ToString();
                if (!string.IsNullOrEmpty(dir))
                    return Path.Combine(dir, fileName);
            }
            catch { /* try next property */ }
        }
        // Last resort: return original path and let SQL Server report the access error
        return fileName;
    }

    // ── Clear all user data ────────────────────────────────────────────

    public async Task<(bool Success, string Message)> ClearAllUserDataAsync(
        int userId)
    {
        const string sql = """
            DELETE FROM Transactions       WHERE UserID = @UserID;
            DELETE FROM RecurringTransactions WHERE UserID = @UserID;
            DELETE FROM Budgets            WHERE UserID = @UserID;
            DELETE FROM NetWorthSnapshots  WHERE UserID = @UserID;
            DELETE FROM CategorizationRules WHERE UserID = @UserID;
            DELETE FROM Accounts           WHERE UserID = @UserID;
            DELETE FROM Categories         WHERE UserID = @UserID;
            DELETE FROM UserSettings       WHERE UserID = @UserID;
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var tx   = (SqlTransaction)await conn.BeginTransactionAsync();
        try
        {
            await using var cmd = new SqlCommand(sql, conn, tx);
            cmd.Parameters.AddWithValue("@UserID", userId);
            await cmd.ExecuteNonQueryAsync();
            await tx.CommitAsync();
            return (true, string.Empty);
        }
        catch (SqlException ex)
        {
            await tx.RollbackAsync();
            AppLogger.Error("BackupService.ClearAllUserDataAsync failed", ex);
            return (false, $"Xóa dữ liệu thất bại: {ex.Message}");
        }
    }

    // ── Clear UI cache (in-memory) ─────────────────────────────────────

    public void ClearCache()
    {
        CacheInvalidated = true;
    }

    public bool CacheInvalidated { get; private set; }

    public void AcknowledgeCacheCleared()
    {
        CacheInvalidated = false;
    }
}