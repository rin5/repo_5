# PROJECT_CONTEXT.md
> Persistent session memory. Update after each implementation session.
> Last updated: 2026-04-18 (UI Final Polishing: Logic & Glassmorphism)

---

## Architecture Summary

| Layer        | Technology                           | Notes                                         |
|--------------|--------------------------------------|-----------------------------------------------|
| UI           | WinForms .NET 8.0                    | UserControls as pages, loaded into MainForm   |
| Service      | Plain C# classes, async/await        | No DI container; manual `new()` throughout    |
| Repository   | ADO.NET, SqlCommand, async           | Each method opens its own connection          |
| Database     | SQL Server (local, `rin\sqlexpress`) | Windows Integrated Security, triggers active  |
| Custom UI    | SelfCreatedUI library (35+ controls) | Double-buffered, theme-aware; do NOT replace  |

**Session state:** `Core/Session.cs` — static singleton, populated on login, cleared on logout.  
**Connection factory:** `Core/DatabaseConnection.cs` — hardcoded connection string (known issue, Phase 2.1).  
**Logging:** `Core/AppLogger.cs` — async Channel-backed file logger, 5 MB rotation, 7-day retention.  
**Error handling:** `Helpers/MessageHelper.TryExecuteAsync` — catches SqlException / InvalidOperationException / Exception, logs + shows dialog.  
**Global handler:** `Program.cs` — `Application.ThreadException` + `AppDomain.CurrentDomain.UnhandledException`.

---

## Database Overview

Database: `PersonalFinanceDB`  
Server: `rin\sqlexpress` (local, Windows auth)

Key tables:

```
Users
  └─ Accounts               (UserID FK)
  └─ Transactions           (UserID, AccountID, ToAccountID, CategoryID FK)
  └─ Categories             (UserID FK)
  └─ Budgets                (UserID FK)
  └─ RecurringTransactions  (UserID, AccountID FK)
  └─ NetWorthSnapshots      (UserID FK)
  └─ CategorizationRules    (UserID FK)
  └─ UserSettings           (UserID FK)
```

**Triggers:** Balance update triggers fire on Transactions INSERT/UPDATE/DELETE.  
**Transaction types:** 1=Income, 2=Expense, 3=Transfer, 4=Adjustment  
**Account types:** 1=Cash, 2=Bank, 3=E-Wallet, 4=Savings, 5=Credit Card, 6=Debt  
**UI language:** Vietnamese throughout.

---

## Completed Systems

### Core
- [x] Authentication (BCrypt, login/register/logout)
- [x] Account CRUD + balance tracking via DB triggers
- [x] Transaction CRUD with paging, filtering, Excel export (ClosedXML)
- [x] Category management with type enforcement
- [x] Budget management + monthly overspend alert
- [x] User profile + settings (theme, currency)

### Intelligence Features (all 7 original specs)
- [x] **Auto-categorization** — `CategorizationService` + rules UI in CategoryControl tab 3
- [x] **Financial Health Score** — `InsightService.GetHealthScoreAsync()` → grade A–F; badge on Dashboard
- [x] **Cash Flow Forecast** — `InsightService.GetForecastAsync()` — days until balance depleted
- [x] **Recurring Transactions** — `RecurringService` + `RecurringScheduler`; startup + midnight timer
- [x] **Net Worth Timeline** — monthly snapshots + `ChartHelper.DrawNetWorthChart`
- [x] **Linear Regression Forecast** — `IForecastStrategy` / `LinearRegressionForecastStrategy` / `ForecastService`; OLS; rendered in ChartControl tab 3
- [x] **Insight Engine (Phase 2.3)** — `InsightEngineService`, 4 rules, `EngineInsightDto` priority-sorted; Priority-1 badge on Dashboard; InsightControl migrated from old InsightService
- [x] **Monthly Review** — `MonthlyReviewService.GenerateAsync(month, year)`

---

## Stability Fixes Applied (Phase 1 — 2026-03-31)

| # | Fix | Files |
|---|-----|-------|
| 1.1 | `BackupService.ClearAllUserDataAsync` — 8 DELETEs wrapped in `SqlTransaction` (atomic) | `BackupService.cs` |
| 1.2 | `RecurringService.ProcessDueAsync` — idempotency guard via `RecurringTransactionExistsAsync`; `UpdateNextRunDateAsync` failure now caught + logged | `RecurringService.cs`, `TransactionRepository.cs` |
| 1.3 | `AppLogger` — async `Channel<string>` drain thread; no UI thread I/O; 5 MB rotation; 7-day purge | `Core/AppLogger.cs` |
| 1.4 | `MainForm_Load` — `RunNowAsync` and `CaptureMonthlySnapshotAsync` individually guarded with try/catch | `MainForm.cs` |

---

## Development Roadmap

---

## Code Quality Hardening (Phase 1.5 — 2026-03-31)

### Performance Optimizations
| # | Change | Impact |
|---|--------|--------|
| H1 | `InsightService.GetHealthScoreAsync` — merged two `GetLastNMonthsAsync` calls (n=3 + n=6) into one `n=6` call; `current` derived from the same result set | −1 DB round-trip per health-score load (Dashboard + InsightControl) |
| H2 | `ForecastService` — `forecastPoints as List<T> ?? .ToList()` avoids copy when strategy already returns `List<T>` | −1 list allocation per forecast call |
| H3 | `ChartControl.GetThemeColors()` helper — resolves `IsDark` + color lookup once per mouse-move handler instead of 2–3 times | Fewer string comparisons on hot path |
| H4 | `CategorizationService.PredictCategoryAsync` — removed `rule.Keyword.ToLowerInvariant()` in loop body (keywords stored lowercase at insert) | −N alloc per categorization call |

### Architecture Fixes
| # | Change | Reason |
|---|--------|--------|
| A1 | `CategoryControl` — removed direct `CategorizationRuleRepository` field; routes through `CategorizationService.GetUserRulesAsync()` | UI control bypassed service layer |
| A2 | `CategorizationService.GetUserRulesAsync()` added | Exposes needed repo method via service boundary |
| A3 | Async lambda `tabCategories.SelectedIndexChanged` → named `async void tabCategories_SelectedIndexChanged` | Consistent with rest of codebase; named methods are easier to trace |

### Dead Code Removed
| # | What | Where |
|---|------|-------|
| D1 | `InsightService.GetInsightsAsync()` (superseded by `InsightEngineService`) | `InsightService.cs` |
| D2 | `InsightResult` and `InsightSeverity` records | `InsightDtos.cs` |
| D3 | `InsightService.DayNames` static field | `InsightService.cs` |
| D4 | `DashboardControl._reportService` field (declared, never read) | `DashboardControl.cs` |
| D5 | `ChartHelper.cs` unused `int pad` variable | `ChartHelper.cs` |

### Threading & Async Safety
| # | Change | Reason |
|---|--------|--------|
| T1 | `InsightEngineService` — per-rule 10s timeout via `CancellationTokenSource` + `Task.WhenAny` | Prevents single slow DB call from blocking entire engine |
| T2 | `ChartControl._isLoading` flag guard in `LoadActiveTabAsync` | Prevents concurrent tab-switch loads racing over shared `_pieData`/`_colData` etc. |

### Refactoring
| # | Change | Reason |
|---|--------|--------|
| R1 | `DashboardControl.PositionAlertBadge()` extracted | Eliminated duplicate badge positioning in `WireEvents` + `LoadAllAsync` |

**Build result after hardening: 0 errors, 0 warnings** (was 2 warnings before)

---

### Phase 1 — Stability & Data Integrity ✅ COMPLETE

### Phase 2 — Configuration & Resilience ← CURRENT PHASE
| Task | Description | Files | Complexity |
|------|-------------|-------|------------|
| 2.1 | Move connection string to `appsettings.json` | `DatabaseConnection.cs`, `.csproj` | Low |
| 2.2 | InsightEngineService — per-rule CancellationToken + 10 s timeout | `InsightEngineService.cs` | Low |
| 2.3 | Unify notification badge — MainForm uses InsightEngine priority-1 count instead of budget-only check | `MainForm.cs` | Low |

### Phase 3 — Intelligence Expansion
| Task | Description | Files | Complexity |
|------|-------------|-------|------------|
| 3.1 | 5th insight rule: spending anomaly (category spike >2σ vs 3-month mean) | `InsightEngineService.cs`, `ReportRepository.cs` | Medium |
| 3.2 | Per-category budget support | New `CategoryBudget` table, `BudgetService`, `BudgetControl` | High |
| 3.3 | Filtered Excel export (honour active filter state) | `ExportService.cs`, `TransactionListControl.cs` | Medium |

### Phase 4 — UX Polish
| Task | Description | Files | Complexity |
|------|-------------|-------|------------|
| 4.1 | Reusable loading overlay (spinner panel) | New helper or programmatic Panel | Low |
| 4.2 | Empty-state panels in TransactionList, AccountList | `TransactionListControl.cs`, `AccountListControl.cs` | Low |
| 4.3 | Button-disable guard for async ops (prevent double-submit) | New `AsyncGuard` helper | Low |
| 4.4 | Session inactivity auto-logout | `Core/Session.cs`, `MainForm.cs` | Medium |

---

## Key Files Quick Reference

| Purpose | File |
|---------|------|
| DB connection | `Core/DatabaseConnection.cs` |
| Session state | `Core/Session.cs` |
| Domain constants | `Core/AppConstants.cs` |
| Async logger | `Core/AppLogger.cs` |
| Error wrapper | `Helpers/MessageHelper.cs` |
| Insight engine | `Services/InsightEngineService.cs` |
| Insight DTOs | `DTOs/InsightEngineDtos.cs` |
| Forecast system | `Services/ForecastService.cs`, `Services/LinearRegressionForecastStrategy.cs` |
| Chart rendering | `Helpers/ChartHelper.cs` |
| Theme system | `SelfCreatedUI/ThemeManager.cs`, `Resources/Colors.cs` |
| Main navigation | `UI/Forms/MainForm.cs` |
| Dashboard | `UI/Controls/DashboardControl.cs` (+ `.Designer.cs`) |
| Insights page | `UI/Controls/InsightControl.cs` |

---

## UI Redesign Progress

### Design System
* [x] **Colors.cs** ✅ — Full palette overhaul: Light (Background #F5F6FA, Surface #FFFFFF, Primary #4F46E5, Accent #EC4899), Dark (Background #1E1E2E, Surface #2A2A40, Primary #89B4FA, Accent #F38BA8, Success #A6E3A1). Added `AccentLight` and `AccentSecond` properties. SidebarBack now vivid deep indigo (#312E81) in Light mode for dramatic sidebar contrast.

### Forms
* [x] **LoginForm** ✅ — **Sliding UI (Glassmorphism) Redesign**
  * Architecture: single 860×540 form; pnlMain (800×480) contains pnlLogin (left), pnlRegister (right), pnlSlide (topmost, slides over)
  * `SlidePanel` class (`UI/Forms/SlidePanel.cs`) — custom Panel overriding `OnPaintBackground` to draw `anhnen.png` + dark overlay so transparent child labels see the image
  * Animation: asymptotic easing `pnlSlide.Left += (targetX - pnlSlide.Left) / 5` via 15 ms timer; `UpdateSlideContent()` called on stop to swap greeting text
  * Initial state: `_isLoginState=true`, pnlSlide at x=400 (covers register half); switch toggles x between 400↔0
  * Glassmorphism main card: `pnlMain` painted with `Color.FromArgb(210,30,28,52)` + white 1.2px border, 20px rounded Region
  * Input wrappers: `pnlWrap*` panels with `BackColor=#2A2A40`, 8px rounded Region; TextBox has `BorderStyle.None`
  * Button gradient: `#89B4FA` → `#F38BA8` (Catppuccin Mocha blue→pink), horizontal, painted via `BtnGradient_Paint`
  * Focus glow: wrapper panel lightens to `#353555` on TextBox Enter, restores on Leave
  * Error labels: pink `#F38BA8` (Catppuccin danger)
  * DoubleBuffered on Form + all panels via reflection
  * `ThemeToggleSwitch` (`Helpers/UIEffects/Advanced/ThemeToggleSwitch.cs`) — pill-shaped sun/moon animated toggle replacing CheckBox in SettingControl; spring physics animation, star fade, moon craters, glow pulse
  * **Visual refinement (2026-04-18)**: `anhnen.png` registered in `Properties/Resources.resx`; `pnlSlide.BackgroundImage = Properties.Resources.anhnen` (Stretch); thick card shadow removed; pnlMain border → 1px `Color.FromArgb(40,255,255,255)`; pnlLogin/pnlRegister blueish tint `Color.FromArgb(200,20,24,46)` via Paint; placeholder text via Win32 `EM_SETCUEBANNER`; slide labels owner-drawn with drop shadow; `SlidePanel.DoubleBuffered = true`
  * **UI Final Polishing (2026-04-18)**: Fixed content logic — slide at right shows "Bạn chưa có tài khoản?"/"Đăng ký ngay →", slide at left shows "Đã có tài khoản?"/"← Đăng nhập ngay"; removed `PnlSection_Paint` (eliminates vertical seam/dividing line); pnlMain alpha reduced to 170 for deeper glassmorphism; double fog pass to simulate blur; wrapper `Paint` event draws blue glow border on focus; all panel Margin/Padding zeroed; `lblSlideGreet`/`lblSlideDesc` invalidated after text update
  * Build: 0 errors, 0 warnings
* [x] **RegisterForm** ✅
  * Designer: form 560×660, card 400×520 at (80, 72), 16 fields with 9.5pt Bold labels, error labels 8.5pt Italic, button 11pt Bold 48px tall
  * Header: same 3-stop indigo→purple gradient strip (68px) painted on form canvas — visual continuity with LoginForm
  * Back button: ghost style (white text, white-tinted rounded bg) rendered entirely in Paint — sits on gradient strip
  * Card: white surface, 16px rounded corners via Region clip, elevation-3 shadow
  * Register button: vertical gradient (indigo→deeper indigo) via Paint override, 14px glow + ripple + 3px lift
  * Error labels: danger red italic 8.5pt, field labels AccentPrimary bold
* [ ] MainForm
* [ ] DashboardControl
* [ ] AccountListControl
* [ ] TransactionListControl
* [ ] BudgetControl
* [ ] CategoryControl
* [ ] ChartControl
* [ ] InsightControl
* [ ] ReportControl
* [ ] SettingControl
* [ ] ProfileControl
* [ ] NoteControl
* [ ] RecurringControl
* [ ] AccountForm
* [ ] CategoryForm
* [ ] TransactionForm
* [ ] TransferForm
* [ ] RecurringForm
* [ ] NoteForm
* [ ] NotificationForm
* [ ] RuleForm

---

## UI Apply Progress

* [x] LoginForm.cs ✅ — **Full Sliding UI Redesign (2026-04-18)**
  * `SlidePanel.cs` new file in `UI/Forms/`; overrides `OnPaintBackground` for image+overlay so transparent labels work
  * Asymptotic slide animation; gradient buttons (#89B4FA→#F38BA8); dark glassmorphism card; rounded input wrappers
* [x] RegisterForm.cs ✅
  * `OnHandleCreated` → `WindowEffects`: dark=false, rounded corners, shadow
  * `ElevationRenderer.ApplyElevation(pnlRegisterCard, 2)` + shadow via `RegisterForm_PaintCardShadow`
  * `btnRegister`: ripple + lift (2px) + glow via `BtnRegister_Paint`
  * `btnBack`: ripple + subtle lift (1px) via `BtnBack_Paint` — no glow (secondary action)
* [x] MainForm.cs ✅
  * Already had `WindowEffects` + `AnimationEngine` fade-in from Step 7 — retained
  * Added `using Advanced` namespace + `ApplyModernUI()` called after `ApplyStyles()`
  * All nav buttons: `RippleEffect.Attach` + `InteractionEffects.Attach` (1px lift) + Paint hook
  * `btnLogout`: ripple + 2px lift + danger `GlowAnimator` + Paint hook
  * `btnNotification`: ripple + `GlowAnimator`; `StartPulse` when `_notifCount > 0`, `StopPulse` when clear — wired in `CheckBudgetAlertAsync`
  * Title-bar buttons (close/min/max): ripple only via Paint hook
* [x] AccountForm.cs ✅
  * `OnHandleCreated` → `WindowEffects`: theme-aware dark mode, small rounded corners, shadow
  * `btnSave`: ripple + 2px lift + accent glow via Paint hook
  * `btnCancel`: ripple + 1px lift — no glow (secondary action)
  * No card panel — form itself is the dialog surface; DWM shadow covers depth
* [x] CategoryForm.cs ✅
  * `OnHandleCreated` → theme-aware dark mode, small rounded corners, DWM shadow
  * `btnSave`: ripple + 2px lift + accent glow via Paint hook
  * `btnCancel`: ripple + 1px lift — no glow
* [x] TransactionForm.cs ✅
  * `OnHandleCreated` → theme-aware dark mode, small rounded corners, DWM shadow
  * `btnSave`: ripple + 2px lift + accent glow via Paint hook
  * `btnCancel`: ripple + 1px lift — no glow
* [x] TransferForm.cs ✅
* [x] RecurringForm.cs ✅
* [x] NoteForm.cs ✅
* [x] NotificationForm.cs ✅
* [x] RuleForm.cs ✅
* [x] DashboardControl.cs ✅
* [x] AccountListControl.cs ✅
* [x] TransactionListControl.cs ✅
* [x] BudgetControl.cs ✅
* [x] CategoryControl.cs ✅
* [x] ChartControl.cs ✅
* [x] InsightControl.cs ✅
* [x] ReportControl.cs ✅
* [x] SettingControl.cs ✅
* [x] ProfileControl.cs ✅
* [x] NoteControl.cs ✅
* [x] RecurringControl.cs ✅

---

## Advanced UI Effects Progress

* [x] Step 8: Elevation / Depth Engine ✅
  * File created: `Helpers/UIEffects/Advanced/ElevationRenderer.cs`
  * Two-pass shadow: near (sharp, tight offset) + far (spread, soft) — both GDI+ only
  * 6 elevation levels (0–5) with interpolated float transitions
  * Single shared 16 ms `System.Windows.Forms.Timer` drives all attached controls
  * API: `ApplyElevation(Control, int level, int cornerRadius)`, `DrawElevation(Graphics, Control, Rectangle)`, `DrawElevationAtLevel(Graphics, Rectangle, float, int)`
  * Hover auto-raises level by +2; mouse-leave restores base level
  * Controls self-remove from state dict on `Disposed`
* [x] Step 9: Advanced Glow System ✅
  * File created: `Helpers/UIEffects/Advanced/GlowAnimator.cs`
  * Single shared 16 ms timer for all attached controls
  * Two modes: hover fade-in/out (lerp α toward target) + continuous pulse (sine wave, 0.25–1.0 α)
  * Quadratic alpha falloff across `radius` layers → soft outer glow, bright inner ring
  * API: `ApplyGlow(ctrl, color, radius, cornerRadius)`, `StartPulse(ctrl, ...)`, `StopPulse(ctrl)`, `DrawGlow(g, ctrl, bounds)`, `DrawGlowCore(g, bounds, ...)`
* [x] Step 10: Ripple / Water Effect ✅
  * File created: `Helpers/UIEffects/Advanced/RippleEffect.cs`
  * Single shared 16 ms timer; unlimited concurrent ripples per control
  * Each ripple: origin = click point, expands to diagonal of control, alpha fades 1→0 as radius/maxRadius progresses
  * Clipped to rounded-rect bounds so ripple never bleeds outside the control shape
  * API: `Attach(ctrl, color, speedFactor)`, `DrawRipples(g, ctrl, bounds, cornerRadius)`
* [x] Step 11: Gradient Light Animation ✅
  * File created: `Helpers/UIEffects/Advanced/GradientAnimator.cs`
  * Single shared 16 ms timer; position advances in normalised 0-1 space each tick
  * 5-stop `ColorBlend` gradient (transparent → highlight peak → transparent) swept L→R
  * Two attach modes: `ApplyShimmer` (continuous loop) + `ApplyHoverShimmer` (one-shot per hover)
  * Master alpha fades in/out smoothly; clip to rounded-rect so shimmer stays inside bounds
  * API: `ApplyShimmer(ctrl,...)`, `ApplyHoverShimmer(ctrl,...)`, `StopShimmer(ctrl)`, `DrawShimmer(g, ctrl, bounds)`
* [x] Step 12: Hover Lift + Micro Interaction ✅
  * File created: `Helpers/UIEffects/Advanced/InteractionEffects.cs`
  * Single shared 16 ms timer for all attached controls
  * Hover: Y-translate animates toward -liftPx (upward); restores on leave
  * Press: scale lerps to pressScale (default 0.96) from centre; lifts back to 0 while held
  * Release: scale returns to 1.0, lift returns to hover level if still hovered
  * `ApplyScaleTransform(g, ctrl)` helper for custom OnPaint integration
  * `GetScale` / `GetLift` accessors for controls that self-render
  * Original location saved and restored on Disposed
* [x] Step 13: Integration into ModernButton & Panel ✅
  * Modified: `Helpers/UIEffects/ModernButton.cs`, `Helpers/UIEffects/ModernPanel.cs`
  * ModernButton — replaced per-instance _animTimer with one static shared timer for ALL instances; wires ElevationRenderer + GlowAnimator + RippleEffect + GradientAnimator + InteractionEffects in OnHandleCreated
  * OnPaint draw order: Elevation → Glow → Body → Border → Shimmer → Ripple → Text
  * ModernPanel — optional EnableElevation / EnableGlow / EnableShimmer props; same draw order minus ripple
  * All effect toggles call ReWire() so properties can be changed at runtime
  * Build: 0 errors, 0 warnings

---

## UI Upgrade Progress

* [x] Step 1: Acrylic Blur ✅
  * File created: `Helpers/UIEffects/AcrylicBlur.cs`
  * APIs used: `SetWindowCompositionAttribute` (User32), `ACCENT_POLICY`, `WindowCompositionAttributeData`
  * Public methods: `ApplyAcrylic(Form, Color, byte)`, `ApplyBlur(Form)`, `Disable(Form)`
* [x] Step 2: Window Effects ✅
  * File created: `Helpers/UIEffects/WindowEffects.cs`
  * APIs used: `DwmSetWindowAttribute` (dwmapi), `DwmExtendFrameIntoClientArea`, `DwmIsCompositionEnabled`
  * Attributes: `DWMWA_USE_IMMERSIVE_DARK_MODE` (20), `DWMWA_WINDOW_CORNER_PREFERENCE` (33), `DWMWA_CAPTION_COLOR` (35), `DWMWA_BORDER_COLOR` (34)
  * Public methods: `EnableDarkMode`, `EnableRoundedCorners`, `DisableRoundedCorners`, `EnableShadow`, `SetCaptionColor`, `SetBorderColor`, `ApplyAll`
* [x] Step 3: Animation Engine ✅
  * File created: `Helpers/UIEffects/AnimationEngine.cs`
  * Timer-based (16 ms default ≈ 60 fps), `System.Windows.Forms.Timer`
  * Static helpers: `EaseInOut`, `Lerp`, `SmoothStep`, `LerpColor`
  * Instance methods: `AnimateTo`, `FadeIn`, `FadeOut`, `SlideIn`, `Stop`
  * Implements `IDisposable`
* [x] Step 4: Shadow Renderer ✅
  * File created: `Helpers/UIEffects/ShadowRenderer.cs`
  * GDI+ only — no third-party libs
  * Multi-layer alpha falloff: alpha ∝ (i/depth)² for smooth penumbra
  * Public methods: `DrawShadow`, `DrawShadowedPanel`, `DrawShadowedGradientPanel`, `RoundedRect`, `ClipToRoundedRect`
* [x] Step 5: ModernPanel ✅
  * File created: `Helpers/UIEffects/ModernPanel.cs`
  * Inherits `Panel`; full custom paint via `ControlStyles.UserPaint`
  * Properties: `CornerRadius`, `ShadowDepth`, `ShadowOffsetX/Y`, `ShadowColor`, `FillColor`, `BorderColor`, `BorderWidth`, `UseGradient`, `GradientTop/Bottom`, `ShowShadow`, `UseAcrylic`
  * Uses `ShadowRenderer.DrawShadow` + `RoundedRect`; double-buffered
* [x] Step 6: ModernButton ✅
  * File created: `Helpers/UIEffects/ModernButton.cs`
  * Inherits `Control` — full custom render, no default Button paint
  * `ControlStyles`: `UserPaint | AllPaintingInWmPaint | OptimizedDoubleBuffer | ResizeRedraw`
  * 16 ms timer animation: `LerpColor` between Normal/Hover/Pressed/Disabled targets
  * Properties: `CornerRadius`, `NormalColor`, `HoverColor`, `PressedColor`, `DisabledColor`, `TextColor`, `UseGradient`, `GradientTop/Bottom`, `ShowShadow`, `ShadowDepth`, `BorderWidth`, `BorderColor`, `TextAlign`
  * Shadow shrinks on press (offsetY 2→1); gradient tints on hover
* [x] Step 7: Apply to MainForm + UI ✅
  * Modified: `UI/Forms/MainForm.cs`
  * Added `using PersonalFinanceApp.Helpers.UIEffects`
  * `OnHandleCreated` → `ApplyWindowEffects()`: `EnableDarkMode`, `EnableRoundedCorners`, `EnableShadow`
  * `ApplyStyles()` re-calls `EnableDarkMode` on theme change (guard: `IsHandleCreated`)
  * `AnimationEngine.FadeIn` on `MainForm_Load` (0.07f speed ≈ smooth 300 ms fade)
  * `_animEngine` disposed on `FormClosed`
  * Build result: 0 errors, 0 warnings
