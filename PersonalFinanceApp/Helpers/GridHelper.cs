using PersonalFinanceApp.Core;
using PersonalFinanceApp.Models;
using PersonalFinanceApp.Resources;

namespace PersonalFinanceApp.Helpers;

public static class GridHelper
{
    // ── Shared grid styling ────────────────────────────────────────────
    public static void StyleGrid(DataGridView grid, string theme)
    {
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.EnableHeadersVisualStyles = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.ReadOnly = true;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowTemplate.Height = 40;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ScrollBars = ScrollBars.Vertical;

        grid.BackgroundColor = Colors.GetSurface(theme);
        grid.GridColor = Colors.GetGridBorder(theme);

        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Colors.GetGridRow(theme),
            ForeColor = Colors.GetTextPrimary(theme),
            SelectionBackColor = Colors.GetGridSelected(theme),
            SelectionForeColor = Colors.GetTextPrimary(theme),
            Font = new Font("Segoe UI", 9.5f),
            Padding = new Padding(4, 0, 4, 0)
        };

        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Colors.GetGridRowAlt(theme),
            ForeColor = Colors.GetTextPrimary(theme),
            SelectionBackColor = Colors.GetGridSelected(theme),
            SelectionForeColor = Colors.GetTextPrimary(theme)
        };

        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Colors.GetGridHeader(theme),
            ForeColor = Colors.GetTextSecondary(theme),
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(4, 0, 4, 0)
        };

        grid.ColumnHeadersHeight = 38;
        grid.ColumnHeadersHeightSizeMode =
            DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
    }

    // ── Transaction columns setup ──────────────────────────────────────
    public static void SetupTransactionColumns(DataGridView grid)
    {
        grid.Columns.Clear();
        grid.AutoGenerateColumns = false;

        grid.Columns.AddRange(
            new DataGridViewTextBoxColumn
            {
                Name = "colDate",
                HeaderText = "Ngày",
                DataPropertyName = "DisplayDate",
                FillWeight = 80
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colType",
                HeaderText = "Loại",
                DataPropertyName = "DisplayType",
                FillWeight = 80
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Danh mục",
                DataPropertyName = "DisplayCategory",
                FillWeight = 110
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colAccount",
                HeaderText = "Tài khoản",
                DataPropertyName = "DisplayAccount",
                FillWeight = 110
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colNote",
                HeaderText = "Ghi chú",
                DataPropertyName = "DisplayNote",
                FillWeight = 140
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colAmount",
                HeaderText = "Số tiền",
                DataPropertyName = "DisplayAmount",
                FillWeight = 100,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight }
            }
        );
    }

    // ── Bind transactions — ID lưu vào Row.Tag ────────────────────────
    public static void BindTransactions(
        DataGridView grid,
        List<Transaction> transactions,
        string theme)
    {
        grid.DataSource = null;
        grid.Rows.Clear();

        // Không dùng DataSource binding để tránh anonymous type column name issues
        // Thêm row thủ công và lưu ID vào Tag
        grid.AutoGenerateColumns = false;

        if (grid.Columns.Count == 0)
            SetupTransactionColumns(grid);

        foreach (var t in transactions)
        {
            string accountDisplay = t.TransactionType == AppConstants.TransactionType.Transfer
                && !string.IsNullOrEmpty(t.ToAccountName)
                    ? $"{t.AccountName} → {t.ToAccountName}"
                    : t.AccountName;

            int rowIdx = grid.Rows.Add(
                t.TransactionDate.ToString(AppConstants.DateFormat),
                FormatHelper.FormatTransactionType(t.TransactionType),
                t.CategoryName,
                accountDisplay,
                t.Note ?? string.Empty,
                FormatHelper.FormatCurrency(t.Amount, t.Currency)
            );

            // Lưu TransactionID vào Tag — GetSelectedTransactionId đọc từ đây
            grid.Rows[rowIdx].Tag = t.TransactionID;

            // Color-code amount by type
            var amountCell = grid.Rows[rowIdx].Cells["colAmount"];
            amountCell.Style.ForeColor = t.TransactionType switch
            {
                AppConstants.TransactionType.Income => Colors.GetIncome(theme),
                AppConstants.TransactionType.Expense => Colors.GetExpense(theme),
                AppConstants.TransactionType.Transfer => Colors.GetTransfer(theme),
                _ => Colors.GetTextSecondary(theme)
            };
        }
    }

    // ── Account columns setup ──────────────────────────────────────────
    public static void SetupAccountColumns(DataGridView grid)
    {
        grid.Columns.Clear();
        grid.AutoGenerateColumns = false;

        grid.Columns.AddRange(
            new DataGridViewTextBoxColumn
            {
                Name = "colAccountName",
                HeaderText = "Tên tài khoản",
                DataPropertyName = "DisplayName",
                FillWeight = 160
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colAccountType",
                HeaderText = "Loại",
                DataPropertyName = "DisplayType",
                FillWeight = 100
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colCurrency",
                HeaderText = "Tiền tệ",
                DataPropertyName = "DisplayCurrency",
                FillWeight = 60
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colInitBalance",
                HeaderText = "Số dư ban đầu",
                DataPropertyName = "DisplayInitBalance",
                FillWeight = 110,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colBalance",
                HeaderText = "Số dư hiện tại",
                DataPropertyName = "DisplayBalance",
                FillWeight = 110,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight }
            }
        );
    }

    // ── Bind accounts — ID lưu vào Row.Tag ────────────────────────────
    public static void BindAccounts(DataGridView grid, List<Account> accounts)
    {
        grid.DataSource = null;
        grid.Rows.Clear();

        grid.AutoGenerateColumns = false;

        if (grid.Columns.Count == 0)
            SetupAccountColumns(grid);

        foreach (var a in accounts)
        {
            int rowIdx = grid.Rows.Add(
                a.AccountName,
                a.AccountTypeName,
                a.Currency,
                FormatHelper.FormatCurrency(a.InitialBalance, a.Currency),
                FormatHelper.FormatCurrency(a.Balance, a.Currency)
            );

            // Lưu AccountID vào Tag — GetSelectedAccountId đọc từ đây
            grid.Rows[rowIdx].Tag = a.AccountID;
        }
    }

    // ── Report columns setup ───────────────────────────────────────────
    public static void SetupReportColumns(DataGridView grid)
    {
        grid.Columns.Clear();
        grid.AutoGenerateColumns = false;

        grid.Columns.AddRange(
            new DataGridViewTextBoxColumn
            {
                Name = "colReportCategory",
                HeaderText = "Danh mục",
                FillWeight = 160
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colReportCount",
                HeaderText = "Số GD",
                FillWeight = 60,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colReportTotal",
                HeaderText = "Tổng tiền",
                FillWeight = 120,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colReportPercent",
                HeaderText = "%",
                FillWeight = 70,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight }
            }
        );
    }

    public static void BindReport(
        DataGridView grid, List<DTOs.CategoryReportDto> categories)
    {
        grid.DataSource = null;
        grid.Rows.Clear();

        grid.AutoGenerateColumns = false;

        if (grid.Columns.Count == 0)
            SetupReportColumns(grid);

        foreach (var c in categories)
        {
            grid.Rows.Add(
                c.CategoryName,
                c.Count.ToString(),
                FormatHelper.FormatCurrency(c.Total),
                FormatHelper.FormatPercent(c.Percentage)
            );
        }
    }

    // ── ID selectors — đọc từ Row.Tag ─────────────────────────────────

    /// <summary>Trả về TransactionID của row đang chọn, 0 nếu không có.</summary>
    public static long GetSelectedTransactionId(DataGridView grid)
    {
        if (grid.SelectedRows.Count == 0) return 0;
        var tag = grid.SelectedRows[0].Tag;
        return tag is long id ? id : Convert.ToInt64(tag ?? 0L);
    }

    /// <summary>Trả về AccountID của row đang chọn, 0 nếu không có.</summary>
    public static int GetSelectedAccountId(DataGridView grid)
    {
        if (grid.SelectedRows.Count == 0) return 0;
        var tag = grid.SelectedRows[0].Tag;
        return tag is int id ? id : Convert.ToInt32(tag ?? 0);
    }

    // ── Private helpers ────────────────────────────────────────────────
    private static Color GetTextSecondary(string theme)
        => Colors.IsDark(theme)
            ? Colors.Dark.TextSecondary
            : Colors.Light.TextSecondary;
}