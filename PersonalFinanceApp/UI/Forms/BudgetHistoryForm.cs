using PersonalFinanceApp.Core;
using PersonalFinanceApp.DTOs;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.Services;

namespace PersonalFinanceApp.UI.Forms;

public partial class BudgetHistoryForm : Form
{
    private readonly BudgetService _budgetService = new();
    private List<BudgetListItemDto> _allData = [];
    private readonly int _defaultYear;

    public BudgetHistoryForm(int defaultYear)
    {
        _defaultYear = defaultYear;
        InitializeComponent();
        ApplyStyles();
        WireEvents();
    }

    private void WireEvents()
    {
        Load += async (_, _) =>
        {
            cmbYear.SelectedItem = _defaultYear.ToString();
            if (cmbYear.SelectedIndex < 0 && cmbYear.Items.Count > 0)
                cmbYear.SelectedIndex = cmbYear.Items.Count - 1;
            await LoadDataAsync();
        };
        btnFilter.Click += async (_, _) => await LoadDataAsync();
        btnClose.Click  += (_, _) => Close();
        dgvHistory.CellPainting += DgvHistory_CellPainting;
    }

    private async Task LoadDataAsync()
    {
        int year = int.TryParse(cmbYear.SelectedItem?.ToString(), out int y) ? y : DateTime.Today.Year;

        await MessageHelper.TryExecuteAsync(async () =>
        {
            _allData = await _budgetService.GetBudgetListAsync(year);
            BindGrid();
        }, "Tải lịch sử ngân sách");
    }

    private void BindGrid()
    {
        dgvHistory.Rows.Clear();
        foreach (var b in _allData.OrderByDescending(x => x.Year * 100 + x.Month))
        {
            int idx = dgvHistory.Rows.Add(
                $"Tháng {b.Month:D2}/{b.Year}",
                "Đặt ngân sách",
                b.CategoryName ?? "Tổng tháng",
                "—",
                FormatHelper.FormatCurrency(b.BudgetAmount),
                $"Đã chi: {FormatHelper.FormatCurrency(b.TotalSpent)}",
                Session.Username);
            dgvHistory.Rows[idx].Tag = b;
        }
    }

    private void DgvHistory_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dgvHistory.Rows[e.RowIndex].Tag is not BudgetListItemDto b) return;

        bool isDark = Colors.IsDark(Session.Theme);
        Color rowColor = b.ProgressPercent > 100
            ? Color.FromArgb(isDark ? 80 : 50, 239, 68, 68)
            : b.ProgressPercent >= 80
                ? Color.FromArgb(isDark ? 70 : 40, 245, 158, 11)
                : Color.Transparent;

        if (rowColor != Color.Transparent)
        {
            using var brush = new SolidBrush(rowColor);
            e.Graphics!.FillRectangle(brush, e.CellBounds);
        }

        e.PaintContent(e.CellBounds);
        e.Handled = true;
    }

    private void ApplyStyles()
    {
        var  t    = Session.Theme;
        bool dark = Colors.IsDark(t);
        var  accent = Colors.GetAccentPrimary(t);
        var  pri    = Colors.GetTextPrimary(t);
        var  sec    = Colors.GetTextSecondary(t);
        var  input  = Colors.GetInputBack(t);
        var  card   = Colors.GetCardBack(t);

        BackColor = Colors.GetBackground(t);

        pnlFilter.BackColor = card;
        lblYear.ForeColor   = sec;
        cmbYear.BackColor   = input; cmbYear.ForeColor = pri;

        ButtonStyler.ApplyPrimary(btnFilter, accent);
        btnFilter.BackColor = accent; btnFilter.ForeColor = Color.White;

        pnlBottom.BackColor = card;

        ButtonStyler.ApplySecondary(btnClose);
        btnClose.BackColor = dark ? Colors.Dark.Surface : Colors.Light.AccentLight;
        btnClose.ForeColor = pri;

        GridHelper.StyleGrid(dgvHistory, t);
        dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
    }
}
