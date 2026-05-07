using PersonalFinanceApp.Core;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Helpers.UIEffects;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Models;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.Services;

namespace PersonalFinanceApp.UI.Forms;

public partial class RecurringForm : Form
{
    // ── State ──────────────────────────────────────────────────────────
    private readonly RecurringTransaction? _editing;
    private readonly bool _isEdit;

    // ── Services ───────────────────────────────────────────────────────
    private readonly RecurringService _service = new();
    private readonly AccountService _accountSvc = new();
    private readonly CategoryService _categorySvc = new();

    public RecurringForm(RecurringTransaction? editing = null)
    {
        _editing = editing;
        _isEdit = editing is not null;
        InitializeComponent();
        ApplyStyles();
        ApplyModernUI();
        WireEvents();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        bool isDark = Colors.IsDark(Session.Theme);
        WindowEffects.EnableDarkMode(this, isDark);
        WindowEffects.EnableRoundedCorners(this, small: true);
        WindowEffects.EnableShadow(this);
    }

    private void ApplyModernUI()
    {
        RippleEffect.Attach(btnSave, Color.FromArgb(180, 255, 255, 255));
        InteractionEffects.Attach(btnSave, liftPx: 2f, pressScale: 0.97f);
        GlowAnimator.ApplyGlow(btnSave, Colors.GetAccentPrimary(Session.Theme), radius: 10, cornerRadius: 8);
        ApplyRoundedButton(btnSave, 8);
        btnSave.Paint += (_, pe) =>
        {
            var g = pe.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var b = new Rectangle(0, 0, btnSave.Width, btnSave.Height);
            GlowAnimator.DrawGlow(g, btnSave, b);
            using var path  = MakeRoundedPath(b, 8);
            using var brush = new SolidBrush(btnSave.BackColor);
            g.FillPath(brush, path);
            TextRenderer.DrawText(g, btnSave.Text, btnSave.Font, b,
                btnSave.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            RippleEffect.DrawRipples(g, btnSave, b, cornerRadius: 8);
        };

        RippleEffect.Attach(btnCancel, Color.FromArgb(80, 100, 100, 100));
        InteractionEffects.Attach(btnCancel, liftPx: 1f, pressScale: 0.98f);
        ApplyRoundedButton(btnCancel, 8);
        btnCancel.Paint += (_, pe) =>
        {
            var g = pe.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var b = new Rectangle(0, 0, btnCancel.Width, btnCancel.Height);
            using var path  = MakeRoundedPath(b, 8);
            using var brush = new SolidBrush(btnCancel.BackColor);
            g.FillPath(brush, path);
            TextRenderer.DrawText(g, btnCancel.Text, btnCancel.Font, b,
                btnCancel.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            RippleEffect.DrawRipples(g, btnCancel, b, cornerRadius: 8);
        };
    }

    private static void ApplyRoundedButton(Button btn, int radius)
    {
        void Update()
        {
            if (btn.Width <= 0 || btn.Height <= 0) return;
            using var p = MakeRoundedPath(new Rectangle(0, 0, btn.Width, btn.Height), radius);
            btn.Region = new Region(p);
        }
        Update();
        btn.Resize += (_, _) => Update();
    }

    private static System.Drawing.Drawing2D.GraphicsPath MakeRoundedPath(Rectangle rect, int radius)
    {
        int d    = radius * 2;
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        path.AddArc(rect.X,          rect.Y,          d, d, 180, 90);
        path.AddArc(rect.Right - d,  rect.Y,          d, d, 270, 90);
        path.AddArc(rect.Right - d,  rect.Bottom - d, d, d,   0, 90);
        path.AddArc(rect.X,          rect.Bottom - d, d, d,  90, 90);
        path.CloseFigure();
        return path;
    }

    // ── Wire ───────────────────────────────────────────────────────────
    private void WireEvents()
    {
        Load += RecurringForm_Load;
        cmbTxType.SelectedIndexChanged += TxType_Changed;
        chkHasEndDate.CheckedChanged += HasEndDate_Changed;
        btnSave.Click += BtnSave_Click;
        btnCancel.Click += (_, _) =>
        { DialogResult = DialogResult.Cancel; Close(); };
    }

    // ── Load ───────────────────────────────────────────────────────────
    private async void RecurringForm_Load(object? sender, EventArgs e)
    {
        // Cập nhật title theo mode
        Text = _isEdit ? "Sửa giao dịch định kỳ" : "Thêm giao dịch định kỳ";
        lblTitle.Text = _isEdit ? "✏️  Sửa giao dịch định kỳ"
                                    : "🔄  Thêm giao dịch định kỳ";
        btnSave.Text = _isEdit ? "Cập nhật" : "Lưu";

        await MessageHelper.TryExecuteAsync(async () =>
        {
            var accounts = await _accountSvc.GetAllForUserAsync();
            var categories = await _categorySvc.GetAllForUserAsync();

            cmbAccount.Items.Clear();
            cmbToAccount.Items.Clear();
            foreach (var a in accounts)
            { cmbAccount.Items.Add(a); cmbToAccount.Items.Add(a); }

            PopulateCategories(categories);

            if (_isEdit && _editing is not null)
                FillForm(_editing, accounts, categories);
            else
                UpdateFieldVisibility();
        }, "Tải dữ liệu");
    }

    // ── Category population ────────────────────────────────────────────
    private void PopulateCategories(List<Category> categories)
    {
        int txType = cmbTxType.SelectedIndex switch
        {
            0 => AppConstants.TransactionType.Income,
            1 => AppConstants.TransactionType.Expense,
            _ => -1
        };
        cmbCategory.Items.Clear();
        foreach (var c in categories.Where(c =>
            c.CategoryType == txType || txType == -1))
            cmbCategory.Items.Add(c);
        if (cmbCategory.Items.Count > 0)
            cmbCategory.SelectedIndex = 0;
    }

    // ── Fill for edit ──────────────────────────────────────────────────
    private void FillForm(RecurringTransaction r,
        List<Account> accounts, List<Category> categories)
    {
        cmbTxType.SelectedIndex = r.TransactionType switch
        {
            AppConstants.TransactionType.Income => 0,
            AppConstants.TransactionType.Expense => 1,
            AppConstants.TransactionType.Transfer => 2,
            _ => 1
        };
        cmbAccount.SelectedItem =
            accounts.FirstOrDefault(a => a.AccountID == r.AccountID);
        cmbToAccount.SelectedItem =
            accounts.FirstOrDefault(a => a.AccountID == r.ToAccountID);
        cmbCategory.SelectedItem =
            categories.FirstOrDefault(c => c.CategoryID == r.CategoryID);

        txtAmount.Text = r.Amount.ToString("0.##");
        int cidx = cmbCurrency.Items.IndexOf(r.Currency);
        if (cidx >= 0) cmbCurrency.SelectedIndex = cidx;

        cmbFrequency.SelectedIndex = r.Frequency switch
        {
            AppConstants.RecurringFrequency.Daily => 0,
            AppConstants.RecurringFrequency.Weekly => 1,
            AppConstants.RecurringFrequency.Monthly => 2,
            _ => 2
        };

        dtpStartDate.Value = r.StartDate;
        chkHasEndDate.Checked = r.EndDate.HasValue;
        if (r.EndDate.HasValue) dtpEndDate.Value = r.EndDate.Value;
        txtNote.Text = r.Note ?? string.Empty;

        UpdateFieldVisibility();
    }

    // ── Field visibility ───────────────────────────────────────────────
    private void UpdateFieldVisibility()
    {
        bool isTransfer = cmbTxType.SelectedIndex == 2;
        lblToAccount.Visible = isTransfer;
        cmbToAccount.Visible = isTransfer;
        lblCategory.Visible = !isTransfer;
        cmbCategory.Visible = !isTransfer;
    }

    // ── Events ─────────────────────────────────────────────────────────
    private async void TxType_Changed(object? sender, EventArgs e)
    {
        UpdateFieldVisibility();
        var categories = await _categorySvc.GetAllForUserAsync();
        PopulateCategories(categories);
    }

    private void HasEndDate_Changed(object? sender, EventArgs e)
        => dtpEndDate.Enabled = chkHasEndDate.Checked;

    private async void BtnSave_Click(object? sender, EventArgs e)
    {
        lblError.Text = string.Empty;

        await MessageHelper.TryExecuteAsync(async () =>
        {
            var r = BuildModel();
            var (ok, msg) = _isEdit
                ? await _service.UpdateAsync(r)
                : await _service.AddAsync(r);

            if (ok) { DialogResult = DialogResult.OK; Close(); }
            else lblError.Text = msg;
        }, "Lưu giao dịch định kỳ");
    }

    // ── Build model ────────────────────────────────────────────────────
    private RecurringTransaction BuildModel()
    {
        var r = _isEdit && _editing is not null
            ? _editing : new RecurringTransaction();

        r.TransactionType = (byte)(cmbTxType.SelectedIndex switch
        {
            0 => AppConstants.TransactionType.Income,
            1 => AppConstants.TransactionType.Expense,
            2 => AppConstants.TransactionType.Transfer,
            _ => AppConstants.TransactionType.Expense
        });
        r.AccountID = (cmbAccount.SelectedItem as Account)?.AccountID;
        r.ToAccountID = (cmbToAccount.SelectedItem as Account)?.AccountID;
        r.CategoryID = (cmbCategory.SelectedItem as Category)?.CategoryID;
        r.Amount = decimal.TryParse(txtAmount.Text.Trim(), out var amt)
                        ? amt : 0;
        r.Currency = cmbCurrency.SelectedItem?.ToString()
                        ?? AppConstants.Currency.VND;
        r.Frequency = (byte)(cmbFrequency.SelectedIndex switch
        {
            0 => AppConstants.RecurringFrequency.Daily,
            1 => AppConstants.RecurringFrequency.Weekly,
            2 => AppConstants.RecurringFrequency.Monthly,
            _ => AppConstants.RecurringFrequency.Monthly
        });
        r.StartDate = dtpStartDate.Value.Date;
        r.EndDate = chkHasEndDate.Checked
                      ? dtpEndDate.Value.Date : null;
        r.Note = string.IsNullOrWhiteSpace(txtNote.Text)
                      ? null : txtNote.Text.Trim();
        return r;
    }

    // ── Styles ─────────────────────────────────────────────────────────
    private void ApplyStyles()
    {
        var t    = Session.Theme;
        bool dark = Colors.IsDark(t);

        BackColor = Colors.GetBackground(t);

        var bg        = Colors.GetBackground(t);
        var cardBack  = Colors.GetCardBack(t);
        var inputBack = Colors.GetInputBack(t);
        var primary   = Colors.GetTextPrimary(t);
        var secondary = Colors.GetTextSecondary(t);
        var accent    = Colors.GetAccentPrimary(t);
        var danger    = dark ? Colors.Dark.Danger : Colors.Light.Danger;

        lblTitle.ForeColor = primary;
        lblTitle.BackColor = cardBack;

        foreach (var lbl in new[] {
            lblTxType, lblAccount, lblToAccount, lblCategory,
            lblAmount, lblCurrency, lblFrequency,
            lblStartDate, lblEndDate, lblNote })
        {
            lbl.ForeColor = secondary;
            lbl.BackColor = bg;
        }

        foreach (var cmb in new[] {
            cmbTxType, cmbAccount, cmbToAccount, cmbCategory,
            cmbCurrency, cmbFrequency })
        {
            cmb.BackColor = inputBack;
            cmb.ForeColor = primary;
        }

        txtAmount.BackColor = inputBack;
        txtAmount.ForeColor = primary;
        txtNote.BackColor   = inputBack;
        txtNote.ForeColor   = primary;

        chkHasEndDate.BackColor = bg;
        chkHasEndDate.ForeColor = secondary;

        lblError.ForeColor = danger;

        btnCancel.BackColor = inputBack;
        btnCancel.ForeColor = primary;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.FlatAppearance.BorderSize = 0;

        btnSave.BackColor = accent;
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.FlatAppearance.BorderSize = 0;
    }
}