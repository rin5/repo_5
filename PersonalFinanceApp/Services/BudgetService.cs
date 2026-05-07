using PersonalFinanceApp.Core;
using PersonalFinanceApp.DataAccess;
using PersonalFinanceApp.DTOs;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.Services;

public class BudgetService
{
    private readonly BudgetRepository     _budgetRepo;
    private readonly CategoryRepository   _categoryRepo;

    public BudgetService()
    {
        _budgetRepo   = new BudgetRepository();
        _categoryRepo = new CategoryRepository();
    }

    // ── Schema check ───────────────────────────────────────────────────

    public Task<bool> IsMigrationDoneAsync() => _budgetRepo.IsMigrationDoneAsync();

    // ── Read API ───────────────────────────────────────────────────────

    public async Task<Budget?> GetByMonthYearAsync(int month, int year)
        => await _budgetRepo.GetByMonthYearAsync(Session.UserID, month, year);

    public async Task<Budget?> GetByIdAsync(int budgetId)
        => await _budgetRepo.GetByIdAsync(budgetId, Session.UserID);

    public async Task<BudgetAlertDto?> GetCurrentMonthAlertAsync()
        => await _budgetRepo.GetMonthlyAlertAsync(Session.UserID, DateTime.Today.Month, DateTime.Today.Year);

    public async Task<BudgetAlertDto?> GetAlertByMonthYearAsync(int month, int year)
        => await _budgetRepo.GetMonthlyAlertAsync(Session.UserID, month, year);

    public async Task<bool> IsCurrentMonthOverBudgetAsync()
    {
        int month = DateTime.Today.Month;
        int year  = DateTime.Today.Year;

        var summary = await GetBudgetSummaryAsync(month, year);
        if (summary is { HasBudget: true, IsOverBudget: true })
            return true;

        var categories = await _budgetRepo.GetCategoryBudgetsAsync(Session.UserID, month, year);
        return categories.Any(c => c.BudgetAmount > 0 && c.TotalSpent >= c.BudgetAmount);
    }

    public async Task<BudgetAlertDto?> GetBudgetSummaryAsync(int month, int year)
        => await _budgetRepo.GetMonthlySummaryAsync(Session.UserID, month, year);

    public async Task<List<BudgetCategoryDto>> GetCategoryOverviewAsync(
        int month, int year, decimal budgetTotal)
        => await _budgetRepo.GetCategoryBudgetsAsync(Session.UserID, month, year);

    public async Task<List<BudgetListItemDto>> GetBudgetListAsync(int year)
        => await _budgetRepo.GetBudgetListAsync(Session.UserID, year);

    public async Task<List<BudgetHistoryDto>> GetHistoryAsync(int year)
    {
        var budgets = await _budgetRepo.GetAllByYearAsync(Session.UserID, year);
        return budgets
            .OrderByDescending(b => b.Year * 100 + b.Month)
            .Select(b => new BudgetHistoryDto
            {
                Icon        = "📋",
                Action      = "Đặt ngân sách",
                Description = !string.IsNullOrWhiteSpace(b.Name)
                    ? $"{b.Name}: {b.Amount:#,##0} ₫"
                    : b.CategoryID.HasValue ? $"{b.Amount:#,##0} ₫ (danh mục)"
                    : $"Tháng {b.Month:D2}/{b.Year}: {b.Amount:#,##0} ₫",
                DateText    = $"Tháng {b.Month:D2}/{b.Year}",
                User        = Session.Username
            })
            .ToList();
    }

    // ── Write API ──────────────────────────────────────────────────────

    public async Task<(bool Success, string Message)> UpsertAsync(
        int month, int year, decimal amount)
    {
        if (amount <= 0)             return (false, "Ngân sách phải lớn hơn 0.");
        if (month < 1 || month > 12) return (false, "Tháng không hợp lệ.");
        if (year < 2000 || year > 2100) return (false, "Năm không hợp lệ.");

        await _budgetRepo.UpsertAsync(new Budget
        {
            UserID   = Session.UserID,
            Month    = month,
            Year     = year,
            Amount   = amount,
            FromDate = new DateTime(year, month, 1),
            ToDate   = new DateTime(year, month, DateTime.DaysInMonth(year, month))
        });
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Message)> UpsertFullAsync(Budget budget)
    {
        if (budget.Amount <= 0)
            return (false, "Ngân sách phải lớn hơn 0.");
        if (budget.Month < 1 || budget.Month > 12)
            return (false, "Tháng không hợp lệ.");
        if (budget.Year < 2000 || budget.Year > 2100)
            return (false, "Năm không hợp lệ.");
        if (budget.FromDate.HasValue && budget.ToDate.HasValue
            && budget.FromDate > budget.ToDate)
            return (false, "Ngày bắt đầu phải trước ngày kết thúc.");

        budget.UserID = Session.UserID;
        await _budgetRepo.UpsertAsync(budget);
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Message)> DeleteBudgetAsync(int budgetId)
    {
        await _budgetRepo.DeleteAsync(budgetId, Session.UserID);
        return (true, string.Empty);
    }

    // ── Category helpers ───────────────────────────────────────────────

    public async Task<List<Category>> GetExpenseCategoriesAsync()
        => await _categoryRepo.GetByTypeAsync(Session.UserID, AppConstants.CategoryType.Expense);

    public async Task<decimal> GetCategoryAvgSpendingAsync(int categoryId)
        => await _budgetRepo.GetCategoryAvgSpendingAsync(Session.UserID, categoryId);

    public async Task<decimal?> GetPreviousBudgetAmountAsync(
        int categoryId, int month, int year)
        => await _budgetRepo.GetPreviousBudgetAmountAsync(Session.UserID, categoryId, month, year);

    public async Task<List<BudgetCategoryDto>> GetOverBudgetCategoriesAsync(int month, int year)
    {
        var all = await _budgetRepo.GetCategoryBudgetsAsync(Session.UserID, month, year);
        return all.Where(c => c.BudgetAmount > 0 && c.TotalSpent >= c.BudgetAmount).ToList();
    }

    // ── RepeatMonthly / AutoRenew / CarryOver ──────────────────────────

    public async Task<bool> ProcessRepeatBudgetsAsync(int currentMonth, int currentYear)
    {
        if (!await _budgetRepo.IsMigrationDoneAsync()) return false;

        int prevMonth = currentMonth == 1 ? 12 : currentMonth - 1;
        int prevYear  = currentMonth == 1 ? currentYear - 1 : currentYear;

        var prevBudgets = await _budgetRepo.GetAllByYearAsync(Session.UserID, prevYear);
        var toRepeat    = prevBudgets
            .Where(b => b.Month == prevMonth && (b.RepeatMonthly || b.AutoRenew))
            .ToList();
        if (toRepeat.Count == 0) return false;

        var currentBudgets    = await _budgetRepo.GetAllByYearAsync(Session.UserID, currentYear);
        var currentForMonth   = currentBudgets.Where(b => b.Month == currentMonth).ToList();

        bool anyCreated = false;
        foreach (var prev in toRepeat)
        {
            bool exists = currentForMonth.Any(c =>
                (prev.CategoryID == null && c.CategoryID == null) ||
                (prev.CategoryID != null && c.CategoryID == prev.CategoryID));

            if (exists) continue;

            decimal amount = prev.Amount;
            if (prev.CarryOver)
            {
                decimal spent    = await _budgetRepo.GetCategoryMonthSpendingAsync(
                    Session.UserID, prev.CategoryID, prevMonth, prevYear);
                decimal leftover = prev.Amount - spent;
                if (leftover > 0) amount += leftover;
            }

            await _budgetRepo.UpsertAsync(new Budget
            {
                UserID        = Session.UserID,
                Month         = currentMonth,
                Year          = currentYear,
                Amount        = amount,
                Name          = prev.Name,
                CategoryID    = prev.CategoryID,
                PeriodType    = prev.PeriodType,
                FromDate      = new DateTime(currentYear, currentMonth, 1),
                ToDate        = new DateTime(currentYear, currentMonth,
                                    DateTime.DaysInMonth(currentYear, currentMonth)),
                AlertEnabled  = prev.AlertEnabled,
                Alert50       = prev.Alert50,
                Alert80       = prev.Alert80,
                Alert100      = prev.Alert100,
                RepeatMonthly = prev.RepeatMonthly,
                AutoRenew     = prev.AutoRenew,
                CarryOver     = prev.CarryOver
            });
            anyCreated = true;
        }
        return anyCreated;
    }
}
