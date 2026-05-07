using PersonalFinanceApp.Core;
using PersonalFinanceApp.DataAccess;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.Services;

public class UserNoteService
{
    private readonly UserNoteRepository _repo = new();

    public Task<List<UserNote>> GetAllAsync()
        => _repo.GetAllAsync(Session.UserID);

    public Task<List<UserNote>> GetDueUnreadAsync()
        => _repo.GetDueUnreadAsync(Session.UserID, DateTime.Today);

    public async Task<List<UserNote>> GetDueTodayUnreadAsync()
    {
        var all = await _repo.GetDueUnreadAsync(Session.UserID, DateTime.Today);
        return all.Where(n => n.NoteDate.Date == DateTime.Today).ToList();
    }

    public async Task<List<UserNote>> GetOverdueUnreadAsync()
    {
        var all = await _repo.GetDueUnreadAsync(Session.UserID, DateTime.Today);
        return all.Where(n => n.NoteDate.Date < DateTime.Today).ToList();
    }

    public async Task<(bool Ok, string Message)> AddAsync(
        string title, string content, DateTime noteDate, string? category)
    {
        if (string.IsNullOrWhiteSpace(title))
            return (false, "Tiêu đề không được để trống.");

        var note = new UserNote
        {
            UserID   = Session.UserID,
            Title    = title.Trim(),
            Content  = content.Trim(),
            NoteDate = noteDate.Date,
            Category = string.IsNullOrWhiteSpace(category) ? null : category.Trim()
        };

        await _repo.AddAsync(note);
        return (true, string.Empty);
    }

    public async Task<(bool Ok, string Message)> UpdateAsync(UserNote note)
    {
        if (string.IsNullOrWhiteSpace(note.Title))
            return (false, "Tiêu đề không được để trống.");

        await _repo.UpdateAsync(note);
        return (true, string.Empty);
    }

    public Task DeleteAsync(int noteId)
        => _repo.DeleteAsync(noteId, Session.UserID);

    public Task MarkReadAsync(int noteId)
        => _repo.MarkReadAsync(noteId, Session.UserID);

    public async Task<List<string>> GetDistinctCategoriesAsync()
    {
        var fromDb = await _repo.GetDistinctCategoriesAsync(Session.UserID);
        string[] defaults =
        [
            "Bảo hiểm",    "Cá nhân",            "Công việc",
            "Gia đình",    "Đầu tư",             "Du lịch",
            "Học tập",     "Hưu trí / Dài hạn",  "Kế hoạch tài chính",
            "Khác",        "Mua sắm",            "Mục tiêu",
            "Nhắc nhở",    "Sức khỏe",           "Tiết kiệm",
            "Thuế",        "Vay / Nợ"
        ];
        return fromDb
            .Union(defaults, StringComparer.OrdinalIgnoreCase)
            .OrderBy(x => x, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }
}
