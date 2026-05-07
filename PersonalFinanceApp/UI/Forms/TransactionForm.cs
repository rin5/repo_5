using PersonalFinanceApp.Core;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Helpers.UIEffects;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Models;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.Services;

namespace PersonalFinanceApp.UI.Forms;

public partial class TransactionForm : Form
{
    // ── State ──────────────────────────────────────────────────────────
    private readonly Transaction? _editTransaction;
    private List<Account> _accounts = [];
    private List<Category> _categories = [];
    private decimal _currentAccountBalance;
    private bool _isPopulating; // suppresses category reload during PopulateEditData

    private readonly TransactionService    _txService           = new();
    private readonly AccountService        _accountService      = new();
    private readonly CategoryService       _categoryService     = new();
    private readonly CategorizationService _categorizationSvc   = new();

    public Transaction? SavedTransaction { get; private set; }

    public TransactionForm(Transaction? editTransaction = null)
    {
        _editTransaction = editTransaction;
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
        Load += TransactionForm_Load;
        btnSave.Click += btnSave_Click;
        btnCancel.Click += btnCancel_Click;
        cmbTransactionType.SelectedIndexChanged += cmbTransactionType_SelectedIndexChanged;
        cmbAccount.SelectedIndexChanged += cmbAccount_SelectedIndexChanged;
        numDesiredBalance.ValueChanged += numDesiredBalance_ValueChanged;
        txtNote.Leave += txtNote_Leave;
    }

    // ── Load ───────────────────────────────────────────────────────────
    private async void TransactionForm_Load(object? sender, EventArgs e)
    {
        ThemeHelper.ApplyTheme(this, Session.Theme);
        lblFormTitle.Text = _editTransaction is null ? "Thêm giao dịch" : "Sửa giao dịch";
        Text = lblFormTitle.Text;

        await LoadAccountsAsync();
        await LoadCurrenciesAsync();

        if (_editTransaction is not null)
        {
            // Pre-load the correct category type so PopulateEditData finds the category
            int catType = _editTransaction.TransactionType == AppConstants.TransactionType.Expense
                ? AppConstants.TransactionType.Expense
                : AppConstants.TransactionType.Income;
            await RefreshCategoriesAsync(catType);

            _isPopulating = true;
            PopulateEditData();
            _isPopulating = false;
        }
        else
        {
            await RefreshCategoriesAsync(AppConstants.TransactionType.Income);
            cmbTransactionType.SelectedIndex = 0;
        }
    }

    private async Task LoadAccountsAsync()
    {
        _accounts = await _accountService.GetAllForUserAsync();
        cmbAccount.Items.Clear();
        cmbToAccount.Items.Clear();
        foreach (var a in _accounts)
        { cmbAccount.Items.Add(a); cmbToAccount.Items.Add(a); }
        if (cmbAccount.Items.Count > 0) cmbAccount.SelectedIndex = 0;
    }

    private async Task LoadCurrenciesAsync()
    {
        var rates = await _accountService.GetSupportedCurrenciesAsync();
        cmbCurrency.Items.Clear();
        foreach (var r in rates)
            cmbCurrency.Items.Add(r.Currency);
        int idx = cmbCurrency.Items.IndexOf(Session.DefaultCurrency);
        cmbCurrency.SelectedIndex = idx >= 0 ? idx : 0;
    }

    private async Task RefreshCategoriesAsync(int categoryType)
    {
        _categories = await _categoryService.GetByTypeAsync(categoryType);
        cmbCategory.Items.Clear();
        foreach (var c in _categories)
            cmbCategory.Items.Add(c);
        // Không tự chọn sẵn để quy tắc phân loại có thể hoạt động.
        // Nếu ghi chú đã được nhập, thử gợi ý danh mục ngay.
        if (!string.IsNullOrWhiteSpace(txtNote?.Text))
            await TryAutoCategoryAsync();
    }

    /// <summary>
    /// Dùng quy tắc phân loại để gợi ý danh mục dựa trên nội dung ghi chú.
    /// Chỉ áp dụng khi chưa có danh mục nào được chọn.
    /// </summary>
    private async Task TryAutoCategoryAsync()
    {
        if (cmbCategory.SelectedItem is not null || string.IsNullOrWhiteSpace(txtNote.Text))
            return;

        int? categoryId = await _categorizationSvc.PredictCategoryAsync(txtNote.Text);
        if (categoryId is null) return;

        for (int i = 0; i < cmbCategory.Items.Count; i++)
        {
            if (cmbCategory.Items[i] is Category c && c.CategoryID == categoryId)
            {
                cmbCategory.SelectedIndex = i;
                break;
            }
        }
    }

    private void PopulateEditData()
    {
        if (_editTransaction is null) return;
        int typeIdx = _editTransaction.TransactionType - 1;
        if (typeIdx >= 0 && typeIdx < cmbTransactionType.Items.Count)
            cmbTransactionType.SelectedIndex = typeIdx;

        SelectComboById(cmbAccount, _accounts, a => a.AccountID == _editTransaction.AccountID);
        if (_editTransaction.ToAccountID.HasValue)
            SelectComboById(cmbToAccount, _accounts, a => a.AccountID == _editTransaction.ToAccountID);
        if (_editTransaction.CategoryID.HasValue)
            SelectComboById(cmbCategory, _categories, c => c.CategoryID == _editTransaction.CategoryID);

        numAmount.Value = Math.Min(_editTransaction.Amount, numAmount.Maximum);
        dtpDate.Value = _editTransaction.TransactionDate;
        txtNote.Text = _editTransaction.Note ?? string.Empty;
        int cidx = cmbCurrency.Items.IndexOf(_editTransaction.Currency);
        if (cidx >= 0) cmbCurrency.SelectedIndex = cidx;
    }

    // ── Events ─────────────────────────────────────────────────────────
    private async void cmbTransactionType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        int typeValue = cmbTransactionType.SelectedIndex + 1;
        bool isTransfer = typeValue == AppConstants.TransactionType.Transfer;
        bool isAdjustment = typeValue == AppConstants.TransactionType.Adjustment;
        bool needsCategory = typeValue == AppConstants.TransactionType.Income ||
                            typeValue == AppConstants.TransactionType.Expense;

        lblToAccountLabel.Visible = isTransfer;
        cmbToAccount.Visible = isTransfer;
        lblCategoryLabel.Visible = needsCategory;
        cmbCategory.Visible = needsCategory;
        lblDesiredBalanceLabel.Visible = isAdjustment;
        numDesiredBalance.Visible = isAdjustment;
        lblDeltaPreview.Visible = isAdjustment;
        numAmount.Enabled = !isAdjustment;
        lblAmountLabel.Text = isAdjustment
            ? "Số tiền điều chỉnh (tuyệt đối)"
            : "Số tiền *";

        // Skip reloading categories when we are pre-populating edit data — the correct
        // category list was already loaded before PopulateEditData() was called.
        if (needsCategory && !_isPopulating)
            await RefreshCategoriesAsync(typeValue);

        UpdateDeltaPreview();
    }

    private void cmbAccount_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbAccount.SelectedItem is Account selected)
            _currentAccountBalance = selected.Balance;
        UpdateDeltaPreview();
    }

    private void numDesiredBalance_ValueChanged(object? sender, EventArgs e)
        => UpdateDeltaPreview();

    /// <summary>
    /// Khi người dùng rời khỏi ô ghi chú, thử gợi ý danh mục theo quy tắc phân loại.
    /// </summary>
    private async void txtNote_Leave(object? sender, EventArgs e)
    {
        int typeIdx = cmbTransactionType.SelectedIndex + 1;
        bool needsCategory = typeIdx == AppConstants.TransactionType.Income ||
                             typeIdx == AppConstants.TransactionType.Expense;
        if (!needsCategory) return;

        await TryAutoCategoryAsync();
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        HideGeneralError();
        if (!ValidateForm()) return;

        btnSave.Enabled = false;
        btnSave.Text = "Đang lưu...";

        await MessageHelper.TryExecuteAsync(async () =>
        {
            var tx = BuildTransaction();

            if (tx.TransactionType == AppConstants.TransactionType.Adjustment)
            {
                var (ok, msg, delta) = await _txService.PrepareAdjustmentAsync(
                    tx.AccountID!.Value, numDesiredBalance.Value);
                if (!ok) { ShowGeneralError(msg); return; }
                tx.AdjustmentDelta = delta;
                tx.Amount = Math.Abs(delta);
            }

            var result = _editTransaction is null
                ? await _txService.AddAsync(tx)
                : await _txService.UpdateAsync(tx);

            if (result.Success)
            {
                SavedTransaction = tx;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                ShowGeneralError(result.Message);
            }
        }, "Lưu giao dịch");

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
        int typeValue = cmbTransactionType.SelectedIndex + 1;

        if (cmbAccount.SelectedItem is null)
        { ShowGeneralError("Vui lòng chọn tài khoản."); return false; }

        if (typeValue == AppConstants.TransactionType.Transfer)
        {
            if (cmbToAccount.SelectedItem is null)
            { ShowGeneralError("Vui lòng chọn tài khoản đích."); return false; }
            if (cmbAccount.SelectedItem == cmbToAccount.SelectedItem)
            { ShowGeneralError("Tài khoản nguồn và đích không được trùng."); return false; }
        }

        if ((typeValue == AppConstants.TransactionType.Income ||
             typeValue == AppConstants.TransactionType.Expense) &&
             cmbCategory.SelectedItem is null)
        { ShowGeneralError("Vui lòng chọn danh mục."); return false; }

        if (typeValue != AppConstants.TransactionType.Adjustment && numAmount.Value <= 0)
        { ShowGeneralError("Số tiền phải lớn hơn 0."); return false; }

        return true;
    }

    private Transaction BuildTransaction() => new()
    {
        TransactionID = _editTransaction?.TransactionID ?? 0,
        UserID = Session.UserID,
        TransactionType = cmbTransactionType.SelectedIndex + 1,
        AccountID = (cmbAccount.SelectedItem as Account)?.AccountID,
        ToAccountID = cmbTransactionType.SelectedIndex + 1 ==
                          AppConstants.TransactionType.Transfer
                          ? (cmbToAccount.SelectedItem as Account)?.AccountID : null,
        CategoryID = (cmbCategory.SelectedItem as Category)?.CategoryID,
        Amount = numAmount.Value,
        Currency = cmbCurrency.SelectedItem?.ToString() ?? Session.DefaultCurrency,
        TransactionDate = dtpDate.Value.Date,
        Note = string.IsNullOrWhiteSpace(txtNote.Text)
                          ? null : txtNote.Text.Trim()
    };

    private void UpdateDeltaPreview()
    {
        int typeValue = cmbTransactionType.SelectedIndex + 1;
        if (typeValue != AppConstants.TransactionType.Adjustment)
        { lblDeltaPreview.Visible = false; return; }

        decimal delta = numDesiredBalance.Value - _currentAccountBalance;
        lblDeltaPreview.Text = delta >= 0 ? $"+{delta:N0} ₫" : $"{delta:N0} ₫";
        lblDeltaPreview.ForeColor = delta >= 0
            ? Resources.Colors.Light.Income
            : Resources.Colors.Light.Expense;
        numAmount.Value = Math.Min(Math.Abs(delta), numAmount.Maximum);
    }

    private void ShowGeneralError(string msg)
    {
        lblGeneralError.Text = msg;
        lblGeneralError.Visible = true;
    }

    private void HideGeneralError()
    {
        lblGeneralError.Text = string.Empty;
        lblGeneralError.Visible = false;
    }

    private static void SelectComboById<T>(
        ComboBox combo, List<T> list, Func<T, bool> predicate)
    {
        for (int i = 0; i < list.Count; i++)
            if (predicate(list[i])) { combo.SelectedIndex = i; return; }
    }

    // ── Styles ─────────────────────────────────────────────────────────
    private void ApplyStyles()
    {
        var t    = Session.Theme;
        bool dark = Colors.IsDark(t);

        BackColor = Colors.GetBackground(t);

        pnlFormTitle.BackColor = dark ? Colors.Dark.Surface : Colors.Light.SidebarBack;
        lblFormTitle.ForeColor = Color.White;

        var secondary = Colors.GetTextSecondary(t);
        foreach (var lbl in new[] {
            lblTypeLabel, lblAccountLabel, lblToAccountLabel,
            lblCategoryLabel, lblAmountLabel, lblDesiredBalanceLabel,
            lblDateLabel, lblNoteLabel, lblCurrencyLabel })
            lbl.ForeColor = secondary;

        lblDeltaPreview.ForeColor = secondary;
        lblGeneralError.ForeColor = dark ? Colors.Dark.Danger : Colors.Light.Danger;

        var inputBack    = Colors.GetInputBack(t);
        var textPrimary  = Colors.GetTextPrimary(t);
        foreach (var cmb in new[] {
            cmbTransactionType, cmbAccount, cmbToAccount,
            cmbCategory, cmbCurrency })
        { cmb.BackColor = inputBack; cmb.ForeColor = textPrimary; }

        txtNote.BackColor          = inputBack;
        txtNote.ForeColor          = textPrimary;
        numAmount.BackColor        = inputBack;
        numAmount.ForeColor        = textPrimary;
        numDesiredBalance.BackColor = inputBack;
        numDesiredBalance.ForeColor = textPrimary;

        pnlButtons.BackColor = Colors.GetCardBack(t);

        btnSave.BackColor = Colors.GetAccentPrimary(t);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.FlatAppearance.BorderSize = 0;

        btnCancel.BackColor = inputBack;
        btnCancel.ForeColor = textPrimary;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.FlatAppearance.BorderSize = 0;
    }
}