using PersonalFinanceApp.Core;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Models;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.Services;
using PersonalFinanceApp.UI.Forms;

namespace PersonalFinanceApp.UI.Controls;

public partial class RecurringControl : UserControl
{
    // ── Services ───────────────────────────────────────────────────────
    private readonly RecurringService _service = new();

    // ── Data ───────────────────────────────────────────────────────────
    private List<RecurringTransaction> _items = [];

    public RecurringControl()
    {
        InitializeComponent();
        ApplyStyles();
        ApplyModernUI();
        WireEvents();
    }

    private void ApplyModernUI()
    {
        ButtonStyler.ApplyPrimary(btnAdd, Colors.GetAccentPrimary(Session.Theme));
        ButtonStyler.ApplySecondary(btnEdit);
        ButtonStyler.ApplySecondary(btnToggle);
        ButtonStyler.ApplySecondary(btnDelete);
    }

    // ── Wire ───────────────────────────────────────────────────────────
    private void WireEvents()
    {
        Load += RecurringControl_Load;
        btnAdd.Click += BtnAdd_Click;
        btnEdit.Click += BtnEdit_Click;
        btnToggle.Click += BtnToggle_Click;
        btnDelete.Click += BtnDelete_Click;
        grdRecurring.SelectionChanged += Grid_SelectionChanged;
        grdRecurring.CellDoubleClick += Grid_CellDoubleClick;

        pnlActionBar.Resize += (_, _) =>
            lblCount.Left = pnlActionBar.Width - lblCount.Width - 8;
        pnlHeader.Resize += (_, _) =>
            btnAdd.Location = new Point(pnlHeader.Width - btnAdd.Width - 4, 13);
    }

    // ── Load ───────────────────────────────────────────────────────────
    private async void RecurringControl_Load(object? sender, EventArgs e)
        => await LoadDataAsync();

    private async Task LoadDataAsync()
    {
        await MessageHelper.TryExecuteAsync(async () =>
        {
            _items = await _service.GetAllAsync();
            BindGrid();
        }, "Tải danh sách định kỳ");
    }

    // ── Grid bind ─────────────────────────────────────────────────────
    private void BindGrid()
    {
        grdRecurring.Rows.Clear();
        foreach (var r in _items)
        {
            grdRecurring.Rows.Add(
                r.TypeName,
                r.AccountName,
                r.CategoryName,
                FormatHelper.FormatCurrency(r.Amount, r.Currency),
                r.FrequencyLabel,
                r.StartDate.ToString(AppConstants.DateFormat),
                r.NextRunDate.ToString(AppConstants.DateFormat),
                r.StatusLabel
            );
            grdRecurring.Rows[^1].Tag = r;
        }
        lblCount.Text = $"{_items.Count} quy tắc";
        UpdateActionButtons();
    }

    private void UpdateActionButtons()
    {
        bool has = SelectedRule is not null;
        btnEdit.Enabled = has;
        btnToggle.Enabled = has;
        btnDelete.Enabled = has;
        if (SelectedRule is { } rule)
            btnToggle.Text = rule.IsActive ? "⏸  Tạm dừng" : "▶  Kích hoạt";
    }

    private RecurringTransaction? SelectedRule
        => grdRecurring.CurrentRow?.Tag as RecurringTransaction;

    // ── Events ─────────────────────────────────────────────────────────
    private async void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var form = new RecurringForm();
        if (form.ShowDialog(this) == DialogResult.OK)
            await LoadDataAsync();
    }

    private async void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (SelectedRule is null) return;
        using var form = new RecurringForm(SelectedRule);
        if (form.ShowDialog(this) == DialogResult.OK)
            await LoadDataAsync();
    }

    private async void BtnToggle_Click(object? sender, EventArgs e)
    {
        if (SelectedRule is null) return;
        await MessageHelper.TryExecuteAsync(async () =>
        {
            var (ok, msg) = await _service.ToggleActiveAsync(
                SelectedRule.RecurringID, SelectedRule.IsActive);
            if (ok) await LoadDataAsync();
            else MessageHelper.ShowError(msg);
        }, "Thay đổi trạng thái");
    }

    private async void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (SelectedRule is null) return;
        var label = SelectedRule.Note ?? SelectedRule.TypeName;
        if (!MessageHelper.Confirm(
                $"Xóa quy tắc định kỳ '{label}'?\nCác giao dịch đã tạo sẽ không bị xóa.",
                "Xác nhận xóa"))
            return;

        await MessageHelper.TryExecuteAsync(async () =>
        {
            var (ok, msg) = await _service.DeleteAsync(SelectedRule.RecurringID);
            if (ok) await LoadDataAsync();
            else MessageHelper.ShowError(msg);
        }, "Xóa giao dịch định kỳ");
    }

    private void Grid_SelectionChanged(object? sender, EventArgs e)
        => UpdateActionButtons();

    private async void Grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || SelectedRule is null) return;
        using var form = new RecurringForm(SelectedRule);
        if (form.ShowDialog(this) == DialogResult.OK)
            await LoadDataAsync();
    }

    // ── Styles ─────────────────────────────────────────────────────────
    private void ApplyStyles()
    {
        bool isDark = Colors.IsDark(Session.Theme);
        var bg = isDark ? Colors.Dark.Background : Colors.Light.Background;
        var inputBack = isDark ? Colors.Dark.InputBack : Colors.Light.InputBack;
        var textPri = isDark ? Colors.Dark.TextPrimary : Colors.Light.TextPrimary;
        var textSec = isDark ? Colors.Dark.TextSecondary : Colors.Light.TextSecondary;
        var dangerBg = isDark ? Colors.Dark.DangerLight : Colors.Light.DangerLight;
        var dangerFg = isDark ? Colors.Dark.Danger : Colors.Light.Danger;
        var gridRow = isDark ? Colors.Dark.GridRow : Colors.Light.GridRow;
        var gridAlt = isDark ? Colors.Dark.GridRowAlt : Colors.Light.GridRowAlt;
        var gridHdr = isDark ? Colors.Dark.GridHeader : Colors.Light.GridHeader;
        var gridSel = isDark ? Colors.Dark.GridSelected : Colors.Light.GridSelected;
        var gridBord = isDark ? Colors.Dark.GridBorder : Colors.Light.GridBorder;

        BackColor = bg;
        pnlHeader.BackColor = bg;
        lblTitle.ForeColor = textPri;

        btnAdd.BackColor = Colors.GetAccentPrimary(Session.Theme);
        btnAdd.ForeColor = Color.White;

        pnlActionBar.BackColor = bg;
        btnEdit.BackColor = inputBack;
        btnEdit.ForeColor = textPri;
        btnToggle.BackColor = inputBack;
        btnToggle.ForeColor = textPri;
        btnDelete.BackColor = dangerBg;
        btnDelete.ForeColor = dangerFg;
        lblCount.ForeColor = textSec;

        grdRecurring.BackgroundColor = bg;
        grdRecurring.GridColor = gridBord;
        grdRecurring.DefaultCellStyle.BackColor = gridRow;
        grdRecurring.DefaultCellStyle.ForeColor = textPri;
        grdRecurring.DefaultCellStyle.SelectionBackColor = gridSel;
        grdRecurring.DefaultCellStyle.SelectionForeColor = textPri;
        grdRecurring.DefaultCellStyle.Font =
            new Font("Segoe UI", 9.5f);
        grdRecurring.AlternatingRowsDefaultCellStyle.BackColor = gridAlt;
        grdRecurring.ColumnHeadersDefaultCellStyle.BackColor = gridHdr;
        grdRecurring.ColumnHeadersDefaultCellStyle.ForeColor = textSec;
        grdRecurring.ColumnHeadersDefaultCellStyle.Font =
            new Font("Segoe UI", 9f, FontStyle.Bold);
        grdRecurring.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }
}