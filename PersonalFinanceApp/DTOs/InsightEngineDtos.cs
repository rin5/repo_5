namespace PersonalFinanceApp.DTOs;

public enum InsightType { Info, Warning, Positive }

public class EngineInsightDto
{
    public InsightType Type            { get; init; }
    public string      Icon            { get; init; } = string.Empty;
    public string      Title           { get; init; } = string.Empty;
    public string      Description     { get; init; } = string.Empty;

    public int         Priority        { get; init; }

    public string?     RelatedCategory { get; init; }
}
