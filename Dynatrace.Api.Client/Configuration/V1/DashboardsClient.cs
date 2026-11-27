using System.Text.Json;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Dynatrace.Api.Client.Internal.Serialization;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.ConfigurationV1JsonContext;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Dashboard operations.</summary>
public sealed class DashboardsClient
{
    private const string Path = "api/config/v1/dashboards";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<DashboardsPage<DashboardStub>, DashboardStub> _list;

    internal DashboardsClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "ConfigurationV1.Dashboards.List", Ctx.Default.DashboardsPageDashboardStub);
    }

    /// <summary>Lists every dashboard, following all pages.</summary>
    /// <param name="owner">Only dashboards of this owner (<c>owner</c>).</param>
    /// <param name="tags">Only dashboards with all of these tags (repeated <c>tags</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The dashboards.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<DashboardStub> ListAsync(
        string? owner = null, IEnumerable<string>? tags = null, CancellationToken cancellationToken = default)
    {
        var tagList = tags?.ToList();
        return _list.ListAsync(() => Query(owner, tagList), cancellationToken);
    }

    /// <summary>Gets one page of dashboards.</summary>
    /// <param name="owner">Only dashboards of this owner (<c>owner</c>); sent with the first page only.</param>
    /// <param name="tags">Only dashboards with all of these tags (repeated <c>tags</c>); sent with the first page only.</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<DashboardStub>> GetPageAsync(
        string? owner = null, IEnumerable<string>? tags = null, string? nextPageKey = null, CancellationToken cancellationToken = default)
    {
        var tagList = tags?.ToList();
        return _list.GetPageAsync(nextPageKey, () => Query(owner, tagList), cancellationToken);
    }

    /// <summary>Gets a dashboard; each tile is read as the class for its <c>tileType</c>.</summary>
    /// <param name="dashboardId">The dashboard identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The dashboard.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<Dashboard> GetAsync(string dashboardId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(ItemPath(dashboardId), "ConfigurationV1.Dashboards.Get"), Ctx.Default.Dashboard, cancellationToken);

    /// <summary>Creates a dashboard from a JSON definition, sent unchanged.</summary>
    /// <param name="dashboard">The dashboard JSON object.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The new dashboard's identifier and name.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<EntityShortRepresentation> CreateAsync(JsonElement dashboard, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            new DynatraceRequest(HttpMethod.Post, Path, "ConfigurationV1.Dashboards.Create") { Content = Contents.Json(dashboard) },
            Ctx.Default.EntityShortRepresentation,
            cancellationToken);

    /// <summary>Updates a dashboard from a JSON definition, sent unchanged.</summary>
    /// <param name="dashboardId">The dashboard identifier.</param>
    /// <param name="dashboard">The dashboard JSON object.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The identifier and name when Dynatrace created the dashboard, otherwise <see langword="null"/>.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<EntityShortRepresentation?> UpdateAsync(string dashboardId, JsonElement dashboard, CancellationToken cancellationToken = default)
        => _transport.SendOptionalJsonAsync(
            new DynatraceRequest(HttpMethod.Put, ItemPath(dashboardId), "ConfigurationV1.Dashboards.Update") { Content = Contents.Json(dashboard) },
            Ctx.Default.EntityShortRepresentation,
            cancellationToken);

    /// <summary>Creates a dashboard from a model; tiles are written with their concrete class's members.</summary>
    /// <param name="dashboard">The dashboard.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The new dashboard's identifier and name.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<EntityShortRepresentation> CreateAsync(Dashboard dashboard, CancellationToken cancellationToken = default)
        => CreateAsync(JsonSerializer.SerializeToElement(dashboard ?? throw new ArgumentNullException(nameof(dashboard)), Ctx.Default.Dashboard), cancellationToken);

    /// <summary>Updates a dashboard from a model; tiles are written with their concrete class's members.</summary>
    /// <param name="dashboardId">The dashboard identifier.</param>
    /// <param name="dashboard">The dashboard.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The identifier and name when Dynatrace created the dashboard, otherwise <see langword="null"/>.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<EntityShortRepresentation?> UpdateAsync(string dashboardId, Dashboard dashboard, CancellationToken cancellationToken = default)
        => UpdateAsync(
            dashboardId,
            JsonSerializer.SerializeToElement(dashboard ?? throw new ArgumentNullException(nameof(dashboard)), Ctx.Default.Dashboard),
            cancellationToken);

    /// <summary>Gets the share settings of a dashboard.</summary>
    /// <param name="dashboardId">The dashboard identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The share settings.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DashboardSharing> GetShareSettingsAsync(string dashboardId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{ItemPath(dashboardId)}/shareSettings", "ConfigurationV1.Dashboards.GetShareSettings"),
            Ctx.Default.DashboardSharing,
            cancellationToken);

    /// <summary>Updates the share settings of a dashboard.</summary>
    /// <param name="dashboardId">The dashboard identifier.</param>
    /// <param name="sharing">The share settings.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the settings have been updated.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateShareSettingsAsync(string dashboardId, DashboardSharing sharing, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            new DynatraceRequest(HttpMethod.Put, $"{ItemPath(dashboardId)}/shareSettings", "ConfigurationV1.Dashboards.UpdateShareSettings")
            {
                Content = SharingBody(sharing),
            },
            cancellationToken);

    /// <summary>Validates share settings for a dashboard.</summary>
    /// <param name="dashboardId">The dashboard identifier.</param>
    /// <param name="sharing">The share settings to validate.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the settings are valid.</returns>
    /// <exception cref="DynatraceApiException">The settings are invalid or Dynatrace returned another error status.</exception>
    public Task ValidateShareSettingsAsync(string dashboardId, DashboardSharing sharing, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            new DynatraceRequest(
                HttpMethod.Post, $"{ItemPath(dashboardId)}/shareSettings/validator", "ConfigurationV1.Dashboards.ValidateShareSettings")
            {
                Content = SharingBody(sharing),
            },
            cancellationToken);

    /// <summary>Deletes a dashboard.</summary>
    /// <param name="dashboardId">The dashboard identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the dashboard has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string dashboardId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(OperationRequest.Delete(ItemPath(dashboardId), "ConfigurationV1.Dashboards.Delete"), cancellationToken);

    private static QueryBuilder Query(string? owner, List<string>? tags) => new QueryBuilder().Add("owner", owner).Add("tags", tags);

    private static Func<HttpContent> SharingBody(DashboardSharing sharing)
        => ModelBody.From(sharing, Ctx.Default.DashboardSharing, node => ModelBody.KeepOnly(node, "enabled", "id", "permissions", "preset", "publicAccess"));

    private static string ItemPath(string dashboardId) => $"{Path}/{RequestUri.Segment(dashboardId, nameof(dashboardId))}";
}
