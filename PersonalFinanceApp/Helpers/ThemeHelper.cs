using PersonalFinanceApp.Core;
using PersonalFinanceApp.Resources;

namespace PersonalFinanceApp.Helpers;

public static class ThemeHelper
{
    public static void ApplyTheme(Control root)
        => ApplyTheme(root, Session.Theme);

    public static void ApplyTheme(Control root, string theme)
    {
        bool isDark = Colors.IsDark(theme);

        Color bg = isDark ? Colors.Dark.Background : Colors.Light.Background;
        Color surface = isDark ? Colors.Dark.Surface : Colors.Light.Surface;
        Color text = isDark ? Colors.Dark.TextPrimary : Colors.Light.TextPrimary;
        Color textSec = isDark ? Colors.Dark.TextSecondary : Colors.Light.TextSecondary;
        Color input = isDark ? Colors.Dark.InputBack : Colors.Light.InputBack;
        Color card = isDark ? Colors.Dark.CardBack : Colors.Light.CardBack;

        ApplyRecursive(root, bg, surface, text, textSec, input, card);
    }

    private static void ApplyRecursive(
        Control ctrl,
        Color bg, Color surface, Color text, Color textSec,
        Color input, Color card)
    {
        switch (ctrl)
        {
            case TextBox tb:
                tb.BackColor = input;
                tb.ForeColor = text;
                break;

            case ComboBox cmb:
                cmb.BackColor = input;
                cmb.ForeColor = text;
                break;

            case NumericUpDown nud:
                nud.BackColor = input;
                nud.ForeColor = text;
                break;

            case Label lbl:
                lbl.ForeColor =
                    lbl.Tag?.ToString() == "secondary" ? textSec : text;
                break;

            case TabPage tp:
                tp.BackColor = bg;
                tp.ForeColor = text;
                break;

            case TabControl tab:
                tab.BackColor = bg;
                break;

            case Panel p:
                p.BackColor =
                    p.Tag?.ToString() == "sidebar" ? surface : bg;
                p.ForeColor = text;
                break;

            case Form f:
                f.BackColor = bg;
                f.ForeColor = text;
                break;
        }

        foreach (Control child in ctrl.Controls)
            ApplyRecursive(child, bg, surface, text, textSec, input, card);
    }

    public static Color GetTransactionTypeColor(int transactionType, string theme)
    {
        if (transactionType == AppConstants.TransactionType.Income)
            return Colors.GetIncome(theme);

        if (transactionType == AppConstants.TransactionType.Expense)
            return Colors.GetExpense(theme);

        if (transactionType == AppConstants.TransactionType.Transfer)
            return Colors.GetTransfer(theme);

        // Adjustment và các giá trị không xác định
        return Colors.IsDark(theme)
            ? Colors.Dark.TextSecondary
            : Colors.Light.TextSecondary;
    }

    public static Color GetProgressColor(bool isOverBudget, string theme)
    {
        return isOverBudget
            ? Colors.GetProgressDanger(theme)
            : Colors.GetProgressFill(theme);
    }
}