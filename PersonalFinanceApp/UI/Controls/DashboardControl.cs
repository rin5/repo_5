using System.Drawing.Drawing2D;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.DataAccess;
using PersonalFinanceApp.DTOs;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.Services;
using PersonalFinanceApp.UI.Forms;

namespace PersonalFinanceApp.UI.Controls;

public partial class DashboardControl : UserControl
{
    private readonly DashboardRepository  _dashRepo       = new();
    private readonly TransactionService   _txService      = new();
    private readonly BudgetService        _budgetService  = new();
    private readonly InsightService       _insightService = new();
    private readonly InsightEngineService _engineService  = new();
    private readonly ReportService        _reportService  = new();

    private List<DTOs.CategoryReportDto> _categoryData  = [];
    private int                          _pieMiniHovered = -1;
    private readonly TooltipOverlay      _pieMiniTooltip = new();

    private readonly Label lblAlertBadge = new()
    {
        AutoSize  = true,
        Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
        ForeColor = Color.White,
        BackColor = Color.FromArgb(220, 38, 38),
        Padding   = new Padding(6, 2, 6, 2),
        Cursor    = Cursors.Hand,
        Visible   = false
    };

    public DashboardControl()
    {
        InitializeComponent();
        ApplyStyles();
        ApplyModernUI();
        WireEvents();
    }

    private void ApplyModernUI()
    {
        // KPI cards: rounded corners + colored left accent bars
        (Panel card, Func<Color> getColor)[] kpiCards =
        [
            (cardIncome,   () => Colors.GetIncome(Session.Theme)),
            (cardExpense,  () => Colors.GetExpense(Session.Theme)),
            (cardBalance,  () => Colors.GetAccentPrimary(Session.Theme)),
            (cardNetWorth, () => Colors.GetAccentSecond(Session.Theme)),
        ];

        foreach (var (card, getColor) in kpiCards)
        {
            var c  = card;
            var gc = getColor;
            ApplyRounding(c, 12);
            c.SizeChanged += (_, _) => { ApplyRounding(c, 12); c.Invalidate(); };
            c.Paint += (_, pe) =>
            {
                DrawAccentBar(pe.Graphics, c, gc());
                DrawCardShadowLine(pe.Graphics, c);
            };
        }

        // Section panels: rounded corners + border
        foreach (var panel in new[] { pnlChartArea, pnlBudgetArea, pnlEvaluate, pnlRecentTransactions })
        {
            var p = panel;
            ApplyRounding(p, 12);
            p.SizeChanged += (_, _) => { ApplyRounding(p, 12); p.Invalidate(); };
            p.Paint += (_, pe) => DrawPanelBorder(pe.Graphics, p);
        }

        // picCategoryChart: double-buffer to eliminate flicker
        typeof(PictureBox)
            .GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(picCategoryChart, true);

        // Refresh button: gradient + glow + ripple
        RippleEffect.Attach(btnRefresh, Color.FromArgb(100, 255, 255, 255));
        InteractionEffects.Attach(btnRefresh, liftPx: 2f, pressScale: 0.97f);
        GlowAnimator.ApplyGlow(btnRefresh, Colors.Light.AccentPrimary, radius: 10, cornerRadius: 6);
        btnRefresh.Paint += BtnRefresh_Paint;
    }

    private void DrawPanelBorder(Graphics g, Panel p)
    {
        if (p.Width <= 1 || p.Height <= 1) return;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var borderColor = Colors.GetCardBorder(Session.Theme);
        using var path = MakeRoundedPath(new Rectangle(0, 0, p.Width - 1, p.Height - 1), 12);
        using var pen = new Pen(borderColor, 1.5f);
        g.DrawPath(pen, path);
    }

    private static void DrawCardShadowLine(Graphics g, Panel card)
    {
        // Subtle bottom highlight for depth
        using var pen = new Pen(Color.FromArgb(18, 255, 255, 255), 1f);
        g.DrawLine(pen, 4, card.Height - 1, card.Width - 4, card.Height - 1);
    }

    private static void ApplyRounding(Panel p, int radius)
    {
        if (p.Width <= 0 || p.Height <= 0) return;
        using var path = MakeRoundedPath(new Rectangle(0, 0, p.Width, p.Height), radius);
        p.Region = new Region(path);
    }

    private static void DrawAccentBar(Graphics g, Panel card, Color color)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var brush = new SolidBrush(color);
        g.FillRectangle(brush, 0, 0, 4, card.Height);
    }

    private void BtnRefresh_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = new Rectangle(0, 0, btnRefresh.Width, btnRefresh.Height);
        bool isDark = Colors.IsDark(Session.Theme);

        // 1. Glow first — body covers inner glow so text is never obscured
        GlowAnimator.DrawGlow(g, btnRefresh, bounds);

        // 2. Rounded gradient body
        var c1 = isDark ? Colors.Dark.AccentPrimary : Color.FromArgb(99, 102, 241);
        var c2 = isDark ? Colors.Dark.AccentHover   : Color.FromArgb(67, 56, 202);
        using var brush = new LinearGradientBrush(bounds, c1, c2, LinearGradientMode.Vertical);
        using var path  = MakeRoundedPath(bounds, 6);
        g.FillPath(brush, path);

        // 3. Text on top
        TextRenderer.DrawText(g, btnRefresh.Text, btnRefresh.Font, bounds,
            Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        // 4. Ripple overlay
        RippleEffect.DrawRipples(g, btnRefresh, bounds, cornerRadius: 6);
    }

    // Reduces font size until text fits within maxWidth; resets to defaultPt each call.
    private static void ShrinkFontToFit(Label lbl, int maxWidth, float defaultPt = 20f, float minPt = 10f)
    {
        float pt = defaultPt;
        while (pt > minPt)
        {
            using var f = new Font(lbl.Font.FontFamily, pt, lbl.Font.Style);
            if (TextRenderer.MeasureText(lbl.Text, f).Width <= maxWidth) break;
            pt -= 1f;
        }
        if (Math.Abs(lbl.Font.Size - pt) > 0.4f)
            lbl.Font = new Font(lbl.Font.FontFamily, pt, lbl.Font.Style);
    }

    private static GraphicsPath MakeRoundedPath(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        int d = radius * 2;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    private void WireEvents()
    {
        Load += DashboardControl_Load;
        Resize += DashboardControl_Resize;
        btnRefresh.Click += btnRefresh_Click;
        grdRecentTransactions.CellDoubleClick += grdRecentTransactions_CellDoubleClick;

        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Left;

        pnlRecentHeader.Resize += (_, _) => PositionAlertBadge();
        pnlRecentHeader.Controls.Add(lblAlertBadge);
        lblAlertBadge.Top = (pnlRecentHeader.Height - lblAlertBadge.PreferredHeight) / 2;

        picCategoryChart.Paint      += (_, e) => DrawMiniPie(e.Graphics);
        picCategoryChart.Resize     += (_, _) => picCategoryChart.Invalidate();
        picCategoryChart.MouseMove  += PieMini_MouseMove;
        picCategoryChart.MouseLeave += PieMini_MouseLeave;
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        _pieMiniTooltip.Hide();
        _pieMiniTooltip.Dispose();
        base.OnHandleDestroyed(e);
    }

    private void DrawMiniPie(Graphics g)
        => ChartHelper.DrawPieChart(g, picCategoryChart.Width, picCategoryChart.Height,
               _categoryData, Session.Theme, _pieMiniHovered);

    private void PieMini_MouseMove(object? sender, MouseEventArgs e)
    {
        int idx = ChartHelper.HitTestPie(e.X, e.Y,
            picCategoryChart.Width, picCategoryChart.Height, _categoryData);
        if (idx == _pieMiniHovered) return;
        _pieMiniHovered = idx;
        picCategoryChart.Invalidate();
        picCategoryChart.Cursor = idx >= 0 ? Cursors.Hand : Cursors.Default;

        if (idx >= 0 && idx < _categoryData.Count)
        {
            var pt   = _categoryData[idx];
            var hits = new List<ChartHitPoint>
            {
                new(0, 0, pt.CategoryName, pt.Total,
                    ChartHelper.Palette[idx % ChartHelper.Palette.Length],
                    $"{pt.Percentage:0.0}%")
            };
            _pieMiniTooltip.ShowAt(picCategoryChart, e.Location, hits, Session.Theme);
        }
        else _pieMiniTooltip.Hide();
    }

    private void PieMini_MouseLeave(object? sender, EventArgs e)
    {
        _pieMiniHovered = -1;
        picCategoryChart.Invalidate();
        _pieMiniTooltip.Hide();
        picCategoryChart.Cursor = Cursors.Default;
    }

    private async void DashboardControl_Load(object? sender, EventArgs e)
    {
        PositionAlertBadge();
        await LoadAllAsync();
    }

    private void DashboardControl_Resize(object? sender, EventArgs e)
    {
        int gap       = 12;
        int total     = pnlMiddleRow.Width;
        int evaluateW = pnlEvaluate.Width + gap;
        int available = Math.Max(total - evaluateW, 0);
        int chartW    = (int)(available * 0.45);
        int budgetW   = available - chartW - gap;

        pnlChartArea.Left    = 0;
        pnlChartArea.Width   = chartW;
        pnlBudgetArea.Left   = chartW + gap;
        pnlBudgetArea.Width  = Math.Max(budgetW, 0);
        pnlBudgetArea.Height = pnlMiddleRow.Height;
        pgbBudget.Width      = Math.Max(budgetW - 28, 10);

        LayoutKpiCards();
    }

    private async Task LoadAllAsync()
    {
        await MessageHelper.TryExecuteAsync(async () =>
        {
            var now          = DateTime.Today;
            var summaryTask  = _dashRepo.GetSummaryAsync(Session.UserID);
            var netWorthTask = _dashRepo.GetNetWorthAsync(Session.UserID);
            var recentTask   = _txService.GetRecentAsync(5);
            var budgetTask   = _budgetService.GetBudgetSummaryAsync(now.Month, now.Year);
            var healthTask   = _insightService.GetHealthScoreAsync();
            var alertTask    = _engineService.GetInsightsAsync();
            var categoryTask = _reportService.GetCategoryExpensePieAsync(now.Month, now.Year);

            await Task.WhenAll(summaryTask, netWorthTask, recentTask, budgetTask, healthTask, alertTask, categoryTask);

            if (IsDisposed || !IsHandleCreated) return;

            var summary  = await summaryTask;
            var netWorth = await netWorthTask;
            var recent   = await recentTask;
            var budget   = await budgetTask;
            var health   = await healthTask;
            var alerts   = await alertTask;

            _categoryData   = await categoryTask;
            _pieMiniHovered = -1;
            lblChartPeriod.Text = $"Tháng {now.Month:D2}/{now.Year}";
            picCategoryChart.Invalidate();

            lblIncomeAmount.Text   = FormatHelper.FormatCurrency(summary.TotalIncome);
            lblExpenseAmount.Text  = FormatHelper.FormatCurrency(summary.TotalExpense);
            lblBalanceAmount.Text  = FormatHelper.FormatCurrency(netWorth.Assets);
            lblNetWorthAmount.Text = FormatHelper.FormatCurrency(netWorth.NetWorth);

            // Shrink font when the formatted amount is too wide for its card
            int cardW  = pnlKpiRow.Width > 0 ? (pnlKpiRow.Width - 12 * 3) / 4 : 240;
            int maxLbW = Math.Max(cardW - 24, 60);
            foreach (var lbl in new[] { lblIncomeAmount, lblExpenseAmount, lblBalanceAmount, lblNetWorthAmount })
                ShrinkFontToFit(lbl, maxLbW);

            var t = Session.Theme;
            lblNetWorthAmount.ForeColor = netWorth.NetWorth >= 0
                ? Colors.GetIncome(t)
                : (Colors.IsDark(t) ? Colors.Dark.Danger : Colors.Light.Danger);

            lblHealthBadge.Text = health.Grade;
            lblHealthLabel.Text = health.GradeLabel;
            bool dark = Colors.IsDark(t);
            var gradeColor = health.Grade switch
            {
                "A" => Colors.GetIncome(t),
                "B" => Colors.GetAccentPrimary(t),
                "C" => dark ? Color.FromArgb(251, 146, 60) : Color.FromArgb(249, 115, 22),
                "D" => dark ? Color.FromArgb(250, 204, 21) : Color.FromArgb(234, 179, 8),
                "—" => Colors.GetTextSecondary(t),
                _   => dark ? Colors.Dark.Danger : Colors.Light.Danger,
            };
            lblHealthBadge.ForeColor  = gradeColor;
            lblHealthLabel.ForeColor  = gradeColor;
            lblEvaluateScore.Text     = health.Grade == "—" ? "" : $"Điểm: {health.Score:0}";
            lblEvaluateScore.ForeColor = Colors.GetTextSecondary(t);
            lblEvaluateTip.Text       = health.Grade switch
            {
                "A" => "Tài chính xuất sắc! Tiếp tục duy trì.",
                "B" => "Tài chính tốt. Tối ưu thêm chi tiêu.",
                "C" => "Cần cải thiện. Xem tab Phân tích trong Báo cáo.",
                "D" => "Cảnh báo! Kiểm soát chi tiêu ngay.",
                "—" => "Chưa có đủ dữ liệu để đánh giá.",
                _   => "Tài chính nguy hiểm. Xem ngay.",
            };
            lblEvaluateTip.ForeColor = Colors.GetTextSecondary(t);

            int p1Count = alerts.Count(i => i.Priority == 1);
            lblAlertBadge.Text    = p1Count > 0 ? $"🚨 {p1Count} cảnh báo" : string.Empty;
            lblAlertBadge.Visible = p1Count > 0;
            if (p1Count > 0) PositionAlertBadge();

            lblBudgetMonth.Text = $"Tháng {now.Month:D2}/{now.Year}";
            if (budget is { HasBudget: true })
            {
                pgbBudget.Value = budget.ProgressPercent;
                lblBudgetAmount.Text =
                    $"Đã chi: {FormatHelper.FormatCurrency(budget.TotalSpent)} " +
                    $"/ {FormatHelper.FormatCurrency(budget.BudgetAmount)}";
                var remaining = budget.BudgetAmount - budget.TotalSpent;
                lblBudgetRemaining.Text = budget.IsOverBudget
                    ? $"Vượt: {FormatHelper.FormatCurrency(Math.Max(0, -remaining))}"
                    : $"Còn lại: {FormatHelper.FormatCurrency(Math.Max(0, remaining))}";
                lblBudgetRemaining.ForeColor = budget.IsOverBudget
                    ? (dark ? Colors.Dark.Danger : Colors.Light.Danger)
                    : Colors.GetIncome(t);
                lblBudgetWarning.Visible  = budget.IsOverBudget;
                lblBudgetRemaining.Visible = true;
                pgbBudget.ForeColor = ThemeHelper.GetProgressColor(budget.IsOverBudget, t);
            }
            else
            {
                pgbBudget.Value = 0;
                lblBudgetAmount.Text      = "Chưa đặt ngân sách tháng này.";
                lblBudgetWarning.Visible  = false;
                lblBudgetRemaining.Visible = false;
            }

            GridHelper.BindTransactions(grdRecentTransactions, recent, t);
        }, "Tải dashboard");
    }

    private async void btnRefresh_Click(object? sender, EventArgs e)
        => await LoadAllAsync();

    private void grdRecentTransactions_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        long txId = GridHelper.GetSelectedTransactionId(grdRecentTransactions);
        if (txId <= 0) return;
        using var dlg = new TransactionForm();
        if (dlg.ShowDialog(this) == DialogResult.OK)
            _ = LoadAllAsync();
    }

    private void PositionAlertBadge()
    {
        btnRefresh.Left    = pnlRecentHeader.Width - 108;
        lblAlertBadge.Left = pnlRecentHeader.Width - 108 - lblAlertBadge.Width - 8;
        lblAlertBadge.Top  = (pnlRecentHeader.Height - lblAlertBadge.Height) / 2;
    }

    private void LayoutKpiCards()
    {
        if (pnlKpiRow is null) return;
        int total = pnlKpiRow.Width;
        if (total <= 0) return;
        int gap    = 12;
        int cardW  = (total - gap * 3) / 4;
        int x      = 0;
        int maxLbW = Math.Max(cardW - 24, 60);
        foreach (var (card, amtLbl) in new (Panel, Label)[]
        {
            (cardIncome,   lblIncomeAmount),
            (cardExpense,  lblExpenseAmount),
            (cardBalance,  lblBalanceAmount),
            (cardNetWorth, lblNetWorthAmount)
        })
        {
            card.Left  = x;
            card.Top   = 7;
            card.Width = cardW;
            card.Height = 108;
            amtLbl.MaximumSize = new Size(maxLbW, 50);
            x += cardW + gap;
        }
    }

    private void ApplyStyles()
    {
        var t = Session.Theme;
        BackColor = Colors.GetBackground(t);

        // KPI card backgrounds
        cardIncome.BackColor   = Colors.IsDark(t) ? Colors.Dark.IncomeLight   : Colors.Light.IncomeLight;
        cardExpense.BackColor  = Colors.IsDark(t) ? Colors.Dark.ExpenseLight  : Colors.Light.ExpenseLight;
        cardBalance.BackColor  = Colors.IsDark(t) ? Colors.Dark.AccentLight   : Colors.Light.AccentLight;
        cardNetWorth.BackColor = Colors.GetCardBack(t);

        // KPI labels
        var titleFont = new Font("Segoe UI", 9f, FontStyle.Bold);
        lblIncomeTitle.Font    = titleFont;
        lblExpenseTitle.Font   = titleFont;
        lblBalanceTitle.Font   = titleFont;
        lblNetWorthTitle.Font  = titleFont;

        lblIncomeTitle.ForeColor    = Colors.GetIncome(t);
        lblIncomeAmount.ForeColor   = Colors.GetIncome(t);
        lblExpenseTitle.ForeColor   = Colors.GetExpense(t);
        lblExpenseAmount.ForeColor  = Colors.GetExpense(t);
        lblBalanceTitle.ForeColor   = Colors.GetAccentPrimary(t);
        lblBalanceAmount.ForeColor  = Colors.GetIncome(t);
        lblNetWorthTitle.ForeColor  = Colors.GetTextPrimary(t);
        lblNetWorthAmount.ForeColor = Colors.GetTextPrimary(t);
        lblHealthBadge.ForeColor    = Colors.GetTextSecondary(t);
        lblHealthLabel.ForeColor    = Colors.GetTextSecondary(t);

        // Section panels
        pnlChartArea.BackColor   = Colors.GetCardBack(t);
        pnlBudgetArea.BackColor  = Colors.GetCardBack(t);
        pnlEvaluate.BackColor    = Colors.GetCardBack(t);
        lblChartTitle.ForeColor   = Colors.GetTextPrimary(t);
        lblChartPeriod.ForeColor  = Colors.GetTextSecondary(t);
        lblBudgetTitle.ForeColor  = Colors.GetTextPrimary(t);
        lblBudgetMonth.ForeColor  = Colors.GetTextSecondary(t);
        lblBudgetAmount.ForeColor = Colors.GetTextSecondary(t);
        lblBudgetRemaining.ForeColor = Colors.GetTextSecondary(t);
        lblBudgetWarning.ForeColor = Colors.IsDark(t) ? Colors.Dark.Danger : Colors.Light.Danger;
        lblEvaluate.ForeColor     = Colors.GetTextPrimary(t);
        lblEvaluateScore.ForeColor = Colors.GetTextSecondary(t);
        lblEvaluateTip.ForeColor  = Colors.GetTextSecondary(t);

        // Match the background color ChartHelper uses internally (Surface/CardBack)
        picCategoryChart.BackColor = Colors.IsDark(t) ? Colors.Dark.Surface : Colors.Light.CardBack;

        // Recent panel
        pnlRecentTransactions.BackColor = Colors.GetCardBack(t);
        pnlRecentHeader.BackColor       = Colors.GetCardBack(t);
        lblRecentTitle.ForeColor        = Colors.GetTextPrimary(t);

        // Refresh button (gradient painted, BackColor just sets base)
        btnRefresh.BackColor = Colors.GetAccentPrimary(t);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.FlatAppearance.BorderSize = 0;

        GridHelper.SetupTransactionColumns(grdRecentTransactions);
        GridHelper.StyleGrid(grdRecentTransactions, t);
    }
}
