namespace PersonalFinanceApp.Models;

public class PagedResult<T>
{
    public List<T> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public bool HasMore => Page * PageSize < TotalCount;

    public int TotalPages =>
        TotalCount == 0 ? 1 : (int)Math.Ceiling((double)TotalCount / PageSize);
}