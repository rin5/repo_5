using PersonalFinanceApp.Core;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Helpers.UIEffects;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Models;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.Services;

namespace PersonalFinanceApp.UI.Forms;

public partial class AddEditBudgetForm : Form
{
    private readonly BudgetService _budgetService = new();
    private readonly int _defaultMonth;
    private readonly int _defaultYear;
    private readonly int? _existingBudgetId;
    private readonly bool _isEdit;

    // Set before DialogResult.OK so callers can detect which mode was saved
    public int? SavedCategoryID { get; private set; }

    // Used to avoid recursive preview updates
    private bool _updatingPreview;

    public AddEditBudgetForm(int month, int year)
    {
        _defaultMonth = month;
        _defaultYear = year;
        _existingBudgetId = null;
        _isEdit = false;
        InitializeComponent();
        ApplyStyles();
        ApplyModernUI();
        WireEvents();
    }

    public AddEditBudgetForm(DTOs.BudgetListItemDto existing)
    {
        _defaultMonth = existing.Month;
        _defaultYear = existing.Year;
        _existingBudgetId = existing.BudgetID;
        _isEdit = true;
        InitializeComponent();
        ApplyStyles();
        ApplyModernUI();
        WireEvents();
        _ = LoadExistingAsync(existing);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        bool isDark = Colors.IsDark(Session.Theme);
        WindowEffects.EnableDarkMode(this, isDark);
        WindowEffects.EnableShadow(this);
    }

    // ── Initialization ─────────────────────────────────────────────────

    private void WireEvents()
    {
        Load += async (_, _) => await InitFormAsync();

        numAmount.ValueChanged += (_, _) => UpdatePreview();
        dtpFromDate.ValueChanged += (_, _) => UpdatePreview();
        dtpToDate.ValueChanged += (_, _) => UpdatePreview();
        cmbCategory.SelectedIndexChanged += async (_, _) => await OnCategoryChangedAsync();
        cmbPeriodType.SelectedIndexChanged += OnPeriodTypeChanged;

        chkAlertEnabled.CheckedChanged += (_, _) =>
        {
            bool en = chkAlertEnabled.Checked;
            chk50.Enabled = chk80.Enabled = chk100.Enabled = en;
            lblAlertNote.Enabled = en;
        };

        btnSave.Click += BtnSave_Click;
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
    }

    private async Task InitFormAsync()
    {
        Text = _isEdit ? "Sửa ngân sách" : "Thêm ngân sách";
        lblFormTitle.Text = _isEdit ? "Sửa ngân sách" : "Thêm ngân sách";

        // Default period type
        cmbPeriodType.SelectedIndex = 0; // Monthly

        // Auto-fill dates for the default month/year
        AutoFillMonthlyDates(_defaultMonth, _defaultYear);

        // Load expense categories
        await LoadCategoriesAsync();

        // Enable alert checkboxes based on master checkbox
        chk50.Enabled = chk80.Enabled = chk100.Enabled = chkAlertEnabled.Checked;

        numAmount.Focus();
    }

    private async Task LoadCategoriesAsync()
    {
        var categories = await _budgetService.GetExpenseCategoriesAsync();
        cmbCategory.Items.Clear();
        cmbCategory.Items.Add(new CategoryItem(null, "— Tất cả danh mục —"));
        foreach (var cat in categories)
            cmbCategory.Items.Add(new CategoryItem(cat.CategoryID, cat.CategoryName));
        cmbCategory.SelectedIndex = 0;
        cmbCategory.DisplayMember = "DisplayName";
    }

    private async Task LoadExistingAsync(DTOs.BudgetListItemDto b)
    {
        // Wait for categories to be loaded first
        while (cmbCategory.Items.Count == 0)
            await Task.Delay(50);

        txtBudgetName.Text = b.Name ?? string.Empty;

        // Select category
        if (b.CategoryID.HasValue)
        {
            for (int i = 0; i < cmbCategory.Items.Count; i++)
            {
                if (cmbCategory.Items[i] is CategoryItem ci && ci.Id == b.CategoryID)
                {
                    cmbCategory.SelectedIndex = i;
                    break;
                }
            }
        }

        numAmount.Value = Math.Min(b.BudgetAmount, numAmount.Maximum);

        if (b.FromDate.HasValue) dtpFromDate.Value = b.FromDate.Value;
        if (b.ToDate.HasValue) dtpToDate.Value = b.ToDate.Value;

        // Set period type
        int ptIdx = b.PeriodType switch
        {
            "Weekly" => 1,
            "Yearly" => 2,
            "Custom" => 3,
            _ => 0
        };
        cmbPeriodType.SelectedIndex = ptIdx;
    }

    // ── Period type handling ───────────────────────────────────────────

    private void OnPeriodTypeChanged(object? sender, EventArgs e)
    {
        string period = cmbPeriodType.SelectedItem?.ToString() ?? "Monthly";
        bool custom = period == "Custom";
        dtpFromDate.Enabled = custom;
        dtpToDate.Enabled = custom;

        switch (period)
        {
            case "Monthly":
                AutoFillMonthlyDates(_defaultMonth, _defaultYear);
                break;
            case "Weekly":
                var weekStart = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 1);
                dtpFromDate.Value = weekStart;
                dtpToDate.Value = weekStart.AddDays(6);
                break;
            case "Yearly":
                dtpFromDate.Value = new DateTime(_defaultYear, 1, 1);
                dtpToDate.Value = new DateTime(_defaultYear, 12, 31);
                break;
        }
        UpdatePreview();
    }

    private void AutoFillMonthlyDates(int month, int year)
    {
        dtpFromDate.Value = new DateTime(year, month, 1);
        dtpToDate.Value = new DateTime(year, month, DateTime.DaysInMonth(year, month));
        dtpFromDate.Enabled = false;
        dtpToDate.Enabled = false;
    }

    // ── Category selection ─────────────────────────────────────────────

    private async Task OnCategoryChangedAsync()
    {
        if (cmbCategory.SelectedItem is not CategoryItem ci || ci.Id == null)
        {
            lblCategoryHint.Text = "Chọn danh mục để xem gợi ý";
            UpdatePreview();
            return;
        }

        lblCategoryHint.Text = "Đang tải...";

        // Load avg spending and previous budget concurrently
        var avgTask = _budgetService.GetCategoryAvgSpendingAsync(ci.Id.Value);
        var prevTask = _budgetService.GetPreviousBudgetAmountAsync(ci.Id.Value, _defaultMonth, _defaultYear);
        await Task.WhenAll(avgTask, prevTask);

        decimal avg = avgTask.Result;
        decimal? prev = prevTask.Result;

        if (avg > 0)
        {
            lblCategoryHint.Text = $"Chi tiêu TB 3 tháng: {FormatHelper.FormatCurrency(avg)}";
            lblSuggestValue.Text = $"Gợi ý: {FormatHelper.FormatCurrency(avg)}\n" +
                                   $"(Dựa vào chi tiêu thực tế\n3 tháng gần nhất)";
            if (numAmount.Value == 0)
                numAmount.Value = Math.Min(avg, numAmount.Maximum);
        }
        else if (prev is > 0)
        {
            // Fallback: no recent spending data — suggest previous month's budget
            lblCategoryHint.Text = "Gợi ý từ ngân sách tháng trước";
            lblSuggestValue.Text = $"Gợi ý: {FormatHelper.FormatCurrency(prev.Value)}\n" +
                                   $"(Dựa trên ngân sách\ntháng trước)";
            if (numAmount.Value == 0)
                numAmount.Value = Math.Min(prev.Value, numAmount.Maximum);
        }
        else
        {
            lblCategoryHint.Text = "Chưa có dữ liệu chi tiêu cho danh mục này";
            lblSuggestValue.Text = "Chưa có dữ liệu để gợi ý";
        }

        UpdateCompareLabel(prev);
        UpdatePreview();
    }

    // ── Preview update ─────────────────────────────────────────────────

    private void UpdatePreview()
    {
        if (_updatingPreview) return;
        _updatingPreview = true;

        try
        {
            decimal amount = numAmount.Value;
            int days = Math.Max((dtpToDate.Value - dtpFromDate.Value).Days + 1, 1);
            decimal daily = days > 0 ? Math.Round(amount / days) : 0;

            bool isDark = Colors.IsDark(Session.Theme);
            var accent = Colors.GetAccentPrimary(Session.Theme);
            var textPri = Colors.GetTextPrimary(Session.Theme);

            lblPlannedValue.Text = FormatHelper.FormatCurrency(amount);
            lblPlannedValue.ForeColor = accent;
            lblDailyValue.Text = $"{FormatHelper.FormatCurrency(daily)} / ngày";
            lblRemainingValue.Text = FormatHelper.FormatCurrency(amount); // initial = same as planned
            lblRemainingValue.ForeColor = isDark ? Colors.Dark.Success : Colors.Light.Success;

            // Warn if budget looks too low based on category avg
            if (numAmount.Value > 0
                && lblCategoryHint.Text.Contains("TB")
                && TryParseAvgFromHint(out decimal avg)
                && amount < avg * 0.8m)
            {
                lblError.Text = "⚠ Budget có thể thấp hơn chi tiêu trung bình trước đó.";
                lblError.ForeColor = isDark ? Colors.Dark.Warning : Colors.Light.Warning;
                lblError.Visible = true;
            }
            else
            {
                lblError.Visible = false;
            }
        }
        finally
        {
            _updatingPreview = false;
        }
    }

    private void UpdateCompareLabel(decimal? previousAmount)
    {
        if (!previousAmount.HasValue || previousAmount <= 0)
        {
            lblCompareValue.Text = "Chưa có tháng trước";
            lblCompareValue.ForeColor = Colors.GetTextSecondary(Session.Theme);
            return;
        }

        decimal diff = numAmount.Value - previousAmount.Value;
        bool increase = diff >= 0;
        bool isDark = Colors.IsDark(Session.Theme);

        lblCompareValue.Text = diff == 0
            ? "Không đổi so với tháng trước"
            : $"{(increase ? "+" : "")}{FormatHelper.FormatCurrency(diff)} so với T trước";
        lblCompareValue.ForeColor = increase
            ? (isDark ? Colors.Dark.Danger : Colors.Light.Danger)
            : (isDark ? Colors.Dark.Success : Colors.Light.Success);
    }

    private bool TryParseAvgFromHint(out decimal avg)
    {
        avg = 0;
        string hint = lblCategoryHint.Text;
        int idx = hint.IndexOf(':');
        if (idx < 0) return false;
        string numPart = hint[(idx + 1)..].Trim()
            .Replace("₫", "").Replace(",", "").Replace(".", "").Trim();
        return decimal.TryParse(numPart, out avg);
    }

    // ── Save ───────────────────────────────────────────────────────────

    private async void BtnSave_Click(object? sender, EventArgs e)
    {
        lblError.Visible = false;

        // Validation
        if (numAmount.Value <= 0)
        {
            ShowError("Số tiền ngân sách phải lớn hơn 0.");
            numAmount.Focus();
            return;
        }

        // Không bắt buộc chọn danh mục: null = ngân sách tổng tháng

        if (dtpFromDate.Value > dtpToDate.Value)
        {
            ShowError("Ngày bắt đầu phải trước ngày kết thúc.");
            dtpFromDate.Focus();
            return;
        }

        btnSave.Enabled = false;

        await MessageHelper.TryExecuteAsync(async () =>
        {
            int? categoryId = (cmbCategory.SelectedItem as CategoryItem)?.Id;
            string periodType = cmbPeriodType.SelectedItem?.ToString() ?? "Monthly";
            int month = dtpFromDate.Value.Month;
            int year = dtpFromDate.Value.Year;

            var budget = new Budget
            {
                UserID = Session.UserID,
                Month = month,
                Year = year,
                Amount = numAmount.Value,
                Name = string.IsNullOrWhiteSpace(txtBudgetName.Text)
                                    ? null : txtBudgetName.Text.Trim(),
                CategoryID = categoryId,
                PeriodType = periodType,
                FromDate = dtpFromDate.Value.Date,
                ToDate = dtpToDate.Value.Date,
                AlertEnabled = chkAlertEnabled.Checked,
                Alert50 = chk50.Checked,
                Alert80 = chk80.Checked,
                Alert100 = chk100.Checked,
                RepeatMonthly = chkRepeatMonthly.Checked,
                AutoRenew = chkAutoRenew.Checked,
                CarryOver = chkCarryOver.Checked
            };

            if (_existingBudgetId.HasValue)
                budget.BudgetID = _existingBudgetId.Value;

            var (ok, msg) = await _budgetService.UpsertFullAsync(budget);
            if (ok)
            {
                SavedCategoryID = categoryId;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                ShowError(msg);
            }
        }, "Lưu ngân sách");

        if (!IsDisposed) btnSave.Enabled = true;
    }

    private void ShowError(string message)
    {
        lblError.Text = message;
        lblError.ForeColor = Colors.IsDark(Session.Theme)
            ? Colors.Dark.Danger : Colors.Light.Danger;
        lblError.Visible = true;
    }

    // ── Styles ─────────────────────────────────────────────────────────

    private void ApplyStyles()
    {
        var t = Session.Theme;
        bool dark = Colors.IsDark(t);
        var accent = Colors.GetAccentPrimary(t);
        var bg = Colors.GetBackground(t);
        var card = Colors.GetCardBack(t);
        var input = Colors.GetInputBack(t);
        var pri = Colors.GetTextPrimary(t);
        var sec = Colors.GetTextSecondary(t);

        BackColor = bg;

        pnlHeader.BackColor = dark ? Colors.Dark.Surface : Colors.Light.SidebarBack;
        lblFormTitle.ForeColor = Color.White;

        tlpContent.BackColor = bg;
        pnlFormFields.BackColor = bg;

        foreach (var grp in new[] { grpBasicInfo, grpBudgetConfig, grpAdvanced })
        {
            grp.BackColor = card;
            grp.ForeColor = pri;
        }

        lblName.ForeColor = sec; lblCategory.ForeColor = sec;
        lblAmount.ForeColor = sec; lblPeriodType.ForeColor = sec;
        lblFromDate.ForeColor = sec; lblToDate.ForeColor = sec;
        lblAlertNote.ForeColor = sec;
        lblCategoryHint.ForeColor = Colors.GetAccentPrimary(t);

        txtBudgetName.BackColor = input; txtBudgetName.ForeColor = pri;
        cmbCategory.BackColor = input; cmbCategory.ForeColor = pri;
        numAmount.BackColor = input; numAmount.ForeColor = pri;
        cmbPeriodType.BackColor = input; cmbPeriodType.ForeColor = pri;

        foreach (var chk in new[] { chkAlertEnabled, chk50, chk80, chk100,
                                     chkRepeatMonthly, chkAutoRenew, chkCarryOver })
        {
            chk.BackColor = card;
            chk.ForeColor = pri;
        }

        pnlPreview.BackColor = card;
        lblPreviewTitle.ForeColor = pri;
        pnlPreviewBody.BackColor = card;

        lblPlannedLabel.ForeColor = sec; lblDailyLabel.ForeColor = sec;
        lblRemainingLabel.ForeColor = sec; lblCompareLabel.ForeColor = sec;
        lblSuggestTitle.ForeColor = pri;
        lblSuggestValue.ForeColor = sec;
        lblDailyValue.ForeColor = pri; lblRemainingValue.ForeColor = pri;
        lblCompareValue.ForeColor = sec;

        pnlSep1.BackColor = dark ? Color.FromArgb(70, 70, 70) : Color.FromArgb(210, 210, 210);
        pnlSep2.BackColor = pnlSep1.BackColor;

        pnlButtons.BackColor = card;
        lblError.ForeColor = dark ? Colors.Dark.Danger : Colors.Light.Danger;

        btnSave.BackColor = accent;
        btnSave.ForeColor = Color.White;
        btnSave.FlatAppearance.BorderColor = accent;

        btnCancel.BackColor = input;
        btnCancel.ForeColor = pri;
        btnCancel.FlatAppearance.BorderColor = input;
    }

    private void ApplyModernUI()
    {
        var accent = Colors.GetAccentPrimary(Session.Theme);
        RippleEffect.Attach(btnSave, Color.FromArgb(180, 255, 255, 255));
        InteractionEffects.Attach(btnSave, liftPx: 2f, pressScale: 0.97f);
        GlowAnimator.ApplyGlow(btnSave, accent, radius: 10, cornerRadius: 4);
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

    // ── Helper class for ComboBox items ───────────────────────────────

    private sealed class CategoryItem(int? id, string name)
    {
        public int? Id { get; } = id;
        public string DisplayName { get; } = name;
        public override string ToString() => DisplayName;
    }

    private void chk100_CheckedChanged(object sender, EventArgs e)
    {

    }
}
