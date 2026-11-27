using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.ConfigurationV1JsonContext;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Plugin operations.</summary>
public sealed class PluginsClient
{
    private const string Path = "api/config/v1/plugins";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<ValuesPage<EntityShortRepresentation>, EntityShortRepresentation> _list;

    internal PluginsClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "ConfigurationV1.Plugins.List", Ctx.Default.ValuesPageEntityShortRepresentation);
    }

    /// <summary>Lists every uploaded plugin, following all pages.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The plugins' identifiers and names.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<EntityShortRepresentation> ListAsync(CancellationToken cancellationToken = default)
        => _list.ListAsync(PagedList<ValuesPage<EntityShortRepresentation>, EntityShortRepresentation>.NoQuery, cancellationToken);

    /// <summary>Gets one page of plugins.</summary>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<EntityShortRepresentation>> GetPageAsync(string? nextPageKey = null, CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, PagedList<ValuesPage<EntityShortRepresentation>, EntityShortRepresentation>.NoQuery, cancellationToken);

    /// <summary>Lists the states of a plugin, following all pages.</summary>
    /// <param name="pluginId">The plugin identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The plugin states.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<PluginState> ListStatesAsync(string pluginId, CancellationToken cancellationToken = default)
        => new PagedList<StatesPage<PluginState>, PluginState>(
                _transport, $"{ItemPath(pluginId)}/states", "ConfigurationV1.Plugins.ListStates", Ctx.Default.StatesPagePluginState)
            .ListAsync(PagedList<StatesPage<PluginState>, PluginState>.NoQuery, cancellationToken);

    /// <summary>Lists the endpoints of a plugin, following all pages.</summary>
    /// <param name="pluginId">The plugin identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The endpoints' identifiers and names.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<EntityShortRepresentation> ListEndpointsAsync(string pluginId, CancellationToken cancellationToken = default)
        => new PagedList<ValuesPage<EntityShortRepresentation>, EntityShortRepresentation>(
                _transport, $"{ItemPath(pluginId)}/endpoints", "ConfigurationV1.Plugins.ListEndpoints", Ctx.Default.ValuesPageEntityShortRepresentation)
            .ListAsync(PagedList<ValuesPage<EntityShortRepresentation>, EntityShortRepresentation>.NoQuery, cancellationToken);

    /// <summary>Deletes the ZIP file of a plugin (<c>DELETE …/plugins/{id}/binary</c>).</summary>
    /// <param name="pluginId">The plugin identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the plugin has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string pluginId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(OperationRequest.Delete($"{ItemPath(pluginId)}/binary", "ConfigurationV1.Plugins.Delete"), cancellationToken);

    /// <summary>Deletes a plugin endpoint.</summary>
    /// <param name="pluginId">The plugin identifier.</param>
    /// <param name="endpointId">The endpoint identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the endpoint has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteEndpointAsync(string pluginId, string endpointId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.Delete(
                $"{ItemPath(pluginId)}/endpoints/{RequestUri.Segment(endpointId, nameof(endpointId))}", "ConfigurationV1.Plugins.DeleteEndpoint"),
            cancellationToken);

    private static string ItemPath(string pluginId) => $"{Path}/{RequestUri.Segment(pluginId, nameof(pluginId))}";
}
