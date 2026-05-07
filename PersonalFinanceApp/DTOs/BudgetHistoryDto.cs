namespace PersonalFinanceApp.DTOs;

public class BudgetHistoryDto
{
    public string Icon        { get; set; } = "📋";
    public string Action      { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DateText    { get; set; } = string.Empty;
    public string User        { get; set; } = string.Empty;
}
