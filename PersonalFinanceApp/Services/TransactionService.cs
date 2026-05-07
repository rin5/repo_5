using PersonalFinanceApp.Core;
using PersonalFinanceApp.DataAccess;
using PersonalFinanceApp.DTOs;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.Services;

public class TransactionService
{
    private readonly TransactionRepository _txRepo;
    private readonly AccountRepository _accountRepo;

    public TransactionService()
    {
        _txRepo = new TransactionRepository();
        _accountRepo = new AccountRepository();
    }

    // ── Read ───────────────────────────────────────────────────────────

    public async Task<PagedResult<Transaction>> GetPagedAsync(
        TransactionFilterDto filter)
    {
        filter.UserID = Session.UserID;
        return await _txRepo.GetPagedAsync(filter);
    }

    public async Task<List<Transaction>> GetRecentAsync(int top = 5)
        => await _txRepo.GetRecentAsync(Session.UserID, top);

    public async Task<Transaction?> GetByIdAsync(long transactionId)
        => await _txRepo.GetByIdAsync(transactionId, Session.UserID);

    // ── Add ────────────────────────────────────────────────────────────

    public async Task<(bool Success, string Message)> AddAsync(Transaction tx)
    {
        tx.UserID = Session.UserID;

        var (valid, msg) = await ValidateAsync(tx, isUpdate: false);
        if (!valid) return (false, msg);

        await _txRepo.InsertAsync(tx);
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Message, decimal Delta)>
        PrepareAdjustmentAsync(int accountId, decimal desiredBalance)
    {
        var account = await _accountRepo.GetByIdAsync(accountId);
        if (account is null)
            return (false, "Tài khoản không tồn tại.", 0);

        decimal delta = desiredBalance - account.Balance;

        if (delta == 0)
            return (false,
                "Số dư mong muốn bằng số dư hiện tại. Không cần điều chỉnh.",
                0);

        return (true, string.Empty, delta);
    }

    // ── Update ─────────────────────────────────────────────────────────

    public async Task<(bool Success, string Message)> UpdateAsync(Transaction tx)
    {
        tx.UserID = Session.UserID;

        var (valid, msg) = await ValidateAsync(tx, isUpdate: true);
        if (!valid) return (false, msg);

        await _txRepo.UpdateAsync(tx);
        return (true, string.Empty);
    }

    // ── Delete ─────────────────────────────────────────────────────────

    public async Task<(bool Success, string Message)> DeleteAsync(long transactionId)
    {
        await _txRepo.DeleteAsync(transactionId, Session.UserID);
        return (true, string.Empty);
    }

    // ── Validation ─────────────────────────────────────────────────────

    private async Task<(bool Valid, string Message)> ValidateAsync(
        Transaction tx, bool isUpdate)
    {
        if (tx.Amount <= 0)
            return (false, "Số tiền phải lớn hơn 0.");

        if (tx.TransactionDate == default)
            return (false, "Ngày giao dịch không hợp lệ.");

        if (string.IsNullOrWhiteSpace(tx.Currency))
            return (false, "Tiền tệ không hợp lệ.");

        switch (tx.TransactionType)
        {
            case AppConstants.TransactionType.Income:
            case AppConstants.TransactionType.Expense:
                if (tx.AccountID is null)
                    return (false, "Vui lòng chọn tài khoản.");

                if (tx.CategoryID is null)
                    return (false, "Vui lòng chọn danh mục.");

                // AdjustmentDelta must be null for type 1/2
                tx.AdjustmentDelta = null;
                tx.ToAccountID = null;
                break;

            case AppConstants.TransactionType.Transfer:
                if (tx.AccountID is null || tx.ToAccountID is null)
                    return (false, "Vui lòng chọn tài khoản nguồn và tài khoản đích.");

                if (tx.AccountID == tx.ToAccountID)
                    return (false, "Tài khoản nguồn và đích không được trùng nhau.");

                // Verify same currency (DB trigger also catches this)
                var from = await _accountRepo.GetByIdAsync(tx.AccountID.Value);
                var to = await _accountRepo.GetByIdAsync(tx.ToAccountID.Value);

                if (from is not null && to is not null &&
                    from.Currency != to.Currency)
                    return (false,
                        "Không thể chuyển khoản giữa hai tài khoản khác tiền tệ.");

                tx.CategoryID = null;
                tx.AdjustmentDelta = null;
                break;

            case AppConstants.TransactionType.Adjustment:
                if (tx.AccountID is null)
                    return (false, "Vui lòng chọn tài khoản.");

                if (tx.AdjustmentDelta is null)
                    return (false, "AdjustmentDelta phải được tính trước khi lưu.");

                tx.CategoryID = null;
                tx.ToAccountID = null;
                break;

            default:
                return (false, "Loại giao dịch không hợp lệ.");
        }

        return (true, string.Empty);
    }
}