namespace PersonalFinanceApp.Resources;

public static class Colors
{
    public static class Light
    {
        // ── Base surfaces ──────────────────────────────────────────────────
        public static readonly Color Background   = Color.FromArgb(250, 246, 238); // #FAF6EE cream café
        public static readonly Color Surface      = Color.FromArgb(255, 252, 246); // #FFFCF6 warm white
        public static readonly Color CardBack     = Color.FromArgb(255, 252, 246); // warm white cards
        public static readonly Color CardBorder   = Color.FromArgb(226, 215, 196); // #E2D7C4 warm border

        // ── Sidebar (coffee/brown) ────────────────────────────────────────
        public static readonly Color SidebarBack   = Color.FromArgb(111, 78, 55);   // #6F4E37 coffee brown
        public static readonly Color SidebarText   = Color.FromArgb(255, 243, 219); // #FFF3DB warm cream
        public static readonly Color SidebarActive = Color.FromArgb(145, 108, 80);  // #916C50 caramel
        public static readonly Color SidebarHover  = Color.FromArgb(90, 62, 42);    // #5A3E2A dark coffee

        // ── Top bar ───────────────────────────────────────────────────────
        public static readonly Color TopBarBack   = Color.FromArgb(255, 252, 246); // cream
        public static readonly Color TopBarBorder = Color.FromArgb(226, 215, 196); // warm border

        // ── Text ──────────────────────────────────────────────────────────
        public static readonly Color TextPrimary   = Color.FromArgb(31, 41, 55);   // #1F2937
        public static readonly Color TextSecondary = Color.FromArgb(107, 114, 128); // #6B7280
        public static readonly Color TextMuted     = Color.FromArgb(156, 163, 175); // #9CA3AF

        // ── Accent / primary action ───────────────────────────────────────
        public static readonly Color AccentPrimary = Color.FromArgb(79, 70, 229);  // #4F46E5 vivid indigo
        public static readonly Color AccentHover   = Color.FromArgb(67, 56, 202);  // #4338CA
        public static readonly Color AccentLight   = Color.FromArgb(237, 233, 254); // #EDE9FE soft purple bg
        public static readonly Color AccentSecond  = Color.FromArgb(236, 72, 153); // #EC4899 pink accent

        // ── Semantic ──────────────────────────────────────────────────────
        public static readonly Color Success      = Color.FromArgb(16, 185, 129);  // #10B981
        public static readonly Color SuccessLight = Color.FromArgb(209, 250, 229); // #D1FAE5
        public static readonly Color Danger       = Color.FromArgb(239, 68, 68);   // #EF4444
        public static readonly Color DangerLight  = Color.FromArgb(254, 226, 226); // #FEE2E2
        public static readonly Color Warning      = Color.FromArgb(245, 158, 11);  // #F59E0B
        public static readonly Color WarningLight = Color.FromArgb(254, 243, 199); // #FEF3C7

        // ── Finance ───────────────────────────────────────────────────────
        public static readonly Color Income        = Color.FromArgb(16, 185, 129);
        public static readonly Color IncomeLight   = Color.FromArgb(209, 250, 229);
        public static readonly Color Expense       = Color.FromArgb(239, 68, 68);
        public static readonly Color ExpenseLight  = Color.FromArgb(254, 226, 226);
        public static readonly Color Transfer      = Color.FromArgb(99, 102, 241);  // #6366F1
        public static readonly Color TransferLight = Color.FromArgb(237, 233, 254);

        // ── Input fields ──────────────────────────────────────────────────
        public static readonly Color InputBack   = Color.FromArgb(255, 250, 243); // #FFFAF3 warm input
        public static readonly Color InputBorder = Color.FromArgb(210, 198, 178); // #D2C6B2 warm border
        public static readonly Color InputFocus  = Color.FromArgb(79, 70, 229);

        // ── Data grid ─────────────────────────────────────────────────────
        public static readonly Color GridHeader   = Color.FromArgb(243, 234, 217); // #F3EAD9 warm header
        public static readonly Color GridRow      = Color.FromArgb(255, 252, 246); // warm white row
        public static readonly Color GridRowAlt   = Color.FromArgb(248, 242, 229); // #F8F2E5 warm alt
        public static readonly Color GridSelected = Color.FromArgb(237, 233, 254); // indigo tint
        public static readonly Color GridBorder   = Color.FromArgb(226, 215, 196); // #E2D7C4 warm

        // ── Progress ──────────────────────────────────────────────────────
        public static readonly Color ProgressBack   = Color.FromArgb(229, 231, 235);
        public static readonly Color ProgressFill   = Color.FromArgb(79, 70, 229);
        public static readonly Color ProgressDanger = Color.FromArgb(239, 68, 68);
    }

    public static class Dark
    {
        // ── Base surfaces (Catppuccin Mocha-inspired) ─────────────────────
        public static readonly Color Background   = Color.FromArgb(30, 30, 46);   // #1E1E2E
        public static readonly Color Surface      = Color.FromArgb(42, 42, 64);   // #2A2A40
        public static readonly Color CardBack     = Color.FromArgb(42, 42, 64);   // #2A2A40
        public static readonly Color CardBorder   = Color.FromArgb(69, 71, 90);   // #45475A

        // ── Sidebar ───────────────────────────────────────────────────────
        public static readonly Color SidebarBack   = Color.FromArgb(30, 30, 46);  // #1E1E2E
        public static readonly Color SidebarText   = Color.FromArgb(166, 173, 200); // #A6ADC8
        public static readonly Color SidebarActive = Color.FromArgb(137, 180, 250); // #89B4FA blue
        public static readonly Color SidebarHover  = Color.FromArgb(49, 50, 68);  // #313244

        // ── Top bar ───────────────────────────────────────────────────────
        public static readonly Color TopBarBack   = Color.FromArgb(42, 42, 64);
        public static readonly Color TopBarBorder = Color.FromArgb(69, 71, 90);

        // ── Text ──────────────────────────────────────────────────────────
        public static readonly Color TextPrimary   = Color.FromArgb(234, 234, 240); // #EAEAF0
        public static readonly Color TextSecondary = Color.FromArgb(166, 173, 200); // #A6ADC8
        public static readonly Color TextMuted     = Color.FromArgb(108, 112, 134); // #6C7086

        // ── Accent / primary action ───────────────────────────────────────
        public static readonly Color AccentPrimary = Color.FromArgb(137, 180, 250); // #89B4FA
        public static readonly Color AccentHover   = Color.FromArgb(180, 190, 254); // #B4BEFE
        public static readonly Color AccentLight   = Color.FromArgb(49, 50, 100);   // dark indigo bg
        public static readonly Color AccentSecond  = Color.FromArgb(243, 139, 168); // #F38BA8 pink

        // ── Semantic ──────────────────────────────────────────────────────
        public static readonly Color Success      = Color.FromArgb(166, 227, 161); // #A6E3A1
        public static readonly Color SuccessLight = Color.FromArgb(64, 110, 65);
        public static readonly Color Danger       = Color.FromArgb(243, 139, 168); // #F38BA8
        public static readonly Color DangerLight  = Color.FromArgb(100, 42, 55);
        public static readonly Color Warning      = Color.FromArgb(249, 226, 175); // #F9E2AF
        public static readonly Color WarningLight = Color.FromArgb(120, 80, 30);

        // ── Finance ───────────────────────────────────────────────────────
        public static readonly Color Income        = Color.FromArgb(166, 227, 161); // #A6E3A1
        public static readonly Color IncomeLight   = Color.FromArgb(64, 110, 65);
        public static readonly Color Expense       = Color.FromArgb(243, 139, 168); // #F38BA8
        public static readonly Color ExpenseLight  = Color.FromArgb(100, 42, 55);
        public static readonly Color Transfer      = Color.FromArgb(137, 180, 250); // #89B4FA
        public static readonly Color TransferLight = Color.FromArgb(49, 50, 100);

        // ── Input fields ──────────────────────────────────────────────────
        public static readonly Color InputBack   = Color.FromArgb(30, 30, 46);
        public static readonly Color InputBorder = Color.FromArgb(69, 71, 90);
        public static readonly Color InputFocus  = Color.FromArgb(137, 180, 250);

        // ── Data grid ─────────────────────────────────────────────────────
        public static readonly Color GridHeader   = Color.FromArgb(30, 30, 46);
        public static readonly Color GridRow      = Color.FromArgb(42, 42, 64);
        public static readonly Color GridRowAlt   = Color.FromArgb(37, 37, 56);
        public static readonly Color GridSelected = Color.FromArgb(59, 59, 90);
        public static readonly Color GridBorder   = Color.FromArgb(69, 71, 90);

        // ── Progress ──────────────────────────────────────────────────────
        public static readonly Color ProgressBack   = Color.FromArgb(69, 71, 90);
        public static readonly Color ProgressFill   = Color.FromArgb(137, 180, 250);
        public static readonly Color ProgressDanger = Color.FromArgb(243, 139, 168);
    }

    // ── Theme-aware helpers ────────────────────────────────────────────────
    public static bool IsDark(string theme)
        => theme == Core.AppConstants.Theme.Dark;

    public static Color GetBackground(string theme)
        => IsDark(theme) ? Dark.Background : Light.Background;

    public static Color GetSurface(string theme)
        => IsDark(theme) ? Dark.Surface : Light.Surface;

    public static Color GetTextPrimary(string theme)
        => IsDark(theme) ? Dark.TextPrimary : Light.TextPrimary;

    public static Color GetTextSecondary(string theme)
        => IsDark(theme) ? Dark.TextSecondary : Light.TextSecondary;

    public static Color GetCardBack(string theme)
        => IsDark(theme) ? Dark.CardBack : Light.CardBack;

    public static Color GetCardBorder(string theme)
        => IsDark(theme) ? Dark.CardBorder : Light.CardBorder;

    public static Color GetInputBack(string theme)
        => IsDark(theme) ? Dark.InputBack : Light.InputBack;

    public static Color GetGridHeader(string theme)
        => IsDark(theme) ? Dark.GridHeader : Light.GridHeader;

    public static Color GetGridRow(string theme)
        => IsDark(theme) ? Dark.GridRow : Light.GridRow;

    public static Color GetGridRowAlt(string theme)
        => IsDark(theme) ? Dark.GridRowAlt : Light.GridRowAlt;

    public static Color GetGridSelected(string theme)
        => IsDark(theme) ? Dark.GridSelected : Light.GridSelected;

    public static Color GetGridBorder(string theme)
        => IsDark(theme) ? Dark.GridBorder : Light.GridBorder;

    public static Color GetSidebarBack(string theme)
        => IsDark(theme) ? Dark.SidebarBack : Light.SidebarBack;

    public static Color GetSidebarText(string theme)
        => IsDark(theme) ? Dark.SidebarText : Light.SidebarText;

    public static Color GetSidebarHover(string theme)
        => IsDark(theme) ? Dark.SidebarHover : Light.SidebarHover;

    public static Color GetIncome(string theme)
        => IsDark(theme) ? Dark.Income : Light.Income;

    public static Color GetExpense(string theme)
        => IsDark(theme) ? Dark.Expense : Light.Expense;

    public static Color GetTransfer(string theme)
        => IsDark(theme) ? Dark.Transfer : Light.Transfer;

    public static Color GetProgressFill(string theme)
        => IsDark(theme) ? Dark.ProgressFill : Light.ProgressFill;

    public static Color GetProgressDanger(string theme)
        => IsDark(theme) ? Dark.ProgressDanger : Light.ProgressDanger;

    public static Color GetAccentPrimary(string theme)
        => IsDark(theme) ? Dark.AccentPrimary : Light.AccentPrimary;

    public static Color GetAccentSecond(string theme)
        => IsDark(theme) ? Dark.AccentSecond : Light.AccentSecond;
}
