using System.Text.Json.Serialization.Metadata;
using Dynatrace.Api.Client.Internal.Http;

namespace Dynatrace.Api.Client.Internal.Paging;

/// <summary>Paged GET operations that follow <c>nextPageKey</c>.</summary>
internal static class TransportPaging
{
    /// <summary>Gets one page: the full query for the first page, only <c>nextPageKey</c> afterwards.</summary>
    internal static Task<TPage> GetPageAsync<TPage>(
        this DynatraceTransport transport,
        string path,
        string operation,
        JsonTypeInfo<TPage> typeInfo,
        string? nextPageKey,
        Func<QueryBuilder> firstPageQuery,
        CancellationToken cancellationToken,
        IReadOnlyList<KeyValuePair<string, string>>? headers = null)
        => transport.SendJsonAsync(
            new DynatraceRequest(HttpMethod.Get, path, operation)
            {
                Query = Pager.Query(nextPageKey, firstPageQuery),
                Headers = headers ?? [],
            },
            typeInfo,
            cancellationToken);

    /// <summary>Enumerates the items of every page.</summary>
    internal static IAsyncEnumerable<T> ListAsync<TPage, T>(
        this DynatraceTransport transport,
        string path,
        string operation,
        JsonTypeInfo<TPage> typeInfo,
        Func<QueryBuilder> firstPageQuery,
        CancellationToken cancellationToken,
        IReadOnlyList<KeyValuePair<string, string>>? headers = null)
        where TPage : IDynatracePage<T>
        => Pager.EnumerateAsync<TPage, T>(
            (nextPageKey, token) => transport.GetPageAsync(path, operation, typeInfo, nextPageKey, firstPageQuery, token, headers),
            operation,
            cancellationToken);
}
