using PersonalFinanceApp.Core;
using PersonalFinanceApp.DataAccess;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.Services;

public class RecurringService
{
    private readonly RecurringTransactionRepository _recurringRepo = new();
    private readonly TransactionRepository          _txRepo        = new();
    private readonly AccountRepository              _accountRepo   = new();

    // ── Read ───────────────────────────────────────────────────────────

    public async Task<List<RecurringTransaction>> GetAllAsync()
        => await _recurringRepo.GetAllForUserAsync(Session.UserID);

    // ── Startup processing ─────────────────────────────────────────────

    public async Task<(int Created, List<string> Errors)> ProcessDueAsync()
    {
        var today  = DateTime.Today;
        var due    = await _recurringRepo.GetDueAsync(Session.UserID, today);
        int created = 0;
        var errors  = new List<string>();

        foreach (var rule in due)
        {
            var runDate = rule.NextRunDate.Date;

            while (runDate <= today)
            {
                // Stop if EndDate was already passed
                if (rule.EndDate.HasValue && runDate > rule.EndDate.Value.Date)
                    break;

                bool alreadyExists = await _txRepo.RecurringTransactionExistsAsync(
                    rule.UserID, rule.AccountID, rule.Amount, rule.TransactionType,
                    runDate, rule.RecurringID);

                if (!alreadyExists)
                {
                    // Balance check for expense and transfer before hitting the DB trigger
                    if (rule.TransactionType is AppConstants.TransactionType.Expense
                                             or AppConstants.TransactionType.Transfer
                        && rule.AccountID.HasValue)
                    {
                        var account = await _accountRepo.GetByIdAsync(rule.AccountID.Value);
                        if (account is not null && account.Balance < rule.Amount)
                        {
                            errors.Add(
                                $"Giao dịch định kỳ '{rule.Note ?? rule.TypeName}' " +
                                $"ngày {runDate:dd/MM/yyyy}: Tài khoản '{account.AccountName}' " +
                                $"không đủ số dư ({account.Balance:#,##0} ₫ < {rule.Amount:#,##0} ₫).");
                            break;
                        }
                    }

                    var tx = BuildTransaction(rule, runDate);
                    try
                    {
                        await _txRepo.InsertAsync(tx);
                        created++;
                    }
                    catch (Exception ex)
                    {
                        errors.Add(
                            $"Lỗi tạo giao dịch định kỳ '{rule.Note ?? rule.TypeName}' " +
                            $"ngày {runDate:dd/MM/yyyy}: {ex.Message}");
                        break; // skip remaining periods for this rule on DB error
                    }
                }

                runDate = ComputeNextRunDate(runDate, rule.Frequency);
            }
            try
            {
                await _recurringRepo.UpdateNextRunDateAsync(
                    rule.RecurringID,
                    nextRunDate: runDate,
                    lastRunDate: today);
            }
            catch (Exception ex)
            {
                errors.Add(
                    $"Lỗi cập nhật lịch định kỳ '{rule.Note ?? rule.TypeName}': {ex.Message}");
                AppLogger.Error("RecurringService.UpdateNextRunDate failed", ex);
            }
        }

        return (created, errors);
    }

    // ── CRUD ───────────────────────────────────────────────────────────

    public async Task<(bool Success, string Message)> AddAsync(RecurringTransaction r)
    {
        r.UserID = Session.UserID;

        var (valid, msg) = await ValidateAsync(r);
        if (!valid) return (false, msg);

        // NextRunDate starts at StartDate
        r.NextRunDate = r.StartDate.Date;

        await _recurringRepo.InsertAsync(r);
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Message)> UpdateAsync(RecurringTransaction r)
    {
        r.UserID = Session.UserID;

        var (valid, msg) = await ValidateAsync(r);
        if (!valid) return (false, msg);

        await _recurringRepo.UpdateAsync(r);
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Message)> ToggleActiveAsync(int recurringId, bool currentState)
    {
        await _recurringRepo.SetActiveAsync(recurringId, Session.UserID, !currentState);
        var newState = !currentState ? "kích hoạt" : "tạm dừng";
        return (true, $"Đã {newState} giao dịch định kỳ.");
    }

    public async Task<(bool Success, string Message)> DeleteAsync(int recurringId)
    {
        await _recurringRepo.DeleteAsync(recurringId, Session.UserID);
        return (true, string.Empty);
    }

    // ── Private helpers ────────────────────────────────────────────────

    private static Transaction BuildTransaction(RecurringTransaction rule, DateTime date) => new()
    {
        UserID          = rule.UserID,
        TransactionType = rule.TransactionType,
        AccountID       = rule.AccountID,
        ToAccountID     = rule.ToAccountID,
        CategoryID      = rule.CategoryID,
        Amount          = rule.Amount,
        Currency        = rule.Currency,
        TransactionDate = date,
        Note            = rule.Note is { Length: > 0 }
                            ? $"[Định kỳ] {rule.Note}"
                            : $"[Định kỳ]"
    };

    public static DateTime ComputeNextRunDate(DateTime current, byte frequency) =>
        frequency switch
        {
            AppConstants.RecurringFrequency.Daily   => current.AddDays(1),
            AppConstants.RecurringFrequency.Weekly  => current.AddDays(7),
            AppConstants.RecurringFrequency.Monthly => current.AddMonths(1),
            _                                       => current.AddMonths(1)
        };

    private async Task<(bool Valid, string Message)> ValidateAsync(RecurringTransaction r)
    {
        if (r.Amount <= 0)
            return (false, "Số tiền phải lớn hơn 0.");

        if (r.StartDate == default)
            return (false, "Ngày bắt đầu không hợp lệ.");

        if (r.EndDate.HasValue && r.EndDate.Value.Date < r.StartDate.Date)
            return (false, "Ngày kết thúc phải sau ngày bắt đầu.");

        if (string.IsNullOrWhiteSpace(r.Currency))
            return (false, "Tiền tệ không hợp lệ.");

        switch (r.TransactionType)
        {
            case AppConstants.TransactionType.Income:
            case AppConstants.TransactionType.Expense:
                if (r.AccountID is null)
                    return (false, "Vui lòng chọn tài khoản.");
                if (r.CategoryID is null)
                    return (false, "Vui lòng chọn danh mục.");
                r.ToAccountID = null;
                break;

            case AppConstants.TransactionType.Transfer:
                if (r.AccountID is null || r.ToAccountID is null)
                    return (false, "Vui lòng chọn tài khoản nguồn và tài khoản đích.");
                if (r.AccountID == r.ToAccountID)
                    return (false, "Tài khoản nguồn và đích không được trùng nhau.");

                var from = await _accountRepo.GetByIdAsync(r.AccountID.Value);
                var to   = await _accountRepo.GetByIdAsync(r.ToAccountID.Value);
                if (from is not null && to is not null && from.Currency != to.Currency)
                    return (false, "Không thể chuyển khoản giữa hai tài khoản khác tiền tệ.");

                r.CategoryID = null;
                break;

            default:
                return (false, "Loại giao dịch không hợp lệ cho lịch định kỳ.");
        }

        return (true, string.Empty);
    }
}
