using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.ConfigurationV1JsonContext;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Management zone operations.</summary>
public sealed class ManagementZonesClient
{
    private const string Path = "api/config/v1/managementZones";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<ValuesPage<EntityShortRepresentation>, EntityShortRepresentation> _list;

    internal ManagementZonesClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "ConfigurationV1.ManagementZones.List", Ctx.Default.ValuesPageEntityShortRepresentation);
    }

    /// <summary>Lists every management zone, following all pages.</summary>
    /// <param name="pageSize">The number of results per page (<c>pageSize</c>, 1–500).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The management zones' identifiers and names.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<EntityShortRepresentation> ListAsync(int pageSize = 200, CancellationToken cancellationToken = default)
        => _list.ListAsync(() => new QueryBuilder().Add("pageSize", pageSize), cancellationToken);

    /// <summary>Gets one page of management zones.</summary>
    /// <param name="pageSize">The number of results per page (<c>pageSize</c>, 1–500); sent with the first page only.</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<EntityShortRepresentation>> GetPageAsync(
        int pageSize = 200, string? nextPageKey = null, CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, () => new QueryBuilder().Add("pageSize", pageSize), cancellationToken);

    /// <summary>Gets a management zone.</summary>
    /// <param name="managementZoneId">The management zone identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The management zone.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ManagementZone> GetAsync(string managementZoneId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{Path}/{RequestUri.Segment(managementZoneId, nameof(managementZoneId))}", "ConfigurationV1.ManagementZones.Get"),
            Ctx.Default.ManagementZone,
            cancellationToken);

    /// <summary>Deletes a management zone.</summary>
    /// <param name="managementZoneId">The management zone identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the management zone has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string managementZoneId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.Delete($"{Path}/{RequestUri.Segment(managementZoneId, nameof(managementZoneId))}", "ConfigurationV1.ManagementZones.Delete"),
            cancellationToken);
}
