namespace PersonalFinanceApp.DTOs;

public enum InsightSeverity { Good, Neutral, Warning }

public class InsightItemDto
{
    public string Icon        { get; init; } = string.Empty;
    public string Title       { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public InsightSeverity Severity { get; init; }
}
