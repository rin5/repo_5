using PersonalFinanceApp.Core;
using PersonalFinanceApp.DTOs;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.Services;
using PersonalFinanceApp.UI.Forms;

namespace PersonalFinanceApp.UI.Controls;

public partial class TransactionListControl : UserControl
{
    // ── State ──────────────────────────────────────────────────────────
    private int _currentPage = 1;
    private int _totalCount = 0;
    private RecurringControl? _recurringCtrl;

    private readonly TransactionService _txService = new();
    private readonly CategoryService _categoryService = new();
    private readonly AccountService _accountService = new();

    public TransactionListControl()
    {
        InitializeComponent();
        ApplyStyles();
        ApplyModernUI();
        WireEvents();
    }

    private void ApplyModernUI()
    {
        var t      = Session.Theme;
        var accent = Colors.GetAccentPrimary(t);
        var xfer   = Colors.GetTransfer(t);
        var danger = Colors.IsDark(t) ? Colors.Dark.Danger : Colors.Light.Danger;

        ButtonStyler.ApplyPrimary(btnAddTransaction, accent);
        ButtonStyler.ApplyPrimary(btnAddTransfer,    xfer);
        ButtonStyler.ApplyPrimary(btnApplyFilter,    accent);

        foreach (var btn in new[] { btnEditTransaction, btnDeleteTransaction,
                                    btnClearFilter, btnPrevPage, btnNextPage })
            ButtonStyler.ApplySecondary(btn);
    }

    private void WireEvents()
    {
        Load += TransactionListControl_Load;
        tabMain.SelectedIndexChanged += TabMain_SelectedIndexChanged;
        btnApplyFilter.Click += btnApplyFilter_Click;
        btnClearFilter.Click += btnClearFilter_Click;
        btnAddTransaction.Click += btnAddTransaction_Click;
        btnAddTransfer.Click += btnAddTransfer_Click;
        btnEditTransaction.Click += btnEditTransaction_Click;
        btnDeleteTransaction.Click += btnDeleteTransaction_Click;
        btnPrevPage.Click += btnPrevPage_Click;
        btnNextPage.Click += btnNextPage_Click;
        grdTransactions.SelectionChanged += grdTransactions_SelectionChanged;
        grdTransactions.CellDoubleClick += grdTransactions_CellDoubleClick;
        pnlActionBar.Resize += (_, _) =>
            lblTotalCount.Left = pnlActionBar.Width - lblTotalCount.Width - 8;
        pnlPagingBar.Resize += (_, _) =>
        {
            lblPageInfo.Left = (pnlPagingBar.Width - lblPageInfo.Width) / 2;
            btnNextPage.Left = pnlPagingBar.Width - btnNextPage.Width - 8;
        };
    }

    private void TabMain_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (tabMain.SelectedIndex != 1 || _recurringCtrl is not null) return;
        _recurringCtrl = new RecurringControl();
        _recurringCtrl.Dock = DockStyle.Fill;
        tabRecurring.Controls.Add(_recurringCtrl);
        ThemeHelper.ApplyTheme(_recurringCtrl, Session.Theme);
    }

    // ── Load ───────────────────────────────────────────────────────────
    private async void TransactionListControl_Load(object? sender, EventArgs e)
    {
        await LoadFiltersAsync();
        await LoadPageAsync(1);
    }

    private async Task LoadFiltersAsync()
    {
        var categories = await _categoryService.GetAllForUserAsync();
        cmbCategory.Items.Clear();
        cmbCategory.Items.Add("Tất cả danh mục");
        foreach (var c in categories)
            cmbCategory.Items.Add(c);
        cmbCategory.SelectedIndex = 0;

        var accounts = await _accountService.GetAllForUserAsync();
        cmbAccount.Items.Clear();
        cmbAccount.Items.Add("Tất cả tài khoản");
        foreach (var a in accounts)
            cmbAccount.Items.Add(a);
        cmbAccount.SelectedIndex = 0;
    }

    // ── Paging ─────────────────────────────────────────────────────────
    private async Task LoadPageAsync(int page)
    {
        _currentPage = page;
        var filter = BuildFilter();
        filter.Page = page;

        await MessageHelper.TryExecuteAsync(async () =>
        {
            var result = await _txService.GetPagedAsync(filter);
            _totalCount = result.TotalCount;

            GridHelper.BindTransactions(grdTransactions, result.Items, Session.Theme);

            lblTotalCount.Text = $"{_totalCount:N0} giao dịch";
            lblPageInfo.Text = $"Trang {result.Page} / {result.TotalPages}";
            btnPrevPage.Enabled = page > 1;
            btnNextPage.Enabled = result.HasMore;

            UpdateButtonStates();
        }, "Tải giao dịch");
    }

    // ── Filter builder ─────────────────────────────────────────────────
    private TransactionFilterDto BuildFilter()
    {
        int? typeValue = cmbType.SelectedIndex switch
        {
            1 => AppConstants.TransactionType.Income,
            2 => AppConstants.TransactionType.Expense,
            3 => AppConstants.TransactionType.Transfer,
            4 => AppConstants.TransactionType.Adjustment,
            _ => null
        };

        int? categoryId = cmbCategory.SelectedItem is Models.Category cat
            ? cat.CategoryID : null;
        int? accountId = cmbAccount.SelectedItem is Models.Account acc
            ? acc.AccountID : null;

        return new TransactionFilterDto
        {
            UserID = Session.UserID,
            StartDate = dtpFrom.Value.Date,
            EndDate = dtpTo.Value.Date,
            TransactionType = typeValue,
            CategoryID = categoryId,
            AccountID = accountId,
            SearchText = string.IsNullOrWhiteSpace(txtSearch.Text)
                              ? null : txtSearch.Text.Trim(),
            PageSize = AppConstants.PageSize
        };
    }

    // ── Events ─────────────────────────────────────────────────────────
    private async void btnApplyFilter_Click(object? sender, EventArgs e)
        => await LoadPageAsync(1);

    private async void btnClearFilter_Click(object? sender, EventArgs e)
    {
        dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        dtpTo.Value = DateTime.Today;
        cmbType.SelectedIndex = 0;
        cmbCategory.SelectedIndex = 0;
        cmbAccount.SelectedIndex = 0;
        txtSearch.Text = string.Empty;
        await LoadPageAsync(1);
    }

    private void btnAddTransaction_Click(object? sender, EventArgs e)
    {
        using var dlg = new TransactionForm();
        if (dlg.ShowDialog(this) == DialogResult.OK)
            _ = LoadPageAsync(_currentPage);
    }

    private void btnAddTransfer_Click(object? sender, EventArgs e)
    {
        using var dlg = new TransferForm();
        if (dlg.ShowDialog(this) == DialogResult.OK)
            _ = LoadPageAsync(_currentPage);
    }

    private void btnEditTransaction_Click(object? sender, EventArgs e)
        => _ = OpenEditDialogAsync();

    private async void btnDeleteTransaction_Click(object? sender, EventArgs e)
    {
        long txId = GridHelper.GetSelectedTransactionId(grdTransactions);
        if (txId <= 0) return;

        if (!MessageHelper.ConfirmDanger(
                "Bạn có chắc muốn xóa giao dịch này?\nThao tác không thể hoàn tác.",
                "Xác nhận xóa"))
            return;

        await MessageHelper.TryExecuteAsync(async () =>
        {
            await _txService.DeleteAsync(txId);
            await LoadPageAsync(_currentPage);
        }, "Xóa giao dịch");
    }

    private async void btnPrevPage_Click(object? sender, EventArgs e)
        => await LoadPageAsync(_currentPage - 1);

    private async void btnNextPage_Click(object? sender, EventArgs e)
        => await LoadPageAsync(_currentPage + 1);

    private void grdTransactions_SelectionChanged(object? sender, EventArgs e)
        => UpdateButtonStates();

    private void grdTransactions_CellDoubleClick(
        object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) _ = OpenEditDialogAsync();
    }

    // ── Helpers ────────────────────────────────────────────────────────
    private async Task OpenEditDialogAsync()
    {
        long txId = GridHelper.GetSelectedTransactionId(grdTransactions);
        if (txId <= 0) return;

        var tx = await _txService.GetByIdAsync(txId);
        if (tx is null)
        {
            MessageHelper.ShowError("Không tìm thấy giao dịch.");
            return;
        }

        using var dlg = new TransactionForm(tx);
        if (dlg.ShowDialog(this) == DialogResult.OK)
            await LoadPageAsync(_currentPage);
    }

    private void UpdateButtonStates()
    {
        bool has = grdTransactions.SelectedRows.Count > 0;
        btnEditTransaction.Enabled = has;
        btnDeleteTransaction.Enabled = has;
    }

    // ── Styles ─────────────────────────────────────────────────────────
    private void ApplyStyles()
    {
        var t       = Session.Theme;
        bool isDark = Colors.IsDark(t);
        var bg      = Colors.GetBackground(t);
        var card    = Colors.GetCardBack(t);
        var input   = Colors.GetInputBack(t);
        var textPri = Colors.GetTextPrimary(t);
        var textSec = Colors.GetTextSecondary(t);
        var accent  = Colors.GetAccentPrimary(t);
        var xfer    = Colors.GetTransfer(t);
        var danger  = isDark ? Colors.Dark.Danger     : Colors.Light.Danger;
        var dangerL = isDark ? Colors.Dark.DangerLight : Colors.Light.DangerLight;

        BackColor = bg;
        tabMain.BackColor    = bg;
        tabTransactions.BackColor = bg;
        tabRecurring.BackColor    = bg;

        // Filter bar
        pnlFilterBar.BackColor  = card;
        lblFromDate.ForeColor   = textSec;
        lblToDate.ForeColor     = textSec;
        cmbType.BackColor       = input;
        cmbCategory.BackColor   = input;
        cmbAccount.BackColor    = input;
        txtSearch.BackColor     = input;

        btnApplyFilter.BackColor = accent;
        btnApplyFilter.ForeColor = Color.White;
        btnClearFilter.BackColor = input;
        btnClearFilter.ForeColor = textSec;

        // Action bar
        btnAddTransaction.BackColor  = accent;
        btnAddTransaction.ForeColor  = Color.White;
        btnAddTransfer.BackColor     = xfer;
        btnAddTransfer.ForeColor     = Color.White;
        btnEditTransaction.BackColor = input;
        btnEditTransaction.ForeColor = textPri;
        btnDeleteTransaction.BackColor = dangerL;
        btnDeleteTransaction.ForeColor = danger;

        lblTotalCount.ForeColor = textSec;

        // Paging bar
        pnlPagingBar.BackColor  = card;
        btnPrevPage.BackColor   = input;
        btnPrevPage.ForeColor   = textSec;
        btnNextPage.BackColor   = input;
        btnNextPage.ForeColor   = textSec;
        lblPageInfo.ForeColor   = textSec;

        // Grid
        GridHelper.SetupTransactionColumns(grdTransactions);
        GridHelper.StyleGrid(grdTransactions, Session.Theme);
    }
}