using Microsoft.Data.SqlClient;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.DataAccess;

public class UserNoteRepository
{
    // ── Read ───────────────────────────────────────────────────────────

    public async Task<List<UserNote>> GetAllAsync(int userId)
    {
        const string sql = """
            SELECT NoteID, UserID, Title, Content, NoteDate, Category, IsRead, CreatedAt
            FROM UserNotes
            WHERE UserID = @UserID
            ORDER BY NoteDate DESC, CreatedAt DESC
            """;

        var list = new List<UserNote>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        await using var rdr  = await cmd.ExecuteReaderAsync();
        while (await rdr.ReadAsync())
            list.Add(MapRow(rdr));
        return list;
    }

    public async Task<List<UserNote>> GetDueUnreadAsync(int userId, DateTime asOfDate)
    {
        const string sql = """
            SELECT NoteID, UserID, Title, Content, NoteDate, Category, IsRead, CreatedAt
            FROM UserNotes
            WHERE UserID = @UserID AND NoteDate <= @AsOf AND IsRead = 0
            ORDER BY NoteDate ASC
            """;

        var list = new List<UserNote>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@AsOf",   asOfDate.Date);
        await using var rdr  = await cmd.ExecuteReaderAsync();
        while (await rdr.ReadAsync())
            list.Add(MapRow(rdr));
        return list;
    }

    // ── Write ──────────────────────────────────────────────────────────

    public async Task<int> AddAsync(UserNote note)
    {
        const string sql = """
            INSERT INTO UserNotes (UserID, Title, Content, NoteDate, Category, IsRead, CreatedAt)
            OUTPUT INSERTED.NoteID
            VALUES (@UserID, @Title, @Content, @NoteDate, @Category, 0, GETDATE())
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        AddParams(cmd, note);
        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task UpdateAsync(UserNote note)
    {
        const string sql = """
            UPDATE UserNotes
            SET Title = @Title, Content = @Content, NoteDate = @NoteDate,
                Category = @Category
            WHERE NoteID = @NoteID AND UserID = @UserID
            """;

        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        AddParams(cmd, note);
        cmd.Parameters.AddWithValue("@NoteID", note.NoteID);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(int noteId, int userId)
    {
        const string sql = "DELETE FROM UserNotes WHERE NoteID = @NoteID AND UserID = @UserID";
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@NoteID",  noteId);
        cmd.Parameters.AddWithValue("@UserID",  userId);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task MarkReadAsync(int noteId, int userId)
    {
        const string sql = "UPDATE UserNotes SET IsRead = 1 WHERE NoteID = @NoteID AND UserID = @UserID";
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@NoteID", noteId);
        cmd.Parameters.AddWithValue("@UserID", userId);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<List<string>> GetDistinctCategoriesAsync(int userId)
    {
        const string sql = """
            SELECT DISTINCT Category FROM UserNotes
            WHERE UserID = @UserID AND Category IS NOT NULL
            ORDER BY Category
            """;

        var list = new List<string>();
        await using var conn = await DatabaseConnection.GetOpenConnectionAsync();
        await using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserID", userId);
        await using var rdr  = await cmd.ExecuteReaderAsync();
        while (await rdr.ReadAsync())
            list.Add(rdr.GetString(0));
        return list;
    }

    // ── Helpers ────────────────────────────────────────────────────────

    private static UserNote MapRow(SqlDataReader r) => new()
    {
        NoteID    = r.GetInt32(0),
        UserID    = r.GetInt32(1),
        Title     = r.GetString(2),
        Content   = r.GetString(3),
        NoteDate  = r.GetDateTime(4),
        Category  = r.IsDBNull(5) ? null : r.GetString(5),
        IsRead    = r.GetBoolean(6),
        CreatedAt = r.GetDateTime(7)
    };

    private static void AddParams(SqlCommand cmd, UserNote note)
    {
        cmd.Parameters.AddWithValue("@UserID",   note.UserID);
        cmd.Parameters.AddWithValue("@Title",    note.Title);
        cmd.Parameters.AddWithValue("@Content",  note.Content);
        cmd.Parameters.AddWithValue("@NoteDate", note.NoteDate.Date);
        cmd.Parameters.AddWithValue("@Category",
            string.IsNullOrWhiteSpace(note.Category) ? DBNull.Value : (object)note.Category);
    }
}
