using PersonalFinanceApp.Core;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.Services;
using PersonalFinanceApp.UI.Forms;

namespace PersonalFinanceApp.UI.Controls;

public partial class ProfileControl : UserControl
{
    private readonly AuthService   _authService   = new();
    private readonly ThemeService  _themeService;
    private readonly BackupService _backupService = new();

    // Parameterless ctor required by the WinForms designer.
    public ProfileControl() : this(new ThemeService()) { }

    public ProfileControl(ThemeService themeService, int initialTab = 0)
    {
        _themeService = themeService;
        InitializeComponent();
        tabMain.SelectedIndex = initialTab;
        if (!DesignMode)
        {
            ApplyStyles();
            ApplyModernUI();
        }
        WireEvents();
    }

    // ── Wire ───────────────────────────────────────────────────────────
    private void WireEvents()
    {
        Load += ProfileControl_Load;
        // Tab 1
        btnSaveProfile.Click   += btnSaveProfile_Click;
        btnUploadAvatar.Click  += btnUploadAvatar_Click;
        // Tab 2
        btnChangePassword.Click += btnChangePassword_Click;
        btnDeleteAccount.Click  += btnDeleteAccount_Click;
        // Tab 3
        tglTheme.CheckedChanged         += tglTheme_CheckedChanged;
        chkNotifications.CheckedChanged += chkNotifications_CheckedChanged;
        btnSaveCurrency.Click           += btnSaveCurrency_Click;
        btnBackupDB.Click       += btnBackupDB_Click;
        btnClearData.Click      += btnClearData_Click;
        btnClearCache.Click     += btnClearCache_Click;
    }

    // ── Load ───────────────────────────────────────────────────────────
    private async void ProfileControl_Load(object? sender, EventArgs e)
    {
        if (DesignMode) return;
        ThemeHelper.ApplyTheme(this, Session.Theme);
        ApplyStyles();
        ApplyModernUI();

        SetDefaultAvatar();

        var user = await _authService.GetCurrentUserAsync();
        if (user is not null)
        {
            txtUsernameDisplay.Text  = user.Username;
            txtEmail.Text            = user.Email ?? string.Empty;
            lblDisplayName.Text      = user.Username;
            lblCreatedAt.Text        = $"Thành viên từ {FormatHelper.FormatDate(user.CreatedAt)}";
            lblUserIdValue.Text = Session.UserID.ToString();

            if (user.AvatarData is { Length: > 0 })
            {
                using var ms = new System.IO.MemoryStream(user.AvatarData);
                picAvatar.Image?.Dispose();
                picAvatar.Image = Image.FromStream(ms);
            }
        }

        lblVersionValue.Text = Application.ProductVersion;

        await LoadSettingsAsync();
    }

    private void SetDefaultAvatar()
    {
        if (picAvatar.Image != null) return;
        bool isDark   = Colors.IsDark(Session.Theme);
        var  bgColor  = isDark ? Colors.Dark.GridHeader   : Colors.Light.GridHeader;
        var  fgColor  = isDark ? Colors.Dark.TextSecondary : Colors.Light.TextSecondary;
        int  size     = Math.Max(picAvatar.Width, 80);
        var  bmp      = new Bitmap(size, size);
        using var g   = System.Drawing.Graphics.FromImage(bmp);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.Clear(bgColor);
        using var font = new Font("Segoe UI", size * 0.42f, GraphicsUnit.Pixel);
        TextRenderer.DrawText(g, "👤", font, new Rectangle(0, 0, size, size),
            fgColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        picAvatar.Image = bmp;
    }

    private async Task LoadSettingsAsync()
    {
        var setting = await _themeService.GetSettingsAsync(Session.UserID);
        bool isDark  = (setting?.Theme ?? Session.Theme) == AppConstants.Theme.Dark;
        tglTheme.Checked  = isDark;
        lblThemeValue.Text = isDark ? "Tối" : "Sáng";

        string currency = setting?.DefaultCurrency ?? Session.DefaultCurrency;
        int idx = cmbDefaultCurrency.Items.IndexOf(currency);
        cmbDefaultCurrency.SelectedIndex = idx >= 0 ? idx : 0;

        // Tạm bỏ event handler khi load để tránh kích hoạt save
        chkNotifications.CheckedChanged -= chkNotifications_CheckedChanged;
        chkNotifications.Checked         = setting?.EnableNotifications ?? true;
        chkNotifications.CheckedChanged += chkNotifications_CheckedChanged;
    }

    // ── Tab 1 events ───────────────────────────────────────────────────
    private async void btnSaveProfile_Click(object? sender, EventArgs e)
    {
        await MessageHelper.TryExecuteAsync(async () =>
        {
            var (ok, msg) = await _authService.UpdateProfileAsync(
                Session.UserID,
                string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim());
            if (ok) MessageHelper.ShowSuccess("Đã cập nhật thông tin.");
            else    MessageHelper.ShowError(msg);
        }, "Cập nhật hồ sơ");
    }

    private async void btnUploadAvatar_Click(object? sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Title  = "Chọn ảnh đại diện",
            Filter = "Ảnh (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp"
        };
        if (ofd.ShowDialog() != DialogResult.OK) return;

        try
        {
            var img = Image.FromFile(ofd.FileName);
            picAvatar.Image?.Dispose();
            picAvatar.Image = img;

            // Persist to database
            byte[] raw = File.ReadAllBytes(ofd.FileName);
            await MessageHelper.TryExecuteAsync(async () =>
            {
                await _authService.UpdateAvatarAsync(Session.UserID, raw);
            }, "Lưu ảnh đại diện");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            MessageHelper.ShowError("Không thể tải ảnh. Vui lòng chọn file ảnh hợp lệ.");
        }
    }

    // ── Tab 2 events ───────────────────────────────────────────────────
    private async void btnChangePassword_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCurrentPassword.Text) ||
            string.IsNullOrWhiteSpace(txtNewPassword.Text))
        { MessageHelper.ShowError("Vui lòng nhập đầy đủ thông tin mật khẩu."); return; }

        if (txtNewPassword.Text != txtConfirmNewPwd.Text)
        { MessageHelper.ShowError("Mật khẩu mới và xác nhận không khớp."); return; }

        await MessageHelper.TryExecuteAsync(async () =>
        {
            var (ok, msg) = await _authService.ChangePasswordAsync(
                Session.UserID, txtCurrentPassword.Text, txtNewPassword.Text);
            if (ok)
            {
                MessageHelper.ShowSuccess("Đã đổi mật khẩu thành công.");
                txtCurrentPassword.Text = string.Empty;
                txtNewPassword.Text     = string.Empty;
                txtConfirmNewPwd.Text   = string.Empty;
            }
            else MessageHelper.ShowError(msg);
        }, "Đổi mật khẩu");
    }

    private async void btnDeleteAccount_Click(object? sender, EventArgs e)
    {
        if (!MessageHelper.ConfirmDanger(
                "Bạn có CHẮC CHẮN muốn xóa tài khoản?\nToàn bộ dữ liệu sẽ bị xóa vĩnh viễn.",
                "Xác nhận xóa tài khoản"))
            return;
        if (!MessageHelper.ConfirmDanger(
                "Xác nhận lần cuối: Thao tác này KHÔNG THỂ HOÀN TÁC.",
                "Xác nhận lần cuối"))
            return;

        await MessageHelper.TryExecuteAsync(async () =>
        {
            await _authService.DeleteAccountAsync(Session.UserID);
            MessageHelper.ShowInfo("Tài khoản đã được xóa.");
            new AuthForm().Show();
            FindForm()?.Close();
        }, "Xóa tài khoản");
    }

    // ── Tab 3 events ───────────────────────────────────────────────────
    private async void chkNotifications_CheckedChanged(object? sender, EventArgs e)
    {
        await MessageHelper.TryExecuteAsync(async () =>
        {
            await _themeService.SaveNotificationSettingAsync(
                Session.UserID, chkNotifications.Checked);
        }, "Lưu cài đặt thông báo");
    }

    private async void tglTheme_CheckedChanged(object? sender, EventArgs e)
    {
        string theme = tglTheme.Checked ? AppConstants.Theme.Dark : AppConstants.Theme.Light;
        lblThemeValue.Text = tglTheme.Checked ? "Tối" : "Sáng";

        await MessageHelper.TryExecuteAsync(async () =>
        {
            await _themeService.SaveThemeAsync(Session.UserID, theme);
            ThemeHelper.ApplyTheme(this, theme);
            ApplyStyles();
            ApplyModernUI();
        }, "Đổi giao diện");
    }

    private async void btnSaveCurrency_Click(object? sender, EventArgs e)
    {
        string currency = cmbDefaultCurrency.SelectedItem?.ToString() ?? AppConstants.Currency.VND;
        await MessageHelper.TryExecuteAsync(async () =>
        {
            await _themeService.SaveCurrencyAsync(Session.UserID, currency);
            MessageHelper.ShowSuccess($"Đã đặt tiền tệ mặc định: {currency}");
        }, "Lưu tiền tệ");
    }

    private async void btnBackupDB_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog
        {
            Title       = "Chọn nơi lưu file sao lưu",
            Filter      = "SQL Server Backup (*.bak)|*.bak",
            DefaultExt  = "bak",
            FileName    = $"PersonalFinanceDB_{DateTime.Today:yyyyMMdd}.bak"
        };
        if (sfd.ShowDialog() != DialogResult.OK) return;

        btnBackupDB.Enabled = false;
        btnBackupDB.Text    = "Đang sao lưu...";

        await MessageHelper.TryExecuteAsync(async () =>
        {
            var (ok, msg) = await _backupService.BackupDatabaseAsync(sfd.FileName);
            if (ok) MessageHelper.ShowSuccess($"Sao lưu thành công:\n{sfd.FileName}");
            else    MessageHelper.ShowError(msg);
        }, "Sao lưu");

        btnBackupDB.Enabled = true;
        btnBackupDB.Text    = "💾 Sao lưu ngay";
    }

    private async void btnClearData_Click(object? sender, EventArgs e)
    {
        if (!MessageHelper.ConfirmDanger(
                "Xóa TẤT CẢ giao dịch, tài khoản, ngân sách?\nThao tác KHÔNG THỂ HOÀN TÁC.",
                "Xác nhận xóa dữ liệu"))
            return;
        if (!MessageHelper.ConfirmDanger(
                "Xác nhận lần cuối — dữ liệu sẽ bị xóa vĩnh viễn.",
                "Xác nhận lần cuối"))
            return;

        await MessageHelper.TryExecuteAsync(async () =>
        {
            var (ok, msg) = await _backupService.ClearAllUserDataAsync(Session.UserID);
            if (ok) MessageHelper.ShowSuccess("Đã xóa toàn bộ dữ liệu.");
            else    MessageHelper.ShowError(msg);
        }, "Xóa dữ liệu");
    }

    private void btnClearCache_Click(object? sender, EventArgs e)
    {
        _backupService.ClearCache();
        MessageHelper.ShowSuccess("Cache đã được xóa. Dữ liệu sẽ tải lại lần sau.");
    }

    // ── Styles ─────────────────────────────────────────────────────────
    private void ApplyModernUI()
    {
        var accent = Colors.GetAccentPrimary(Session.Theme);
        var danger = Colors.IsDark(Session.Theme) ? Colors.Dark.Danger : Colors.Light.Danger;
        ButtonStyler.ApplyPrimary(btnSaveProfile,    accent);
        ButtonStyler.ApplyPrimary(btnChangePassword, accent);
        ButtonStyler.ApplyPrimary(btnSaveCurrency,   accent);
        ButtonStyler.ApplyPrimary(btnBackupDB,       accent);
        ButtonStyler.ApplyPrimary(btnDeleteAccount,  danger);
        ButtonStyler.ApplyPrimary(btnClearData,      danger);
        ButtonStyler.ApplySecondary(btnClearCache);
        ButtonStyler.ApplySecondary(btnUploadAvatar);
        // Ensure flat style so BackColor is honoured and not overridden by OS theme
        foreach (var btn in new[] { btnSaveProfile, btnChangePassword, btnSaveCurrency,
                                    btnBackupDB, btnDeleteAccount, btnClearData,
                                    btnClearCache, btnUploadAvatar })
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.UseVisualStyleBackColor   = false;
        }
    }

    private void ApplyStyles()
    {
        var t       = Session.Theme;
        bool isDark = Colors.IsDark(t);
        var bg      = Colors.GetBackground(t);
        var card    = Colors.GetCardBack(t);
        var input   = Colors.GetInputBack(t);
        var textPri = Colors.GetTextPrimary(t);
        var textSec = Colors.GetTextSecondary(t);
        var danger  = isDark ? Colors.Dark.Danger      : Colors.Light.Danger;
        var dangerL = isDark ? Colors.Dark.DangerLight  : Colors.Light.DangerLight;
        var gridHdr = isDark ? Colors.Dark.GridHeader   : Colors.Light.GridHeader;

        var accent   = Colors.GetAccentPrimary(t);
        var groupTxt = isDark ? Color.White : Colors.Light.TextPrimary;

        BackColor = bg;

        // GroupBox titles
        foreach (var grp in new[] {
            grpAvatarInfo, grpPersonalInfo,
            grpPasswordChange, grpDangerZone,
            grpTheme, grpCurrency, grpNotifications, grpBackup, grpSystemInfo })
            grp.ForeColor = groupTxt;

        // Tab control
        tabMain.BackColor = bg;

        // Tab 1
        grpAvatarInfo.BackColor      = card;
        grpPersonalInfo.BackColor    = card;
        picAvatar.BackColor          = isDark ? Colors.Dark.GridHeader : Colors.Light.GridHeader;
        lblDisplayName.ForeColor     = textPri;
        lblCreatedAt.ForeColor       = textSec;
        txtUsernameDisplay.BackColor = gridHdr;
        txtEmail.BackColor           = input;
        txtPhone.BackColor           = input;
        btnSaveProfile.BackColor     = accent;   btnSaveProfile.ForeColor    = Color.White;
        btnUploadAvatar.BackColor    = card;     btnUploadAvatar.ForeColor   = textPri;

        // Tab 2
        grpPasswordChange.BackColor  = card;
        grpDangerZone.BackColor      = dangerL;
        txtCurrentPassword.BackColor = input;
        txtNewPassword.BackColor     = input;
        txtConfirmNewPwd.BackColor   = input;
        lblDangerLabel.ForeColor     = danger;
        btnChangePassword.BackColor  = accent;   btnChangePassword.ForeColor = Color.White;
        btnDeleteAccount.BackColor   = danger;   btnDeleteAccount.ForeColor  = Color.White;

        // Tab 3
        grpTheme.BackColor              = card;
        grpCurrency.BackColor           = card;
        grpNotifications.BackColor      = card;
        grpBackup.BackColor             = card;
        cmbDefaultCurrency.BackColor    = input;
        lblThemeLabel.ForeColor         = textPri;
        lblThemeValue.ForeColor         = textSec;
        lblCurrencyLabel.ForeColor      = textSec;
        lblBackupLabel.ForeColor        = textSec;
        lblDangerSettingsLabel.ForeColor = textSec;
        chkNotifications.ForeColor      = textPri;
        btnSaveCurrency.BackColor       = accent;  btnSaveCurrency.ForeColor  = Color.White;
        btnBackupDB.BackColor           = accent;  btnBackupDB.ForeColor      = Color.White;
        btnClearData.BackColor          = danger;  btnClearData.ForeColor     = Color.White;
        btnClearCache.BackColor         = gridHdr; btnClearCache.ForeColor    = textPri;

        // System info (now in Tab 2)
        grpSystemInfo.BackColor   = card;
        lblVersionTitle.ForeColor = textPri;
        lblVersionValue.ForeColor = textSec;
        lblUserIdTitle.ForeColor  = textPri;
        lblUserIdValue.ForeColor  = textSec;
    }
}
