using PersonalFinanceApp.Core;
using PersonalFinanceApp.DataAccess;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.Services;
using PersonalFinanceApp.UI.Forms;

namespace PersonalFinanceApp.UI.Controls;

public partial class AccountListControl : UserControl
{
    private readonly AccountService _accountService = new();
    private readonly DashboardRepository _dashRepo = new();

    public AccountListControl()
    {
        InitializeComponent();
        ApplyStyles();
        ApplyModernUI();
        WireEvents();
    }

    private void ApplyModernUI()
    {
        var accent = Colors.GetAccentPrimary(Session.Theme);
        var danger = Colors.IsDark(Session.Theme) ? Colors.Dark.Danger : Colors.Light.Danger;
        ButtonStyler.ApplyPrimary(btnAddAccount,    accent);
        ButtonStyler.ApplySecondary(btnEditAccount);
        ButtonStyler.ApplyPrimary(btnDeleteAccount, danger);
    }

    private void WireEvents()
    {
        Load += AccountListControl_Load;
        Resize += AccountListControl_Resize;
        btnAddAccount.Click += btnAddAccount_Click;
        btnEditAccount.Click += btnEditAccount_Click;
        btnDeleteAccount.Click += btnDeleteAccount_Click;
        grdAccounts.SelectionChanged += grdAccounts_SelectionChanged;
        grdAccounts.CellDoubleClick += grdAccounts_CellDoubleClick;
    }

    private async void AccountListControl_Load(object? sender, EventArgs e)
        => await LoadAllAsync();

    private void AccountListControl_Resize(object? sender, EventArgs e)
        => LayoutSummaryCards();

    // ── Data ───────────────────────────────────────────────────────────
    private async Task LoadAllAsync()
    {
        await MessageHelper.TryExecuteAsync(async () =>
        {
            var accounts = await _accountService.GetAllForUserAsync();
            var netWorth = await _dashRepo.GetNetWorthAsync(Session.UserID);

            GridHelper.BindAccounts(grdAccounts, accounts);

            lblAssetsAmt.Text = FormatHelper.FormatCurrency(netWorth.Assets);
            lblLiabilitiesAmt.Text = FormatHelper.FormatCurrency(netWorth.Liabilities);
            lblNetWorthAmt.Text = FormatHelper.FormatCurrency(netWorth.NetWorth);

            lblNetWorthAmt.ForeColor = netWorth.NetWorth >= 0
                ? Colors.GetIncome(Session.Theme)
                : (Colors.IsDark(Session.Theme) ? Colors.Dark.Danger : Colors.Light.Danger);

            UpdateButtonStates();
        }, "Tải tài khoản");
    }

    // ── Events ─────────────────────────────────────────────────────────
    private void btnAddAccount_Click(object? sender, EventArgs e)
    {
        using var dlg = new AccountForm();
        if (dlg.ShowDialog(this) == DialogResult.OK)
            _ = LoadAllAsync();
    }

    private void btnEditAccount_Click(object? sender, EventArgs e)
        => _ = OpenEditDialogAsync();

    private async void btnDeleteAccount_Click(object? sender, EventArgs e)
    {
        int id = GridHelper.GetSelectedAccountId(grdAccounts);
        if (id <= 0) return;

        if (!MessageHelper.ConfirmDanger(
                "Bạn có chắc muốn xóa tài khoản này?", "Xác nhận xóa"))
            return;

        await MessageHelper.TryExecuteAsync(async () =>
        {
            var (success, message) = await _accountService.DeleteAsync(id);
            if (success) await LoadAllAsync();
            else MessageHelper.ShowError(message);
        }, "Xóa tài khoản");
    }

    private void grdAccounts_SelectionChanged(object? sender, EventArgs e)
        => UpdateButtonStates();

    private void grdAccounts_CellDoubleClick(
        object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) _ = OpenEditDialogAsync();
    }

    private async Task OpenEditDialogAsync()
    {
        int id = GridHelper.GetSelectedAccountId(grdAccounts);
        if (id <= 0) return;

        var account = await _accountService.GetByIdAsync(id);
        if (account is null) { MessageHelper.ShowError("Không tìm thấy tài khoản."); return; }

        using var dlg = new AccountForm(account);
        if (dlg.ShowDialog(this) == DialogResult.OK)
            await LoadAllAsync();
    }

    private void UpdateButtonStates()
    {
        bool sel = grdAccounts.SelectedRows.Count > 0;
        btnEditAccount.Enabled = sel;
        btnDeleteAccount.Enabled = sel;
    }

    private void LayoutSummaryCards()
    {
        int total = pnlNetWorthSummary.Width;
        if (total <= 0) return;
        int gap = 12;
        int cardW = (total - gap * 2) / 3;
        int x = 0;
        foreach (var card in new[] { cardAssets, cardLiabilities, cardNetWorth })
        {
            card.Left = x; card.Top = 0;
            card.Width = cardW; card.Height = 86;
            x += cardW + gap;
        }
    }

    // ── Styles ─────────────────────────────────────────────────────────
    private void ApplyStyles()
    {
        BackColor = Colors.GetBackground(Session.Theme);

        // Summary cards
        bool isDark = Colors.IsDark(Session.Theme);
        cardAssets.BackColor      = isDark ? Colors.Dark.IncomeLight  : Colors.Light.IncomeLight;
        cardLiabilities.BackColor = isDark ? Colors.Dark.ExpenseLight : Colors.Light.ExpenseLight;
        cardNetWorth.BackColor    = Colors.GetCardBack(Session.Theme);

        lblAssetsTitle.ForeColor      = Colors.GetIncome(Session.Theme);
        lblAssetsAmt.ForeColor        = Colors.GetIncome(Session.Theme);
        lblLiabilitiesTitle.ForeColor = Colors.GetExpense(Session.Theme);
        lblLiabilitiesAmt.ForeColor   = Colors.GetExpense(Session.Theme);
        lblNetWorthTitle.ForeColor    = Colors.GetAccentPrimary(Session.Theme);

        // Action bar
        btnAddAccount.BackColor    = Colors.GetAccentPrimary(Session.Theme);
        btnAddAccount.ForeColor    = Color.White;
        btnEditAccount.BackColor   = Colors.GetInputBack(Session.Theme);
        btnEditAccount.ForeColor   = Colors.GetTextPrimary(Session.Theme);
        btnDeleteAccount.BackColor = isDark ? Colors.Dark.Danger : Colors.Light.Danger;
        btnDeleteAccount.ForeColor = Color.White;

        // Grid
        GridHelper.SetupAccountColumns(grdAccounts);
        GridHelper.StyleGrid(grdAccounts, Session.Theme);
    }
}