using System.Drawing.Drawing2D;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Helpers.UIEffects;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.DTOs;
using PersonalFinanceApp.Models;
using PersonalFinanceApp.Services;
using PersonalFinanceApp.UI.Controls;

using Color = System.Drawing.Color;
using Control = System.Windows.Forms.Control;

namespace PersonalFinanceApp.UI.Forms;

public partial class MainForm : Form
{
    // ── State ──────────────────────────────────────────────────────────
    private Button? _activeNav;
    private UserControl? _activePage;
    private Point _dragOffset;
    private int _notifCount;
    private readonly AnimationEngine _animEngine = new();

    // ── Services ───────────────────────────────────────────────────────
    private readonly AuthService        _authService    = new();
    private readonly BudgetService      _budgetService  = new();
    private readonly ThemeService       _themeService   = new();
    private readonly InsightService     _insightService = new();
    private readonly RecurringScheduler _scheduler      = new();
    private readonly UserNoteService    _noteService    = new();

    public MainForm()
    {
        InitializeComponent();
        ApplyStyles();
        ApplyModernUI();
        WireEvents();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        ApplyWindowEffects();
    }

    private void ApplyWindowEffects()
    {
        if (!IsHandleCreated) return;
        bool isDark = Colors.IsDark(Session.Theme);
        WindowEffects.EnableDarkMode(this, isDark);
        WindowEffects.EnableRoundedCorners(this);
        WindowEffects.EnableShadow(this);
    }

    // ── Modern UI effects ──────────────────────────────────────────────
    private void ApplyModernUI()
    {
        // Logo area: vivid indigo gradient (bright top → deep bottom)
        pnlLogo.Paint += PnlLogo_Paint;

        // Title bar: matches sidebar gradient
        pnlTitleBar.Paint += PnlTitleBar_Paint;

        // Top bar: bottom separator line
        pnlTopBar.Paint += PnlTopBar_Paint;

        // Nav buttons: ripple + active left-accent indicator
        foreach (var btn in GetAllNavButtons())
        {
            RippleEffect.Attach(btn, Color.FromArgb(70, 255, 255, 255));
            InteractionEffects.Attach(btn, liftPx: 1f, pressScale: 0.98f);
            var captured = btn;
            captured.Paint += (_, pe) => NavBtn_Paint(captured, pe);
        }

        // Logout button: danger glow + ripple + lift + rounded corners
        RippleEffect.Attach(btnLogout, Color.FromArgb(120, 255, 80, 80));
        InteractionEffects.Attach(btnLogout, liftPx: 2f, pressScale: 0.97f);
        GlowAnimator.ApplyGlow(btnLogout, Colors.Light.Danger, radius: 10, cornerRadius: 8);
        ApplyRoundedRegion(btnLogout, 8);
        btnLogout.Paint += BtnLogout_Paint;

        // Notification: amber glow + ripple (pulse started by CheckBudgetAlertAsync)
        RippleEffect.Attach(btnNotification, Color.FromArgb(100, 255, 200, 0));
        GlowAnimator.ApplyGlow(btnNotification, Color.FromArgb(255, 180, 0), radius: 12, cornerRadius: 20);
        ApplyRoundedRegion(btnNotification, 20);
        btnNotification.Paint += (_, pe) =>
        {
            var b = new Rectangle(0, 0, btnNotification.Width, btnNotification.Height);
            GlowAnimator.DrawGlow(pe.Graphics, btnNotification, b);
            // Re-draw bell text on top so glow does not obscure it
            TextRenderer.DrawText(pe.Graphics, btnNotification.Text, btnNotification.Font, b,
                btnNotification.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            RippleEffect.DrawRipples(pe.Graphics, btnNotification, b, cornerRadius: 20);
        };

        // Title-bar window controls: ripple + rounded region
        foreach (var btn in new[] { btnClose, btnMinimize, btnMaximize })
        {
            RippleEffect.Attach(btn, Color.FromArgb(60, 255, 255, 255));
            ApplyRoundedRegion(btn, 4);
            var captured = btn;
            captured.Paint += (_, pe) =>
                RippleEffect.DrawRipples(pe.Graphics, captured,
                    new Rectangle(0, 0, captured.Width, captured.Height), cornerRadius: 4);
        }
    }

    // ── Paint handlers ─────────────────────────────────────────────────

    private void PnlLogo_Paint(object? sender, PaintEventArgs e)
    {
        bool isDark = Colors.IsDark(Session.Theme);
        var topColor    = isDark ? Color.FromArgb(60, 65, 90)  : Color.FromArgb(145, 108, 80); // dark: indigo-tint | light: caramel
        var bottomColor = isDark ? Colors.Dark.SidebarBack     : Colors.Light.SidebarBack;      // dark: #1E1E2E   | light: coffee
        using var brush = new LinearGradientBrush(
            pnlLogo.ClientRectangle, topColor, bottomColor, LinearGradientMode.Vertical);
        e.Graphics.FillRectangle(brush, pnlLogo.ClientRectangle);
    }

    private void PnlTitleBar_Paint(object? sender, PaintEventArgs e)
    {
        bool isDark = Colors.IsDark(Session.Theme);
        var leftColor  = isDark ? Colors.Dark.SidebarBack : Colors.Light.SidebarBack;
        // In light mode keep the entire title bar the sidebar blue so window-control
        // button text (white) stays visible instead of blending into white.
        var rightColor = isDark ? Colors.Dark.TopBarBack  : Colors.Light.SidebarHover;
        using var brush = new LinearGradientBrush(
            pnlTitleBar.ClientRectangle, leftColor, rightColor, LinearGradientMode.Horizontal);
        e.Graphics.FillRectangle(brush, pnlTitleBar.ClientRectangle);
    }

    private void PnlTopBar_Paint(object? sender, PaintEventArgs e)
    {
        bool isDark = Colors.IsDark(Session.Theme);
        var borderColor = isDark ? Colors.Dark.CardBorder : Colors.Light.CardBorder;
        using var pen = new Pen(borderColor, 1f);
        e.Graphics.DrawLine(pen, 0, pnlTopBar.Height - 1, pnlTopBar.Width, pnlTopBar.Height - 1);
    }

    // Active nav button: draw left accent bar + ripple; inactive: just ripple
    private void NavBtn_Paint(Button btn, PaintEventArgs pe)
    {
        var g = pe.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = new Rectangle(0, 0, btn.Width, btn.Height);

        if (btn == _activeNav)
        {
            // Bright left accent bar (4px wide, inset 6px from edges)
            using var accentBrush = new SolidBrush(Color.FromArgb(200, 255, 255, 255));
            g.FillRectangle(accentBrush, 0, 6, 4, btn.Height - 12);
        }

        RippleEffect.DrawRipples(g, btn, bounds, cornerRadius: 8);
    }

    // Logout: danger rounded pill — draw order: glow → body → text → ripple
    private void BtnLogout_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = new Rectangle(0, 0, btnLogout.Width, btnLogout.Height);

        bool isDark = Colors.IsDark(Session.Theme);

        // 1. Glow first — body fill below covers the inner glow layers
        GlowAnimator.DrawGlow(g, btnLogout, bounds);

        // 2. Rounded body fill
        var dangerBg = isDark ? Colors.Dark.DangerLight : Colors.Light.DangerLight;
        using var bgBrush = new SolidBrush(dangerBg);
        using var path    = MakeRoundedPath(bounds, 8);
        g.FillPath(bgBrush, path);

        // 3. Text on top of body (never covered by glow)
        var textColor = isDark ? Colors.Dark.Danger : Colors.Light.Danger;
        TextRenderer.DrawText(g, btnLogout.Text, btnLogout.Font, bounds,
            textColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        // 4. Ripple overlay
        RippleEffect.DrawRipples(g, btnLogout, bounds, cornerRadius: 8);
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

    // Sets a rounded Region on a Button and keeps it updated on resize.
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

    private void WireEvents()
    {
        Load      += MainForm_Load;
        FormClosed += (_, _) => { _scheduler.Dispose(); _animEngine.Dispose(); };
        btnClose.Click    += btnClose_Click;
        btnMinimize.Click += btnMinimize_Click;
        btnMaximize.Click += btnMaximize_Click;
        btnLogout.Click   += btnLogout_Click;
        btnNotification.Click += btnNotification_Click;
        _scheduler.DueTransactionsProcessed += OnRecurringProcessed!;
        pnlTitleBar.MouseDown += TitleBar_MouseDown;
        pnlTitleBar.MouseMove += TitleBar_MouseMove;
        navDashboard.Click    += navDashboard_Click;
        navTransactions.Click += navTransactions_Click;
        navAccounts.Click     += navAccounts_Click;
        navCategories.Click   += navCategories_Click;
        navBudget.Click       += navBudget_Click;
        navReports.Click      += navReports_Click;
        navNotes.Click        += navNotes_Click;
        navProfile.Click      += navProfile_Click;
        _themeService.ThemeChanged += OnThemeChanged;
    }

    // ── Load ───────────────────────────────────────────────────────────
    private async void MainForm_Load(object? sender, EventArgs e)
    {
        if (!Session.IsLoggedIn) { new AuthForm().Show(); Close(); return; }

        _animEngine.FadeIn(this, 0.07f);

        await _themeService.LoadThemeAsync(Session.UserID);
        ApplyStyles();
        ThemeHelper.ApplyTheme(this, Session.Theme);
        ApplySidebarTheme(Session.Theme);
        lblCurrentDate.Text = DateTime.Today.ToString("dddd, dd/MM/yyyy");

        await CheckBudgetAlertAsync();

        try { await _scheduler.RunNowAsync(); }
        catch (Exception ex) { AppLogger.Error("MainForm: scheduler startup failed", ex); }
        _scheduler.Start();

        try { await _insightService.CaptureMonthlySnapshotAsync(); }
        catch (Exception ex) { AppLogger.Error("MainForm: monthly snapshot failed", ex); }

        LoadPage(new DashboardControl(), navDashboard, "Tổng quan");
    }

    // ── Nav events ─────────────────────────────────────────────────────
    private void navDashboard_Click(object? s, EventArgs e)    => LoadPage(new DashboardControl(),       navDashboard,    "Tổng quan");
    private void navTransactions_Click(object? s, EventArgs e) => LoadPage(new TransactionListControl(), navTransactions,  "Thu / Chi");
    private void navAccounts_Click(object? s, EventArgs e)     => LoadPage(new AccountListControl(),     navAccounts,     "Tài khoản");
    private void navCategories_Click(object? s, EventArgs e)   => LoadPage(new CategoryControl(),        navCategories,   "Danh mục");
    private void navBudget_Click(object? s, EventArgs e)       => LoadPage(new BudgetControl(),          navBudget,       "Ngân sách");
    private void navReports_Click(object? s, EventArgs e)      => LoadPage(new ReportControl(),          navReports,      "Báo cáo");
    private void navNotes_Click(object? s, EventArgs e)        => LoadPage(new NoteControl(),            navNotes,        "Ghi chú kế hoạch");
    private void navProfile_Click(object? s, EventArgs e)      => LoadPage(new ProfileControl(_themeService), navProfile, "Hồ sơ và Cài đặt");

    // ── Action events ──────────────────────────────────────────────────
    private void btnLogout_Click(object? s, EventArgs e)
    {
        if (!MessageHelper.Confirm("Bạn có chắc muốn đăng xuất?", "Xác nhận đăng xuất")) return;
        _authService.Logout();
        new AuthForm().Show();
        Close();
    }

    private async void btnNotification_Click(object? s, EventArgs e)
    {
        int month = Session.BudgetAlertMonth;
        int year  = Session.BudgetAlertYear;

        var summary        = await _budgetService.GetBudgetSummaryAsync(month, year);
        var overCategories = await _budgetService.GetOverBudgetCategoriesAsync(month, year);
        var dueTodayNotes  = await _noteService.GetDueTodayUnreadAsync();
        var overdueNotes   = await _noteService.GetOverdueUnreadAsync();

        bool overTotal = summary is { HasBudget: true, IsOverBudget: true };

        if (!overTotal && overCategories.Count == 0
            && dueTodayNotes.Count == 0 && overdueNotes.Count == 0)
        { MessageHelper.ShowInfo("Không có cảnh báo nào.", "Thông báo"); return; }

        using var form = new NotificationForm(
            overTotal ? summary : null,
            overCategories,
            dueTodayNotes,
            overdueNotes,
            _noteService,
            CheckBudgetAlertAsync);
        form.ShowDialog(this);
    }

    private void btnClose_Click(object? s, EventArgs e)    => Application.Exit();
    private void btnMinimize_Click(object? s, EventArgs e) => WindowState = FormWindowState.Minimized;
    private void btnMaximize_Click(object? s, EventArgs e)
    {
        if (WindowState == FormWindowState.Maximized)
        { WindowState = FormWindowState.Normal;    btnMaximize.Text = "□"; }
        else
        { WindowState = FormWindowState.Maximized; btnMaximize.Text = "❐"; }
    }

    private void TitleBar_MouseDown(object? s, MouseEventArgs e) { if (e.Button == MouseButtons.Left) _dragOffset = e.Location; }
    private void TitleBar_MouseMove(object? s, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
            Location = new Point(Location.X + e.X - _dragOffset.X, Location.Y + e.Y - _dragOffset.Y);
    }

    // ── Theme ──────────────────────────────────────────────────────────
    private void OnThemeChanged(object? sender, string theme)
    {
        ThemeHelper.ApplyTheme(this, theme);
        ApplyStyles();
        ApplySidebarTheme(theme);
        pnlTitleBar.Invalidate();
        pnlLogo.Invalidate();
        pnlTopBar.Invalidate();
        if (_activePage is not null) ThemeHelper.ApplyTheme(_activePage, theme);
    }

    private void ApplySidebarTheme(string theme)
    {
        bool isDark    = theme == AppConstants.Theme.Dark;
        var sidebarBg  = isDark ? Colors.Dark.SidebarBack   : Colors.Light.SidebarBack;
        var sidebarTxt = isDark ? Colors.Dark.SidebarText   : Colors.Light.SidebarText;
        var hoverColor = isDark ? Colors.Dark.SidebarHover  : Colors.Light.SidebarHover;
        var activeBg   = isDark ? Colors.Dark.SidebarActive : Colors.Light.SidebarActive;

        // All sidebar panels
        pnlSidebar.BackColor    = sidebarBg;
        pnlNavItems.BackColor   = sidebarBg;
        pnlNavBottom.BackColor  = sidebarBg;
        pnlLogo.BackColor       = sidebarBg;
        lblAppBrand.ForeColor   = Color.White;
        lblAppBrand.BackColor   = Color.Transparent;

        foreach (var btn in GetAllNavButtons())
        {
            btn.FlatStyle  = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize           = 0;
            btn.FlatAppearance.MouseOverBackColor   = hoverColor;
            btn.FlatAppearance.MouseDownBackColor   = hoverColor;
            btn.Font = new Font("Segoe UI", 10f);

            if (btn == _activeNav)
            {
                btn.BackColor = activeBg;
                btn.ForeColor = Color.White;
            }
            else
            {
                btn.BackColor = Color.Transparent;
                btn.ForeColor = sidebarTxt;
            }
        }
    }

    // ── Page loading ───────────────────────────────────────────────────
    private void LoadPage(UserControl page, Button nav, string title)
    {
        try
        {
            pnlContent.SuspendLayout();
            bool isDark    = Colors.IsDark(Session.Theme);
            var sidebarTxt = isDark ? Colors.Dark.SidebarText   : Colors.Light.SidebarText;
            var hoverColor = isDark ? Colors.Dark.SidebarHover  : Colors.Light.SidebarHover;
            var activeBg   = isDark ? Colors.Dark.SidebarActive : Colors.Light.SidebarActive;

            // Reset all nav buttons
            foreach (var btn in GetAllNavButtons())
            {
                btn.BackColor = Color.Transparent;
                btn.ForeColor = sidebarTxt;
                btn.Invalidate();
            }

            // Highlight active nav
            nav.BackColor = activeBg;
            nav.ForeColor = Color.White;
            _activeNav = nav;
            nav.Invalidate();

            lblPageTitle.Text = title;

            // Dispose previous page
            foreach (Control old in pnlContent.Controls.OfType<UserControl>().ToList())
            { pnlContent.Controls.Remove(old); old.Dispose(); }
            _activePage = null;

            // Load new page
            page.Dock = DockStyle.Fill;
            _activePage = page;
            pnlContent.Controls.Add(page);
            ThemeHelper.ApplyTheme(page, Session.Theme);
        }
        catch (Exception ex)
        {
            MessageHelper.ShowError($"Không thể tải trang '{title}'.\n\n{ex.Message}", "Lỗi điều hướng");
        }
        finally
        {
            pnlContent.ResumeLayout(true);
        }
    }

    // ── Helpers ────────────────────────────────────────────────────────
    private IEnumerable<Button> GetAllNavButtons()
        => pnlNavItems.Controls.OfType<Button>()
            .Concat(pnlNavBottom.Controls.OfType<Button>());

    private async Task CheckBudgetAlertAsync()
    {
        // Nếu người dùng tắt thông báo, ẩn badge và dừng pulse
        if (!Session.EnableNotifications)
        {
            _notifCount = 0;
            bool isDarkOff = Colors.IsDark(Session.Theme);
            btnNotification.ForeColor = isDarkOff ? Colors.Dark.TextSecondary : Colors.Light.TextSecondary;
            GlowAnimator.StopPulse(btnNotification);
            lblNotifBadge.Visible = false;
            return;
        }

        int month = Session.BudgetAlertMonth;
        int year  = Session.BudgetAlertYear;

        var summary        = await _budgetService.GetBudgetSummaryAsync(month, year);
        var overCategories = await _budgetService.GetOverBudgetCategoriesAsync(month, year);
        var dueTodayNotes  = await _noteService.GetDueTodayUnreadAsync();
        var overdueNotes   = await _noteService.GetOverdueUnreadAsync();

        bool overTotal = summary is { HasBudget: true, IsOverBudget: true };
        _notifCount = (overTotal ? 1 : 0)
                    + overCategories.Count
                    + dueTodayNotes.Count
                    + overdueNotes.Count;

        if (_notifCount > 0)
        {
            btnNotification.ForeColor = Colors.Light.Warning;
            GlowAnimator.StartPulse(btnNotification, Color.FromArgb(255, 180, 0),
                radius: 12, cornerRadius: 20, pulseSpeed: 0.06f);
        }
        else
        {
            bool isDark = Colors.IsDark(Session.Theme);
            btnNotification.ForeColor = isDark ? Colors.Dark.TextSecondary : Colors.Light.TextSecondary;
            GlowAnimator.StopPulse(btnNotification);
        }

        lblNotifBadge.Text    = _notifCount > 9 ? "9+" : _notifCount.ToString();
        lblNotifBadge.Visible = _notifCount > 0;
        lblNotifBadge.BringToFront();
    }

    public async Task RefreshNotificationBadgeAsync() => await CheckBudgetAlertAsync();

    private void OnRecurringProcessed(int created, IReadOnlyList<string> errors, bool isBackground)
    {
        if (!isBackground)
        {
            if (created > 0)
                MessageHelper.ShowInfo($"Đã tự động tạo {created} giao dịch định kỳ.", "Giao dịch định kỳ");
            foreach (var err in errors)
                MessageHelper.ShowWarning(err, "Lỗi giao dịch định kỳ");
        }
        else _ = CheckBudgetAlertAsync();
    }

    // ── Styles ─────────────────────────────────────────────────────────
    private void ApplyStyles()
    {
        bool isDark = Colors.IsDark(Session.Theme);

        if (IsHandleCreated) WindowEffects.EnableDarkMode(this, isDark);

        // Form
        BackColor = isDark ? Colors.Dark.Background : Colors.Light.Background;

        // Title bar — gradient handled by Paint; just set ForeColor for its labels/buttons
        var titleTxtColor = Color.White; // always white — title bar gradient matches sidebar
        lblFormTitle.ForeColor  = titleTxtColor;
        btnMinimize.ForeColor   = titleTxtColor;
        btnMaximize.ForeColor   = titleTxtColor;
        btnClose.ForeColor      = titleTxtColor;
        btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 17, 35);

        // Sidebar panels — gradient/Paint handled per-panel; set base BackColor
        var sidebarBg = isDark ? Colors.Dark.SidebarBack : Colors.Light.SidebarBack;
        pnlSidebar.BackColor   = sidebarBg;
        pnlNavItems.BackColor  = sidebarBg;
        pnlNavBottom.BackColor = sidebarBg;
        pnlLogo.BackColor      = sidebarBg;
        pnlLogo.Invalidate();
        pnlTitleBar.Invalidate();

        // Main area
        var mainBg = isDark ? Colors.Dark.Background : Colors.Light.Background;
        pnlMainArea.BackColor = mainBg;
        pnlContent.BackColor  = mainBg;

        // Top bar
        var topBarBg  = isDark ? Colors.Dark.TopBarBack    : Colors.Light.TopBarBack;
        var textPri   = isDark ? Colors.Dark.TextPrimary   : Colors.Light.TextPrimary;
        var textSec   = isDark ? Colors.Dark.TextSecondary : Colors.Light.TextSecondary;
        pnlTopBar.BackColor       = topBarBg;
        lblPageTitle.ForeColor    = textPri;
        lblCurrentDate.ForeColor  = textSec;
        btnNotification.ForeColor = textSec;
        btnNotification.BackColor = Color.Transparent;

        // Logout: danger styling — rendered via Paint but BackColor used as fallback
        var dangerBg  = isDark ? Colors.Dark.DangerLight : Colors.Light.DangerLight;
        var dangerFg  = isDark ? Colors.Dark.Danger      : Colors.Light.Danger;
        btnLogout.BackColor = dangerBg;
        btnLogout.ForeColor = dangerFg;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.FlatAppearance.MouseOverBackColor = Color.Transparent;

        // Notification badge circle
        lblNotifBadge.BackColor = Colors.Light.Danger;
        lblNotifBadge.ForeColor = Color.White;
        using var badgePath = new System.Drawing.Drawing2D.GraphicsPath();
        badgePath.AddEllipse(0, 0, lblNotifBadge.Width - 1, lblNotifBadge.Height - 1);
        lblNotifBadge.Region = new Region(badgePath);

        ApplySidebarTheme(Session.Theme);
    }
}
