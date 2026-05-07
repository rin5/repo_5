# PROJECT_CONTEXT.md

## No Budget Mode

### Logic Changes

`BudgetControl` detects **No Budget Mode** at the start of every refresh:

```
_hasBudget = summary.HasBudget  (BudgetAmount > 0)
```

`BudgetRepository.GetMonthlySummaryAsync` always returns a DTO with `TotalSpent`
populated from actual transactions, even when no budgets exist (`BudgetAmount = 0`).

### UI Behavior

| Component | Budget exists | No Budget Mode |
|---|---|---|
| Summary Card 1 | Total budget amount | "—" + "Chưa đặt ngân sách" |
| Summary Card 2 | Total spent vs budget % | Actual total expense |
| Summary Cards 3/4/5 | Remaining / Overspent / Alerts | "—" |
| Category table – Budget col | Actual category budget | "—" (gray) |
| Category table – Progress col | Progress bar 0–100% | "N/A" (gray text) |
| Category table – tooltip | — | "Chưa đặt ngân sách cho danh mục này" |
| Pie chart title | "Phân phối ngân sách" | "Phân phối chi tiêu" |
| Pie chart data | Budget allocation (when all cats budgeted) else expense | Expense by category |
| Alerts panel | Per-budget threshold alerts | Single info message only |
| No-budget banner | Hidden | Visible with "Thêm ngân sách" button |

### Mixed-Case Support (some categories budgeted, others not)

- Categories without individual budget show "—" / "N/A" with gray cell styling and tooltips.
- Pie chart always uses **actual expense data** in mixed mode (never partial budget allocation).
- Alert system only fires for categories that have an individual budget and exceed their threshold.

### Affected Components

- `BudgetRepository.GetMonthlySummaryAsync` — always returns `TotalSpent` via
  direct transaction query when no budget rows exist.
- `BudgetControl._hasBudget` — set once per refresh; propagated to all display methods.
- `BudgetControl.CalculateCategoryOverview` — tags each DGV row with `BudgetCategoryDto`;
  progress column stores `-1` when `!HasBudget` so `CellPainting` renders "N/A".
- `BudgetControl.GenerateWarnings` — returns immediately with single info message when
  `!_hasBudget`; per-budget Alert50/80/100 thresholds only checked when budget exists.
- `BudgetControl._pnlNoBudget` / `_btnAddNoBudget` — dynamically created banner inserted
  at Z-order 1 (between filter bar and summary cards); toggled by `UpdateNoBudgetBanner()`.

---

## Budget Mode Logic

### Two Valid Modes

| Mode | DB condition | Trigger |
|---|---|---|
| **Total** | Single budget record where `CategoryID IS NULL` | User sets one budget for the whole month |
| **Category** | One or more records where `CategoryID IS NOT NULL` | User sets per-category budgets |

Mixing both modes in the same month is **never allowed**.

### Conflict Resolution (EnforceSingleModeAsync)

Called at the start of every `RefreshAllAsync`. When both types coexist for the selected month:
- Compare max `BudgetID` for each type — higher = more recently created
- The newer type **wins**; records of the losing type are deleted automatically
- `_budgetList` is reloaded after cleanup
- `_budgetMode` is set to `BudgetMode.Total`, `BudgetMode.Category`, or `BudgetMode.None`

### Add Budget Logic (requirement 6)

Because `EnforceSingleModeAsync` runs on every refresh, adding a budget of the wrong type automatically removes the conflicting records — no separate pre-save cleanup is needed. The highest-BudgetID rule ensures the most recently saved budget determines the active mode.

### UI per Mode

| Component | Total mode | Category mode |
|---|---|---|
| Category Overview | One row: "Tất cả danh mục" (no sub-rows) | One row per category |
| Category col tooltip | "Ngân sách áp dụng cho tất cả danh mục" | "Chưa đặt ngân sách cho danh mục này" (unbudgeted) |
| Pie chart | Expense distribution by category | Budget allocation by category |
| Card 5 | "—" / "Không áp dụng" | Warning category count |
| Totals row | None (the single row IS the total) | "Tổng cộng" row at bottom |

### Data Rules

- `_categoryData` rows are filtered to `HasBudget || TotalSpent > 0`
- In Total mode `totalSpentAll` comes from `summary.TotalSpent` (direct transaction query), not from `_categoryData` sum, for accuracy
- `_budgetMode` is the single source of truth; `CalculateCategoryOverview` branches on it

---

## Change: Merged ProfileControl + SettingControl

### Files Modified
- `PersonalFinanceApp/UI/Controls/ProfileControl.cs` — full rewrite (merged logic)
- `PersonalFinanceApp/UI/Controls/ProfileControl.Designer.cs` — full rewrite (new TabControl UI)
- `PersonalFinanceApp/UI/Forms/MainForm.cs` — updated nav click handlers

### Files Superseded (kept but no longer navigated to)
- `PersonalFinanceApp/UI/Controls/SettingControl.cs`
- `PersonalFinanceApp/UI/Controls/SettingControl.Designer.cs`

### New UI Structure

```
ProfileControl (UserControl, Dock=Fill)
└── tlpRoot (TableLayoutPanel, 2 rows)
    ├── pnlHeader (72px) — title + subtitle on sidebar-colored background
    └── tabMain (TabControl, fill)
        ├── Tab 1: Thông tin cá nhân
        │   └── tlpProfile (2 cols: 220px | fill)
        │       ├── grpAvatarInfo — PictureBox, display name, created-at, upload button
        │       └── grpPersonalInfo — Username(RO), Email, Phone, DOB, Save button
        ├── Tab 2: Tài khoản
        │   └── tlpAccount (2 rows: 240px | fill)
        │       ├── grpPasswordChange — current/new/confirm pwd + change button
        │       └── grpDangerZone — danger label + delete account button
        ├── Tab 3: Cài đặt ứng dụng
        │   └── tlpSettings (5 rows: 80/80/80/90/fill)
        │       ├── grpTheme — ThemeToggleSwitch + value label
        │       ├── grpCurrency — ComboBox VND/USD + save button
        │       ├── grpNotifications — CheckBox enable notifications
        │       ├── grpBackup — backup DB button
        │       └── grpDangerSettings — clear data + clear cache buttons
        └── Tab 4: Thông tin hệ thống
            └── tlpSystem — version, user ID, created date labels
```

### Logic Merged
- From ProfileControl: load user, update email, change password, delete account
- From SettingControl: load/save theme, load/save currency, backup DB, clear data, clear cache
- New UI-only: avatar upload (local display), phone TextBox, DOB DateTimePicker

### Constructor Signature Change
Before: `ProfileControl()`
After:  `ProfileControl(ThemeService themeService, int initialTab = 0)`

### Navigation Update
- navProfile_Click  → ProfileControl(_themeService, 0)  — opens Tab 1
- navSettings_Click → ProfileControl(_themeService, 2)  — opens Tab 3
