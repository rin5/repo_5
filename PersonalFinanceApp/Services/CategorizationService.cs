using PersonalFinanceApp.Core;
using PersonalFinanceApp.DataAccess;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.Services;

public class CategorizationService
{
    private readonly CategorizationRuleRepository _repo = new();

    public async Task<int?> PredictCategoryAsync(string note)
    {
        if (string.IsNullOrWhiteSpace(note))
            return null;

        var rules = await _repo.GetActiveRulesAsync(Session.UserID);
        // Keywords are stored lowercase at insert time — no per-iteration ToLowerInvariant needed.
        var lower = note.ToLowerInvariant();

        foreach (var rule in rules)
        {
            if (lower.Contains(rule.Keyword))
                return rule.CategoryID;
        }

        return null;
    }

    public async Task<(bool Success, string Message)> AddRuleAsync(
        string keyword, int categoryId, int priority = 0)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return (false, "Từ khóa không được để trống.");

        if (keyword.Trim().Length < 2)
            return (false, "Từ khóa phải có ít nhất 2 ký tự.");

        var rule = new CategorizationRule
        {
            UserID     = Session.UserID,
            Keyword    = keyword.Trim().ToLowerInvariant(),
            CategoryID = categoryId,
            Priority   = priority,
            IsActive   = true
        };

        await _repo.InsertAsync(rule);
        return (true, string.Empty);
    }

    public async Task<List<(int RuleID, string Keyword, int CategoryID, string CategoryName, int Priority, bool IsSystem)>>
        GetUserRulesAsync()
        => await _repo.GetUserRulesWithCategoryAsync(Session.UserID);

    public async Task<(bool Success, string Message)> UpdateRuleAsync(
        int ruleId, string keyword, int categoryId, int priority)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return (false, "Từ khóa không được để trống.");

        if (keyword.Trim().Length < 2)
            return (false, "Từ khóa phải có ít nhất 2 ký tự.");

        await _repo.UpdateAsync(ruleId, Session.UserID,
            keyword.Trim().ToLowerInvariant(), categoryId, priority);
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Message)> DeleteRuleAsync(int ruleId)
    {
        await _repo.DeleteAsync(ruleId, Session.UserID);
        return (true, string.Empty);
    }
}
