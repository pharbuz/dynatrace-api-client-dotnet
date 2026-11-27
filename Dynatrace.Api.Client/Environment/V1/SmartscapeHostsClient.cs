using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.EnvironmentV1JsonContext;

namespace Dynatrace.Api.Client.Environment.V1;

/// <summary>Smartscape hosts; pages through the <c>next-page-key</c> header.</summary>
public sealed class SmartscapeHostsClient
{
    private const string Path = "api/v1/entity/infrastructure/hosts";
    private const string Operation = "EnvironmentV1.SmartscapeHosts.List";
    private readonly DynatraceTransport _transport;

    internal SmartscapeHostsClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Lists hosts, following all pages.</summary>
    /// <param name="query">The filters; sent with the first page only.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The hosts.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<SmartscapeHost> ListAsync(SmartscapeHostsQuery? query = null, CancellationToken cancellationToken = default)
    {
        var filters = query ?? new SmartscapeHostsQuery();
        return Pager.EnumerateAsync<HeaderPage<SmartscapeHost>, SmartscapeHost>(
            (nextPageKey, token) => FetchAsync(filters, nextPageKey, token), Operation, cancellationToken);
    }

    /// <summary>Gets one page of hosts; <see cref="DynatracePage{T}.TotalCount"/> comes from the <c>total-count</c> header.</summary>
    /// <param name="query">The filters; sent with the first page only.</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public async Task<DynatracePage<SmartscapeHost>> GetPageAsync(
        SmartscapeHostsQuery? query = null, string? nextPageKey = null, CancellationToken cancellationToken = default)
    {
        var page = await FetchAsync(query ?? new SmartscapeHostsQuery(), nextPageKey, cancellationToken).ConfigureAwait(false);
        return new DynatracePage<SmartscapeHost>(page.Items, page.NextPageKey, page.TotalCount, pageSize: null);
    }

    private Task<HeaderPage<SmartscapeHost>> FetchAsync(SmartscapeHostsQuery query, string? nextPageKey, CancellationToken cancellationToken)
        => _transport.SendHeaderPageAsync(
            new DynatraceRequest(HttpMethod.Get, Path, Operation) { Query = Pager.Query(nextPageKey, query.ToQuery) },
            Ctx.Default.IReadOnlyListSmartscapeHost,
            cancellationToken);
}

/// <summary>Filters of <see cref="SmartscapeHostsClient.ListAsync"/>.</summary>
public sealed class SmartscapeHostsQuery
{
    /// <summary>Gets <c>relativeTime</c> (default <c>3days</c>); sent only when <see cref="StartTimestamp"/> is not set.</summary>
    public string? RelativeTime { get; init; } = RelativeTimeValues.ThreeDays;

    /// <summary>Gets <c>startTimestamp</c>; instants are sent as epoch milliseconds, text verbatim.</summary>
    public DynatraceTime? StartTimestamp { get; init; }

    /// <summary>Gets <c>endTimestamp</c>; instants are sent as epoch milliseconds, text verbatim.</summary>
    public DynatraceTime? EndTimestamp { get; init; }

    /// <summary>Gets <c>pageSize</c> (default 200).</summary>
    public int PageSize { get; init; } = 200;

    /// <summary>Gets <c>managementZone</c> (identifier); not sent when 0.</summary>
    public long? ManagementZone { get; init; }

    /// <summary>Gets <c>hostGroupName</c>; not sent when empty.</summary>
    public string? HostGroupName { get; init; }

    internal QueryBuilder ToQuery()
        => new QueryBuilder()
            .Add("pageSize", PageSize)
            .Add("relativeTime", StartTimestamp is null ? RelativeTime : null)
            .AddUnixMilliseconds("startTimestamp", StartTimestamp)
            .AddUnixMilliseconds("endTimestamp", EndTimestamp)
            .Add("managementZone", ManagementZone is 0 ? null : ManagementZone)
            .Add("hostGroupName", string.IsNullOrEmpty(HostGroupName) ? null : HostGroupName);
}
