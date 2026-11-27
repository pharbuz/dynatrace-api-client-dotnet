using System.Runtime.CompilerServices;
using Dynatrace.Api.Client.Internal.Http;

namespace Dynatrace.Api.Client.Internal.Paging;

/// <summary>A page of results with the cursor of the next page.</summary>
internal interface IDynatracePage<out T>
{
    IReadOnlyList<T>? Items { get; }

    string? NextPageKey { get; }
}

/// <summary>A page read from a JSON array body and the <c>next-page-key</c>/<c>total-count</c> headers.</summary>
internal sealed record HeaderPage<T>(IReadOnlyList<T> Items, string? NextPageKey, long? TotalCount) : IDynatracePage<T>;

/// <summary>
/// Enumerates pages: the first request carries the operation's filters,
/// every later request carries only <c>nextPageKey</c>; paging stops at a missing or empty cursor.
/// </summary>
internal static class Pager
{
    /// <summary>Gets the query for a page: the full filter set for the first page, only the cursor afterwards.</summary>
    internal static QueryBuilder Query(string? nextPageKey, Func<QueryBuilder> firstPage)
    {
        ArgumentNullException.ThrowIfNull(firstPage);
        if (nextPageKey is null)
        {
            return firstPage();
        }

        ArgumentException.ThrowIfNullOrEmpty(nextPageKey);
        return new QueryBuilder().Add("nextPageKey", nextPageKey);
    }

    internal static async IAsyncEnumerable<T> EnumerateAsync<TPage, T>(
        Func<string?, CancellationToken, Task<TPage>> fetchPage,
        string operation,
        [EnumeratorCancellation] CancellationToken cancellationToken)
        where TPage : IDynatracePage<T>
    {
        ArgumentNullException.ThrowIfNull(fetchPage);
        var cursors = new HashSet<string>(StringComparer.Ordinal);
        string? nextPageKey = null;
        do
        {
            cancellationToken.ThrowIfCancellationRequested();
            var page = await fetchPage(nextPageKey, cancellationToken).ConfigureAwait(false);
            foreach (var item in page.Items ?? [])
            {
                yield return item;
            }

            nextPageKey = string.IsNullOrEmpty(page.NextPageKey) ? null : page.NextPageKey;
            if (nextPageKey is not null && !cursors.Add(nextPageKey))
            {
                throw new DynatraceProtocolException(operation, "the server returned a page cursor it had already returned.");
            }
        }
        while (nextPageKey is not null);
    }
}
