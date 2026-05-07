using System.Text.RegularExpressions;

namespace PersonalFinanceApp.Helpers;

public static class ValidationHelper
{
    // ── Field-level validators ─────────────────────────────────────────

    public static bool ValidateNotEmpty(
        TextBox control, Label errorLabel, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(control.Text))
        {
            ShowFieldError(control, errorLabel, $"{fieldName} không được để trống.");
            return false;
        }

        ClearFieldError(control, errorLabel);
        return true;
    }

    public static bool ValidateNotEmpty(
        Control control, Label errorLabel, string fieldName)
    {
        string text = control switch
        {
            TextBox tb => tb.Text,
            ComboBox cmb => cmb.Text,
            _ => string.Empty
        };

        if (string.IsNullOrWhiteSpace(text))
        {
            ShowFieldError(control, errorLabel, $"{fieldName} không được để trống.");
            return false;
        }

        ClearFieldError(control, errorLabel);
        return true;
    }

    public static bool ValidateMinLength(
        TextBox control, Label errorLabel,
        string fieldName, int minLength)
    {
        if (control.Text.Trim().Length < minLength)
        {
            ShowFieldError(control, errorLabel,
                $"{fieldName} phải có ít nhất {minLength} ký tự.");
            return false;
        }

        ClearFieldError(control, errorLabel);
        return true;
    }

    public static bool ValidatePasswordMatch(
        TextBox password, TextBox confirm, Label errorLabel)
    {
        if (password.Text != confirm.Text)
        {
            ShowFieldError(confirm, errorLabel, "Mật khẩu xác nhận không khớp.");
            return false;
        }

        ClearFieldError(confirm, errorLabel);
        return true;
    }

    public static bool ValidateEmail(
        TextBox control, Label errorLabel, bool required = false)
    {
        if (!required && string.IsNullOrWhiteSpace(control.Text))
        {
            ClearFieldError(control, errorLabel);
            return true;
        }

        const string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        if (!Regex.IsMatch(control.Text.Trim(), pattern))
        {
            ShowFieldError(control, errorLabel, "Email không hợp lệ.");
            return false;
        }

        ClearFieldError(control, errorLabel);
        return true;
    }

    public static bool ValidatePositiveAmount(
        Control numericControl, Label errorLabel)
    {
        decimal value = numericControl switch
        {
            NumericUpDown nud => nud.Value,
            _ => 0
        };

        if (value <= 0)
        {
            ShowFieldError(numericControl, errorLabel,
                "Số tiền phải lớn hơn 0.");
            return false;
        }

        ClearFieldError(numericControl, errorLabel);
        return true;
    }

    public static bool ValidateComboSelected(
        ComboBox control, Label errorLabel, string fieldName)
    {
        if (control.SelectedIndex < 0 || control.SelectedItem == null)
        {
            ShowFieldError(control, errorLabel, $"Vui lòng chọn {fieldName}.");
            return false;
        }

        ClearFieldError(control, errorLabel);
        return true;
    }

    // ── Error display helpers ──────────────────────────────────────────

    public static void ShowFieldError(Control input, Label errorLabel, string message)
    {
        errorLabel.Text = message;
        errorLabel.Visible = true;
    }

    public static void ClearFieldError(Control input, Label errorLabel)
    {
        errorLabel.Text = string.Empty;
        errorLabel.Visible = false;
    }

    public static void ClearAllErrors(Control parent)
    {
        foreach (Control ctrl in parent.Controls)
        {
            if (ctrl is Label lbl &&
                lbl.Tag?.ToString() == "error")
            {
                lbl.Text = string.Empty;
                lbl.Visible = false;
            }

            if (ctrl.HasChildren)
                ClearAllErrors(ctrl);
        }
    }

    // ── Composite validators ───────────────────────────────────────────

    public static bool ValidateUsername(
        TextBox control, Label errorLabel)
    {
        if (!ValidateNotEmpty(control, errorLabel, "Tên đăng nhập"))
            return false;

        if (control.Text.Trim().Length < 3)
        {
            ShowFieldError(control, errorLabel,
                "Tên đăng nhập phải có ít nhất 3 ký tự.");
            return false;
        }

        if (control.Text.Trim().Length > 50)
        {
            ShowFieldError(control, errorLabel,
                "Tên đăng nhập không được vượt quá 50 ký tự.");
            return false;
        }

        const string pattern = @"^[a-zA-Z0-9_]+$";
        if (!Regex.IsMatch(control.Text.Trim(), pattern))
        {
            ShowFieldError(control, errorLabel,
                "Tên đăng nhập chỉ được chứa chữ cái, số và dấu gạch dưới.");
            return false;
        }

        ClearFieldError(control, errorLabel);
        return true;
    }
}