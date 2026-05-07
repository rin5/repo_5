using PersonalFinanceApp.Core;
using PersonalFinanceApp.DataAccess;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.Services;

public class AuthService
{
    private readonly UserRepository _userRepo;
    private readonly SettingRepository _settingRepo;

    public AuthService()
    {
        _userRepo = new UserRepository();
        _settingRepo = new SettingRepository();
    }

    // ── Login ──────────────────────────────────────────────────────────

    public async Task<(bool Success, string Message)> LoginAsync(
        string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
            return (false, "Vui lòng nhập tên đăng nhập và mật khẩu.");

        var user = await _userRepo.GetByUsernameAsync(username.Trim());

        if (user is null)
            return (false, "Tên đăng nhập không tồn tại.");

        if (!PasswordHelper.VerifyPassword(password, user.PasswordHash))
            return (false, "Mật khẩu không đúng.");

        // Populate session
        Session.UserID = user.UserID;
        Session.Username = user.Username;
        Session.IsLoggedIn = true;

        // Load user settings into session
        var setting = await _settingRepo.GetByUserAsync(user.UserID);
        if (setting is not null)
        {
            Session.Theme = setting.Theme;
            Session.DefaultCurrency = setting.DefaultCurrency;
        }
        else
        {
            // Create default settings row on first login
            await _settingRepo.SaveAsync(new UserSetting
            {
                UserID = user.UserID,
                Theme = AppConstants.Theme.Light,
                DefaultCurrency = AppConstants.DefaultCurrency
            });
        }

        return (true, string.Empty);
    }

    // ── Register ───────────────────────────────────────────────────────

    public async Task<(bool Success, string Message)> RegisterAsync(
        string username, string password, string? email)
    {
        if (string.IsNullOrWhiteSpace(username))
            return (false, "Tên đăng nhập không được để trống.");

        username = username.Trim();

        if (username.Length < 3 || username.Length > 50)
            return (false, "Tên đăng nhập phải từ 3 đến 50 ký tự.");

        var (pwValid, pwMsg) = PasswordHelper.ValidateStrength(password);
        if (!pwValid)
            return (false, pwMsg);

        bool exists = await _userRepo.UsernameExistsAsync(username);
        if (exists)
            return (false, "Tên đăng nhập đã được sử dụng.");

        if (!string.IsNullOrWhiteSpace(email) &&
            !email.Contains('@'))
            return (false, "Email không hợp lệ.");

        var user = new User
        {
            Username = username,
            PasswordHash = PasswordHelper.HashPassword(password),
            Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim()
        };

        int newUserId = await _userRepo.InsertAsync(user);

        // Create default settings
        await _settingRepo.SaveAsync(new UserSetting
        {
            UserID = newUserId,
            Theme = AppConstants.Theme.Light,
            DefaultCurrency = AppConstants.DefaultCurrency
        });

        var accountRepo = new AccountRepository();
        await accountRepo.InsertAsync(new Account
        {
            UserID         = newUserId,
            AccountTypeID  = AppConstants.AccountTypeId.Cash,
            AccountName    = "Cash",
            InitialBalance = 0,
            Currency       = AppConstants.DefaultCurrency
        });

        return (true, string.Empty);
    }

    // ── Logout ─────────────────────────────────────────────────────────

    public void Logout()
    {
        Session.Clear();
    }

    // ── Profile ────────────────────────────────────────────────────────

    public async Task<(bool Success, string Message)> UpdateProfileAsync(
        int userId, string? email)
    {
        if (!string.IsNullOrWhiteSpace(email) && !email.Contains('@'))
            return (false, "Email không hợp lệ.");

        await _userRepo.UpdateProfileAsync(
            userId,
            string.IsNullOrWhiteSpace(email) ? null : email.Trim());

        return (true, string.Empty);
    }

    public async Task<(bool Success, string Message)> ChangePasswordAsync(
        int userId, string currentPassword, string newPassword)
    {
        var user = await _userRepo.GetByIdAsync(userId);
        if (user is null)
            return (false, "Không tìm thấy người dùng.");

        if (!PasswordHelper.VerifyPassword(currentPassword, user.PasswordHash))
            return (false, "Mật khẩu hiện tại không đúng.");

        var (valid, msg) = PasswordHelper.ValidateStrength(newPassword);
        if (!valid)
            return (false, msg);

        if (currentPassword == newPassword)
            return (false, "Mật khẩu mới phải khác mật khẩu hiện tại.");

        string newHash = PasswordHelper.HashPassword(newPassword);
        await _userRepo.UpdatePasswordAsync(userId, newHash);

        return (true, string.Empty);
    }

    public async Task<(bool Success, string Message)> DeleteAccountAsync(int userId)
    {
        await _userRepo.SoftDeleteAsync(userId);
        Session.Clear();
        return (true, string.Empty);
    }

    public async Task UpdateAvatarAsync(int userId, byte[] data)
        => await _userRepo.UpdateAvatarAsync(userId, data);

    public async Task<User?> GetCurrentUserAsync()
        => await _userRepo.GetByIdAsync(Session.UserID);
}