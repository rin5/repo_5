using PersonalFinanceApp.Core;
using PersonalFinanceApp.DTOs;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.Services;
using System.Drawing.Drawing2D;

namespace PersonalFinanceApp.UI.Forms;

public partial class BudgetAlertsForm : Form
{
    private readonly BudgetService _budgetService = new();
    private List<BudgetListItemDto> _allData    = [];
    private List<BudgetListItemDto> _filtered   = [];
    private readonly int _defaultYear;

    // Colors for alert levels
    private static readonly Color WarningColor  = Color.FromArgb(245, 158, 11);
    private static readonly Color DangerColor   = Color.FromArgb(239, 68,  68);

    public BudgetAlertsForm(int defaultYear)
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
            cmbYear.SelectedItem          = _defaultYear.ToString();
            cmbAlertType.SelectedIndex    = 0;
            if (cmbYear.SelectedIndex < 0 && cmbYear.Items.Count > 0)
                cmbYear.SelectedIndex = cmbYear.Items.Count - 1;
            await LoadDataAsync();
        };

        btnFilter.Click        += async (_, _) => await LoadDataAsync();
        txtSearch.TextChanged  += (_, _) => ApplyFiltersAndBind();
        cmbAlertType.SelectedIndexChanged += (_, _) => ApplyFiltersAndBind();
        dgvAlerts.SelectionChanged        += DgvAlerts_SelectionChanged;
        dgvAlerts.CellPainting            += DgvAlerts_CellPainting;
        btnMarkReviewed.Click             += (_, _) => MessageHelper.ShowInfo("Đã đánh dấu tất cả cảnh báo hiện tại là đã xem.", "Đánh dấu đã xem");
        btnClose.Click                    += (_, _) => Close();
    }

    // ── Data loading ───────────────────────────────────────────────────

    private async Task LoadDataAsync()
    {
        int year = int.TryParse(cmbYear.SelectedItem?.ToString(), out int y) ? y : DateTime.Today.Year;

        await MessageHelper.TryExecuteAsync(async () =>
        {
            _allData = await _budgetService.GetBudgetListAsync(year);
            ApplyFiltersAndBind();
            UpdateTop5Panel();
        }, "Tải cảnh báo ngân sách");
    }

    private void ApplyFiltersAndBind()
    {
        string search    = txtSearch.Text.Trim();
        string alertType = cmbAlertType.SelectedItem?.ToString() ?? "Tất cả";

        _filtered = _allData
            .Where(b =>
            {
                if (alertType == "Cảnh báo (≥80%)")       return b.ProgressPercent >= 80 && b.ProgressPercent <= 100;
                if (alertType == "Vượt ngân sách (>100%)") return b.ProgressPercent > 100;
                return b.ProgressPercent >= 80;           // "Tất cả" → only alerts
            })
            .Where(b => string.IsNullOrEmpty(search)
                || b.DisplayName.Contains(search, StringComparison.OrdinalIgnoreCase)
                || (b.CategoryName ?? "").Contains(search, StringComparison.OrdinalIgnoreCase)
                || $"Tháng {b.Month:D2}/{b.Year}".Contains(search, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(b => b.ProgressPercent)
            .ToList();

        BindGrid();
        ClearDetailPanel();
    }

    private void BindGrid()
    {
        dgvAlerts.Rows.Clear();
        foreach (var b in _filtered)
        {
            bool over = b.ProgressPercent > 100;
            int  idx  = dgvAlerts.Rows.Add(
                b.DisplayName,
                over ? "Vượt ngân sách" : "Cảnh báo",
                FormatHelper.FormatCurrency(b.TotalSpent),
                FormatHelper.FormatCurrency(b.BudgetAmount),
                $"{b.ProgressPercent}%",
                over ? "Nguy hiểm" : "Cảnh báo",
                over
                    ? $"Vượt {FormatHelper.FormatCurrency(b.TotalSpent - b.BudgetAmount)}"
                    : $"Đã dùng {b.ProgressPercent}% ngân sách");
            dgvAlerts.Rows[idx].Tag = b;
        }
    }

    // ── Grid cell painting ─────────────────────────────────────────────

    private void DgvAlerts_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dgvAlerts.Rows[e.RowIndex].Tag is not BudgetListItemDto b) return;

        bool over     = b.ProgressPercent > 100;
        int  sevIdx   = dgvAlerts.Columns["colAlertSeverity"].Index;
        int  typeIdx  = dgvAlerts.Columns["colAlertType"].Index;
        bool colorCol = e.ColumnIndex == sevIdx || e.ColumnIndex == typeIdx;

        if (colorCol)
        {
            e.PaintBackground(e.ClipBounds, true);
            Color fc = over ? DangerColor : WarningColor;
            using var brush = new SolidBrush(fc);
            using var sf    = new StringFormat
            {
                Alignment     = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            e.Graphics!.DrawString(e.Value?.ToString(), e.CellStyle.Font ?? dgvAlerts.Font!, brush, e.CellBounds, sf);
            e.Handled = true;
            return;
        }

        // Subtle row tint
        Color rowTint = over
            ? Color.FromArgb(Colors.IsDark(Session.Theme) ? 60 : 35, 239, 68, 68)
            : Color.FromArgb(Colors.IsDark(Session.Theme) ? 55 : 30, 245, 158, 11);
        using var bg = new SolidBrush(rowTint);
        e.Graphics!.FillRectangle(bg, e.CellBounds);
        e.PaintContent(e.CellBounds);
        e.Handled = true;
    }

    // ── Detail panel ───────────────────────────────────────────────────

    private void DgvAlerts_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvAlerts.SelectedRows.Count == 0) { ClearDetailPanel(); return; }
        if (dgvAlerts.SelectedRows[0].Tag is not BudgetListItemDto b) { ClearDetailPanel(); return; }
        ShowDetailPanel(b);
    }

    private void ClearDetailPanel()
    {
        lblDetailTitle.Text = "Chi tiết cảnh báo";
        pnlDetailBody.SuspendLayout();
        pnlDetailBody.Controls.Clear();
        pnlDetailBody.Controls.Add(lblNoSelection);
        lblNoSelection.Visible = true;
        pnlDetailBody.ResumeLayout();
    }

    private void ShowDetailPanel(BudgetListItemDto b)
    {
        bool isDark  = Colors.IsDark(Session.Theme);
        bool over    = b.ProgressPercent > 100;
        Color accent = over ? DangerColor : WarningColor;
        var   textPri = Colors.GetTextPrimary(Session.Theme);
        var   textSec = Colors.GetTextSecondary(Session.Theme);

        lblDetailTitle.Text      = b.DisplayName;
        lblDetailTitle.ForeColor = accent;

        pnlDetailBody.SuspendLayout();
        pnlDetailBody.Controls.Clear();
        pnlDetailBody.BackColor = Colors.GetBackground(Session.Theme);

        int y = 8;

        // Status badge
        var lblStatus = MakeLabel(b.Status, accent, new Font("Segoe UI", 10F, FontStyle.Bold), y, 320, 26);
        pnlDetailBody.Controls.Add(lblStatus);
        y += 32;

        // Progress bar panel
        var pnlProgress = new Panel
        {
            Location  = new Point(10, y),
            Size      = new Size(pnlDetailBody.Width - 20, 22),
            Anchor    = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = Color.Transparent
        };
        int pct = b.ProgressPercent;
        pnlProgress.Paint += (_, pe) =>
        {
            var g     = pe.Graphics;
            var bar   = new Rectangle(0, 4, pnlProgress.Width, 14);
            Color bg  = isDark ? Color.FromArgb(60, 60, 60) : Color.FromArgb(220, 220, 220);
            using var bgBrush   = new SolidBrush(bg);
            g.FillRectangle(bgBrush, bar);
            int fillW = (int)(bar.Width * Math.Min(pct, 100) / 100.0);
            if (fillW > 0)
            {
                using var fillBrush = new SolidBrush(accent);
                g.FillRectangle(fillBrush, bar.X, bar.Y, fillW, bar.Height);
            }
            using var txtBrush = new SolidBrush(Color.FromArgb(160, 60, 60, 60));
            using var sf       = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString($"{pct}%", new Font("Segoe UI", 7.5F), txtBrush, bar, sf);
        };
        pnlDetailBody.Controls.Add(pnlProgress);
        y += 30;

        // Amounts
        pnlDetailBody.Controls.Add(MakeLabel($"Đã chi:     {FormatHelper.FormatCurrency(b.TotalSpent)}",    textPri, new Font("Segoe UI", 9.5F),            y, 340, 24)); y += 26;
        pnlDetailBody.Controls.Add(MakeLabel($"Ngân sách: {FormatHelper.FormatCurrency(b.BudgetAmount)}", textSec, new Font("Segoe UI", 9.5F),            y, 340, 24)); y += 26;
        decimal diff = b.TotalSpent - b.BudgetAmount;
        string  diffLabel = over
            ? $"Vượt:       {FormatHelper.FormatCurrency(Math.Max(0, diff))}"
            : $"Còn lại:    {FormatHelper.FormatCurrency(Math.Max(0, -diff))}";
        pnlDetailBody.Controls.Add(MakeLabel(diffLabel, over ? DangerColor : Colors.GetTextPrimary(Session.Theme), new Font("Segoe UI", 9.5F, FontStyle.Bold), y, 340, 24)); y += 34;

        // Separator
        var sep = new Panel { Location = new Point(10, y), Size = new Size(pnlDetailBody.Width - 20, 1), BackColor = isDark ? Color.FromArgb(80, 80, 80) : Color.FromArgb(210, 210, 210), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        pnlDetailBody.Controls.Add(sep);
        y += 10;

        // Suggestion
        pnlDetailBody.Controls.Add(MakeLabel("Gợi ý:", textPri, new Font("Segoe UI", 9.5F, FontStyle.Bold), y, 340, 22)); y += 24;
        string suggestion = over
            ? "Ngân sách đã vượt quá mức. Hãy xem xét giảm chi tiêu hoặc tăng ngân sách cho tháng tiếp theo."
            : "Ngân sách sắp vượt mức. Hãy kiểm soát chi tiêu trong những ngày còn lại của tháng.";
        var lblSuggestion = new Label
        {
            Text      = suggestion,
            ForeColor = textSec,
            Font      = new Font("Segoe UI", 9F),
            Location  = new Point(10, y),
            Size      = new Size(pnlDetailBody.Width - 20, 56),
            Anchor    = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            AutoSize  = false
        };
        pnlDetailBody.Controls.Add(lblSuggestion);
        y += 66;

        // Top 5 summary
        var top5 = _filtered.Take(5).ToList();
        if (top5.Count > 0)
        {
            var sep2 = new Panel { Location = new Point(10, y), Size = new Size(pnlDetailBody.Width - 20, 1), BackColor = isDark ? Color.FromArgb(80, 80, 80) : Color.FromArgb(210, 210, 210), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            pnlDetailBody.Controls.Add(sep2);
            y += 10;

            pnlDetailBody.Controls.Add(MakeLabel("Top 5 cảnh báo nghiêm trọng nhất:", textPri, new Font("Segoe UI", 9.5F, FontStyle.Bold), y, 340, 22)); y += 26;
            for (int i = 0; i < top5.Count; i++)
            {
                var t5   = top5[i];
                bool t5over = t5.ProgressPercent > 100;
                Color t5c = t5over ? DangerColor : WarningColor;
                string line = $"  {i + 1}. {t5.DisplayName} — {t5.ProgressPercent}%";
                pnlDetailBody.Controls.Add(MakeLabel(line, t5c, new Font("Segoe UI", 9F), y, 340, 22)); y += 22;
            }
        }

        pnlDetailBody.ResumeLayout(true);
    }

    private Label MakeLabel(string text, Color fore, Font font, int y, int width, int height) => new Label
    {
        Text      = text,
        ForeColor = fore,
        Font      = font,
        Location  = new Point(10, y),
        Size      = new Size(width, height),
        AutoSize  = false,
        BackColor = Color.Transparent
    };

    private void UpdateTop5Panel()
    {
    }


    // ── Styles ─────────────────────────────────────────────────────────

    private void ApplyStyles()
    {
        var  t      = Session.Theme;
        bool isDark = Colors.IsDark(t);
        var  accent = Colors.GetAccentPrimary(t);
        var  pri    = Colors.GetTextPrimary(t);
        var  sec    = Colors.GetTextSecondary(t);
        var  input  = Colors.GetInputBack(t);
        var  card   = Colors.GetCardBack(t);

        BackColor = Colors.GetBackground(t);

        pnlFilter.BackColor = card;
        lblYear.ForeColor   = sec;
        lblAlertType.ForeColor = sec;
        cmbYear.BackColor      = input; cmbYear.ForeColor      = pri;
        cmbAlertType.BackColor = input; cmbAlertType.ForeColor = pri;
        txtSearch.BackColor    = input; txtSearch.ForeColor    = pri;

        ButtonStyler.ApplyPrimary(btnFilter, accent);
        btnFilter.BackColor = accent; btnFilter.ForeColor = Color.White;

        pnlBottom.BackColor = card;

        ButtonStyler.ApplySecondary(btnMarkReviewed);
        btnMarkReviewed.BackColor = isDark ? Colors.Dark.Surface : Colors.Light.AccentLight;
        btnMarkReviewed.ForeColor = pri;
        ButtonStyler.ApplySecondary(btnClose);
        btnClose.BackColor = isDark ? Colors.Dark.Surface : Colors.Light.AccentLight;
        btnClose.ForeColor = pri;

        tlpMain.BackColor    = Colors.GetBackground(t);
        pnlLeft.BackColor    = Colors.GetBackground(t);

        pnlDetail.BackColor       = card;
        pnlDetailHeader.BackColor = isDark ? Colors.Dark.Surface : Colors.Light.SidebarBack;
        lblDetailTitle.ForeColor  = Color.White;
        pnlDetailBody.BackColor   = Colors.GetBackground(t);
        lblNoSelection.ForeColor  = sec;

        GridHelper.StyleGrid(dgvAlerts, t);
        dgvAlerts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
    }
}
