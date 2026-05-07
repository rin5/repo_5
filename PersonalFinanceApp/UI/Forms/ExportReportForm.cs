using PersonalFinanceApp.Core;
using PersonalFinanceApp.DTOs;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.Services;

namespace PersonalFinanceApp.UI.Forms;

public partial class ExportReportForm : Form
{
    private readonly ExportService _exportService = new();
    private readonly DateTime _defaultFrom;
    private readonly DateTime _defaultTo;

    public ExportReportForm(DateTime defaultFrom, DateTime defaultTo)
    {
        _defaultFrom = defaultFrom;
        _defaultTo   = defaultTo;
        InitializeComponent();
        ApplyStyles();
        WireEvents();
    }

    private void WireEvents()
    {
        Load += ExportReportForm_Load;
        btnExportNow.Click += btnExportNow_Click;
        btnCancel.Click    += (_, _) => Close();
    }

    private void ExportReportForm_Load(object? sender, EventArgs e)
    {
        dtpExportFrom.Value = _defaultFrom;
        dtpExportTo.Value   = _defaultTo;
    }

    private async void btnExportNow_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog
        {
            Title       = "Lưu báo cáo Excel",
            Filter      = "Excel Files (*.xlsx)|*.xlsx",
            DefaultExt  = "xlsx",
            FileName    = $"BaoCao_TongHop_{DateTime.Today:yyyyMMdd}.xlsx"
        };
        if (sfd.ShowDialog() != DialogResult.OK) return;

        btnExportNow.Enabled = false;
        btnExportNow.Text    = "Đang xuất…";

        await MessageHelper.TryExecuteAsync(async () =>
        {
            var options = new FullReportExportOptionsDto
            {
                IncludeSummary        = chkSummary.Checked,
                IncludeDetailedReport = chkDetailedReport.Checked,
                IncludeCharts         = chkCharts.Checked,
                IncludeAnalytics      = chkAnalytics.Checked,
                IncomeFilter          = chkIncome.Checked,
                ExpenseFilter         = chkExpense.Checked,
                DateFrom              = dtpExportFrom.Value.Date,
                DateTo                = dtpExportTo.Value.Date,
                FilePath              = sfd.FileName
            };

            var (ok, msg) = await _exportService.ExportFullReportAsync(options);
            if (ok)
            {
                MessageHelper.ShowSuccess($"Đã xuất báo cáo:\n{sfd.FileName}", "Xuất thành công");
                Close();
            }
            else
                MessageHelper.ShowError(msg, "Lỗi xuất báo cáo");

        }, "Xuất báo cáo");

        btnExportNow.Enabled = true;
        btnExportNow.Text    = "📥 Xuất";
    }

    private void ApplyStyles()
    {
        var t    = Session.Theme;
        bool dark = Colors.IsDark(t);

        BackColor       = Colors.GetBackground(t);
        pnlMain.BackColor = Colors.GetBackground(t);

        var textPrimary = Colors.GetTextPrimary(t);
        var secondary   = Colors.GetTextSecondary(t);
        var cardBack    = Colors.GetCardBack(t);
        var inputBack   = Colors.GetInputBack(t);

        lblTitle.ForeColor = textPrimary;

        foreach (var grp in new Control[] { grpSections, grpFilters, grpDateRange, grpExportType })
        {
            grp.BackColor = cardBack;
            grp.ForeColor = textPrimary;
        }

        foreach (var chk in new[] { chkSummary, chkDetailedReport, chkCharts, chkAnalytics,
                                     chkIncome, chkExpense })
        {
            chk.BackColor = cardBack;
            chk.ForeColor = textPrimary;
        }

        radExcel.BackColor = cardBack;
        radExcel.ForeColor = textPrimary;

        foreach (var dtp in new[] { dtpExportFrom, dtpExportTo })
        {
            dtp.BackColor = inputBack;
            dtp.ForeColor = textPrimary;
            dtp.CalendarForeColor = textPrimary;
        }

        foreach (var lbl in new[] { lblFromDate, lblToDate })
            lbl.ForeColor = secondary;

        btnExportNow.BackColor = Colors.GetAccentPrimary(t);
        btnExportNow.ForeColor = Color.White;
        btnExportNow.FlatStyle = FlatStyle.Flat;
        btnExportNow.FlatAppearance.BorderSize = 0;

        btnCancel.BackColor = dark ? Colors.Dark.CardBack : Colors.Light.CardBack;
        btnCancel.ForeColor = textPrimary;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.FlatAppearance.BorderSize = 1;
    }
}
