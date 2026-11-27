using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.ConfigurationV1JsonContext;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Auto tag operations.</summary>
public sealed class AutoTagsClient
{
    private const string Path = "api/config/v1/autoTags";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<ValuesPage<EntityShortRepresentation>, EntityShortRepresentation> _list;

    internal AutoTagsClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "ConfigurationV1.AutoTags.List", Ctx.Default.ValuesPageEntityShortRepresentation);
    }

    /// <summary>Lists every auto tag, following all pages.</summary>
    /// <param name="pageSize">The number of results per page (<c>pageSize</c>, 1–500).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The auto tags' identifiers and names.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<EntityShortRepresentation> ListAsync(int pageSize = 200, CancellationToken cancellationToken = default)
        => _list.ListAsync(() => new QueryBuilder().Add("pageSize", pageSize), cancellationToken);

    /// <summary>Gets one page of auto tags.</summary>
    /// <param name="pageSize">The number of results per page (<c>pageSize</c>, 1–500); sent with the first page only.</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<EntityShortRepresentation>> GetPageAsync(
        int pageSize = 200, string? nextPageKey = null, CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, () => new QueryBuilder().Add("pageSize", pageSize), cancellationToken);

    /// <summary>Gets an auto tag.</summary>
    /// <param name="autoTagId">The auto tag identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The auto tag.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AutoTag> GetAsync(string autoTagId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{Path}/{RequestUri.Segment(autoTagId, nameof(autoTagId))}", "ConfigurationV1.AutoTags.Get"),
            Ctx.Default.AutoTag,
            cancellationToken);
}
