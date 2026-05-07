using PersonalFinanceApp.DTOs;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Helpers.UIEffects;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Models;
using PersonalFinanceApp.Services;

namespace PersonalFinanceApp.UI.Forms;

public partial class NotificationForm : Form
{
    private readonly BudgetAlertDto?         _totalAlert;
    private readonly List<BudgetCategoryDto> _overCategories;
    private readonly List<UserNote>          _dueTodayNotes;
    private readonly List<UserNote>          _overdueNotes;
    private readonly UserNoteService         _noteService;
    private readonly Func<Task>              _onRefresh;

    public NotificationForm(
        BudgetAlertDto?         totalAlert,
        List<BudgetCategoryDto> overCategories,
        List<UserNote>          dueTodayNotes,
        List<UserNote>          overdueNotes,
        UserNoteService         noteService,
        Func<Task>              onRefresh)
    {
        _totalAlert     = totalAlert;
        _overCategories = overCategories;
        _dueTodayNotes  = dueTodayNotes;
        _overdueNotes   = overdueNotes;
        _noteService    = noteService;
        _onRefresh      = onRefresh;

        InitializeComponent();
        ApplyStyles();
        ApplyModernUI();
        WireEvents();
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
        RippleEffect.Attach(btnClose, Color.FromArgb(120, 100, 100, 100));
        InteractionEffects.Attach(btnClose, liftPx: 1f, pressScale: 0.97f);
        GlowAnimator.ApplyGlow(btnClose, Resources.Colors.Light.AccentPrimary, radius: 8, cornerRadius: 4);
        btnClose.Paint += (_, pe) =>
        {
            var b = new Rectangle(0, 0, btnClose.Width, btnClose.Height);
            GlowAnimator.DrawGlow(pe.Graphics, btnClose, b);
            RippleEffect.DrawRipples(pe.Graphics, btnClose, b, cornerRadius: 4);
        };
    }

    private void WireEvents()
    {
        Load           += NotificationForm_Load;
        btnClose.Click += (_, _) => { DialogResult = DialogResult.OK; Close(); };
    }

    private void NotificationForm_Load(object? sender, EventArgs e)
    {
        int total = (_totalAlert is not null ? 1 : 0)
                  + _overCategories.Count
                  + _dueTodayNotes.Count
                  + _overdueNotes.Count;
        lblBadge.Text = total.ToString();

        BuildContent();

        int needed = pnlScroll.AutoScrollMinSize.Height + 56 + 52 + 24;
        ClientSize = new Size(ClientSize.Width, Math.Max(200, Math.Min(600, needed)));
    }

    // ── Content builder ────────────────────────────────────────────────

    private void BuildContent()
    {
        pnlScroll.Controls.Clear();
        int y = 0;

        BuildBudgetSection(ref y);
        BuildDueTodaySection(ref y);
        BuildOverdueSection(ref y);

        pnlScroll.AutoScrollMinSize = new Size(0, y + 8);
    }

    // ── Budget section: total + per-category (only items that are exceeded) ──

    private void BuildBudgetSection(ref int y)
    {
        bool hasTotal    = _totalAlert is not null;
        bool hasCategory = _overCategories.Count > 0;
        if (!hasTotal && !hasCategory) return;

        AddSectionHeader("⚠  Cảnh báo ngân sách", Resources.Colors.Light.Danger, ref y);

        // Total budget alert (only shown when total mode is exceeded)
        if (hasTotal)
        {
            var card  = MakeCard(0, y, 460, 72);
            var accent = MakeAccentBar(72, Resources.Colors.Light.Danger);

            var lblHead = MakeLabel(
                "Tổng ngân sách tháng: Đã vượt mức",
                new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Resources.Colors.Light.Danger,
                14, 8, 420, 22);

            var lblBody = MakeLabel(
                $"Đã chi: {FormatHelper.FormatCurrency(_totalAlert!.TotalSpent)}" +
                $"   /   Ngân sách: {FormatHelper.FormatCurrency(_totalAlert.BudgetAmount)}",
                new Font("Segoe UI", 9F),
                Resources.Colors.Light.TextPrimary,
                14, 34, 420, 22);

            card.Controls.AddRange([accent, lblHead, lblBody]);
            pnlScroll.Controls.Add(card);
            y += 80;
        }

        // Per-category overruns (only shown when category mode has items exceeded)
        foreach (var cat in _overCategories)
        {
            decimal excess = cat.TotalSpent - cat.BudgetAmount;
            var card  = MakeCard(0, y, 460, 72);
            var accent = MakeAccentBar(72, Resources.Colors.Light.Danger);

            var lblHead = MakeLabel(
                $"Danh mục \"{cat.CategoryName}\": Đã vượt ngân sách",
                new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Resources.Colors.Light.Danger,
                14, 8, 420, 22);

            var lblBody = MakeLabel(
                $"Đã chi: {FormatHelper.FormatCurrency(cat.TotalSpent)}" +
                $"   /   Ngân sách: {FormatHelper.FormatCurrency(cat.BudgetAmount)}" +
                $"   (vượt {FormatHelper.FormatCurrency(excess)})",
                new Font("Segoe UI", 9F),
                Resources.Colors.Light.TextPrimary,
                14, 34, 420, 22);

            card.Controls.AddRange([accent, lblHead, lblBody]);
            pnlScroll.Controls.Add(card);
            y += 80;
        }
    }

    // ── Due-today notes section ────────────────────────────────────────

    private void BuildDueTodaySection(ref int y)
    {
        if (_dueTodayNotes.Count == 0) return;

        AddSectionHeader(
            $"📅  Ghi chú đến hạn hôm nay ({_dueTodayNotes.Count})",
            Resources.Colors.Light.AccentPrimary, ref y);

        foreach (var note in _dueTodayNotes)
            AddNoteCard(note, daysLate: 0, ref y);
    }

    // ── Overdue notes section ──────────────────────────────────────────

    private void BuildOverdueSection(ref int y)
    {
        if (_overdueNotes.Count == 0) return;

        AddSectionHeader(
            $"⏰  Ghi chú quá hạn ({_overdueNotes.Count})",
            Resources.Colors.Light.Warning, ref y);

        foreach (var note in _overdueNotes)
        {
            int daysLate = (DateTime.Today - note.NoteDate.Date).Days;
            AddNoteCard(note, daysLate, ref y);
        }
    }

    // ── Shared card builders ───────────────────────────────────────────

    private void AddSectionHeader(string text, Color color, ref int y)
    {
        var lbl = new Label
        {
            Text      = text,
            Font      = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = color,
            Left = 0, Top = y, Width = 460, Height = 28, AutoSize = false,
            Padding   = new Padding(2, 4, 0, 0)
        };
        pnlScroll.Controls.Add(lbl);
        y += 34;
    }

    private void AddNoteCard(UserNote note, int daysLate, ref int y)
    {
        var accentColor = daysLate > 0
            ? Resources.Colors.Light.Warning
            : Resources.Colors.Light.AccentPrimary;

        var card  = MakeCard(0, y, 460, 68);
        var accent = MakeAccentBar(68, accentColor);

        var lblTitle = MakeLabel(
            note.Title,
            new Font("Segoe UI", 10F, FontStyle.Bold),
            Resources.Colors.Light.TextPrimary,
            14, 8, 320, 22);

        string dateText = daysLate > 0
            ? $"📅 {note.NoteDate:dd/MM/yyyy}  •  Quá hạn {daysLate} ngày"
            : $"📅 {note.NoteDate:dd/MM/yyyy}" +
              (string.IsNullOrEmpty(note.Category) ? "" : $"  •  {note.Category}");

        var lblMeta = MakeLabel(
            dateText,
            new Font("Segoe UI", 8.5F),
            Resources.Colors.Light.TextSecondary,
            14, 34, 300, 20);

        int captureId = note.NoteID;
        var btnMark   = new Button
        {
            Text      = "✓ Đã đọc",
            Left      = 360, Top = 19, Width = 90, Height = 30,
            FlatStyle = FlatStyle.Flat,
            BackColor = accentColor,
            ForeColor = Color.White,
            Font      = new Font("Segoe UI", 8.5F),
            Cursor    = Cursors.Hand
        };
        btnMark.FlatAppearance.BorderSize = 0;
        btnMark.Click += async (_, _) =>
        {
            btnMark.Enabled = false;
            btnMark.Text    = "✓";
            await _noteService.MarkReadAsync(captureId);
            await _onRefresh();
        };

        card.Controls.AddRange([accent, lblTitle, lblMeta, btnMark]);
        pnlScroll.Controls.Add(card);
        y += 76;
    }

    // ── Factory helpers ────────────────────────────────────────────────

    private static Panel MakeCard(int x, int y, int width, int height) => new()
    {
        Left = x, Top = y, Width = width, Height = height,
        BackColor = Resources.Colors.Light.CardBack
    };

    private static Panel MakeAccentBar(int height, Color color) => new()
    {
        Left = 0, Top = 0, Width = 4, Height = height, BackColor = color
    };

    private static Label MakeLabel(
        string text, Font font, Color foreColor,
        int left, int top, int width, int height) => new()
    {
        Text = text, Font = font, ForeColor = foreColor,
        Left = left, Top = top, Width = width, Height = height,
        AutoSize = false
    };

    // ── Styles ─────────────────────────────────────────────────────────

    private void ApplyStyles()
    {
        BackColor = Resources.Colors.Light.Background;

        pnlHeader.BackColor  = Resources.Colors.Light.SidebarBack;
        lblTitle.ForeColor   = Color.White;

        lblBadge.BackColor = Resources.Colors.Light.Danger;
        lblBadge.ForeColor = Color.White;
        using var path = new System.Drawing.Drawing2D.GraphicsPath();
        path.AddRoundedRectangle(new Rectangle(0, 0, lblBadge.Width, lblBadge.Height), 10);
        lblBadge.Region = new Region(path);

        pnlBottom.BackColor  = Resources.Colors.Light.CardBack;
        pnlScroll.BackColor  = Resources.Colors.Light.Background;

        btnClose.BackColor = Resources.Colors.Light.InputBack;
        btnClose.ForeColor = Resources.Colors.Light.TextPrimary;
        btnClose.FlatAppearance.BorderColor = Resources.Colors.Light.InputBack;

        lblBadge.Resize += (_, _) =>
        {
            int size = Math.Min(lblBadge.Width, lblBadge.Height);
            lblBadge.Width = lblBadge.Height = size;
            using var p = new System.Drawing.Drawing2D.GraphicsPath();
            p.AddEllipse(new Rectangle(0, 0, size, size));
            lblBadge.Region = new Region(p);
        };
    }
}

// ── Extension helper for rounded rectangle on GraphicsPath ─────────────
internal static class GraphicsPathExtensions
{
    public static void AddRoundedRectangle(
        this System.Drawing.Drawing2D.GraphicsPath path, Rectangle r, int radius)
    {
        int d = radius * 2;
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
    }
}
