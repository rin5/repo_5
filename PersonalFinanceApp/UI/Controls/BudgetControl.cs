using PersonalFinanceApp.Core;
using PersonalFinanceApp.DTOs;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.Services;
using PersonalFinanceApp.UI.Forms;

namespace PersonalFinanceApp.UI.Controls;

public partial class BudgetControl : UserControl
{
    private readonly BudgetService _budgetService = new();

    private List<BudgetListItemDto>  _budgetList    = [];
    private List<BudgetCategoryDto>  _categoryData  = [];
    private List<CategoryReportDto>  _budgetPieData = [];
    private int _hoveredPieIndex = -1;

    private enum BudgetMode { None, Total, Category }
    private BudgetMode _budgetMode;

    private bool _hasBudget;
    private (int Month, int Year)? _lastAutoRenewCheck;

    public BudgetControl()
    {
        InitializeComponent();
        if (DesignMode) return;
        ApplyStyles();
        ApplyModernUI();
        WireEvents();
    }

    // ── Initialization ─────────────────────────────────────────────────

    private void WireEvents()
    {
        Load += BudgetControl_Load;

        cmbPeriodType.SelectedIndexChanged  += cmbPeriodType_SelectedIndexChanged;
        btnView.Click                        += async (_, _) => await RefreshAllAsync();
        btnAddBudget.Click                   += btnAddBudget_Click;
        btnExport.Click                      += btnExport_Click;
        btnViewAllAlerts.Click               += btnViewAllAlerts_Click;
        btnViewAllHistory.Click              += btnViewAllHistory_Click;

        txtSearch.TextChanged                += (_, _) => FilterAndBindBudgetList();
        cmbStatusFilter.SelectedIndexChanged += (_, _) => FilterAndBindBudgetList();

        dgvCategory.CellPainting     += dgvCategory_CellPainting;
        dgvCategory.CellFormatting   += dgvCategory_CellFormatting;
        dgvBudgetList.CellPainting   += dgvBudgetList_CellPainting;
        dgvBudgetList.CellFormatting += dgvBudgetList_CellFormatting;
        dgvBudgetList.CellClick      += dgvBudgetList_CellClick;

        // Pie chart via ChartHelper — hover + resize support
        pnlPie.Paint      += pnlPie_Paint;
        pnlPie.MouseMove  += PnlPie_MouseMove;
        pnlPie.MouseLeave += PnlPie_MouseLeave;
        pnlPie.Resize     += (_, _) => pnlPie.Invalidate();
    }

    private async void BudgetControl_Load(object? sender, EventArgs e)
    {
        cmbPeriodType.SelectedIndex   = 0;
        cmbMonth.SelectedIndex        = DateTime.Today.Month - 1;
        cmbYear.SelectedItem          = DateTime.Today.Year.ToString();
        cmbStatusFilter.SelectedIndex = 0;
        await RefreshAllAsync();
    }

    // ── Data loading ───────────────────────────────────────────────────

    private async Task RefreshAllAsync()
    {
        await MessageHelper.TryExecuteAsync(async () =>
        {
            int month = cmbMonth.SelectedIndex + 1;
            int year  = GetSelectedYear();

            // Keep Session in sync so the notification bell reflects this period
            Session.BudgetAlertMonth = month;
            Session.BudgetAlertYear  = year;

            await TryAutoRenewAsync(month, year);

            // Load budget list first so mode can be detected and conflicts resolved
            _budgetList = await _budgetService.GetBudgetListAsync(year);
            await EnforceSingleModeAsync(month, year);

            var summary = await _budgetService.GetBudgetSummaryAsync(month, year);
            _hasBudget  = summary?.HasBudget ?? false;

            LoadBudgetSummaryCards(summary, month, year);
            await CalculateCategoryOverview(month, year, summary);
            GenerateWarnings(summary, month, year);
            FilterAndBindBudgetList();
            await LoadHistory(year);

            // Refresh the notification bell in MainForm to reflect the selected period
            if (Application.OpenForms.OfType<MainForm>().FirstOrDefault() is { } main)
                _ = main.RefreshNotificationBadgeAsync();
        }, "Tải ngân sách");
    }

    private async Task TryAutoRenewAsync(int month, int year)
    {
        if (_lastAutoRenewCheck == (month, year)) return;
        _lastAutoRenewCheck = (month, year);
        await _budgetService.ProcessRepeatBudgetsAsync(month, year);
    }
    private async Task EnforceSingleModeAsync(int month, int year)
    {
        var mb = _budgetList
            .Where(b => b.Month == month && b.Year == year)
            .ToList();

        bool hasTotal    = mb.Any(b => b.CategoryID == null);
        bool hasCategory = mb.Any(b => b.CategoryID != null);

        if (hasTotal && hasCategory)
        {
            // Safety: category mode wins — remove stale total budget
            foreach (var t in mb.Where(b => b.CategoryID == null))
                await _budgetService.DeleteBudgetAsync(t.BudgetID);
            hasTotal = false;
            _budgetList = await _budgetService.GetBudgetListAsync(year);
        }

        _budgetMode = hasCategory ? BudgetMode.Category :
                      hasTotal    ? BudgetMode.Total    : BudgetMode.None;
    }

    private async Task CleanupAfterSaveAsync(int month, int year, int? savedCategoryId)
    {
        var mb = _budgetList.Where(b => b.Month == month && b.Year == year).ToList();

        IEnumerable<BudgetListItemDto> toDelete = savedCategoryId.HasValue
            ? mb.Where(b => b.CategoryID == null)       // category saved → remove total
            : mb.Where(b => b.CategoryID != null);      // total saved    → remove categories

        foreach (var t in toDelete)
            await _budgetService.DeleteBudgetAsync(t.BudgetID);
    }

    // ── Summary Cards ──────────────────────────────────────────────────

    private void LoadBudgetSummaryCards(BudgetAlertDto? alert, int month, int year)
    {
        bool dark = Colors.IsDark(Session.Theme);
        var  t    = Session.Theme;

        if (_hasBudget)
        {
            decimal excess = (alert?.IsOverBudget ?? false) ? alert!.TotalSpent - alert.BudgetAmount : 0;
            SetCard(lblCard1Value, lblCard1Sub,
                FormatHelper.FormatCurrency(alert!.BudgetAmount), $"Tháng {month:D2}/{year}");
            SetCard(lblCard2Value, lblCard2Sub,
                FormatHelper.FormatCurrency(alert.TotalSpent), $"{alert.ProgressPercent}% ngân sách");
            SetCard(lblCard3Value, lblCard3Sub,
                FormatHelper.FormatCurrency(alert.Remaining),
                alert.Remaining >= 0 ? "An toàn" : "Đã vượt quá");
            SetCard(lblCard4Value, lblCard4Sub,
                FormatHelper.FormatCurrency(excess),
                alert.IsOverBudget ? "Đã vượt mức" : "Trong ngân sách");

            // Dynamic colors: green when safe, red when over budget
            lblCard3Value.ForeColor = alert.Remaining >= 0
                ? Colors.GetIncome(t)
                : (dark ? Colors.Dark.Danger : Colors.Light.Danger);
            lblCard4Value.ForeColor = alert.IsOverBudget
                ? (dark ? Colors.Dark.Danger : Colors.Light.Danger)
                : Colors.GetTextSecondary(t);
        }
        else
        {
            decimal totalSpent = alert?.TotalSpent ?? 0;
            SetCard(lblCard1Value, lblCard1Sub, "—", "Chưa đặt ngân sách");
            SetCard(lblCard2Value, lblCard2Sub,
                FormatHelper.FormatCurrency(totalSpent), "Chi tiêu thực tế");
            SetCard(lblCard3Value, lblCard3Sub, "—", "Chưa đặt ngân sách");
            SetCard(lblCard4Value, lblCard4Sub, "—", "Chưa đặt ngân sách");
            lblCard3Value.ForeColor = Colors.GetTextSecondary(t);
            lblCard4Value.ForeColor = Colors.GetTextSecondary(t);
        }
    }

    // ── Category Overview + Pie (budget distribution) ─────────────────

    private async Task CalculateCategoryOverview(int month, int year, BudgetAlertDto? summary)
    {
        decimal budgetTotal  = summary?.BudgetAmount ?? 0;
        decimal summarySpent = summary?.TotalSpent   ?? 0;

        _categoryData = await _budgetService.GetCategoryOverviewAsync(month, year, budgetTotal);
        _categoryData = _categoryData
            .Where(c => c.HasBudget || c.TotalSpent > 0)
            .ToList();

        bool isTotalMode    = _budgetMode == BudgetMode.Total;
        bool isCategoryMode = _budgetMode == BudgetMode.Category;

        var monthBudgets = _budgetList
            .Where(b => b.Month == month && b.Year == year)
            .ToList();

        decimal totalSpentAll = isTotalMode
            ? summarySpent
            : _categoryData.Sum(c => c.TotalSpent);

        // ── Card 5 ────────────────────────────────────────────────────
        bool dark5 = Colors.IsDark(Session.Theme);
        if (_hasBudget)
        {
            if (isCategoryMode)
            {
                int warnCount = _categoryData.Count(c => c.HasBudget && c.ProgressPercent >= 80);
                SetCard(lblCard5Value, lblCard5Sub, warnCount.ToString(), "danh mục cảnh báo");
                lblCard5Value.ForeColor = warnCount == 0
                    ? Colors.GetIncome(Session.Theme)
                    : (dark5 ? Colors.Dark.Warning : Colors.Light.Warning);
            }
            else
            {
                // Total mode: category warning count is not applicable
                SetCard(lblCard5Value, lblCard5Sub, "—", "Không áp dụng");
                lblCard5Value.ForeColor = Colors.GetTextSecondary(Session.Theme);
            }
        }
        else
        {
            SetCard(lblCard5Value, lblCard5Sub, "—", "Chưa đặt ngân sách");
            lblCard5Value.ForeColor = Colors.GetTextSecondary(Session.Theme);
        }

        // ── Pie data + group title (usage % moved here from pie center) ─
        decimal usedPct = 0;

        if (isCategoryMode)
        {
            // Category mode: pie = budget allocation per category
            var catBudgets     = monthBudgets.Where(b => b.CategoryID.HasValue).ToList();
            decimal totalCatBudget = catBudgets.Sum(b => b.BudgetAmount);

            _budgetPieData = catBudgets
                .Select(b => new CategoryReportDto
                {
                    CategoryID   = b.CategoryID!.Value,
                    CategoryName = b.CategoryName ?? $"Danh mục #{b.CategoryID}",
                    Total        = b.BudgetAmount,
                    Percentage   = totalCatBudget > 0
                        ? Math.Round(b.BudgetAmount / totalCatBudget * 100, 1) : 0
                })
                .ToList();

            usedPct = totalCatBudget > 0
                ? Math.Round(totalSpentAll / totalCatBudget * 100, 0) : 0;
        }
        else if (isTotalMode)
        {
            // Total mode: pie = expense distribution by category
            if (totalSpentAll > 0)
            {
                _budgetPieData = _categoryData
                    .Where(c => c.TotalSpent > 0)
                    .Select(c => new CategoryReportDto
                    {
                        CategoryID   = c.CategoryID,
                        CategoryName = c.CategoryName,
                        Total        = c.TotalSpent,
                        Percentage   = Math.Round(c.TotalSpent / totalSpentAll * 100, 1)
                    })
                    .ToList();
            }
            else
            {
                _budgetPieData = [new CategoryReportDto
                {
                    CategoryID   = 0,
                    CategoryName = "Tất cả danh mục",
                    Total        = budgetTotal,
                    Percentage   = 100
                }];
            }

            usedPct = budgetTotal > 0
                ? Math.Round(totalSpentAll / budgetTotal * 100, 0) : 0;
        }
        else
        {
            _budgetPieData = [];
        }

        // Show usage % in the group box title instead of the pie center
        grpPieChart.Text = _hasBudget && usedPct > 0
            ? $"Phân phối ngân sách  •  Đã chi {usedPct:0}%"
            : "Phân phối ngân sách";
        _hoveredPieIndex = -1;
        pnlPie.Invalidate();

        // ── Category DataGridView ──────────────────────────────────────
        bool isDark  = Colors.IsDark(Session.Theme);
        var grayFore = isDark ? Color.FromArgb(120, 120, 120) : Color.FromArgb(160, 160, 160);

        dgvCategory.Rows.Clear();

        // ── CASE 1: Total mode — exactly one row ───────────────────────
        if (isTotalMode)
        {
            var total = monthBudgets.FirstOrDefault(b => b.CategoryID == null);
            if (total == null) return;

            decimal spent     = total.TotalSpent;
            decimal budget    = total.BudgetAmount;
            decimal remaining = Math.Max(0, budget - spent);
            int pct = budget > 0
                ? (int)Math.Min(100, Math.Round(spent / budget * 100))
                : 0;

            int topIdx = dgvCategory.Rows.Add(
                "Tất cả danh mục",
                FormatHelper.FormatCurrency(budget),
                FormatHelper.FormatCurrency(spent),
                FormatHelper.FormatCurrency(remaining),
                pct);

            var topRow = dgvCategory.Rows[topIdx];
            topRow.Tag = new BudgetCategoryDto
            {
                CategoryName = "Tất cả danh mục",
                BudgetAmount = budget,
                TotalSpent   = spent
            };
            topRow.DefaultCellStyle.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            topRow.DefaultCellStyle.BackColor = isDark
                ? Color.FromArgb(50, 55, 80)
                : Color.FromArgb(228, 234, 252);
            topRow.DefaultCellStyle.ForeColor = isDark
                ? Color.FromArgb(200, 210, 235)
                : Color.FromArgb(35, 45, 100);

            string totalTip = "Ngân sách áp dụng cho tất cả danh mục";
            foreach (DataGridViewCell cell in topRow.Cells)
                cell.ToolTipText = totalTip;

            return;
        }

        // ── CASE 2: Category mode — one row per budget + totals ────────
        if (isCategoryMode)
        {
            var categoryBudgets = monthBudgets
                .Where(b => b.CategoryID.HasValue)
                .ToList();

            if (categoryBudgets.Count == 0)
            {
                int emptyIdx = dgvCategory.Rows.Add("Không có dữ liệu", "—", "—", "—", -1);
                dgvCategory.Rows[emptyIdx].Tag = null;
                foreach (DataGridViewCell cell in dgvCategory.Rows[emptyIdx].Cells)
                    cell.Style.ForeColor = grayFore;
                return;
            }

            decimal totalBudget = 0;
            decimal totalSpent  = 0;

            foreach (var b in categoryBudgets)
            {
                decimal remaining = Math.Max(0, b.BudgetAmount - b.TotalSpent);
                int pct = b.BudgetAmount > 0
                    ? (int)Math.Min(100, Math.Round(b.TotalSpent / b.BudgetAmount * 100))
                    : 0;

                int idx = dgvCategory.Rows.Add(
                    b.CategoryName ?? $"Danh mục #{b.CategoryID}",
                    FormatHelper.FormatCurrency(b.BudgetAmount),
                    FormatHelper.FormatCurrency(b.TotalSpent),
                    FormatHelper.FormatCurrency(remaining),
                    pct);

                dgvCategory.Rows[idx].Tag = new BudgetCategoryDto
                {
                    CategoryID   = b.CategoryID!.Value,
                    CategoryName = b.CategoryName ?? string.Empty,
                    BudgetAmount = b.BudgetAmount,
                    TotalSpent   = b.TotalSpent
                };

                totalBudget += b.BudgetAmount;
                totalSpent  += b.TotalSpent;
            }

            // Totals row — remaining is clamped to 0 (negative = overrun, shown via progress bar)
            decimal totalRemaining = Math.Max(0, totalBudget - totalSpent);
            int totalPct = totalBudget > 0
                ? (int)Math.Min(100, Math.Round(totalSpent / totalBudget * 100))
                : 0;

            int totalIdx = dgvCategory.Rows.Add(
                "Tổng cộng",
                FormatHelper.FormatCurrency(totalBudget),
                FormatHelper.FormatCurrency(totalSpent),
                FormatHelper.FormatCurrency(totalRemaining),
                totalPct);

            dgvCategory.Rows[totalIdx].Tag = "TOTAL";
            var totalRow = dgvCategory.Rows[totalIdx];
            totalRow.DefaultCellStyle.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            totalRow.DefaultCellStyle.BackColor = isDark
                ? Color.FromArgb(50, 55, 80)
                : Color.FromArgb(228, 234, 252);
            totalRow.DefaultCellStyle.ForeColor = isDark
                ? Color.FromArgb(200, 210, 235)
                : Color.FromArgb(35, 45, 100);
        }
    }

    // ── Pie chart paint via ChartHelper ────────────────────────────────

    private void pnlPie_Paint(object? sender, PaintEventArgs e)
        => ChartHelper.DrawPieChart(e.Graphics, pnlPie.Width, pnlPie.Height,
               _budgetPieData, Session.Theme, _hoveredPieIndex);
               // No center-text override: shows hovered slice % on hover,
               // or first slice info when idle — "đã chi" moved to group title

    private void PnlPie_MouseMove(object? sender, MouseEventArgs e)
    {
        int idx = ChartHelper.HitTestPie(e.X, e.Y, pnlPie.Width, pnlPie.Height, _budgetPieData);
        if (idx == _hoveredPieIndex) return;
        _hoveredPieIndex = idx;
        pnlPie.Invalidate();
    }

    private void PnlPie_MouseLeave(object? sender, EventArgs e)
    {
        if (_hoveredPieIndex < 0) return;
        _hoveredPieIndex = -1;
        pnlPie.Invalidate();
    }

    // ── Alerts ─────────────────────────────────────────────────────────

    private void GenerateWarnings(BudgetAlertDto? alert, int month, int year)
    {
        pnlAlertList.Controls.Clear();
        bool isDark  = Colors.IsDark(Session.Theme);
        var  danger  = isDark ? Colors.Dark.Danger  : Colors.Light.Danger;
        var  warn    = isDark ? Colors.Dark.Warning : Colors.Light.Warning;
        var  success = isDark ? Colors.Dark.Success : Colors.Light.Success;
        var  info    = Colors.GetTextSecondary(Session.Theme);

        if (!_hasBudget)
        {
            AddAlertItem("ℹ️ Chưa đặt ngân sách cho kỳ này.", info);
            return;
        }

        if (alert is { HasBudget: true })
        {
            if (alert.IsOverBudget)
            {
                decimal excess = alert.TotalSpent - alert.BudgetAmount;
                AddAlertItem($"🚨 Tổng vượt ngân sách {FormatHelper.FormatCurrency(excess)}!", danger);
            }
            else if (alert.ProgressPercent >= 80)
                AddAlertItem($"⚠️ Tổng đã dùng {alert.ProgressPercent}% ngân sách.", warn);
            else
                AddAlertItem($"✅ Tổng sử dụng {alert.ProgressPercent}% – Trong ngân sách.", success);
        }

        // Filter to current month/year only to avoid duplicate key when multiple months share the same CategoryID
        var budgetLookup = _budgetList
            .Where(b => b.CategoryID.HasValue && b.Month == month && b.Year == year)
            .ToDictionary(b => b.CategoryID!.Value, b => b);
        foreach (var cat in _categoryData.Where(c => c.HasBudget && c.TotalSpent > 0))
        {
            budgetLookup.TryGetValue(cat.CategoryID, out var budgetItem);
            if (budgetItem?.AlertEnabled == false) continue;

            bool a100 = budgetItem?.Alert100 ?? true;
            bool a80  = budgetItem?.Alert80  ?? true;
            bool a50  = budgetItem?.Alert50  ?? false;
            int  pct  = cat.ProgressPercent;

            if (pct >= 100 && a100)
                AddAlertItem($"🔴 {cat.CategoryName}: Vượt ngân sách ({pct}% – {FormatHelper.FormatCurrency(cat.TotalSpent - cat.BudgetAmount)})", danger);
            else if (pct >= 80 && a80)
                AddAlertItem($"🟡 {cat.CategoryName}: {pct}% ngân sách ({FormatHelper.FormatCurrency(cat.Remaining)} còn lại)", warn);
            else if (pct >= 50 && a50)
                AddAlertItem($"ℹ️ {cat.CategoryName}: {pct}% ngân sách", info);
        }
    }

    // ── Budget list ────────────────────────────────────────────────────

    private async Task LoadBudgetList(int year)
    {
        _budgetList = await _budgetService.GetBudgetListAsync(year);
        FilterAndBindBudgetList();
    }

    private void FilterAndBindBudgetList()
    {
        string search = txtSearch.Text.Trim();
        string status = cmbStatusFilter.SelectedItem?.ToString() ?? "Tất cả";

        var filtered = _budgetList
            .Where(b => string.IsNullOrEmpty(search)
                || b.DisplayName.Contains(search, StringComparison.OrdinalIgnoreCase)
                || b.TimeRange.Contains(search, StringComparison.OrdinalIgnoreCase)
                || (b.CategoryName ?? "").Contains(search, StringComparison.OrdinalIgnoreCase))
            .Where(b => status == "Tất cả" || b.Status == status)
            .ToList();

        dgvBudgetList.Rows.Clear();
        foreach (var b in filtered)
        {
            int idx = dgvBudgetList.Rows.Add(
                b.CategoryName ?? "Tổng tháng",
                FormatHelper.FormatCurrency(b.BudgetAmount),
                b.TimeRange,
                FormatHelper.FormatCurrency(b.TotalSpent),
                FormatHelper.FormatCurrency(b.Remaining),
                b.ProgressPercent,
                b.Status,
                "Sửa",
                "Xóa");
            dgvBudgetList.Rows[idx].Tag = b;
        }

        // Show empty-state label in list area when no data
        bool showEmpty = filtered.Count == 0;
        dgvBudgetList.Visible    = !showEmpty;
        _lblNoBudgetList.Visible = showEmpty;
    }

    private async Task LoadHistory(int year)
    {
        var history = await _budgetService.GetHistoryAsync(year);
        bool isDark = Colors.IsDark(Session.Theme);
        var textPri = Colors.GetTextPrimary(Session.Theme);
        var textSec = Colors.GetTextSecondary(Session.Theme);
        var itemBg  = isDark ? Colors.Dark.Surface : Colors.Light.CardBack;

        pnlHistoryList.SuspendLayout();
        pnlHistoryList.Controls.Clear();
        foreach (var h in history)
        {
            var item = new Panel
            {
                Dock = DockStyle.Top, Height = 52,
                Padding = new Padding(8, 4, 8, 4), BackColor = itemBg, Margin = new Padding(0, 0, 0, 1)
            };
            item.Controls.AddRange([
                new Label { Text=h.Icon, Font=new Font("Segoe UI",14F), AutoSize=false,
                    Size=new Size(34,34), Location=new Point(8,9),
                    TextAlign=ContentAlignment.MiddleCenter, ForeColor=textPri },
                new Label { Text=h.Description, Font=new Font("Segoe UI",9F,FontStyle.Bold),
                    ForeColor=textPri, AutoSize=false, Location=new Point(48,8), Size=new Size(260,18),
                    Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right },
                new Label { Text=h.DateText, Font=new Font("Segoe UI",8F),
                    ForeColor=textSec, AutoSize=false, Location=new Point(48,28), Size=new Size(260,16),
                    Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right }
            ]);
            pnlHistoryList.Controls.Add(item);
        }
        pnlHistoryList.ResumeLayout(true);
    }

    // ── Add / Edit ─────────────────────────────────────────────────────

    private async void btnAddBudget_Click(object? sender, EventArgs e)
    {
        int month = cmbMonth.SelectedIndex + 1;
        int year  = GetSelectedYear();
        using var form = new AddEditBudgetForm(month, year);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            _budgetList = await _budgetService.GetBudgetListAsync(year);
            await CleanupAfterSaveAsync(month, year, form.SavedCategoryID);
            await RefreshAllAsync();
        }
    }

    private async void dgvBudgetList_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        int editCol   = dgvBudgetList.Columns["colBudEdit"].Index;
        int deleteCol = dgvBudgetList.Columns["colBudDelete"].Index;
        if (e.ColumnIndex != editCol && e.ColumnIndex != deleteCol) return;
        if (dgvBudgetList.Rows[e.RowIndex].Tag is not BudgetListItemDto b) return;

        if (e.ColumnIndex == editCol)
        {
            using var form = new AddEditBudgetForm(b);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _budgetList = await _budgetService.GetBudgetListAsync(b.Year);
                await CleanupAfterSaveAsync(b.Month, b.Year, form.SavedCategoryID);
                await RefreshAllAsync();
            }
        }
        else
        {
            string label = b.CategoryName ?? "tháng";
            if (!MessageHelper.ConfirmDanger($"Xóa ngân sách {label} {b.Month:D2}/{b.Year}?")) return;
            await MessageHelper.TryExecuteAsync(async () =>
            {
                await _budgetService.DeleteBudgetAsync(b.BudgetID);
                await RefreshAllAsync();
            }, "Xóa ngân sách");
        }
    }

    private void btnExport_Click(object? sender, EventArgs e)
    {
        using var form = new BudgetExportForm(GetSelectedYear());
        form.ShowDialog(this);
    }

    private void btnViewAllAlerts_Click(object? sender, EventArgs e)
    {
        using var form = new BudgetAlertsForm(GetSelectedYear());
        form.ShowDialog(this);
    }

    private void btnViewAllHistory_Click(object? sender, EventArgs e)
    {
        using var form = new BudgetHistoryForm(GetSelectedYear());
        form.ShowDialog(this);
    }

    // ── Period filter ──────────────────────────────────────────────────

    private void cmbPeriodType_SelectedIndexChanged(object? sender, EventArgs e)
        => cmbMonth.Visible = cmbPeriodType.SelectedIndex != 1;

    // ── Category DGV painting ──────────────────────────────────────────

    private void dgvCategory_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (e.ColumnIndex != dgvCategory.Columns["colCatProgress"].Index) return;

        e.PaintBackground(e.ClipBounds, true);

        if (e.Value is int pct && pct < 0)
        {
            // -1 = no budget → draw "N/A"
            bool isDark = Colors.IsDark(Session.Theme);
            using var brush = new SolidBrush(isDark
                ? Color.FromArgb(110, 110, 110) : Color.FromArgb(160, 160, 160));
            using var sf = new StringFormat
                { Alignment=StringAlignment.Center, LineAlignment=StringAlignment.Center };
            e.Graphics!.DrawString("N/A", e.CellStyle.Font ?? dgvCategory.Font!,
                brush, e.CellBounds, sf);
            e.Handled = true;
            return;
        }

        int progress = e.Value is int p ? p : 0;
        bool dark    = Colors.IsDark(Session.Theme);
        Color fill   = progress >= 100
            ? (dark ? Colors.Dark.Danger  : Colors.Light.Danger)
            : progress >= 80
                ? (dark ? Colors.Dark.Warning : Colors.Light.Warning)
                : Colors.GetProgressFill(Session.Theme);
        DrawProgressBar(e.Graphics!, e.CellBounds, progress, fill,
            dark ? Colors.Dark.ProgressBack : Colors.Light.ProgressBack);
        e.Handled = true;
    }

    private void dgvBudgetList_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        bool isDark     = Colors.IsDark(Session.Theme);
        int  progressIdx = dgvBudgetList.Columns["colBudProgress"].Index;
        int  statusIdx   = dgvBudgetList.Columns["colBudStatus"].Index;

        if (e.ColumnIndex == progressIdx)
        {
            e.PaintBackground(e.ClipBounds, true);
            int pct = e.Value is int p ? p : 0;
            Color fill = pct >= 100
                ? (isDark ? Colors.Dark.Danger  : Colors.Light.Danger)
                : pct >= 80
                    ? (isDark ? Colors.Dark.Warning : Colors.Light.Warning)
                    : Colors.GetProgressFill(Session.Theme);
            DrawProgressBar(e.Graphics!, e.CellBounds, pct, fill,
                isDark ? Colors.Dark.ProgressBack : Colors.Light.ProgressBack);
            e.Handled = true;
            return;
        }

        if (e.ColumnIndex == statusIdx && e.Value is string status)
        {
            e.PaintBackground(e.ClipBounds, true);
            Color fc = status switch
            {
                "Vượt ngân sách" => isDark ? Colors.Dark.Danger  : Colors.Light.Danger,
                "Cảnh báo"       => isDark ? Colors.Dark.Warning : Colors.Light.Warning,
                _                => isDark ? Colors.Dark.Success : Colors.Light.Success
            };
            using var brush = new SolidBrush(fc);
            using var sf = new StringFormat
                { Alignment=StringAlignment.Center, LineAlignment=StringAlignment.Center };
            e.Graphics!.DrawString(status, e.CellStyle.Font ?? dgvBudgetList.Font!,
                brush, e.CellBounds, sf);
            e.Handled = true;
        }
    }

    private void dgvCategory_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        int remainIdx = dgvCategory.Columns["colCatRemain"]?.Index ?? -1;
        if (e.ColumnIndex != remainIdx) return;
        if (dgvCategory.Rows[e.RowIndex].Tag is not BudgetCategoryDto cat) return;

        bool dark = Colors.IsDark(Session.Theme);
        decimal rem = cat.Remaining;
        e.CellStyle!.ForeColor = rem > 0
            ? Colors.GetIncome(Session.Theme)
            : rem < 0 ? (dark ? Colors.Dark.Danger : Colors.Light.Danger)
            : Colors.GetTextSecondary(Session.Theme);
    }

    private void dgvBudgetList_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        int remainIdx = dgvBudgetList.Columns["colBudRemain"]?.Index ?? -1;
        if (e.ColumnIndex != remainIdx) return;
        if (dgvBudgetList.Rows[e.RowIndex].Tag is not BudgetListItemDto item) return;

        bool dark = Colors.IsDark(Session.Theme);
        decimal rem = item.Remaining;
        e.CellStyle!.ForeColor = rem > 0
            ? Colors.GetIncome(Session.Theme)
            : rem < 0 ? (dark ? Colors.Dark.Danger : Colors.Light.Danger)
            : Colors.GetTextSecondary(Session.Theme);
    }

    private static void DrawProgressBar(
        Graphics g, Rectangle cell, int percent, Color fill, Color back)
    {
        const int margin = 6;
        var bar = new Rectangle(cell.X+margin, cell.Y+(cell.Height-10)/2,
                                cell.Width-margin*2, 10);
        using var bgBrush = new SolidBrush(back);
        g.FillRectangle(bgBrush, bar);
        if (percent > 0)
        {
            int fillW = (int)(bar.Width * Math.Min(percent, 100) / 100.0);
            using var fillBrush = new SolidBrush(fill);
            g.FillRectangle(fillBrush, bar.X, bar.Y, fillW, bar.Height);
        }
        using var txtBrush = new SolidBrush(Color.FromArgb(160, 60, 60, 60));
        using var sf = new StringFormat
            { Alignment=StringAlignment.Center, LineAlignment=StringAlignment.Center };
        g.DrawString($"{percent}%", new Font("Segoe UI", 7.5F), txtBrush, cell, sf);
    }

    // ── Styles ─────────────────────────────────────────────────────────

    private void ApplyStyles()
    {
        var  t      = Session.Theme;
        bool isDark = Colors.IsDark(t);
        var  bg     = Colors.GetBackground(t);
        var  card   = Colors.GetCardBack(t);
        var  input  = Colors.GetInputBack(t);
        var  pri    = Colors.GetTextPrimary(t);
        var  sec    = Colors.GetTextSecondary(t);
        var  accent = Colors.GetAccentPrimary(t);
        var  danger = isDark ? Colors.Dark.Danger  : Colors.Light.Danger;
        var  warn   = isDark ? Colors.Dark.Warning : Colors.Light.Warning;
        var  income = isDark ? Colors.Dark.Income  : Colors.Light.Income;
        var  expense = isDark ? Colors.Dark.Expense : Colors.Light.Expense;

        BackColor = bg;

        pnlFilterBar.BackColor   = card;
        lblPeriodLabel.ForeColor = sec;
        cmbPeriodType.BackColor  = input; cmbPeriodType.ForeColor = pri;
        cmbMonth.BackColor       = input; cmbMonth.ForeColor      = pri;
        cmbYear.BackColor        = input; cmbYear.ForeColor       = pri;

        pnlSummaryCards.BackColor = bg; tlpCards.BackColor = bg;
        StyleCardColors(pnlCard1, lblCard1Icon, lblCard1Title, lblCard1Value, lblCard1Sub, accent,  card, sec);
        StyleCardColors(pnlCard2, lblCard2Icon, lblCard2Title, lblCard2Value, lblCard2Sub, expense, card, sec);
        StyleCardColors(pnlCard3, lblCard3Icon, lblCard3Title, lblCard3Value, lblCard3Sub, income,  card, sec);
        StyleCardColors(pnlCard4, lblCard4Icon, lblCard4Title, lblCard4Value, lblCard4Sub, danger,  card, sec);
        StyleCardColors(pnlCard5, lblCard5Icon, lblCard5Title, lblCard5Value, lblCard5Sub, warn,    card, sec);

        pnlMiddle.BackColor           = bg;
        grpCategoryOverview.BackColor = bg; grpCategoryOverview.ForeColor = pri;
        grpPieChart.BackColor         = bg; grpPieChart.ForeColor         = pri;
        grpWarnings.BackColor         = bg; grpWarnings.ForeColor         = pri;
        pnlAlertList.BackColor        = card;
        pnlPie.BackColor              = card;
        StyleDgv(dgvCategory, t);

        pnlBottom.BackColor     = bg;
        grpBudgetList.BackColor = bg; grpBudgetList.ForeColor = pri;
        grpHistory.BackColor    = bg; grpHistory.ForeColor    = pri;
        pnlListTools.BackColor  = card;
        txtSearch.BackColor     = input; txtSearch.ForeColor     = pri;
        cmbStatusFilter.BackColor = input; cmbStatusFilter.ForeColor = pri;
        pnlHistoryList.BackColor  = card;
        StyleDgv(dgvBudgetList, t);

        _lblNoBudgetList.BackColor = bg;
        _lblNoBudgetList.ForeColor = sec;
    }

    private static void StyleCardColors(Panel card, Label icon, Label title, Label value, Label sub,
        Color valueColor, Color cardBack, Color secColor)
    {
        card.BackColor  = cardBack;  icon.ForeColor   = valueColor;
        title.ForeColor = secColor;  value.ForeColor  = valueColor;
        sub.ForeColor   = secColor;
    }

    private static void StyleDgv(DataGridView dgv, string theme)
    {
        GridHelper.StyleGrid(dgv, theme);
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        dgv.ScrollBars = ScrollBars.Both;
        if (dgv.Name == "dgvBudgetList") dgv.ReadOnly = false;

        // Enforce minimum column widths so horizontal scroll appears on small screens
        int minW = dgv.Name == "dgvBudgetList" ? 85 : 90;
        foreach (DataGridViewColumn col in dgv.Columns)
        {
            col.MinimumWidth = minW;
            if (col.Width < minW) col.Width = minW;
        }
    }

    private void ApplyModernUI()
    {
        var accent  = Colors.GetAccentPrimary(Session.Theme);
        bool isDark = Colors.IsDark(Session.Theme);
        var secBg   = isDark ? Colors.Dark.Surface : Colors.Light.AccentLight;
        var secFg   = Colors.GetTextPrimary(Session.Theme);

        ButtonStyler.ApplyPrimary(btnView, accent);
        ButtonStyler.ApplyPrimary(btnAddBudget, accent);
        btnView.BackColor      = accent; btnView.ForeColor      = Color.White;
        btnAddBudget.BackColor = accent; btnAddBudget.ForeColor = Color.White;

        foreach (var btn in new[] { btnExport, btnViewAllAlerts, btnViewAllHistory })
        {
            btn.BackColor = secBg; btn.ForeColor = secFg;
            ButtonStyler.ApplySecondary(btn);
        }
    }

    // ── Helpers ────────────────────────────────────────────────────────

    private int GetSelectedYear()
        => int.TryParse(cmbYear.SelectedItem?.ToString(), out int y) ? y : DateTime.Today.Year;

    private static void SetCard(Label value, Label sub, string valueText, string subText)
    { value.Text = valueText; sub.Text = subText; }

    private void AddAlertItem(string text, Color foreColor)
        => pnlAlertList.Controls.Add(new Label
        {
            Text = text, Dock = DockStyle.Top, Height = 30,
            Font = new Font("Segoe UI", 9F), ForeColor = foreColor,
            Padding = new Padding(6, 6, 4, 0), AutoSize = false, BackColor = Color.Transparent
        });
}
