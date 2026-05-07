using PersonalFinanceApp.Core;
using PersonalFinanceApp.Helpers.UIEffects;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Models;

namespace PersonalFinanceApp.UI.Forms;

public partial class RuleForm : Form
{
    // Wraps a Category for display in ComboBox, showing type label
    private sealed record CategoryItem(int CategoryID, string CategoryName, int CategoryType)
    {
        public override string ToString() =>
            CategoryType == AppConstants.CategoryType.Income
                ? $"{CategoryName}  (Thu nhập)"
                : $"{CategoryName}  (Chi phí)";
    }

    /// <summary>Contains validated input after DialogResult.OK.</summary>
    public (string Keyword, int CategoryID, int Priority)? Result { get; private set; }

    public RuleForm(List<Category> categories,
        string? existingKeyword = null, int? existingCategoryId = null, int? existingPriority = null)
    {
        InitializeComponent();
        ApplyStyles();
        ApplyModernUI();

        foreach (var c in categories)
            cmbCategory.Items.Add(new CategoryItem(c.CategoryID, c.CategoryName, c.CategoryType));

        bool isEdit = existingKeyword is not null;

        if (isEdit)
        {
            lblFormTitle.Text = "Sửa quy tắc phân loại";
            Text              = "Sửa quy tắc phân loại";
            txtKeyword.Text   = existingKeyword!;
            nudPriority.Value = Math.Clamp(existingPriority ?? 0, 0, 100);

            // Pre-select category by ID
            for (int i = 0; i < cmbCategory.Items.Count; i++)
            {
                if (cmbCategory.Items[i] is CategoryItem item && item.CategoryID == existingCategoryId)
                {
                    cmbCategory.SelectedIndex = i;
                    break;
                }
            }
        }
        else if (cmbCategory.Items.Count > 0)
        {
            cmbCategory.SelectedIndex = 0;
        }

        btnSave.Click   += BtnSave_Click;
        btnCancel.Click += BtnCancel_Click;
        Load            += (_, _) => { txtKeyword.Focus(); txtKeyword.SelectAll(); };
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        lblError.Visible = false;

        if (string.IsNullOrWhiteSpace(txtKeyword.Text))
        {
            lblError.Text    = "Vui lòng nhập từ khóa.";
            lblError.Visible = true;
            txtKeyword.Focus();
            return;
        }

        if (txtKeyword.Text.Trim().Length < 2)
        {
            lblError.Text    = "Từ khóa phải có ít nhất 2 ký tự.";
            lblError.Visible = true;
            txtKeyword.Focus();
            return;
        }

        if (cmbCategory.SelectedItem is not CategoryItem selected)
        {
            lblError.Text    = "Vui lòng chọn danh mục.";
            lblError.Visible = true;
            return;
        }

        Result       = (txtKeyword.Text.Trim(), selected.CategoryID, (int)nudPriority.Value);
        DialogResult = DialogResult.OK;
        Close();
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        bool isDark = Resources.Colors.IsDark(Session.Theme);
        WindowEffects.EnableDarkMode(this, isDark);
        WindowEffects.EnableRoundedCorners(this, small: true);
        WindowEffects.EnableShadow(this);
    }

    private void ApplyModernUI()
    {
        RippleEffect.Attach(btnSave, Color.FromArgb(180, 255, 255, 255));
        InteractionEffects.Attach(btnSave, liftPx: 2f, pressScale: 0.97f);
        GlowAnimator.ApplyGlow(btnSave, Resources.Colors.Light.AccentPrimary, radius: 10, cornerRadius: 4);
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

    private void ApplyStyles()
    {
        BackColor = Resources.Colors.Light.Background;

        pnlHeader.BackColor    = Resources.Colors.Light.SidebarBack;
        lblFormTitle.ForeColor = Color.White;

        pnlButtons.BackColor = Resources.Colors.Light.CardBack;

        btnSave.BackColor = Resources.Colors.Light.AccentPrimary;
        btnSave.ForeColor = Color.White;
        btnSave.FlatAppearance.BorderColor = Resources.Colors.Light.AccentPrimary;

        btnCancel.BackColor = Resources.Colors.Light.InputBack;
        btnCancel.ForeColor = Resources.Colors.Light.TextPrimary;
        btnCancel.FlatAppearance.BorderColor = Resources.Colors.Light.InputBack;

        lblError.ForeColor = Resources.Colors.Light.Danger;

        pnlBody.BackColor  = Resources.Colors.Light.Background;
        pnlRow.BackColor   = Resources.Colors.Light.Background;

        lblKwLabel.ForeColor  = Resources.Colors.Light.TextSecondary;
        lblCatLabel.ForeColor = Resources.Colors.Light.TextSecondary;
        lblPriLabel.ForeColor = Resources.Colors.Light.TextSecondary;

        txtKeyword.BackColor  = Resources.Colors.Light.InputBack;
        txtKeyword.ForeColor  = Resources.Colors.Light.TextPrimary;
        cmbCategory.BackColor = Resources.Colors.Light.InputBack;
        cmbCategory.ForeColor = Resources.Colors.Light.TextPrimary;
    }
}
