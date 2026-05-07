using PersonalFinanceApp.Core;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Helpers.UIEffects;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Models;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.Services;

namespace PersonalFinanceApp.UI.Forms;

public partial class AccountForm : Form
{
    // ── State ──────────────────────────────────────────────────────────
    private readonly Account? _editAccount;
    private readonly AccountService _accountService = new();
    public Account? SavedAccount { get; private set; }

    public AccountForm(Account? editAccount = null)
    {
        _editAccount = editAccount;
        InitializeComponent();
        ApplyStyles();
        ApplyModernUI();
        WireEvents();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        bool isDark = Resources.Colors.IsDark(Core.Session.Theme);
        WindowEffects.EnableDarkMode(this, isDark);
        WindowEffects.EnableRoundedCorners(this, small: true);
        WindowEffects.EnableShadow(this);
    }

    private void ApplyModernUI()
    {
        // Save button: ripple + lift + accent glow
        RippleEffect.Attach(btnSave, Color.FromArgb(180, 255, 255, 255));
        InteractionEffects.Attach(btnSave, liftPx: 2f, pressScale: 0.97f);
        GlowAnimator.ApplyGlow(btnSave, Colors.GetAccentPrimary(Session.Theme), radius: 10, cornerRadius: 4);
        btnSave.Paint += (_, pe) =>
        {
            var b = new Rectangle(0, 0, btnSave.Width, btnSave.Height);
            GlowAnimator.DrawGlow(pe.Graphics, btnSave, b);
            RippleEffect.DrawRipples(pe.Graphics, btnSave, b, cornerRadius: 4);
        };

        // Cancel button: ripple + subtle lift only
        RippleEffect.Attach(btnCancel, Color.FromArgb(80, 100, 100, 100));
        InteractionEffects.Attach(btnCancel, liftPx: 1f, pressScale: 0.98f);
        btnCancel.Paint += (_, pe) =>
            RippleEffect.DrawRipples(pe.Graphics, btnCancel,
                new Rectangle(0, 0, btnCancel.Width, btnCancel.Height), cornerRadius: 4);
    }

    private void WireEvents()
    {
        Load += AccountForm_Load;
        btnSave.Click += btnSave_Click;
        btnCancel.Click += btnCancel_Click;
    }

    // ── Load ───────────────────────────────────────────────────────────
    private async void AccountForm_Load(object? sender, EventArgs e)
    {
        ThemeHelper.ApplyTheme(this, Core.Session.Theme);
        Text = _editAccount is null ? "Thêm tài khoản" : "Sửa tài khoản";
        lblFormTitle.Text = _editAccount is null ? "Thêm tài khoản" : "Sửa tài khoản";

        await LoadAccountTypesAsync();
        await LoadCurrenciesAsync();
        PopulateEditData();
    }

    private async Task LoadAccountTypesAsync()
    {
        var types = await _accountService.GetAllTypesAsync();
        cmbAccountType.Items.Clear();
        foreach (var t in types)
            cmbAccountType.Items.Add(t);
        if (cmbAccountType.Items.Count > 0)
            cmbAccountType.SelectedIndex = 0;
    }

    private async Task LoadCurrenciesAsync()
    {
        var rates = await _accountService.GetSupportedCurrenciesAsync();
        cmbCurrency.Items.Clear();
        foreach (var r in rates)
            cmbCurrency.Items.Add(r.Currency);
        int idx = cmbCurrency.Items.IndexOf(Core.Session.DefaultCurrency);
        cmbCurrency.SelectedIndex = idx >= 0 ? idx : 0;
    }

    private void PopulateEditData()
    {
        if (_editAccount is null) return;

        txtAccountName.Text = _editAccount.AccountName;
        numInitBalance.Value = Math.Min(_editAccount.InitialBalance, numInitBalance.Maximum);
        numInitBalance.Enabled = false;
        lblBalanceLabel.Text = "Số dư ban đầu (không thể sửa)";

        for (int i = 0; i < cmbAccountType.Items.Count; i++)
        {
            if (cmbAccountType.Items[i] is AccountType at &&
                at.AccountTypeID == _editAccount.AccountTypeID)
            { cmbAccountType.SelectedIndex = i; break; }
        }

        int cidx = cmbCurrency.Items.IndexOf(_editAccount.Currency);
        if (cidx >= 0) cmbCurrency.SelectedIndex = cidx;
    }

    // ── Events ─────────────────────────────────────────────────────────
    private async void btnSave_Click(object? sender, EventArgs e)
    {
        if (!ValidateForm()) return;

        btnSave.Enabled = false;
        btnSave.Text = "Đang lưu...";

        await MessageHelper.TryExecuteAsync(async () =>
        {
            var account = BuildAccount();
            var result = _editAccount is null
                ? await _accountService.AddAsync(account)
                : await _accountService.UpdateAsync(account);

            if (result.Success)
            {
                SavedAccount = account;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageHelper.ShowError(result.Message);
            }
        }, "Lưu tài khoản");

        btnSave.Enabled = true;
        btnSave.Text = "Lưu";
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    // ── Helpers ────────────────────────────────────────────────────────
    private bool ValidateForm()
    {
        bool ok = true;

        if (string.IsNullOrWhiteSpace(txtAccountName.Text))
        { lblNameError.Text = "Tên tài khoản không được để trống."; lblNameError.Visible = true; ok = false; }
        else
        { lblNameError.Visible = false; }

        if (cmbAccountType.SelectedIndex < 0)
        { lblTypeError.Text = "Vui lòng chọn loại tài khoản."; lblTypeError.Visible = true; ok = false; }
        else
        { lblTypeError.Visible = false; }

        return ok;
    }

    private Account BuildAccount() => new()
    {
        AccountID = _editAccount?.AccountID ?? 0,
        UserID = Core.Session.UserID,
        AccountName = txtAccountName.Text.Trim(),
        AccountTypeID = ((AccountType)cmbAccountType.SelectedItem!).AccountTypeID,
        InitialBalance = _editAccount is null
                         ? numInitBalance.Value
                         : _editAccount.InitialBalance,
        Currency = cmbCurrency.SelectedItem?.ToString()
                         ?? Core.AppConstants.Currency.VND
    };

    // ── Styles ─────────────────────────────────────────────────────────
    private void ApplyStyles()
    {
        var t    = Session.Theme;
        bool dark = Colors.IsDark(t);

        BackColor = Colors.GetBackground(t);
        lblFormTitle.ForeColor = Colors.GetTextPrimary(t);

        lblNameLabel.ForeColor     = Colors.GetTextSecondary(t);
        lblTypeLabel.ForeColor     = Colors.GetTextSecondary(t);
        lblBalanceLabel.ForeColor  = Colors.GetTextSecondary(t);
        lblCurrencyLabel.ForeColor = Colors.GetTextSecondary(t);

        var danger = dark ? Colors.Dark.Danger : Colors.Light.Danger;
        lblNameError.ForeColor = danger;
        lblTypeError.ForeColor = danger;

        txtAccountName.BackColor = Colors.GetInputBack(t);
        txtAccountName.ForeColor = Colors.GetTextPrimary(t);
        cmbAccountType.BackColor = Colors.GetInputBack(t);
        cmbAccountType.ForeColor = Colors.GetTextPrimary(t);
        cmbCurrency.BackColor    = Colors.GetInputBack(t);
        cmbCurrency.ForeColor    = Colors.GetTextPrimary(t);
        numInitBalance.BackColor = Colors.GetInputBack(t);
        numInitBalance.ForeColor = Colors.GetTextPrimary(t);

        btnSave.BackColor = Colors.GetAccentPrimary(t);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.FlatAppearance.BorderSize = 0;

        btnCancel.BackColor = Colors.GetInputBack(t);
        btnCancel.ForeColor = Colors.GetTextPrimary(t);
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.FlatAppearance.BorderSize = 0;

        pnlButtons.BackColor = Colors.GetCardBack(t);
    }
}