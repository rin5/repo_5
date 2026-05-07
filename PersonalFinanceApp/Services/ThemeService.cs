using PersonalFinanceApp.Core;
using PersonalFinanceApp.DataAccess;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.Services;

public class ThemeService
{
    private readonly SettingRepository _settingRepo;

    // Raised when the theme changes so MainForm can re-apply
    public event EventHandler<string>? ThemeChanged;

    public ThemeService()
    {
        _settingRepo = new SettingRepository();
    }

    public string CurrentTheme => Session.Theme;

    public async Task<string> LoadThemeAsync(int userId)
    {
        var setting = await _settingRepo.GetByUserAsync(userId);
        string theme = setting?.Theme ?? AppConstants.Theme.Light;
        Session.Theme = theme;
        Session.EnableNotifications = setting?.EnableNotifications ?? true;
        return theme;
    }

    public async Task SaveThemeAsync(int userId, string theme)
    {
        if (theme != AppConstants.Theme.Light &&
            theme != AppConstants.Theme.Dark)
            return;

        Session.Theme = theme;

        var setting = await _settingRepo.GetByUserAsync(userId)
                      ?? new UserSetting { UserID = userId };

        setting.Theme = theme;
        await _settingRepo.SaveAsync(setting);

        ThemeChanged?.Invoke(this, theme);
    }

    public async Task SaveCurrencyAsync(int userId, string currency)
    {
        Session.DefaultCurrency = currency;

        var setting = await _settingRepo.GetByUserAsync(userId)
                      ?? new UserSetting { UserID = userId };

        setting.DefaultCurrency = currency;
        await _settingRepo.SaveAsync(setting);
    }

    public async Task SaveNotificationSettingAsync(int userId, bool enable)
    {
        Session.EnableNotifications = enable;

        var setting = await _settingRepo.GetByUserAsync(userId)
                      ?? new UserSetting { UserID = userId };

        setting.EnableNotifications = enable;
        await _settingRepo.SaveAsync(setting);
    }

    public async Task<UserSetting?> GetSettingsAsync(int userId)
        => await _settingRepo.GetByUserAsync(userId);

    public void ToggleTheme()
    {
        Session.Theme = Session.Theme == AppConstants.Theme.Dark
            ? AppConstants.Theme.Light
            : AppConstants.Theme.Dark;
    }
}