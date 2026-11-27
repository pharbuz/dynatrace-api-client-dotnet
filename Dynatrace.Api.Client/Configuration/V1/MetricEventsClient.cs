using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.ConfigurationV1JsonContext;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Metric event operations.</summary>
public sealed class MetricEventsClient
{
    private const string Path = "api/config/v1/anomalyDetection/metricEvents";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<ValuesPage<EntityShortRepresentation>, EntityShortRepresentation> _list;

    internal MetricEventsClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "ConfigurationV1.MetricEvents.List", Ctx.Default.ValuesPageEntityShortRepresentation);
    }

    /// <summary>Lists every metric event, following all pages.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The metric events' identifiers and names.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<EntityShortRepresentation> ListAsync(CancellationToken cancellationToken = default)
        => _list.ListAsync(PagedList<ValuesPage<EntityShortRepresentation>, EntityShortRepresentation>.NoQuery, cancellationToken);

    /// <summary>Gets one page of metric events.</summary>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<EntityShortRepresentation>> GetPageAsync(string? nextPageKey = null, CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, PagedList<ValuesPage<EntityShortRepresentation>, EntityShortRepresentation>.NoQuery, cancellationToken);

    /// <summary>Gets a metric event.</summary>
    /// <param name="metricEventId">The metric event identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The metric event.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<MetricEvent> GetAsync(string metricEventId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{Path}/{RequestUri.Segment(metricEventId, nameof(metricEventId))}", "ConfigurationV1.MetricEvents.Get"),
            Ctx.Default.MetricEvent,
            cancellationToken);

    /// <summary>Deletes a metric event.</summary>
    /// <param name="metricEventId">The metric event identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the metric event has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string metricEventId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.Delete($"{Path}/{RequestUri.Segment(metricEventId, nameof(metricEventId))}", "ConfigurationV1.MetricEvents.Delete"),
            cancellationToken);
}
