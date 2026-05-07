using PersonalFinanceApp.Core;
using PersonalFinanceApp.DataAccess;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.Services;

public class AccountService
{
    private readonly AccountRepository _accountRepo;
    private readonly ExchangeRateRepository _exchangeRepo;

    public AccountService()
    {
        _accountRepo = new AccountRepository();
        _exchangeRepo = new ExchangeRateRepository();
    }

    public async Task<List<Account>> GetAllForUserAsync()
        => await _accountRepo.GetAllByUserAsync(Session.UserID);

    public async Task<Account?> GetByIdAsync(int accountId)
        => await _accountRepo.GetByIdAsync(accountId);

    public async Task<List<AccountType>> GetAllTypesAsync()
        => await _accountRepo.GetAllTypesAsync();

    public async Task<List<ExchangeRate>> GetSupportedCurrenciesAsync()
        => await _exchangeRepo.GetAllAsync();

    public async Task<(bool Success, string Message)> AddAsync(Account account)
    {
        if (string.IsNullOrWhiteSpace(account.AccountName))
            return (false, "Tên tài khoản không được để trống.");

        account.AccountName = account.AccountName.Trim();
        account.UserID = Session.UserID;

        if (account.InitialBalance < 0)
            return (false, "Số dư ban đầu không được âm.");

        int id = await _accountRepo.InsertAsync(account);
        account.AccountID = id;

        return (true, string.Empty);
    }

    public async Task<(bool Success, string Message)> UpdateAsync(Account account)
    {
        if (string.IsNullOrWhiteSpace(account.AccountName))
            return (false, "Tên tài khoản không được để trống.");

        account.AccountName = account.AccountName.Trim();
        account.UserID = Session.UserID;

        await _accountRepo.UpdateAsync(account);
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Message)> DeleteAsync(int accountId)
    {
        bool hasTransactions = await _accountRepo.HasTransactionsAsync(accountId);
        if (hasTransactions)
            return (false,
                "Không thể xóa tài khoản đang có giao dịch. " +
                "Hãy xóa các giao dịch liên quan trước.");

        await _accountRepo.DeleteAsync(accountId, Session.UserID);
        return (true, string.Empty);
    }

    public async Task RebuildBalanceAsync(int accountId)
        => await _accountRepo.RebuildBalanceAsync(accountId);
}