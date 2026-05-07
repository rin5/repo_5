using System.Drawing.Drawing2D;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Models;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.Services;
using PersonalFinanceApp.UI.Forms;

namespace PersonalFinanceApp.UI.Controls;

public partial class CategoryControl : UserControl
{
    private readonly CategoryService       _categoryService = new();
    private readonly CategorizationService _catRuleSvc      = new();

    // Cache rule rows: row index → RuleID / IsSystem flag
    private readonly List<int>  _ruleIds      = [];
    private readonly List<bool> _ruleIsSystem = [];

    // Track selected chip per tab
    private Panel?    _selectedIncomeChip;
    private Panel?    _selectedExpenseChip;
    private Category? _selectedIncomeCategory;
    private Category? _selectedExpenseCategory;

    public CategoryControl()
    {
        InitializeComponent();
        ApplyStyles();
        ApplyModernUI();
        WireEvents();
    }

    private void ApplyModernUI()
    {
        var accent = Colors.GetAccentPrimary(Session.Theme);
        foreach (var btn in new[] { btnAddCategoryIncome, btnAddCategoryExpense, btnAddRule })
            ButtonStyler.ApplyPrimary(btn, accent);

        foreach (var btn in new[] { btnEditCategoryIncome,  btnDeleteCategoryIncome,
                                    btnEditCategoryExpense, btnDeleteCategoryExpense,
                                    btnEditRule, btnDeleteRule })
            ButtonStyler.ApplySecondary(btn);
    }

    private void WireEvents()
    {
        Load += CategoryControl_Load;

        btnAddCategoryIncome.Click    += btnAddCategoryIncome_Click;
        btnEditCategoryIncome.Click   += btnEditCategoryIncome_Click;
        btnDeleteCategoryIncome.Click += btnDeleteCategoryIncome_Click;

        btnAddCategoryExpense.Click    += btnAddCategoryExpense_Click;
        btnEditCategoryExpense.Click   += btnEditCategoryExpense_Click;
        btnDeleteCategoryExpense.Click += btnDeleteCategoryExpense_Click;

        // Rules tab
        tabCategories.SelectedIndexChanged += tabCategories_SelectedIndexChanged;
        btnAddRule.Click    += BtnAddRule_Click;
        btnEditRule.Click   += BtnEditRule_Click;
        btnDeleteRule.Click += BtnDeleteRule_Click;
        grdRules.SelectionChanged += (_, _) => UpdateRuleButtons();

        BuildRulesGridColumns();
    }

    private async void CategoryControl_Load(object? sender, EventArgs e)
        => await LoadBothTabsAsync();

    private async void tabCategories_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (tabCategories.SelectedIndex == 2)
            await LoadRulesAsync();
    }

    private async Task LoadBothTabsAsync()
    {
        await LoadFlpAsync(AppConstants.CategoryType.Income,  flpIncome);
        await LoadFlpAsync(AppConstants.CategoryType.Expense, flpExpense);
    }

    // ── FlowLayoutPanel chip loader ────────────────────────────────────

    private async Task LoadFlpAsync(int categoryType, FlowLayoutPanel flp)
    {
        var cats = await _categoryService.GetByTypeAsync(categoryType);

        flp.SuspendLayout();
        flp.Controls.Clear();

        bool isIncome = categoryType == AppConstants.CategoryType.Income;

        // Clear selection for this tab
        if (isIncome)  { _selectedIncomeChip = null;  _selectedIncomeCategory  = null; }
        else           { _selectedExpenseChip = null; _selectedExpenseCategory = null; }

        foreach (var cat in cats)
            flp.Controls.Add(BuildChip(cat, categoryType));

        flp.ResumeLayout(true);

        // Update buttons (nothing selected after reload)
        if (isIncome) UpdateIncomeButtons();
        else          UpdateExpenseButtons();
    }

    // ── Chip building ──────────────────────────────────────────────────

    private Panel BuildChip(Category cat, int categoryType)
    {
        // Auto-width based on text length
        var measured = TextRenderer.MeasureText(
            cat.CategoryName,
            new Font("Segoe UI", 9.5f, FontStyle.Bold));
        int chipW = Math.Max(150, Math.Min(240, measured.Width + 58));

        var chip = new Panel
        {
            Width     = chipW,
            Height    = 52,
            Margin    = new Padding(6),
            Cursor    = Cursors.Hand,
            Tag       = cat,
            BackColor = Color.Transparent
        };

        chip.Paint += ChipPaint;
        chip.Click += (_, _) => SelectChip(chip, cat, categoryType);

        // Forward click from any child labels (none here, but safe)
        return chip;
    }

    private void SelectChip(Panel chip, Category cat, int categoryType)
    {
        bool isIncome = categoryType == AppConstants.CategoryType.Income;

        if (isIncome)
        {
            var prev = _selectedIncomeChip;
            _selectedIncomeChip      = chip;
            _selectedIncomeCategory  = cat;
            prev?.Invalidate();
        }
        else
        {
            var prev = _selectedExpenseChip;
            _selectedExpenseChip     = chip;
            _selectedExpenseCategory = cat;
            prev?.Invalidate();
        }

        chip.Invalidate();

        if (isIncome) UpdateIncomeButtons();
        else          UpdateExpenseButtons();
    }

    // ── Chip rendering ─────────────────────────────────────────────────

    private void ChipPaint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel chip || chip.Tag is not Category cat) return;

        bool isDark     = Colors.IsDark(Session.Theme);
        bool isIncome   = cat.CategoryType == AppConstants.CategoryType.Income;
        bool isSelected = chip == _selectedIncomeChip || chip == _selectedExpenseChip;

        var accent  = isIncome ? Colors.Light.Income : Colors.Light.Expense;
        var bg      = isSelected
            ? Color.FromArgb(35, accent)
            : (isDark ? Colors.Dark.CardBack : Colors.Light.CardBack);
        var border  = isSelected
            ? accent
            : (isDark ? Colors.Dark.CardBorder : Colors.Light.CardBorder);
        var textClr = isDark ? Colors.Dark.TextPrimary : Colors.Light.TextPrimary;
        var subClr  = isDark ? Colors.Dark.TextSecondary : Colors.Light.TextSecondary;

        var g = e.Graphics;
        g.SmoothingMode   = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var rect = new Rectangle(1, 1, chip.Width - 3, chip.Height - 3);

        // Rounded background
        using var path = RoundedRect(rect, 10);
        using var bgBrush = new SolidBrush(bg);
        g.FillPath(bgBrush, path);

        // Border
        float bw = isSelected ? 2f : 1.2f;
        using var borderPen = new Pen(border, bw);
        g.DrawPath(borderPen, path);

        // Accent dot (left, vertically centered)
        int dotSize = 10;
        int dotX    = 14;
        int dotY    = (chip.Height - dotSize) / 2;
        using var dotBrush = new SolidBrush(accent);
        g.FillEllipse(dotBrush, dotX, dotY, dotSize, dotSize);

        // Category name
        int textLeft = dotX + dotSize + 9;
        int textRight = cat.IsSystemCategory ? chip.Width - 32 : chip.Width - 10;
        using var nameFont  = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        using var nameBrush = new SolidBrush(textClr);
        var sf = new StringFormat
        {
            Alignment     = StringAlignment.Near,
            LineAlignment = StringAlignment.Center,
            Trimming      = StringTrimming.EllipsisCharacter
        };
        g.DrawString(
            cat.CategoryName, nameFont, nameBrush,
            new RectangleF(textLeft, 0, textRight - textLeft, chip.Height), sf);

        // "HT" badge for system categories (top-right corner)
        if (cat.IsSystemCategory)
        {
            string badge = "HT";
            using var badgeFont  = new Font("Segoe UI", 7f, FontStyle.Bold);
            var bSz = g.MeasureString(badge, badgeFont);
            float bx = chip.Width - bSz.Width - 5;
            float by = 5;
            using var badgeBg  = new SolidBrush(Color.FromArgb(55, accent));
            g.FillRectangle(badgeBg, bx - 2, by, bSz.Width + 4, bSz.Height);
            using var badgeBrush = new SolidBrush(subClr);
            g.DrawString(badge, badgeFont, badgeBrush, bx, by);
        }
    }

    private static GraphicsPath RoundedRect(Rectangle r, int radius)
    {
        int d    = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X,             r.Y,              d, d, 180, 90);
        path.AddArc(r.Right - d,     r.Y,              d, d, 270, 90);
        path.AddArc(r.Right - d,     r.Bottom - d,     d, d,   0, 90);
        path.AddArc(r.X,             r.Bottom - d,     d, d,  90, 90);
        path.CloseFigure();
        return path;
    }

    // ── Income events ──────────────────────────────────────────────────

    private void btnAddCategoryIncome_Click(object? sender, EventArgs e)
        => OpenAddDialog(AppConstants.CategoryType.Income);

    private void btnEditCategoryIncome_Click(object? sender, EventArgs e)
        => OpenEditDialog(_selectedIncomeCategory, flpIncome);

    private async void btnDeleteCategoryIncome_Click(object? sender, EventArgs e)
        => await DeleteSelectedAsync(_selectedIncomeCategory, flpIncome, AppConstants.CategoryType.Income);

    // ── Expense events ─────────────────────────────────────────────────

    private void btnAddCategoryExpense_Click(object? sender, EventArgs e)
        => OpenAddDialog(AppConstants.CategoryType.Expense);

    private void btnEditCategoryExpense_Click(object? sender, EventArgs e)
        => OpenEditDialog(_selectedExpenseCategory, flpExpense);

    private async void btnDeleteCategoryExpense_Click(object? sender, EventArgs e)
        => await DeleteSelectedAsync(_selectedExpenseCategory, flpExpense, AppConstants.CategoryType.Expense);

    // ── Dialog helpers ─────────────────────────────────────────────────

    private void OpenAddDialog(int categoryType)
    {
        using var form = new CategoryForm("Thêm danh mục");
        if (form.ShowDialog(this) != DialogResult.OK || form.Result is null) return;

        var flp = categoryType == AppConstants.CategoryType.Income ? flpIncome : flpExpense;
        _ = MessageHelper.TryExecuteAsync(async () =>
        {
            var (ok, msg) = await _categoryService.AddAsync(form.Result, categoryType);
            if (ok) await LoadFlpAsync(categoryType, flp);
            else    MessageHelper.ShowError(msg);
        }, "Thêm danh mục");
    }

    private void OpenEditDialog(Category? cat, FlowLayoutPanel flp)
    {
        if (cat is null) return;
        if (cat.IsSystemCategory)
        { MessageHelper.ShowError("Không thể sửa danh mục hệ thống."); return; }

        using var form = new CategoryForm("Sửa danh mục", cat.CategoryName);
        if (form.ShowDialog(this) != DialogResult.OK || form.Result is null) return;
        cat.CategoryName = form.Result;

        _ = MessageHelper.TryExecuteAsync(async () =>
        {
            var (ok, msg) = await _categoryService.UpdateAsync(cat);
            if (ok) await LoadFlpAsync(cat.CategoryType, flp);
            else    MessageHelper.ShowError(msg);
        }, "Sửa danh mục");
    }

    private async Task DeleteSelectedAsync(Category? cat, FlowLayoutPanel flp, int categoryType)
    {
        if (cat is null) return;
        if (cat.IsSystemCategory)
        { MessageHelper.ShowError("Không thể xóa danh mục hệ thống."); return; }

        if (!MessageHelper.ConfirmDanger(
                $"Xóa danh mục '{cat.CategoryName}'?", "Xác nhận xóa"))
            return;

        await MessageHelper.TryExecuteAsync(async () =>
        {
            var (ok, msg) = await _categoryService.DeleteAsync(cat);
            if (ok) await LoadFlpAsync(categoryType, flp);
            else    MessageHelper.ShowError(msg);
        }, "Xóa danh mục");
    }

    // ── Button state ───────────────────────────────────────────────────

    private void UpdateIncomeButtons()
    {
        bool sel = _selectedIncomeCategory is { IsSystemCategory: false };
        btnEditCategoryIncome.Enabled   = sel;
        btnDeleteCategoryIncome.Enabled = sel;
    }

    private void UpdateExpenseButtons()
    {
        bool sel = _selectedExpenseCategory is { IsSystemCategory: false };
        btnEditCategoryExpense.Enabled   = sel;
        btnDeleteCategoryExpense.Enabled = sel;
    }

    // ── Categorization Rules tab ───────────────────────────────────────

    private void BuildRulesGridColumns()
    {
        grdRules.Columns.Add(new DataGridViewTextBoxColumn
            { HeaderText = "Từ khóa", Width = 200, SortMode = DataGridViewColumnSortMode.NotSortable });
        grdRules.Columns.Add(new DataGridViewTextBoxColumn
            { HeaderText = "Danh mục", Width = 200, SortMode = DataGridViewColumnSortMode.NotSortable });
        grdRules.Columns.Add(new DataGridViewTextBoxColumn
            { HeaderText = "Độ ưu tiên", Width = 90,
              SortMode = DataGridViewColumnSortMode.NotSortable,
              DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
        grdRules.Columns.Add(new DataGridViewTextBoxColumn
            { HeaderText = "Loại", Width = 100, SortMode = DataGridViewColumnSortMode.NotSortable,
              DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
    }

    private async Task LoadRulesAsync()
    {
        await MessageHelper.TryExecuteAsync(async () =>
        {
            var rules = await _catRuleSvc.GetUserRulesAsync();

            grdRules.Rows.Clear();
            _ruleIds.Clear();
            _ruleIsSystem.Clear();

            foreach (var (ruleId, keyword, _, categoryName, priority, isSystem) in rules)
            {
                int rowIdx = grdRules.Rows.Add(keyword, categoryName, priority,
                    isSystem ? "Hệ thống" : "Cá nhân");

                // Gray out system rule rows
                if (isSystem)
                {
                    var row = grdRules.Rows[rowIdx];
                    row.DefaultCellStyle.ForeColor = SystemColors.GrayText;
                    row.DefaultCellStyle.SelectionForeColor = SystemColors.GrayText;
                }

                _ruleIds.Add(ruleId);
                _ruleIsSystem.Add(isSystem);
            }

            UpdateRuleButtons();
        }, "Tải quy tắc");
    }

    private void UpdateRuleButtons()
    {
        int idx    = grdRules.CurrentRow?.Index ?? -1;
        bool canAct = idx >= 0 && idx < _ruleIsSystem.Count && !_ruleIsSystem[idx];
        btnEditRule.Enabled   = canAct;
        btnDeleteRule.Enabled = canAct;
    }

    private async void BtnAddRule_Click(object? sender, EventArgs e)
    {
        var allCats = await _categoryService.GetAllForUserAsync();
        if (allCats.Count == 0)
        {
            MessageHelper.ShowError("Chưa có danh mục nào. Vui lòng tạo danh mục trước.");
            return;
        }

        using var form = new RuleForm(allCats);
        if (form.ShowDialog(this) != DialogResult.OK || form.Result is null) return;

        var r = form.Result.Value;
        await MessageHelper.TryExecuteAsync(async () =>
        {
            var (ok, msg) = await _catRuleSvc.AddRuleAsync(r.Keyword, r.CategoryID, r.Priority);
            if (ok) await LoadRulesAsync();
            else    MessageHelper.ShowError(msg);
        }, "Thêm quy tắc");
    }

    private async void BtnEditRule_Click(object? sender, EventArgs e)
    {
        int rowIdx = grdRules.CurrentRow?.Index ?? -1;
        if (rowIdx < 0 || rowIdx >= _ruleIds.Count) return;
        if (_ruleIsSystem[rowIdx]) return;

        // Read current values from grid
        string curKeyword  = grdRules.Rows[rowIdx].Cells[0].Value?.ToString() ?? string.Empty;
        string curCatName  = grdRules.Rows[rowIdx].Cells[1].Value?.ToString() ?? string.Empty;
        int    curPriority = int.TryParse(grdRules.Rows[rowIdx].Cells[2].Value?.ToString(), out var p) ? p : 0;
        int    curRuleId   = _ruleIds[rowIdx];

        var allCats = await _categoryService.GetAllForUserAsync();
        if (allCats.Count == 0)
        {
            MessageHelper.ShowError("Chưa có danh mục nào.");
            return;
        }

        // Find existing CategoryID by matching the stored category name
        int existingCatId = allCats.FirstOrDefault(c => c.CategoryName == curCatName)?.CategoryID
                            ?? allCats[0].CategoryID;

        using var form = new RuleForm(allCats, curKeyword, existingCatId, curPriority);
        if (form.ShowDialog(this) != DialogResult.OK || form.Result is null) return;

        var r = form.Result.Value;
        await MessageHelper.TryExecuteAsync(async () =>
        {
            var (ok, msg) = await _catRuleSvc.UpdateRuleAsync(curRuleId, r.Keyword, r.CategoryID, r.Priority);
            if (ok) await LoadRulesAsync();
            else    MessageHelper.ShowError(msg);
        }, "Sửa quy tắc");
    }

    private async void BtnDeleteRule_Click(object? sender, EventArgs e)
    {
        int rowIdx = grdRules.CurrentRow?.Index ?? -1;
        if (rowIdx < 0 || rowIdx >= _ruleIds.Count) return;

        string keyword = grdRules.Rows[rowIdx].Cells[0].Value?.ToString() ?? string.Empty;
        if (!MessageHelper.Confirm($"Xóa quy tắc '{keyword}'?", "Xác nhận xóa")) return;

        await MessageHelper.TryExecuteAsync(async () =>
        {
            var (ok, msg) = await _catRuleSvc.DeleteRuleAsync(_ruleIds[rowIdx]);
            if (ok) await LoadRulesAsync();
            else    MessageHelper.ShowError(msg);
        }, "Xóa quy tắc");
    }

    // ── Styles ─────────────────────────────────────────────────────────

    private void ApplyStyles()
    {
        bool isDark   = Colors.IsDark(Session.Theme);
        var bg        = isDark ? Colors.Dark.Background   : Colors.Light.Background;
        var inputBack = isDark ? Colors.Dark.InputBack     : Colors.Light.InputBack;
        var textPri   = isDark ? Colors.Dark.TextPrimary   : Colors.Light.TextPrimary;
        var textSec   = isDark ? Colors.Dark.TextSecondary : Colors.Light.TextSecondary;
        var dangerBg  = isDark ? Colors.Dark.DangerLight   : Colors.Light.DangerLight;
        var dangerFg  = isDark ? Colors.Dark.Danger        : Colors.Light.Danger;
        var gridRow   = isDark ? Colors.Dark.GridRow       : Colors.Light.GridRow;
        var gridAlt   = isDark ? Colors.Dark.GridRowAlt    : Colors.Light.GridRowAlt;
        var gridHdr   = isDark ? Colors.Dark.GridHeader    : Colors.Light.GridHeader;
        var gridSel   = isDark ? Colors.Dark.GridSelected  : Colors.Light.GridSelected;
        var gridBord  = isDark ? Colors.Dark.GridBorder    : Colors.Light.GridBorder;

        BackColor = bg;
        tabCategories.BackColor = bg;

        foreach (var (flp, tab) in new[] {
            (flpIncome,  tabPageIncome),
            (flpExpense, tabPageExpense) })
        {
            flp.BackColor = bg;
            tab.BackColor = bg;
            flp.Invalidate(true); // redraw all chips
        }

        var accentCol = Colors.GetAccentPrimary(Session.Theme);
        foreach (var btn in new[] { btnAddCategoryIncome, btnAddCategoryExpense })
        {
            btn.BackColor = accentCol;
            btn.ForeColor = Color.White;
        }
        foreach (var btn in new[] { btnEditCategoryIncome, btnEditCategoryExpense })
        {
            btn.BackColor = inputBack;
            btn.ForeColor = textPri;
        }
        foreach (var btn in new[] { btnDeleteCategoryIncome, btnDeleteCategoryExpense })
        {
            btn.BackColor = dangerBg;
            btn.ForeColor = dangerFg;
        }

        // Rules tab
        pnlActionBarRules.BackColor = bg;
        lblRulesHint.ForeColor      = textSec;

        btnAddRule.BackColor    = accentCol;
        btnAddRule.ForeColor    = Color.White;
        btnEditRule.BackColor   = inputBack;
        btnEditRule.ForeColor   = textPri;
        btnDeleteRule.BackColor = dangerBg;
        btnDeleteRule.ForeColor = dangerFg;

        grdRules.BackgroundColor = bg;
        grdRules.GridColor       = gridBord;
        grdRules.BorderStyle     = BorderStyle.None;
        grdRules.DefaultCellStyle.BackColor          = gridRow;
        grdRules.DefaultCellStyle.ForeColor          = textPri;
        grdRules.DefaultCellStyle.SelectionBackColor = gridSel;
        grdRules.DefaultCellStyle.SelectionForeColor = textPri;
        grdRules.DefaultCellStyle.Font               = new Font("Segoe UI", 9.5f);
        grdRules.AlternatingRowsDefaultCellStyle.BackColor  = gridAlt;
        grdRules.ColumnHeadersDefaultCellStyle.BackColor    = gridHdr;
        grdRules.ColumnHeadersDefaultCellStyle.ForeColor    = textSec;
        grdRules.ColumnHeadersDefaultCellStyle.Font         = new Font("Segoe UI", 9f, FontStyle.Bold);
    }
}
