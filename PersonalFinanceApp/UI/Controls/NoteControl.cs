using System.Drawing.Drawing2D;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Models;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.Services;
using PersonalFinanceApp.UI.Forms;

namespace PersonalFinanceApp.UI.Controls;

public partial class NoteControl : UserControl
{
    private readonly UserNoteService _noteService = new();

    // Cache loaded notes — index matches grid row index
    private List<UserNote> _currentNotes = [];

    public NoteControl()
    {
        InitializeComponent();
        ApplyStyles();
        ApplyModernUI();
        WireEvents();
    }

    private void ApplyModernUI()
    {
        foreach (var btn in new[] { btnAdd, btnMarkRead })
        {
            RippleEffect.Attach(btn, Color.FromArgb(180, 255, 255, 255));
            InteractionEffects.Attach(btn, liftPx: 2f, pressScale: 0.97f);
            GlowAnimator.ApplyGlow(btn, Colors.Light.AccentPrimary, radius: 8, cornerRadius: 8);
            ApplyRoundedRegion(btn, 8);
            var captured = btn;
            captured.Paint += (_, pe) =>
            {
                var g = pe.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var b = new Rectangle(0, 0, captured.Width, captured.Height);

                // 1. Glow — drawn first so body covers inner layers
                GlowAnimator.DrawGlow(g, captured, b);

                // 2. Rounded body (re-draw to cover inner glow)
                using var path = MakeRoundedPath(b, 8);
                using var brush = new SolidBrush(captured.BackColor);
                g.FillPath(brush, path);

                // 3. Text on top
                TextRenderer.DrawText(g, captured.Text, captured.Font, b,
                    captured.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                // 4. Ripple
                RippleEffect.DrawRipples(g, captured, b, cornerRadius: 8);
            };
        }

        foreach (var btn in new[] { btnRefresh, btnEdit, btnDelete })
        {
            RippleEffect.Attach(btn, Color.FromArgb(80, 100, 100, 100));
            InteractionEffects.Attach(btn, liftPx: 1f, pressScale: 0.98f);
            ApplyRoundedRegion(btn, 8);
            var captured = btn;
            captured.Paint += (_, pe) =>
            {
                var g = pe.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var b = new Rectangle(0, 0, captured.Width, captured.Height);
                using var path = MakeRoundedPath(b, 8);
                using var brush = new SolidBrush(captured.BackColor);
                g.FillPath(brush, path);
                TextRenderer.DrawText(g, captured.Text, captured.Font, b,
                    captured.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                RippleEffect.DrawRipples(g, captured, b, cornerRadius: 8);
            };
        }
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
        int d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    private void WireEvents()
    {
        Load += NoteControl_Load;

        btnAdd.Click += btnAdd_Click;
        btnEdit.Click += btnEdit_Click;
        btnDelete.Click += btnDelete_Click;
        btnMarkRead.Click += btnMarkRead_Click;
        btnRefresh.Click += btnRefresh_Click;
        grdNotes.SelectionChanged += grdNotes_SelectionChanged;
    }

    // ── Load ───────────────────────────────────────────────────────────

    private async void NoteControl_Load(object? sender, EventArgs e)
    {
        ThemeHelper.ApplyTheme(this, Session.Theme);
        await LoadNotesAsync();
    }

    private async Task LoadNotesAsync()
    {
        await MessageHelper.TryExecuteAsync(async () =>
        {
            var notes = await _noteService.GetAllAsync();

            // Suspend SelectionChanged while rebuilding the grid
            grdNotes.SelectionChanged -= grdNotes_SelectionChanged;
            grdNotes.Rows.Clear();
            _currentNotes = notes;

            foreach (var n in notes)
            {
                bool isDue = !n.IsRead && n.NoteDate.Date <= DateTime.Today;
                string status = n.IsRead ? "✓ Đã đọc"
                              : isDue ? "⚠ Đến hạn"
                              : "⏰ Sắp tới";

                int rowIdx = grdNotes.Rows.Add(
                    n.NoteDate.ToString("dd/MM/yyyy"),
                    n.Category ?? "—",
                    n.Title,
                    n.Content,
                    status);

                if (isDue)
                    grdNotes.Rows[rowIdx].DefaultCellStyle.ForeColor =
                        Colors.IsDark(Session.Theme) ? Colors.Dark.Danger : Colors.Light.Danger;
            }

            lblCount.Text = notes.Count > 0 ? $"{notes.Count} ghi chú" : string.Empty;
            grdNotes.SelectionChanged += grdNotes_SelectionChanged;
            // Sync button state with whatever row the grid auto-selected
            grdNotes_SelectionChanged(null, EventArgs.Empty);
        }, "Tải ghi chú");
    }

    // ── Events ─────────────────────────────────────────────────────────

    private void grdNotes_SelectionChanged(object? sender, EventArgs e)
    {
        var row = grdNotes.CurrentRow;
        if (row is null || row.Index < 0 || row.Index >= _currentNotes.Count)
            UpdateButtons(null);
        else
            UpdateButtons(row);
    }

    private async void btnAdd_Click(object? sender, EventArgs e)
    {
        using var form = new NoteForm();
        if (form.ShowDialog(this) != DialogResult.OK || form.Result is null) return;

        await MessageHelper.TryExecuteAsync(async () =>
        {
            var n = form.Result;
            var (ok, msg) = await _noteService.AddAsync(n.Title, n.Content, n.NoteDate, n.Category);
            if (ok) await LoadNotesAsync();
            else MessageHelper.ShowError(msg);
        }, "Thêm ghi chú");
    }

    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        await LoadNotesAsync();
    }

    private async void btnEdit_Click(object? sender, EventArgs e)
    {
        int rowIdx = grdNotes.CurrentRow?.Index ?? -1;
        if (rowIdx < 0 || rowIdx >= _currentNotes.Count) return;

        var note = _currentNotes[rowIdx];

        using var form = new NoteForm(note);
        if (form.ShowDialog(this) != DialogResult.OK || form.Result is null) return;

        var updated = form.Result;
        note.Title = updated.Title;
        note.Content = updated.Content;
        note.NoteDate = updated.NoteDate;
        note.Category = updated.Category;

        await MessageHelper.TryExecuteAsync(async () =>
        {
            var (ok, msg) = await _noteService.UpdateAsync(note);
            if (ok) await LoadNotesAsync();
            else MessageHelper.ShowError(msg);
        }, "Sửa ghi chú");
    }

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        int rowIdx = grdNotes.CurrentRow?.Index ?? -1;
        if (rowIdx < 0 || rowIdx >= _currentNotes.Count) return;

        var note = _currentNotes[rowIdx];
        if (!MessageHelper.Confirm($"Xóa ghi chú '{note.Title}'?", "Xác nhận xóa")) return;

        await MessageHelper.TryExecuteAsync(async () =>
        {
            await _noteService.DeleteAsync(note.NoteID);
            await LoadNotesAsync();
        }, "Xóa ghi chú");
    }

    private async void btnMarkRead_Click(object? sender, EventArgs e)
    {
        int rowIdx = grdNotes.CurrentRow?.Index ?? -1;
        if (rowIdx < 0 || rowIdx >= _currentNotes.Count) return;

        await MessageHelper.TryExecuteAsync(async () =>
        {
            await _noteService.MarkReadAsync(_currentNotes[rowIdx].NoteID);
            await LoadNotesAsync();
        }, "Đánh dấu đã đọc");
    }

    // ── Helpers ────────────────────────────────────────────────────────

    private void UpdateButtons(DataGridViewRow? row)
    {
        bool selected = row is not null;
        btnEdit.Enabled = selected;
        btnDelete.Enabled = selected;
        btnMarkRead.Enabled = selected && row is not null
            && _currentNotes[row.Index] is { IsRead: false };
    }

    // ── Styles ─────────────────────────────────────────────────────────

    private void ApplyStyles()
    {
        bool isDark = Colors.IsDark(Session.Theme);
        var bg = isDark ? Colors.Dark.Background : Colors.Light.Background;
        var inputBack = isDark ? Colors.Dark.InputBack : Colors.Light.InputBack;
        var textPri = isDark ? Colors.Dark.TextPrimary : Colors.Light.TextPrimary;
        var textSec = isDark ? Colors.Dark.TextSecondary : Colors.Light.TextSecondary;
        var gridRow = isDark ? Colors.Dark.GridRow : Colors.Light.GridRow;
        var gridAlt = isDark ? Colors.Dark.GridRowAlt : Colors.Light.GridRowAlt;
        var gridHdr = isDark ? Colors.Dark.GridHeader : Colors.Light.GridHeader;
        var gridSel = isDark ? Colors.Dark.GridSelected : Colors.Light.GridSelected;
        var gridBord = isDark ? Colors.Dark.GridBorder : Colors.Light.GridBorder;
        var dangerBg = isDark ? Colors.Dark.DangerLight : Colors.Light.DangerLight;
        var dangerFg = isDark ? Colors.Dark.Danger : Colors.Light.Danger;

        BackColor = bg;

        pnlHeader.BackColor = bg;
        lblTitle.ForeColor = textPri;
        pnlActionBar.BackColor = bg;
        lblCount.ForeColor = textSec;

        var accentBg = Colors.GetAccentPrimary(Session.Theme);
        btnAdd.BackColor = accentBg;
        btnAdd.ForeColor = Color.White;

        btnRefresh.BackColor = inputBack;
        btnRefresh.ForeColor = textPri;
        btnRefresh.Cursor = Cursors.Hand;

        btnEdit.BackColor = inputBack;
        btnEdit.ForeColor = textPri;

        btnDelete.BackColor = dangerBg;
        btnDelete.ForeColor = dangerFg;

        btnMarkRead.BackColor = accentBg;
        btnMarkRead.ForeColor = Color.White;

        grdNotes.BackgroundColor = bg;
        grdNotes.GridColor = gridBord;
        grdNotes.BorderStyle = BorderStyle.None;
        grdNotes.DefaultCellStyle.BackColor = gridRow;
        grdNotes.DefaultCellStyle.ForeColor = textPri;
        grdNotes.DefaultCellStyle.SelectionBackColor = gridSel;
        grdNotes.DefaultCellStyle.SelectionForeColor = textPri;
        grdNotes.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
        grdNotes.AlternatingRowsDefaultCellStyle.BackColor = gridAlt;
        grdNotes.ColumnHeadersDefaultCellStyle.BackColor = gridHdr;
        grdNotes.ColumnHeadersDefaultCellStyle.ForeColor = textSec;
        grdNotes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
    }
}
