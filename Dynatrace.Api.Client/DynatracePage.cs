namespace Dynatrace.Api.Client;

/// <summary>One page of a Dynatrace list.</summary>
/// <typeparam name="T">The item type.</typeparam>
public sealed class DynatracePage<T> : DynatraceModel
{
    internal DynatracePage(IReadOnlyList<T> items, string? nextPageKey, long? totalCount, long? pageSize)
    {
        Items = items;
        NextPageKey = nextPageKey;
        TotalCount = totalCount;
        PageSize = pageSize;
    }

    /// <summary>Gets the items of this page; empty when the response had no list.</summary>
    public IReadOnlyList<T> Items { get; }

    /// <summary>Gets the cursor of the next page, or <see langword="null"/> on the last page.</summary>
    public string? NextPageKey { get; }

    /// <summary>Gets <c>totalCount</c>, when the server returned it.</summary>
    public long? TotalCount { get; }

    /// <summary>Gets <c>pageSize</c>, when the server returned it.</summary>
    public long? PageSize { get; }
}
