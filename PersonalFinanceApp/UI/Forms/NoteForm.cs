using System.Drawing.Drawing2D;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.Helpers.UIEffects;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Models;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.Services;

namespace PersonalFinanceApp.UI.Forms;

public partial class NoteForm : Form
{
    private readonly UserNote?         _existing;
    private readonly UserNoteService   _noteService = new();

    public UserNote? Result { get; private set; }

    public NoteForm(UserNote? existing = null)
    {
        _existing = existing;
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
        ApplyRoundedRegion(btnSave, 8);
        btnSave.Paint += (_, pe) =>
        {
            var g = pe.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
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
        ApplyRoundedRegion(btnCancel, 8);
        btnCancel.Paint += (_, pe) =>
        {
            var g = pe.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var b = new Rectangle(0, 0, btnCancel.Width, btnCancel.Height);
            using var path  = MakeRoundedPath(b, 8);
            using var brush = new SolidBrush(btnCancel.BackColor);
            g.FillPath(brush, path);
            TextRenderer.DrawText(g, btnCancel.Text, btnCancel.Font, b,
                btnCancel.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            RippleEffect.DrawRipples(g, btnCancel, b, cornerRadius: 8);
        };
    }

    private static void ApplyRoundedRegion(Button btn, int cornerRadius)
    {
        void Update()
        {
            if (btn.Width <= 0 || btn.Height <= 0) return;
            using var p = MakeRoundedPath(new Rectangle(0, 0, btn.Width, btn.Height), cornerRadius);
            btn.Region = new Region(p);
        }
        Update();
        btn.Resize += (_, _) => Update();
    }

    private static GraphicsPath MakeRoundedPath(Rectangle rect, int radius)
    {
        int d    = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(rect.X,          rect.Y,          d, d, 180, 90);
        path.AddArc(rect.Right - d,  rect.Y,          d, d, 270, 90);
        path.AddArc(rect.Right - d,  rect.Bottom - d, d, d,   0, 90);
        path.AddArc(rect.X,          rect.Bottom - d, d, d,  90, 90);
        path.CloseFigure();
        return path;
    }

    private void WireEvents()
    {
        Load             += NoteForm_Load;
        btnSave.Click    += BtnSave_Click;
        btnCancel.Click  += BtnCancel_Click;
    }

    private async void NoteForm_Load(object? sender, EventArgs e)
    {
        // Load available categories
        var cats = await _noteService.GetDistinctCategoriesAsync();
        cmbCategory.Items.Clear();
        cmbCategory.Items.Add(string.Empty); // blank option
        foreach (var c in cats)
            cmbCategory.Items.Add(c);

        if (_existing is not null)
        {
            lblFormTitle.Text  = "Sửa ghi chú";
            Text               = "Sửa ghi chú";
            txtTitle.Text      = _existing.Title;
            dtpNoteDate.Value  = _existing.NoteDate;
            rtbContent.Text    = _existing.Content;

            // Select existing category in combo, or type it as custom value
            if (!string.IsNullOrWhiteSpace(_existing.Category))
            {
                int idx = cmbCategory.Items.IndexOf(_existing.Category);
                if (idx >= 0)
                    cmbCategory.SelectedIndex = idx;
                else
                    cmbCategory.Text = _existing.Category;
            }
        }
        else
        {
            dtpNoteDate.Value = DateTime.Today;
            cmbCategory.SelectedIndex = 0;
        }

        txtTitle.Focus();
        txtTitle.SelectAll();
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        lblError.Visible = false;

        if (string.IsNullOrWhiteSpace(txtTitle.Text))
        {
            lblError.Text    = "Vui lòng nhập tiêu đề.";
            lblError.Visible = true;
            txtTitle.Focus();
            return;
        }

        string? category = string.IsNullOrWhiteSpace(cmbCategory.Text)
            ? null : cmbCategory.Text.Trim();

        Result = new UserNote
        {
            NoteID    = _existing?.NoteID ?? 0,
            UserID    = _existing?.UserID ?? 0,
            Title     = txtTitle.Text.Trim(),
            Content   = rtbContent.Text.Trim(),
            NoteDate  = dtpNoteDate.Value.Date,
            Category  = category,
            IsRead    = _existing?.IsRead ?? false,
            CreatedAt = _existing?.CreatedAt ?? DateTime.Now
        };

        DialogResult = DialogResult.OK;
        Close();
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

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

        pnlHeader.BackColor    = dark ? Colors.Dark.Surface : Colors.Light.SidebarBack;
        lblFormTitle.ForeColor = Color.White;

        pnlButtons.BackColor = cardBack;

        btnSave.BackColor = accent;
        btnSave.ForeColor = Color.White;
        btnSave.FlatAppearance.BorderColor = accent;

        btnCancel.BackColor = inputBack;
        btnCancel.ForeColor = primary;
        btnCancel.FlatAppearance.BorderColor = inputBack;

        lblError.ForeColor = danger;

        pnlBody.BackColor        = bg;
        pnlMeta.BackColor        = bg;
        lblTitleLabel.ForeColor  = secondary;
        lblDateLabel.ForeColor   = secondary;
        lblCatLabel.ForeColor    = secondary;
        lblContentLabel.ForeColor = secondary;

        txtTitle.BackColor    = inputBack;
        txtTitle.ForeColor    = primary;
        cmbCategory.BackColor = inputBack;
        cmbCategory.ForeColor = primary;

        rtbContent.BackColor   = inputBack;
        rtbContent.ForeColor   = primary;
        rtbContent.BorderStyle = BorderStyle.FixedSingle;
    }
}
