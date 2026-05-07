using PersonalFinanceApp.Core;
using PersonalFinanceApp.Helpers.UIEffects;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Resources;

namespace PersonalFinanceApp.UI.Forms;

public partial class CategoryForm : Form
{
    public string? Result { get; private set; }

    public CategoryForm(string title, string initial = "")
    {
        InitializeComponent();
        ApplyStyles();
        ApplyModernUI();
        lblFormTitle.Text = title;
        Text              = title;
        txtName.Text      = initial;
        btnSave.Click    += BtnSave_Click;
        btnCancel.Click  += BtnCancel_Click;
        Load             += (_, _) => { txtName.Focus(); txtName.SelectAll(); };
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        bool isDark = Resources.Colors.IsDark(Core.Session.Theme);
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

        // Cancel button: ripple + subtle lift
        RippleEffect.Attach(btnCancel, Color.FromArgb(80, 100, 100, 100));
        InteractionEffects.Attach(btnCancel, liftPx: 1f, pressScale: 0.98f);
        btnCancel.Paint += (_, pe) =>
            RippleEffect.DrawRipples(pe.Graphics, btnCancel,
                new Rectangle(0, 0, btnCancel.Width, btnCancel.Height), cornerRadius: 4);
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            lblError.Text    = "Vui lòng nhập tên danh mục.";
            lblError.Visible = true;
            txtName.Focus();
            return;
        }

        Result       = txtName.Text.Trim();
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

        pnlHeader.BackColor    = dark ? Colors.Dark.Surface : Colors.Light.SidebarBack;
        lblFormTitle.ForeColor = Color.White;

        pnlButtons.BackColor = Colors.GetCardBack(t);

        var accent = Colors.GetAccentPrimary(t);
        btnSave.BackColor = accent;
        btnSave.ForeColor = Color.White;
        btnSave.FlatAppearance.BorderColor = accent;

        btnCancel.BackColor = Colors.GetInputBack(t);
        btnCancel.ForeColor = Colors.GetTextPrimary(t);
        btnCancel.FlatAppearance.BorderColor = Colors.GetInputBack(t);

        lblError.ForeColor     = dark ? Colors.Dark.Danger : Colors.Light.Danger;
        pnlBody.BackColor      = Colors.GetBackground(t);
        lblNameLabel.ForeColor = Colors.GetTextSecondary(t);
        txtName.BackColor      = Colors.GetInputBack(t);
        txtName.ForeColor      = Colors.GetTextPrimary(t);
    }
}
