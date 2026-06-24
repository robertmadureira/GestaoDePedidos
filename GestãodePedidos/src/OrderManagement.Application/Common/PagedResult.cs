namespace OrderManagement.Application.Common;

public class PagedResult<T>
{
    public List<T> Items { get; }
    public string? NextCursor { get; }
    public bool HasNextPage { get; }

    public PagedResult(List<T> items, string? nextCursor, bool hasNextPage)
    {
        Items = items;
        NextCursor = nextCursor;
        HasNextPage = hasNextPage;
    }
}
