using System.Drawing.Drawing2D;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.DTOs;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Resources;
using PersonalFinanceApp.Services;

using Color = System.Drawing.Color;

namespace PersonalFinanceApp.UI.Controls;

public partial class ReportControl : UserControl
{
    // ── Services ──────────────────────────────────────────────────────
    private readonly ReportService            _reportService   = new();
    private readonly InsightService           _insightService  = new();
    private readonly ForecastService          _forecastService = new();
    private readonly ExportService            _exportService   = new();
    private readonly FinancialAnalysisService _analysisSvc     = new();
    private readonly MLForecastService        _mlSvc           = new();

    // ── Analytics state ───────────────────────────────────────────────
    private bool              _analyticsLoaded    = false;
    private InsightResultDto? _analyticsResult;
    private MLForecastService.ForecastDetail? _analyticsForecastDetail;

    // ── Chart data cache ──────────────────────────────────────────────
    private List<CategoryReportDto> _pieData           = [];
    private List<MonthlyReportDto>  _colData           = [];
    private List<TrendDto>          _lineData          = [];
    private List<NetWorthPoint>     _netWorthData      = [];
    private List<NetWorthPoint>     _netWorthForecast  = [];

    // ── Chart hit points ──────────────────────────────────────────────
    private List<ChartHitPoint> _colHits      = [];
    private List<ChartHitPoint> _lineHits     = [];
    private List<ChartHitPoint> _netWorthHits = [];

    // ── Chart hover state ─────────────────────────────────────────────
    private int   _pieHoveredIndex = -1;
    private int   _colHoveredGroup = -1;
    private float _lineHoverX      = -1;
    private float _netWorthHoverX  = -1;

    // ── Chart pan state ───────────────────────────────────────────────
    private int  _colPanOffset      = 0;
    private int  _linePanOffset     = 0;
    private int  _netWorthPanOffset = 0;
    private bool _isDragging  = false;
    private int  _dragStartX  = 0;
    private int  _dragPanStart = 0;
    private const int VisibleWindow = 12;

    // ── Tooltip overlay ───────────────────────────────────────────────
    private readonly TooltipOverlay _tooltip = new();

    // ── Load guard ────────────────────────────────────────────────────
    private bool _isLoading;

    public ReportControl()
    {
        InitializeComponent();
        ApplyStyles();
        ApplyModernUI();
        WireEvents();
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        _tooltip.Hide();
        _tooltip.Dispose();
        base.OnHandleDestroyed(e);
    }

    // ── Modern UI ─────────────────────────────────────────────────────
    private void ApplyModernUI()
    {
        RippleEffect.Attach(btnGenerate, Color.FromArgb(180, 255, 255, 255));
        InteractionEffects.Attach(btnGenerate, liftPx: 2f, pressScale: 0.97f);
        GlowAnimator.ApplyGlow(btnGenerate, Colors.GetAccentPrimary(Session.Theme), radius: 8, cornerRadius: 4);
        btnGenerate.Paint += (_, pe) =>
        {
            var b = new Rectangle(0, 0, btnGenerate.Width, btnGenerate.Height);
            GlowAnimator.DrawGlow(pe.Graphics, btnGenerate, b);
            RippleEffect.DrawRipples(pe.Graphics, btnGenerate, b, cornerRadius: 4);
        };

        RippleEffect.Attach(btnExport, Color.FromArgb(180, 255, 255, 255));
        InteractionEffects.Attach(btnExport, liftPx: 2f, pressScale: 0.97f);
        GlowAnimator.ApplyGlow(btnExport, Colors.GetIncome(Session.Theme), radius: 8, cornerRadius: 4);
        btnExport.Paint += (_, pe) =>
        {
            var b = new Rectangle(0, 0, btnExport.Width, btnExport.Height);
            GlowAnimator.DrawGlow(pe.Graphics, btnExport, b);
            RippleEffect.DrawRipples(pe.Graphics, btnExport, b, cornerRadius: 4);
        };
    }

    // ── Wire events ───────────────────────────────────────────────────
    private void WireEvents()
    {
        Load += ReportControl_Load;

        cmbPeriodType.SelectedIndex = 0; // Tháng
        cmbMonth.SelectedIndex = DateTime.Today.Month - 1;
        var yi = cmbYear.Items.IndexOf(DateTime.Today.Year.ToString());
        cmbYear.SelectedIndex = yi >= 0 ? yi : cmbYear.Items.Count - 1;

        cmbPeriodType.SelectedIndexChanged += cmbPeriodType_Changed;
        btnGenerate.Click += btnGenerate_Click;
        btnExport.Click   += btnExport_Click;

        tabMain.SelectedIndexChanged += tabMain_Changed;

        // Chart paint events
        picPie.Paint      += (_, e) => DrawPie(e.Graphics);
        picColumn.Paint   += (_, e) => DrawColumn(e.Graphics);
        picLine.Paint     += (_, e) => DrawLine(e.Graphics);
        picNetWorth.Paint += (_, e) => DrawNetWorth(e.Graphics);

        // Chart resize
        picPie.Resize     += (_, _) => picPie.Invalidate();
        picColumn.Resize  += (_, _) => picColumn.Invalidate();
        picLine.Resize    += (_, _) => picLine.Invalidate();
        picNetWorth.Resize += (_, _) => picNetWorth.Invalidate();

        // Chart mouse
        picPie.MouseMove  += PieMouse_Move;
        picPie.MouseLeave += PieMouse_Leave;

        picColumn.MouseMove  += ColMouse_Move;
        picColumn.MouseLeave += ColMouse_Leave;
        picColumn.MouseDown  += Chart_MouseDown;
        picColumn.MouseUp    += Chart_MouseUp;

        picLine.MouseMove  += LineMouse_Move;
        picLine.MouseLeave += LineMouse_Leave;
        picLine.MouseDown  += Chart_MouseDown;
        picLine.MouseUp    += Chart_MouseUp;

        picNetWorth.MouseMove  += NetWorthMouse_Move;
        picNetWorth.MouseLeave += NetWorthMouse_Leave;
        picNetWorth.MouseDown  += Chart_MouseDown;
        picNetWorth.MouseUp    += Chart_MouseUp;

        tabSubCharts.SelectedIndexChanged += (_, _) =>
        {
            _tooltip.Hide();
            _ = LoadActiveChartTabAsync();
        };
        tabSubCharts.MouseDown += (_, _) => _tooltip.Hide();

        // Analytics tab controls
        var ai = cmbAnalysisYear.Items.IndexOf(DateTime.Today.Year.ToString());
        cmbAnalysisMonth.SelectedIndex = DateTime.Today.Month - 1;
        cmbAnalysisYear.SelectedIndex  = ai >= 0 ? ai : cmbAnalysisYear.Items.Count - 1;
        btnRunAnalysis.Click += async (_, _) => await RunAnalyticsAsync(force: true);
        btnCompare.Click     += async (_, _) => await RunCompareAsync();

        // Init compare combos to previous month vs current month
        int prevMonth = DateTime.Today.Month == 1 ? 12 : DateTime.Today.Month - 1;
        int prevYear  = DateTime.Today.Month == 1 ? DateTime.Today.Year - 1 : DateTime.Today.Year;
        cmbCompareAMonth.SelectedIndex = prevMonth - 1;
        var cai = cmbCompareAYear.Items.IndexOf(prevYear.ToString());
        cmbCompareAYear.SelectedIndex = cai >= 0 ? cai : cmbCompareAYear.Items.Count - 1;
        cmbCompareBMonth.SelectedIndex = DateTime.Today.Month - 1;
        var cbi = cmbCompareBYear.Items.IndexOf(DateTime.Today.Year.ToString());
        cmbCompareBYear.SelectedIndex = cbi >= 0 ? cbi : cmbCompareBYear.Items.Count - 1;

        flpAnalyticsInsights.SizeChanged += (_, _) => UpdateAnalyticsInsightCardWidths();

        // Double-buffer all PictureBoxes
        foreach (var pic in new[] { picPie, picColumn, picLine, picNetWorth })
        {
            pic.BackColor = Colors.GetCardBack(Session.Theme);
            pic.BorderStyle = BorderStyle.None;
            typeof(PictureBox)
                .GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance)
                ?.SetValue(pic, true);
        }
    }

    // ── Load ──────────────────────────────────────────────────────────
    private async void ReportControl_Load(object? sender, EventArgs e)
    {
        await LoadAllAsync();
    }

    private async void btnGenerate_Click(object? sender, EventArgs e)
        => await LoadAllAsync();

    private async void tabMain_Changed(object? sender, EventArgs e)
    {
        if (tabMain.SelectedIndex == 2)
            await LoadActiveChartTabAsync();
        else if (tabMain.SelectedIndex == 3 && !_analyticsLoaded)
            await RunAnalyticsAsync(force: false);
    }

    private void cmbPeriodType_Changed(object? sender, EventArgs e)
    {
        bool isCustom = cmbPeriodType.SelectedIndex == 4;
        bool isMonth  = cmbPeriodType.SelectedIndex == 0;

        pnlDateRange.Visible = isCustom;
        cmbMonth.Visible     = isMonth;
    }

    private async void btnExport_Click(object? sender, EventArgs e)
    {
        var (from, to) = GetDateRange();
        using var form = new Forms.ExportReportForm(from, to);
        form.ShowDialog(this);
        await Task.CompletedTask;
    }

    // ── Main load ─────────────────────────────────────────────────────
    private async Task LoadAllAsync()
    {
        if (_isLoading) return;
        _isLoading = true;
        try
        {
            await MessageHelper.TryExecuteAsync(async () =>
            {
                var (from, to) = GetDateRange();
                int year = GetSelectedYear();

                var summaryTask    = _reportService.GetSummaryDataAsync(from, to);
                var categoriesTask = _reportService.GetCategoryBreakdownAsync(from, to);
                var detailTask     = _reportService.GetDetailedTransactionsAsync(from, to);
                var netWorthTask   = _reportService.GetNetWorthAsync();

                await Task.WhenAll(summaryTask, categoriesTask, detailTask, netWorthTask);

                var summary    = await summaryTask;
                var categories = await categoriesTask;
                var details    = await detailTask;
                var netWorth   = await netWorthTask;

                UpdateSummaryCards(summary, netWorth.NetWorth);
                BindOverviewTab(categories, summary);
                BindDetailedReportTab(details);

                if (tabMain.SelectedIndex == 2)
                    await LoadChartsAsync(from, to, year);

            }, "Tải báo cáo");
        }
        finally
        {
            _isLoading = false;
        }
    }

    // ── Summary cards ─────────────────────────────────────────────────
    private void UpdateSummaryCards(ReportSummaryDto s, decimal actualBalance)
    {
        var t = Session.Theme;
        lblIncomeAmt.Text   = FormatHelper.FormatCurrency(s.TotalIncome);
        lblExpenseAmt.Text  = FormatHelper.FormatCurrency(s.TotalExpense);
        lblBalanceAmt.Text  = FormatHelper.FormatCurrency(actualBalance);
        lblBalanceAmt.ForeColor = actualBalance >= 0
            ? Colors.GetIncome(t)
            : Colors.GetExpense(t);
        lblSavingAmt.Text   = $"{s.SavingRate:0.0}%";
        bool isDark = Colors.IsDark(t);
        lblSavingAmt.ForeColor = s.SavingRate >= 20 ? Colors.GetIncome(t)
            : s.SavingRate >= 10 ? (isDark ? Colors.Dark.Warning : Colors.Light.Warning)
            : Colors.GetExpense(t);
    }

    // ── Overview tab ──────────────────────────────────────────────────
    private void BindOverviewTab(List<CategoryReportDto> categories, ReportSummaryDto summary)
    {
        lblStatTxCount.Text = $"Số giao dịch: {summary.TransactionCount}";

        var top = categories.FirstOrDefault();
        lblStatTopCat.Text = top is not null
            ? $"Danh mục lớn nhất: {top.CategoryName} ({top.Percentage:0.0}%)"
            : "Danh mục lớn nhất: —";

        var monthCount = Math.Max(1,
            (int)Math.Ceiling((GetDateRange().End - GetDateRange().Start).TotalDays / 30.0));
        decimal avgExp = summary.TransactionCount > 0
            ? Math.Round(summary.TotalExpense / monthCount, 0) : 0;
        lblStatAvgExpense.Text = $"Chi tiêu TB/tháng: {FormatHelper.FormatCurrency(avgExp)}";

        BindCategoryGrid(grdTopCategories, categories);
    }

    // ── Detailed report tab ───────────────────────────────────────────
    private void BindDetailedReportTab(List<TransactionReportDto> details)
    {
        grdDetailedReport.Columns.Clear();
        GridHelper.StyleGrid(grdDetailedReport, Session.Theme);

        grdDetailedReport.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Date", HeaderText = "Ngày",
            DataPropertyName = "TransactionDate", Width = 100
        });
        grdDetailedReport.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Type", HeaderText = "Loại",
            DataPropertyName = "TypeDisplay", Width = 100
        });
        grdDetailedReport.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Category", HeaderText = "Danh mục",
            DataPropertyName = "CategoryName", Width = 180
        });
        grdDetailedReport.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Account", HeaderText = "Tài khoản",
            DataPropertyName = "AccountName", Width = 150
        });
        grdDetailedReport.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Amount", HeaderText = "Số tiền",
            DataPropertyName = "AmountDisplay", Width = 130,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight
            }
        });
        grdDetailedReport.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Note", HeaderText = "Ghi chú",
            DataPropertyName = "Note"
        });

        var rows = details.Select(d => new
        {
            d.TransactionDate,
            TypeDisplay   = FormatHelper.FormatTransactionType(d.TransactionType),
            d.CategoryName,
            d.AccountName,
            AmountDisplay = FormatHelper.FormatCurrency(d.Amount),
            Note          = d.Note ?? string.Empty
        }).ToList();

        // Format date column
        grdDetailedReport.Columns["Date"]!.DefaultCellStyle.Format = "dd/MM/yyyy";

        var bs = new System.Windows.Forms.BindingSource();
        bs.DataSource = rows;
        grdDetailedReport.DataSource = bs;

        // Color income/expense rows
        grdDetailedReport.CellFormatting -= DetailGrid_CellFormatting;
        grdDetailedReport.Tag = details;
        grdDetailedReport.CellFormatting += DetailGrid_CellFormatting;
    }

    private void DetailGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (grdDetailedReport.Tag is not List<TransactionReportDto> details) return;
        if (e.RowIndex < 0 || e.RowIndex >= details.Count) return;
        if (e.ColumnIndex != grdDetailedReport.Columns["Amount"]?.Index) return;

        var d = details[e.RowIndex];
        e.CellStyle!.ForeColor = d.TransactionType == AppConstants.TransactionType.Income
            ? Colors.GetIncome(Session.Theme)
            : Colors.GetExpense(Session.Theme);
    }


    private void BindCategoryGrid(DataGridView grid, List<CategoryReportDto> categories)
    {
        grid.Columns.Clear();
        GridHelper.StyleGrid(grid, Session.Theme);
        grid.Columns.Add(new DataGridViewTextBoxColumn
        { Name = "CatName", HeaderText = "Danh mục", DataPropertyName = "CategoryName", Width = 220 });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        { Name = "Count", HeaderText = "Số GD", DataPropertyName = "Count", Width = 80 });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        { Name = "Total", HeaderText = "Tổng tiền", DataPropertyName = "TotalDisplay", Width = 160,
          DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        { Name = "Pct", HeaderText = "Tỷ lệ (%)", DataPropertyName = "Percentage", Width = 100,
          DefaultCellStyle = new DataGridViewCellStyle
          { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "0.0" } });

        var rows = categories.Select(c => new
        {
            c.CategoryName,
            c.Count,
            TotalDisplay = FormatHelper.FormatCurrency(c.Total),
            c.Percentage
        }).ToList();

        grid.DataSource = new System.Windows.Forms.BindingSource { DataSource = rows };
    }


    // ── Chart loading ─────────────────────────────────────────────────
    private async Task LoadActiveChartTabAsync()
    {
        try
        {
            var (from, to) = GetDateRange();
            await LoadChartsAsync(from, to, GetSelectedYear());
        }
        catch (Exception ex)
        {
            MessageHelper.ShowError($"Không thể tải biểu đồ: {ex.Message}");
        }
    }

    private async Task LoadChartsAsync(DateTime from, DateTime to, int year)
    {
        switch (tabSubCharts.SelectedIndex)
        {
            case 0: await LoadPieAsync(from, to);      break;
            case 1: await LoadColumnAsync(from, to);   break;
            case 2: await LoadLineAsync(from, to);     break;
            case 3: await LoadNetWorthAsync();         break;
        }
    }

    private async Task LoadPieAsync(DateTime from, DateTime to)
    {
        _pieData = await _reportService.GetCategoryBreakdownAsync(from, to);
        _pieHoveredIndex = -1;
        picPie.Invalidate();
    }

    private async Task LoadColumnAsync(DateTime from, DateTime to)
    {
        var all = new List<MonthlyReportDto>();
        for (int y = from.Year; y <= to.Year; y++)
            all.AddRange(await _reportService.GetMonthlyColumnDataAsync(y));

        // Show all months of the fetched year(s) — no month-level filter so the chart
        // always shows meaningful context rather than a single bar when "Tháng" is selected.
        _colData = all.OrderBy(d => d.Year).ThenBy(d => d.Month).ToList();

        _colPanOffset = Math.Max(0, _colData.Count - VisibleWindow);
        _colHoveredGroup = -1;
        picColumn.Invalidate();
    }

    private async Task LoadLineAsync(DateTime from, DateTime to)
    {
        _lineData = await _reportService.GetTrendDataAsync(from, to);
        _linePanOffset = Math.Max(0, _lineData.Count - VisibleWindow);
        _lineHoverX = -1;
        picLine.Invalidate();
    }

    private async Task LoadNetWorthAsync()
    {
        var dataTask     = _insightService.GetNetWorthTimelineAsync(24);
        var forecastTask = _forecastService.GetNetWorthForecastAsync(3);
        await Task.WhenAll(dataTask, forecastTask);

        _netWorthData    = await dataTask;
        var fr           = await forecastTask;
        _netWorthForecast = fr.HasForecast ? fr.ForecastPoints : [];

        _netWorthPanOffset = Math.Max(0, _netWorthData.Count - VisibleWindow);
        _netWorthHoverX = -1;
        picNetWorth.Invalidate();
    }

    // ── Chart paint ───────────────────────────────────────────────────
    private void DrawPie(Graphics g)
    {
        var (from, to) = GetDateRange();
        ChartHelper.DrawPieChart(g, picPie.Width, picPie.Height,
            _pieData, Session.Theme, _pieHoveredIndex,
            periodLabel: FormatPeriodLabel(from, to),
            chartTitle: "Tỷ lệ chi tiêu theo danh mục");
    }

    private void DrawColumn(Graphics g)
    {
        _colHits = ChartHelper.DrawColumnChart(
            g, picColumn.Width, picColumn.Height,
            _colData, Session.Theme,
            _colHoveredGroup, _colPanOffset, VisibleWindow,
            chartTitle: "Thu nhập & Chi tiêu theo tháng");

        if (_colHoveredGroup >= 0) DrawColumnCrosshair(g);
    }

    private void DrawLine(Graphics g)
    {
        _lineHits = ChartHelper.DrawLineChart(
            g, picLine.Width, picLine.Height,
            _lineData, Session.Theme,
            _lineHoverX, _linePanOffset, VisibleWindow,
            chartTitle: "Xu hướng thu chi theo thời gian");
    }

    private void DrawNetWorth(Graphics g)
    {
        _netWorthHits = ChartHelper.DrawNetWorthChart(
            g, picNetWorth.Width, picNetWorth.Height,
            _netWorthData, _netWorthForecast, Session.Theme,
            _netWorthHoverX, _netWorthPanOffset, VisibleWindow,
            chartTitle: "Biến động tài sản ròng");
    }

    private void DrawColumnCrosshair(Graphics g)
    {
        if (_colHits.Count == 0) return;
        int padLeft = 64, padRight = 20, padTop = 36, padBottom = 48;
        int chartW = picColumn.Width - padLeft - padRight;
        int groupCount = Math.Min(VisibleWindow, _colData.Count);
        if (groupCount <= 0) return;
        int gw  = chartW / groupCount;
        int rel = _colHoveredGroup - _colPanOffset;
        if (rel < 0 || rel >= groupCount) return;
        int gx = padLeft + rel * gw + gw / 2;
        using var pen = new Pen(Color.FromArgb(45, 108, 99, 241), 1f)
        { DashStyle = DashStyle.Dash };
        g.DrawLine(pen, gx, padTop, gx, padTop + (picColumn.Height - padTop - padBottom));
    }

    // ── Chart mouse — Pie ─────────────────────────────────────────────
    private void PieMouse_Move(object? sender, MouseEventArgs e)
    {
        int idx = ChartHelper.HitTestPie(e.X, e.Y, picPie.Width, picPie.Height, _pieData);
        if (idx == _pieHoveredIndex) return;
        _pieHoveredIndex = idx;
        picPie.Invalidate();
        picPie.Cursor = idx >= 0 ? Cursors.Hand : Cursors.Default;

        if (idx >= 0 && idx < _pieData.Count)
        {
            var pt = _pieData[idx];
            var hits = new List<ChartHitPoint>
            {
                new(0, 0, pt.CategoryName, pt.Total,
                    ChartHelper.Palette[idx % ChartHelper.Palette.Length],
                    $"{pt.Percentage:0.0}%")
            };
            _tooltip.ShowAt(picPie, e.Location, hits, Session.Theme);
        }
        else _tooltip.Hide();
    }

    private void PieMouse_Leave(object? sender, EventArgs e)
    {
        _pieHoveredIndex = -1;
        picPie.Invalidate();
        _tooltip.Hide();
    }

    // ── Chart mouse — Column ──────────────────────────────────────────
    private void ColMouse_Move(object? sender, MouseEventArgs e)
    {
        if (_isDragging)
        {
            int delta = (_dragStartX - e.X) / 28;
            int newOffset = Math.Clamp(_dragPanStart + delta, 0,
                Math.Max(0, _colData.Count - VisibleWindow));
            if (newOffset != _colPanOffset) { _colPanOffset = newOffset; picColumn.Invalidate(); }
            _tooltip.Hide();
            picColumn.Cursor = Cursors.SizeWE;
            return;
        }

        int padLeft  = 64;
        int chartW   = picColumn.Width - padLeft - 20;
        int groupCount = Math.Min(VisibleWindow, _colData.Count);
        if (groupCount <= 0) return;
        int gw = chartW / groupCount;
        int relIdx = (e.X - padLeft) / Math.Max(gw, 1);
        int absIdx = relIdx < 0 || relIdx >= groupCount ? -1 : relIdx + _colPanOffset;

        if (absIdx == _colHoveredGroup) return;
        _colHoveredGroup = absIdx;
        picColumn.Invalidate();

        if (absIdx >= 0 && absIdx < _colData.Count)
        {
            var d = _colData[absIdx];
            var (inc, exp) = GetThemeColors();
            string lbl = $"T{d.Month:D2}/{d.Year % 100:D2}";
            _tooltip.ShowAt(picColumn, e.Location, [
                new(0,0,lbl,d.TotalIncome,  inc, "Thu nhập"),
                new(0,0,lbl,d.TotalExpense, exp, "Chi tiêu")
            ], Session.Theme);
            picColumn.Cursor = Cursors.Hand;
        }
        else { _tooltip.Hide(); picColumn.Cursor = Cursors.Default; }
    }

    private void ColMouse_Leave(object? sender, EventArgs e)
    {
        _colHoveredGroup = -1;
        _isDragging = false;
        _tooltip.Hide();
        picColumn.Invalidate();
        picColumn.Cursor = Cursors.Default;
    }

    // ── Chart mouse — Line ────────────────────────────────────────────
    private void LineMouse_Move(object? sender, MouseEventArgs e)
    {
        if (_isDragging)
        {
            int delta = (_dragStartX - e.X) / 22;
            int newOffset = Math.Clamp(_dragPanStart + delta, 0,
                Math.Max(0, _lineData.Count - VisibleWindow));
            if (newOffset != _linePanOffset) { _linePanOffset = newOffset; picLine.Invalidate(); }
            _tooltip.Hide();
            picLine.Cursor = Cursors.SizeWE;
            return;
        }

        if (Math.Abs(e.X - _lineHoverX) < 3) return;
        _lineHoverX = e.X;
        picLine.Invalidate();

        int visCount = Math.Min(VisibleWindow, _lineData.Count);
        if (visCount < 2) { _tooltip.Hide(); return; }

        int padLeft = 64;
        int chartW  = picLine.Width - padLeft - 20;
        float step  = (float)chartW / (visCount - 1);
        int nearest = Math.Clamp((int)Math.Round((e.X - padLeft) / step), 0, visCount - 1);
        int absIdx  = nearest + _linePanOffset;

        if (absIdx >= 0 && absIdx < _lineData.Count)
        {
            var d = _lineData[absIdx];
            var (inc, exp) = GetThemeColors();
            _tooltip.ShowAt(picLine, e.Location, [
                new(0,0,d.PeriodLabel,d.Income,  inc, "Thu nhập"),
                new(0,0,d.PeriodLabel,d.Expense, exp, "Chi tiêu")
            ], Session.Theme);
        }
        else _tooltip.Hide();
    }

    private void LineMouse_Leave(object? sender, EventArgs e)
    {
        _lineHoverX = -1;
        _isDragging = false;
        _tooltip.Hide();
        picLine.Invalidate();
        picLine.Cursor = Cursors.Default;
    }

    // ── Chart mouse — Net Worth ───────────────────────────────────────
    private void NetWorthMouse_Move(object? sender, MouseEventArgs e)
    {
        if (_isDragging)
        {
            int delta = (_dragStartX - e.X) / 22;
            int newOffset = Math.Clamp(_dragPanStart + delta, 0,
                Math.Max(0, _netWorthData.Count - VisibleWindow));
            if (newOffset != _netWorthPanOffset)
            { _netWorthPanOffset = newOffset; picNetWorth.Invalidate(); }
            _tooltip.Hide();
            picNetWorth.Cursor = Cursors.SizeWE;
            return;
        }

        if (Math.Abs(e.X - _netWorthHoverX) < 3) return;
        _netWorthHoverX = e.X;
        picNetWorth.Invalidate();

        int visCount = Math.Min(VisibleWindow, _netWorthData.Count);
        if (visCount < 2) { _tooltip.Hide(); return; }

        int padLeft = 72;
        int chartW  = picNetWorth.Width - padLeft - 20;
        float step  = (float)chartW / (visCount - 1);
        int nearest = Math.Clamp((int)Math.Round((e.X - padLeft) / step), 0, visCount - 1);
        int absIdx  = nearest + _netWorthPanOffset;

        if (absIdx >= 0 && absIdx < _netWorthData.Count)
        {
            var d = _netWorthData[absIdx];
            var (inc, exp) = GetThemeColors();
            var dotColor = d.NetWorth >= 0 ? inc : exp;
            _tooltip.ShowAt(picNetWorth, e.Location, [
                new(0,0,d.Label,d.NetWorth,dotColor,"Tài sản ròng")
            ], Session.Theme);
            picNetWorth.Cursor = Cursors.Hand;
        }
        else { _tooltip.Hide(); picNetWorth.Cursor = Cursors.Default; }
    }

    private void NetWorthMouse_Leave(object? sender, EventArgs e)
    {
        _netWorthHoverX = -1;
        _isDragging = false;
        _tooltip.Hide();
        picNetWorth.Invalidate();
        picNetWorth.Cursor = Cursors.Default;
    }

    // ── Drag pan ──────────────────────────────────────────────────────
    private void Chart_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        _isDragging  = true;
        _dragStartX  = e.X;
        _dragPanStart = sender == picColumn   ? _colPanOffset
                      : sender == picNetWorth ? _netWorthPanOffset
                      :                         _linePanOffset;
    }

    private void Chart_MouseUp(object? sender, MouseEventArgs e)
    {
        _isDragging = false;
        if (sender is PictureBox pb) pb.Cursor = Cursors.Default;
    }

    private string FormatPeriodLabel(DateTime from, DateTime to)
    {
        if (from.Month == to.Month && from.Year == to.Year)
            return $"Tháng {from.Month:D2}/{from.Year}";
        if (from.Year == to.Year)
            return $"T{from.Month:D2} – T{to.Month:D2}/{from.Year}";
        return $"{from:MM/yyyy} – {to:MM/yyyy}";
    }

    // ── Date range helpers ────────────────────────────────────────────
    private (DateTime Start, DateTime End) GetDateRange()
    {
        int year  = GetSelectedYear();
        int month = cmbMonth.SelectedIndex >= 0 ? cmbMonth.SelectedIndex + 1 : DateTime.Today.Month;

        return cmbPeriodType.SelectedIndex switch
        {
            0 => (new DateTime(year, month, 1),
                  new DateTime(year, month, 1).AddMonths(1).AddDays(-1)),
            1 => (new DateTime(year, 1, 1), new DateTime(year, 12, 31)),
            2 => (DateTime.Today.AddMonths(-3).Date, DateTime.Today),
            3 => (DateTime.Today.AddMonths(-6).Date, DateTime.Today),
            4 => (dtpFrom.Value.Date, dtpTo.Value.Date),
            _ => (new DateTime(year, month, 1),
                  new DateTime(year, month, 1).AddMonths(1).AddDays(-1))
        };
    }

    private int GetSelectedYear()
        => int.TryParse(cmbYear.SelectedItem?.ToString(), out int y)
            ? y : DateTime.Today.Year;

    private (Color Income, Color Expense) GetThemeColors()
    {
        bool dark = Colors.IsDark(Session.Theme);
        return (
            dark ? Colors.Dark.Income  : Colors.Light.Income,
            dark ? Colors.Dark.Expense : Colors.Light.Expense
        );
    }

    // ── Styles ────────────────────────────────────────────────────────
    private void ApplyStyles()
    {
        var t    = Session.Theme;
        bool dark = Colors.IsDark(t);

        BackColor = Colors.GetBackground(t);
        pnlTopFilter.BackColor = Colors.GetCardBack(t);
        pnlSummary.BackColor   = Colors.GetBackground(t);

        var inputBack   = Colors.GetInputBack(t);
        var textPrimary = Colors.GetTextPrimary(t);
        var secondary   = Colors.GetTextSecondary(t);

        lblPeriodType.ForeColor  = secondary;
        cmbPeriodType.BackColor  = inputBack;
        cmbPeriodType.ForeColor  = textPrimary;
        cmbMonth.BackColor       = inputBack;
        cmbMonth.ForeColor       = textPrimary;
        cmbYear.BackColor        = inputBack;
        cmbYear.ForeColor        = textPrimary;

        btnGenerate.BackColor = Colors.GetAccentPrimary(t);
        btnGenerate.ForeColor = Color.White;
        btnGenerate.FlatStyle = FlatStyle.Flat;
        btnGenerate.FlatAppearance.BorderSize = 0;

        var income      = Colors.GetIncome(t);
        var incomeLight = dark ? Colors.Dark.IncomeLight : Colors.Light.IncomeLight;
        btnExport.BackColor = incomeLight;
        btnExport.ForeColor = income;
        btnExport.FlatStyle = FlatStyle.Flat;
        btnExport.FlatAppearance.BorderSize = 0;

        // Summary cards
        var cardBack = Colors.GetCardBack(t);
        cardIncome.BackColor  = incomeLight;
        cardExpense.BackColor = dark ? Colors.Dark.ExpenseLight : Colors.Light.ExpenseLight;
        cardBalance.BackColor = cardBack;
        cardSaving.BackColor  = cardBack;

        lblBalanceTxt.Text      = "Số tiền hiện tại";
        lblIncomeAmt.ForeColor  = income;
        lblExpenseAmt.ForeColor = Colors.GetExpense(t);
        lblBalanceAmt.ForeColor = Colors.GetAccentPrimary(t);

        foreach (var lbl in new[] { lblIncomeTxt, lblExpenseTxt, lblBalanceTxt, lblSavingTxt,
                                     lblStatTxCount, lblStatTopCat, lblStatAvgExpense,
                                     lblTopCatsTitle })
            lbl.ForeColor = secondary;

        // Overview section
        pnlQuickStats.BackColor = Colors.GetCardBack(t);
        pnlTopCats.BackColor    = Colors.GetBackground(t);

        // Grids
        foreach (var grid in new[] { grdTopCategories, grdDetailedReport })
            GridHelper.StyleGrid(grid, t);

        // Chart PictureBoxes
        foreach (var pic in new[] { picPie, picColumn, picLine, picNetWorth })
            pic.BackColor = cardBack;

        // Analytics tab
        var accent = Colors.GetAccentPrimary(t);
        pnlAnalyticsHeader.BackColor    = cardBack;
        lblAnalyticsPeriod.ForeColor    = secondary;
        cmbAnalysisMonth.BackColor      = inputBack; cmbAnalysisMonth.ForeColor = textPrimary;
        cmbAnalysisYear.BackColor       = inputBack; cmbAnalysisYear.ForeColor  = textPrimary;
        btnRunAnalysis.BackColor        = accent;
        btnRunAnalysis.ForeColor        = Color.White;

        pnlAnalyticsBody.BackColor      = Colors.GetBackground(t);
        pnlAnalyticsScore.BackColor     = cardBack;
        lblAnalyticsScoreTitle.ForeColor = secondary;
        lblAnalyticsScore.ForeColor     = secondary;
        lblAnalyticsGrade.ForeColor     = secondary;
        lblAnalyticsScoreDetails.ForeColor = secondary;

        pnlAnalyticsInsights.BackColor  = cardBack;
        lblAnalyticsInsightTitle.ForeColor = textPrimary;
        flpAnalyticsInsights.BackColor  = cardBack;

        tblAnalyticsMid.BackColor       = Colors.GetBackground(t);
        pnlAnalyticsCatSection.BackColor = Colors.GetBackground(t);
        lblAnalyticsCatTitle.ForeColor  = textPrimary;
        GridHelper.StyleGrid(grdAnalyticsCategories, t);

        pnlAnalyticsBudgetSection.BackColor  = cardBack;
        lblAnalyticsBudgetTitle.ForeColor    = textPrimary;
        lblAnalyticsBudgetContent.ForeColor  = textPrimary;

        pnlAnalyticsForecastRow.BackColor      = cardBack;
        lblAnalyticsForecastTitle.ForeColor    = textPrimary;
        lblAnalyticsForecastAmount.ForeColor   = Colors.GetExpense(t);
        lblAnalyticsForecastCI.ForeColor       = secondary;
        lblAnalyticsForecastCompare.ForeColor  = secondary;
        lblAnalyticsForecastNote.ForeColor     = secondary;

        // Compare section
        pnlAnalyticsCompare.BackColor    = Colors.GetBackground(t);
        pnlCompareHeader.BackColor       = cardBack;
        lblCompareTitle.ForeColor        = textPrimary;
        lblCompareA.ForeColor            = secondary;
        lblCompareVs.ForeColor           = secondary;
        lblCompareB.ForeColor            = secondary;
        cmbCompareAMonth.BackColor       = inputBack; cmbCompareAMonth.ForeColor = textPrimary;
        cmbCompareAYear.BackColor        = inputBack; cmbCompareAYear.ForeColor  = textPrimary;
        cmbCompareBMonth.BackColor       = inputBack; cmbCompareBMonth.ForeColor = textPrimary;
        cmbCompareBYear.BackColor        = inputBack; cmbCompareBYear.ForeColor  = textPrimary;
        btnCompare.BackColor             = Colors.GetAccentPrimary(t);
        btnCompare.ForeColor             = Color.White;
        GridHelper.StyleGrid(grdCompareResult, t);
    }

    // ── Analytics ─────────────────────────────────────────────────────
    private async Task RunAnalyticsAsync(bool force)
    {
        if (_isLoading) return;
        if (!force && _analyticsLoaded) return;

        int month = cmbAnalysisMonth.SelectedIndex >= 0
            ? cmbAnalysisMonth.SelectedIndex + 1 : DateTime.Today.Month;
        int year  = int.TryParse(cmbAnalysisYear.SelectedItem?.ToString(), out int ay)
            ? ay : DateTime.Today.Year;

        btnRunAnalysis.Enabled = false;
        btnRunAnalysis.Text    = "Đang phân tích...";

        try
        {
            await MessageHelper.TryExecuteAsync(async () =>
            {
                var analysisTask = _analysisSvc.AnalyzeAsync(month, year);
                var forecastTask = _mlSvc.ForecastDetailAsync();
                await Task.WhenAll(analysisTask, forecastTask);

                _analyticsResult       = await analysisTask;
                _analyticsForecastDetail = await forecastTask;
                _analyticsLoaded = true;

                RenderAnalytics();
                if (!force) await RunCompareAsync();
            }, "Phân tích tài chính");
        }
        finally
        {
            btnRunAnalysis.Enabled = true;
            btnRunAnalysis.Text    = "🔍  Phân tích";
        }
    }

    private void RenderAnalytics()
    {
        RenderAnalyticsScore();
        RenderAnalyticsInsights();
        BindAnalyticsCategoryGrid();
        RenderAnalyticsBudgetAndTrend();
        RenderAnalyticsForecast();
    }

    private void RenderAnalyticsScore()
    {
        var t    = Session.Theme;
        var muted = Colors.GetTextSecondary(t);

        if (_analyticsResult is null || !_analyticsResult.HasData)
        {
            lblAnalyticsScore.Text      = "—";
            lblAnalyticsScore.ForeColor = muted;
            lblAnalyticsGrade.Text      = _analyticsResult is null ? "" : "Không có dữ liệu";
            lblAnalyticsGrade.ForeColor = muted;
            lblAnalyticsScoreDetails.Text = "Không có giao dịch nào trong kỳ được chọn.";
            return;
        }

        var r = _analyticsResult;
        lblAnalyticsScore.Text      = r.HealthScore.ToString();
        lblAnalyticsScore.ForeColor = AnalyticsScoreColor(r.HealthScore);
        lblAnalyticsGrade.Text      = $"{r.HealthGrade}  {r.HealthGradeLabel}";
        lblAnalyticsGrade.ForeColor = AnalyticsScoreColor(r.HealthScore);

        string trend = r.PreviousMonthExpense > 0
            ? $"\nXu hướng: {(r.TrendChangePercent >= 0 ? "+" : "")}{r.TrendChangePercent:0.0}% chi tiêu so với tháng trước"
            : "";

        lblAnalyticsScoreDetails.Text =
            $"Tiết kiệm:  {r.SavingsPoints}/40 pt  ({r.SavingsRatio:P0})\n" +
            $"Ngân sách: {r.BudgetPoints}/20 pt\n" +
            $"Ổn định:   {r.StabilityPoints}/20 pt\n" +
            $"Tỷ lệ nợ:  {r.DebtPoints}/20 pt  ({r.DebtRatio:P0})" +
            trend;
    }

    private void RenderAnalyticsInsights()
    {
        flpAnalyticsInsights.Controls.Clear();

        if (_analyticsResult is null || !_analyticsResult.HasData || _analyticsResult.Insights.Count == 0)
        {
            flpAnalyticsInsights.Controls.Add(new Label
            {
                Text      = _analyticsResult?.HasData == false
                    ? "Không có dữ liệu để phân tích."
                    : "Không phát hiện vấn đề. Tài chính ổn định!",
                Font      = new Font("Segoe UI", 9.5f),
                ForeColor = Colors.GetTextSecondary(Session.Theme),
                AutoSize  = true, Margin = new Padding(4)
            });
            return;
        }

        int w = Math.Max(200, flpAnalyticsInsights.Width - 10);
        foreach (var item in _analyticsResult.Insights)
            flpAnalyticsInsights.Controls.Add(BuildAnalyticsInsightCard(item, w));
    }

    private Panel BuildAnalyticsInsightCard(InsightItemDto item, int width)
    {
        bool dark = Colors.IsDark(Session.Theme);
        var (bg, fg) = item.Severity switch
        {
            InsightSeverity.Warning => (
                dark ? Colors.Dark.WarningLight : Colors.Light.WarningLight,
                dark ? Colors.Dark.Warning      : Colors.Light.Warning),
            InsightSeverity.Good => (
                dark ? Colors.Dark.IncomeLight  : Colors.Light.IncomeLight,
                dark ? Colors.Dark.Income       : Colors.Light.Income),
            _ => (
                dark ? Colors.Dark.GridRowAlt   : Colors.Light.GridRowAlt,
                dark ? Colors.Dark.TextPrimary  : Colors.Light.TextPrimary)
        };
        var card = new Panel
        {
            Width = width, Height = 46, BackColor = bg,
            Margin = new Padding(0, 0, 0, 4), Padding = new Padding(10, 0, 8, 0)
        };
        card.Controls.Add(new Label
        {
            Text = $"{item.Icon}  {item.Title}: {item.Description}",
            Font = new Font("Segoe UI", 9.5f), ForeColor = fg,
            AutoSize = false, Width = width - 20, Height = 46,
            Location = new Point(10, 0), TextAlign = ContentAlignment.MiddleLeft
        });
        return card;
    }

    private void UpdateAnalyticsInsightCardWidths()
    {
        int w = Math.Max(200, flpAnalyticsInsights.Width - 10);
        foreach (Control c in flpAnalyticsInsights.Controls)
        {
            c.Width = w;
            if (c.Controls.Count > 0) c.Controls[0].Width = w - 20;
        }
    }

    private void BindAnalyticsCategoryGrid()
    {
        grdAnalyticsCategories.Columns.Clear();
        GridHelper.StyleGrid(grdAnalyticsCategories, Session.Theme);

        grdAnalyticsCategories.Columns.Add(new DataGridViewTextBoxColumn
        { Name = "Cat", HeaderText = "Danh mục", DataPropertyName = "CategoryName", Width = 200 });
        grdAnalyticsCategories.Columns.Add(new DataGridViewTextBoxColumn
        { Name = "Cnt", HeaderText = "GD", DataPropertyName = "Count", Width = 50 });
        grdAnalyticsCategories.Columns.Add(new DataGridViewTextBoxColumn
        { Name = "Total", HeaderText = "Số tiền", DataPropertyName = "TotalDisplay", Width = 140,
          DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });
        grdAnalyticsCategories.Columns.Add(new DataGridViewTextBoxColumn
        { Name = "Pct", HeaderText = "Tỷ lệ (%)", DataPropertyName = "Percentage", Width = 80,
          DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "0.0" } });

        var cats = _analyticsResult?.CategoryBreakdown ?? [];
        var rows = cats.Select(c => new
        {
            c.CategoryName, c.Count,
            TotalDisplay = FormatHelper.FormatCurrency(c.Total),
            c.Percentage
        }).ToList();

        grdAnalyticsCategories.DataSource = new System.Windows.Forms.BindingSource { DataSource = rows };
    }

    private void RenderAnalyticsBudgetAndTrend()
    {
        if (_analyticsResult is null)
        { lblAnalyticsBudgetContent.Text = "Chưa có dữ liệu."; return; }

        var r    = _analyticsResult;
        var sb   = new System.Text.StringBuilder();
        bool dark = Colors.IsDark(Session.Theme);

        // Summary numbers
        sb.AppendLine($"Thu nhập:   {FormatHelper.FormatCurrency(r.TotalIncome)}");
        sb.AppendLine($"Chi tiêu:   {FormatHelper.FormatCurrency(r.TotalExpense)}");
        sb.AppendLine($"Tiết kiệm:  {FormatHelper.FormatCurrency(r.TotalIncome - r.TotalExpense)}  ({r.SavingsRatio:P0})");
        sb.AppendLine();

        // Trend vs previous month
        if (r.PreviousMonthExpense > 0)
        {
            string dir    = r.TrendChangePercent >= 0 ? "▲ tăng" : "▼ giảm";
            string sign   = r.TrendChangePercent >= 0 ? "+" : "";
            sb.AppendLine($"So với tháng trước:");
            sb.AppendLine($"  Chi tiêu {dir} {sign}{r.TrendChangePercent:0.0}%");
            sb.AppendLine($"  Tháng trước: {FormatHelper.FormatCurrency(r.PreviousMonthExpense)}");
            sb.AppendLine();
        }

        // Category anomaly flag
        var top = r.CategoryBreakdown.FirstOrDefault();
        if (top != null)
            sb.AppendLine($"Danh mục lớn nhất: {top.CategoryName} ({top.Percentage:0.0}%){(top.Percentage > 40 ? " ⚠ cao" : "")}");

        lblAnalyticsBudgetContent.Text = sb.ToString().TrimEnd();
    }

    private void RenderAnalyticsForecast()
    {
        var t   = Session.Theme;
        var sec = Colors.GetTextSecondary(t);
        var fd  = _analyticsForecastDetail;

        lblAnalyticsForecastNote.ForeColor = sec;
        lblAnalyticsForecastCI.ForeColor   = sec;

        if (fd is null || fd.Predicted <= 0)
        {
            lblAnalyticsForecastAmount.Text      = "—";
            lblAnalyticsForecastAmount.ForeColor = sec;
            lblAnalyticsForecastCI.Text          = string.Empty;
            lblAnalyticsForecastCompare.Text     = string.Empty;
            lblAnalyticsForecastNote.Text        = fd?.Note ?? string.Empty;
            return;
        }

        lblAnalyticsForecastAmount.Text      = FormatHelper.FormatCurrency(fd.Predicted);
        lblAnalyticsForecastAmount.ForeColor = Colors.GetExpense(t);

        // Confidence interval
        if (fd.LowerBound > 0 && fd.UpperBound > 0 && fd.UpperBound > fd.LowerBound)
            lblAnalyticsForecastCI.Text =
                $"Khoảng tin cậy 95%: {FormatHelper.FormatCurrency(fd.LowerBound)} – {FormatHelper.FormatCurrency(fd.UpperBound)}" +
                (fd.IsReliable ? "" : "  ⚠ Dữ liệu còn ít, độ chính xác thấp");
        else
            lblAnalyticsForecastCI.Text = fd.IsReliable ? string.Empty : "⚠ Dữ liệu còn ít, kết quả mang tính tham khảo.";

        // Comparison with current month
        if (_analyticsResult is { TotalExpense: > 0 })
        {
            decimal diff = fd.Predicted - _analyticsResult.TotalExpense;
            decimal pct  = diff / _analyticsResult.TotalExpense * 100m;
            string  dir  = diff >= 0 ? "▲ tăng" : "▼ giảm";
            lblAnalyticsForecastCompare.Text =
                $"Phương pháp: {fd.Method}  |  " +
                $"{dir} {Math.Abs(pct):0.0}% so với tháng {_analyticsResult.Month:D2}/{_analyticsResult.Year} " +
                $"({FormatHelper.FormatCurrency(_analyticsResult.TotalExpense)})";
            lblAnalyticsForecastCompare.ForeColor = diff >= 0 ? Colors.GetExpense(t) : Colors.GetIncome(t);
        }
        else
        {
            lblAnalyticsForecastCompare.Text     = $"Phương pháp: {fd.Method}";
            lblAnalyticsForecastCompare.ForeColor = sec;
        }

        lblAnalyticsForecastNote.Text = fd.Note;
    }

    // ── Period comparison ─────────────────────────────────────────────
    private async Task RunCompareAsync()
    {
        int monthA = cmbCompareAMonth.SelectedIndex >= 0 ? cmbCompareAMonth.SelectedIndex + 1 : 1;
        int yearA  = int.TryParse(cmbCompareAYear.SelectedItem?.ToString(), out int ya) ? ya : DateTime.Today.Year;
        int monthB = cmbCompareBMonth.SelectedIndex >= 0 ? cmbCompareBMonth.SelectedIndex + 1 : 1;
        int yearB  = int.TryParse(cmbCompareBYear.SelectedItem?.ToString(), out int yb) ? yb : DateTime.Today.Year;

        if (monthA == monthB && yearA == yearB)
        {
            MessageHelper.ShowError("Kỳ A và Kỳ B phải khác nhau để so sánh.");
            return;
        }

        btnCompare.Enabled = false;
        btnCompare.Text    = "Đang so sánh...";

        try
        {
            await MessageHelper.TryExecuteAsync(async () =>
            {
                var startA = new DateTime(yearA, monthA, 1);
                var endA   = startA.AddMonths(1).AddDays(-1);
                var startB = new DateTime(yearB, monthB, 1);
                var endB   = startB.AddMonths(1).AddDays(-1);

                var taskA = _reportService.GetSummaryDataAsync(startA, endA);
                var taskB = _reportService.GetSummaryDataAsync(startB, endB);
                await Task.WhenAll(taskA, taskB);

                var a = await taskA;
                var b = await taskB;

                BindCompareGrid(a, b, $"T{monthA:D2}/{yearA}", $"T{monthB:D2}/{yearB}");
            }, "So sánh kỳ");
        }
        finally
        {
            btnCompare.Enabled = true;
            btnCompare.Text    = "So sánh";
        }
    }

    private void BindCompareGrid(ReportSummaryDto a, ReportSummaryDto b, string labelA, string labelB)
    {
        grdCompareResult.Columns.Clear();
        GridHelper.StyleGrid(grdCompareResult, Session.Theme);

        grdCompareResult.Columns.Add(new DataGridViewTextBoxColumn
        { Name = "Metric", HeaderText = "Chỉ số", Width = 180 });
        grdCompareResult.Columns.Add(new DataGridViewTextBoxColumn
        { Name = "ColA", HeaderText = labelA, Width = 160,
          DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });
        grdCompareResult.Columns.Add(new DataGridViewTextBoxColumn
        { Name = "ColB", HeaderText = labelB, Width = 160,
          DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });
        grdCompareResult.Columns.Add(new DataGridViewTextBoxColumn
        { Name = "Diff", HeaderText = "Chênh lệch", Width = 160,
          DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });
        grdCompareResult.Columns.Add(new DataGridViewTextBoxColumn
        { Name = "Pct", HeaderText = "Thay đổi (%)", Width = 110,
          DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });

        grdCompareResult.Rows.Clear();

        AddCompareRow("Thu nhập",          a.TotalIncome,  b.TotalIncome);
        AddCompareRow("Chi tiêu",          a.TotalExpense, b.TotalExpense);
        AddCompareRow("Tiết kiệm",         a.TotalIncome - a.TotalExpense, b.TotalIncome - b.TotalExpense);
        AddCompareRow("Tỷ lệ tiết kiệm (%)", a.SavingRate,   b.SavingRate,   isPercent: true);
        AddCompareRow("Số giao dịch",      a.TransactionCount, b.TransactionCount);

        grdCompareResult.CellFormatting -= CompareGrid_CellFormatting;
        grdCompareResult.CellFormatting += CompareGrid_CellFormatting;
    }

    private void AddCompareRow(string metric, decimal valA, decimal valB, bool isPercent = false)
    {
        decimal diff = valB - valA;
        string  pct  = valA != 0 ? $"{(diff / Math.Abs(valA) * 100m):+0.0;-0.0}%" : "—";
        string  fmtA = isPercent ? $"{valA:0.0}%" : FormatHelper.FormatCurrency(valA);
        string  fmtB = isPercent ? $"{valB:0.0}%" : FormatHelper.FormatCurrency(valB);
        string  fmtD = isPercent ? $"{diff:+0.0;-0.0}%" : FormatHelper.FormatCurrency(diff);

        grdCompareResult.Rows.Add(metric, fmtA, fmtB, fmtD, pct);
        grdCompareResult.Rows[grdCompareResult.Rows.Count - 1].Tag = diff;
    }

    private void AddCompareRow(string metric, int valA, int valB)
    {
        decimal diff = valB - valA;
        string pct   = valA != 0 ? $"{(diff / Math.Abs(valA) * 100m):+0.0;-0.0}%" : "—";
        grdCompareResult.Rows.Add(metric, valA, valB, (int)diff, pct);
        grdCompareResult.Rows[grdCompareResult.Rows.Count - 1].Tag = diff;
    }

    private void CompareGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (grdCompareResult.Rows[e.RowIndex].Tag is not decimal diff) return;
        int diffIdx = grdCompareResult.Columns["Diff"]?.Index ?? -1;
        int pctIdx  = grdCompareResult.Columns["Pct"]?.Index  ?? -1;
        if (e.ColumnIndex != diffIdx && e.ColumnIndex != pctIdx) return;

        // For savings: positive diff is good; for expense: positive diff is bad
        string metric = grdCompareResult.Rows[e.RowIndex].Cells["Metric"].Value?.ToString() ?? "";
        bool positiveIsBad = metric == "Chi tiêu";
        bool isGood = positiveIsBad ? diff < 0 : diff > 0;

        e.CellStyle!.ForeColor = diff == 0 ? Colors.GetTextSecondary(Session.Theme)
            : isGood ? Colors.GetIncome(Session.Theme)
            : Colors.GetExpense(Session.Theme);
    }

    private Color AnalyticsScoreColor(int score)
    {
        bool dark = Colors.IsDark(Session.Theme);
        return score switch
        {
            >= 85 => dark ? Colors.Dark.Income        : Colors.Light.Income,
            >= 70 => dark ? Colors.Dark.AccentPrimary : Colors.Light.AccentPrimary,
            >= 55 => dark ? Colors.Dark.Warning       : Colors.Light.Warning,
            _     => dark ? Colors.Dark.Danger        : Colors.Light.Danger
        };
    }
}
