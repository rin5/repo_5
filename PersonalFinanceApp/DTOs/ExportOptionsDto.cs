namespace PersonalFinanceApp.DTOs;

public enum ExportType
{
    All,
    ByMonth,
    ByDateRange,
    ByTransactionType
}

public class ExportOptionsDto
{
    public ExportType ExportType { get; set; } = ExportType.All;
    public int? Month { get; set; }
    public int? Year { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public int? TransactionType { get; set; }
    public bool IncludeChart { get; set; }
    public string FilePath { get; set; } = string.Empty;
}

public class FullReportExportOptionsDto
{
    public bool IncludeSummary        { get; set; } = true;
    public bool IncludeDetailedReport { get; set; } = true;
    public bool IncludeCharts         { get; set; } = true;
    public bool IncludeAnalytics      { get; set; } = true;
    public bool IncomeFilter          { get; set; } = true;
    public bool ExpenseFilter         { get; set; } = true;
    public DateTime? DateFrom         { get; set; }
    public DateTime? DateTo           { get; set; }
    public string FilePath            { get; set; } = string.Empty;
}