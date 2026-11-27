using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.EnvironmentV1JsonContext;

namespace Dynatrace.Api.Client.Environment.V1;

/// <summary>Synthetic monitors.</summary>
public sealed class SyntheticMonitorsClient
{
    private const string Path = "api/v1/synthetic/monitors";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<MonitorsPage<MonitorCollectionElement>, MonitorCollectionElement> _list;

    internal SyntheticMonitorsClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "EnvironmentV1.SyntheticMonitors.List", Ctx.Default.MonitorsPageMonitorCollectionElement);
    }

    /// <summary>Lists synthetic monitors, following all pages.</summary>
    /// <param name="monitorType">Only monitors of this type (<c>type</c>); see <see cref="MonitorTypeValues"/>.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The monitors.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<MonitorCollectionElement> ListAsync(string? monitorType = null, CancellationToken cancellationToken = default)
        => _list.ListAsync(() => Query(monitorType), cancellationToken);

    /// <summary>Gets one page of synthetic monitors.</summary>
    /// <param name="monitorType">Only monitors of this type (<c>type</c>); sent with the first page only.</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<MonitorCollectionElement>> GetPageAsync(
        string? monitorType = null, string? nextPageKey = null, CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, () => Query(monitorType), cancellationToken);

    /// <summary>Gets the full configuration of a synthetic monitor.</summary>
    /// <param name="monitorId">The monitor entity identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The monitor.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<SyntheticMonitor> GetAsync(string monitorId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{Path}/{RequestUri.Segment(monitorId, nameof(monitorId))}", "EnvironmentV1.SyntheticMonitors.Get"),
            Ctx.Default.SyntheticMonitor,
            cancellationToken);

    private static QueryBuilder Query(string? monitorType) => new QueryBuilder().Add("type", string.IsNullOrEmpty(monitorType) ? null : monitorType);
}
