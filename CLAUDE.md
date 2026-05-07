# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

```bash
# Build the solution
dotnet build

# Run the application
dotnet run --project PersonalFinanceApp/PersonalFinanceApp.csproj

# Build in release mode
dotnet build --configuration Release
```

There are no test projects in this solution.

## Architecture

This is a **Windows Forms (.NET 8.0)** desktop application for personal finance management, structured as two projects:

- `PersonalFinanceApp/` — Main WinForms app
- `SelfCreatedUI/` — Custom UI controls library (referenced by the main app)

### Layering

```
UI Layer        → UI/Forms/, UI/Controls/
Service Layer   → Services/
Repository Layer → Repositories/
Database        → SQL Server (ADO.NET, no ORM)
```

Each layer instantiates the next manually — there is no DI container. Services call repositories directly via `new()`. The UI layer instantiates services.

### Session State

`Core/Session.cs` is a static class that holds the authenticated user's context (UserID, Username, DefaultCurrency, Theme, IsLoggedIn). It is populated on login and cleared on logout. All layers access it directly.

### Database

`Core/DatabaseConnection.cs` is a static connection factory with a hardcoded connection string targeting a local SQL Server instance (`rin\sqlexpress`, database `PersonalFinanceDB`, Windows Integrated Security). All repository methods use async/await with parameterized queries via ADO.NET `SqlCommand`.

### Custom UI Controls (SelfCreatedUI)

The `SelfCreatedUI` library contains 35+ hand-crafted WinForms controls (buttons, grids, charts, toasts, sidebars, etc.) with built-in animation, double-buffering, and theme awareness. Do not replace these with standard WinForms controls — the visual design depends on them.

### Theme System

Dual Light/Dark themes are implemented via `SelfCreatedUI/ThemeManager.cs` and `PersonalFinanceApp/Resources/Colors.cs`. The active theme is persisted in the `UserSetting` DB table and loaded into `Session` at login. Controls read from `ThemeManager` or `Colors` at paint time.

### Key Domain Enumerations (defined in `Core/AppConstants.cs`)

| Domain | Values |
|---|---|
| Transaction types | 1 = Income, 2 = Expense, 3 = Transfer, 4 = Adjustment |
| Account types | 1 = Cash, 2 = Bank, 3 = E-Wallet, 4 = Savings, 5 = Credit Card, 6 = Debt |
| Category types | 1 = Income, 2 = Expense |
| Default currency | VND (also supports USD) |

### UI Text

The UI is in **Vietnamese**. Validation messages, labels, and user-facing strings throughout the app are in Vietnamese.

### Excel Export

`Services/ExportService.cs` uses **ClosedXML** to generate `.xlsx` reports. Password hashing uses **BCrypt.Net-Next** via `Helpers/PasswordHelper.cs`.
