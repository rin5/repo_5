using PersonalFinanceApp.Core;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Helpers.UIEffects;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Models;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.Services;

namespace PersonalFinanceApp.UI.Forms;

public partial class TransferForm : Form
{
    private List<Account> _accounts = [];
    private readonly AccountService _accountService = new();
    private readonly TransactionService _txService = new();

    public bool TransferCompleted { get; private set; }

    public TransferForm()
    {
        InitializeComponent();
        ApplyStyles();
        ApplyModernUI();
        WireEvents();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        bool isDark = Resources.Colors.IsDark(Session.Theme);
        WindowEffects.EnableDarkMode(this, isDark);
        WindowEffects.EnableRoundedCorners(this, small: true);
        WindowEffects.EnableShadow(this);
    }

    private void ApplyModernUI()
    {
        RippleEffect.Attach(btnSave, Color.FromArgb(180, 255, 255, 255));
        InteractionEffects.Attach(btnSave, liftPx: 2f, pressScale: 0.97f);
        GlowAnimator.ApplyGlow(btnSave, Colors.GetAccentPrimary(Session.Theme), radius: 10, cornerRadius: 4);
        btnSave.Paint += (_, pe) =>
        {
            var b = new Rectangle(0, 0, btnSave.Width, btnSave.Height);
            GlowAnimator.DrawGlow(pe.Graphics, btnSave, b);
            RippleEffect.DrawRipples(pe.Graphics, btnSave, b, cornerRadius: 4);
        };

        RippleEffect.Attach(btnCancel, Color.FromArgb(80, 100, 100, 100));
        InteractionEffects.Attach(btnCancel, liftPx: 1f, pressScale: 0.98f);
        btnCancel.Paint += (_, pe) =>
            RippleEffect.DrawRipples(pe.Graphics, btnCancel,
                new Rectangle(0, 0, btnCancel.Width, btnCancel.Height), cornerRadius: 4);
    }

    private void WireEvents()
    {
        Load += TransferForm_Load;
        btnSave.Click += btnSave_Click;
        btnCancel.Click += btnCancel_Click;
        cmbFrom.SelectedIndexChanged += cmbFrom_SelectedIndexChanged;
        cmbTo.SelectedIndexChanged += cmbTo_SelectedIndexChanged;
        numAmount.ValueChanged += (_, _) => UpdateConvertedPreview();
        numExchangeRate.ValueChanged += (_, _) => UpdateConvertedPreview();
    }

    // ── Load ───────────────────────────────────────────────────────────
    private async void TransferForm_Load(object? sender, EventArgs e)
    {
        ThemeHelper.ApplyTheme(this, Session.Theme);
        await LoadAccountsAsync();
    }

    private async Task LoadAccountsAsync()
    {
        _accounts = await _accountService.GetAllForUserAsync();
        cmbFrom.Items.Clear();
        cmbTo.Items.Clear();
        foreach (var a in _accounts)
        { cmbFrom.Items.Add(a); cmbTo.Items.Add(a); }
        if (_accounts.Count >= 1) cmbFrom.SelectedIndex = 0;
        if (_accounts.Count >= 2) cmbTo.SelectedIndex = 1;
    }

    // ── Events ─────────────────────────────────────────────────────────
    private void cmbFrom_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbFrom.SelectedItem is Account from)
        {
            lblFromBalance.Text = $"Số dư: {FormatHelper.FormatCurrency(from.Balance, from.Currency)}";
            lblFromBalance.Visible = true;
        }
        else lblFromBalance.Visible = false;
        UpdateCurrencyConvertPanel();
    }

    private void cmbTo_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbTo.SelectedItem is Account to)
        {
            lblToBalance.Text = $"Số dư: {FormatHelper.FormatCurrency(to.Balance, to.Currency)}";
            lblToBalance.Visible = true;
        }
        else lblToBalance.Visible = false;
        UpdateCurrencyConvertPanel();
    }

    private void UpdateCurrencyConvertPanel()
    {
        if (cmbFrom.SelectedItem is not Account from || cmbTo.SelectedItem is not Account to)
        {
            pnlCurrencyConvert.Visible = false;
            return;
        }

        bool crossCurrency = from.Currency != to.Currency;
        pnlCurrencyConvert.Visible = crossCurrency;

        if (crossCurrency)
        {
            lblRateLabel.Text = $"Tỷ giá (1 {from.Currency} = ? {to.Currency}):";
            // Default rate: 1 USD → VND or inverse
            if (numExchangeRate.Value == 26339m || numExchangeRate.Value == 1m)
            {
                bool usdToVnd = from.Currency == "USD" && to.Currency == "VND";
                bool vndToUsd = from.Currency == "VND" && to.Currency == "USD";
                if (usdToVnd) numExchangeRate.Value = 26339m;
                else if (vndToUsd) numExchangeRate.Value = 0.0000379m; // 1/26339
            }
            UpdateConvertedPreview();
        }
    }

    private void UpdateConvertedPreview()
    {
        if (cmbTo.SelectedItem is not Account to) return;
        decimal dest = numAmount.Value * numExchangeRate.Value;
        lblConvertedPreview.Text = $"Nhận được: {FormatHelper.FormatCurrency(dest, to.Currency)}";
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        HideError();
        if (!ValidateForm()) return;

        btnSave.Enabled = false;
        btnSave.Text = "Đang xử lý...";

        var from = (Account)cmbFrom.SelectedItem!;
        var to   = (Account)cmbTo.SelectedItem!;

        if (from.Currency != to.Currency)
            await SaveCrossCurrencyTransferAsync(from, to);
        else
            await SaveSameCurrencyTransferAsync(from, to);

        btnSave.Enabled = true;
        btnSave.Text = "Chuyển khoản";
    }

    private async Task SaveSameCurrencyTransferAsync(Account from, Account to)
    {
        await MessageHelper.TryExecuteAsync(async () =>
        {
            var tx = new Transaction
            {
                UserID          = Session.UserID,
                TransactionType = AppConstants.TransactionType.Transfer,
                AccountID       = from.AccountID,
                ToAccountID     = to.AccountID,
                Amount          = numAmount.Value,
                Currency        = from.Currency,
                TransactionDate = dtpDate.Value.Date,
                Note            = string.IsNullOrWhiteSpace(txtNote.Text)
                                      ? null : txtNote.Text.Trim(),
                AdjustmentDelta = null,
                CategoryID      = null
            };
            var (success, message) = await _txService.AddAsync(tx);
            if (success)
            { TransferCompleted = true; DialogResult = DialogResult.OK; Close(); }
            else ShowError(message);
        }, "Chuyển khoản");
    }

    private async Task SaveCrossCurrencyTransferAsync(Account from, Account to)
    {
        await MessageHelper.TryExecuteAsync(async () =>
        {
            decimal sourceAmount = numAmount.Value;
            decimal destAmount   = Math.Round(sourceAmount * numExchangeRate.Value, 2);
            string  note         = string.IsNullOrWhiteSpace(txtNote.Text) ? string.Empty
                                   : " — " + txtNote.Text.Trim();
            string  date         = dtpDate.Value.ToString("dd/MM/yyyy");

            // Deduct from source account
            var (ok1, msg1, delta1) = await _txService.PrepareAdjustmentAsync(
                from.AccountID, from.Balance - sourceAmount);
            if (!ok1) { ShowError(msg1); return; }

            var txOut = new Transaction
            {
                UserID          = Session.UserID,
                TransactionType = AppConstants.TransactionType.Adjustment,
                AccountID       = from.AccountID,
                Amount          = Math.Abs(delta1),
                AdjustmentDelta = delta1,
                Currency        = from.Currency,
                TransactionDate = dtpDate.Value.Date,
                Note            = $"[Chuyển ngoại tệ → {to}]{note}  ({date})"
            };
            var (s1, m1) = await _txService.AddAsync(txOut);
            if (!s1) { ShowError(m1); return; }

            // Add to destination account
            var (ok2, msg2, delta2) = await _txService.PrepareAdjustmentAsync(
                to.AccountID, to.Balance + destAmount);
            if (!ok2) { ShowError(msg2); return; }

            var txIn = new Transaction
            {
                UserID          = Session.UserID,
                TransactionType = AppConstants.TransactionType.Adjustment,
                AccountID       = to.AccountID,
                Amount          = Math.Abs(delta2),
                AdjustmentDelta = delta2,
                Currency        = to.Currency,
                TransactionDate = dtpDate.Value.Date,
                Note            = $"[Chuyển ngoại tệ ← {from}]{note}  ({date})"
            };
            var (s2, m2) = await _txService.AddAsync(txIn);
            if (!s2) { ShowError(m2); return; }

            TransferCompleted = true;
            DialogResult = DialogResult.OK;
            Close();
        }, "Chuyển khoản ngoại tệ");
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    // ── Validation ─────────────────────────────────────────────────────
    private bool ValidateForm()
    {
        if (cmbFrom.SelectedItem is null)
        { ShowError("Vui lòng chọn tài khoản nguồn."); return false; }
        if (cmbTo.SelectedItem is null)
        { ShowError("Vui lòng chọn tài khoản đích."); return false; }
        var from = (Account)cmbFrom.SelectedItem;
        var to = (Account)cmbTo.SelectedItem;
        if (from.AccountID == to.AccountID)
        { ShowError("Tài khoản nguồn và đích không được trùng."); return false; }
        if (numAmount.Value <= 0)
        { ShowError("Số tiền phải lớn hơn 0."); return false; }
        if (from.Currency != to.Currency && numExchangeRate.Value <= 0)
        { ShowError("Vui lòng nhập tỷ giá quy đổi hợp lệ."); return false; }
        return true;
    }

    private void ShowError(string msg)
    { lblErrorLabel.Text = msg; lblErrorLabel.Visible = true; }

    private void HideError()
    { lblErrorLabel.Text = string.Empty; lblErrorLabel.Visible = false; }

    // ── Styles ─────────────────────────────────────────────────────────
    private void ApplyStyles()
    {
        var t    = Session.Theme;
        bool dark = Colors.IsDark(t);

        BackColor = Colors.GetBackground(t);

        pnlFormTitle.BackColor = Colors.GetTransfer(t);
        lblFormTitle.ForeColor = Color.White;

        var secondary  = Colors.GetTextSecondary(t);
        var inputBack  = Colors.GetInputBack(t);
        var textPrimary = Colors.GetTextPrimary(t);

        lblFromLabel.ForeColor   = secondary;
        lblToLabel.ForeColor     = secondary;
        lblAmountLabel.ForeColor = secondary;
        lblDateLabel.ForeColor   = secondary;
        lblNoteLabel.ForeColor   = secondary;

        lblFromBalance.ForeColor = secondary;
        lblToBalance.ForeColor   = secondary;
        lblErrorLabel.ForeColor  = dark ? Colors.Dark.Danger : Colors.Light.Danger;

        cmbFrom.BackColor        = inputBack;
        cmbFrom.ForeColor        = textPrimary;
        cmbTo.BackColor          = inputBack;
        cmbTo.ForeColor          = textPrimary;
        numAmount.BackColor      = inputBack;
        numAmount.ForeColor      = textPrimary;
        txtNote.BackColor        = inputBack;
        txtNote.ForeColor        = textPrimary;
        numExchangeRate.BackColor = inputBack;
        numExchangeRate.ForeColor = textPrimary;

        pnlCurrencyConvert.BackColor  = Colors.GetCardBack(t);
        lblRateLabel.ForeColor        = secondary;
        lblConvertedPreview.ForeColor = Colors.GetAccentPrimary(t);

        pnlButtons.BackColor = Colors.GetCardBack(t);

        btnSave.BackColor = Colors.GetTransfer(t);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.FlatAppearance.BorderSize = 0;

        btnCancel.BackColor = inputBack;
        btnCancel.ForeColor = textPrimary;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.FlatAppearance.BorderSize = 0;
    }
}