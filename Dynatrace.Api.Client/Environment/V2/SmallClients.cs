using System.Text.Json.Nodes;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Dynatrace.Api.Client.Internal.Serialization;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.EnvironmentV2JsonContext;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Audit logs.</summary>
public sealed class AuditLogsClient
{
    private const string Path = "api/v2/auditlogs";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<AuditLogsPage<AuditLogEntry>, AuditLogEntry> _list;

    internal AuditLogsClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "EnvironmentV2.AuditLogs.List", Ctx.Default.AuditLogsPageAuditLogEntry);
    }

    /// <summary>Lists audit log entries, following all pages.</summary>
    /// <param name="filter">The filter (<c>filter</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="sort">The sort order (<c>sort</c>).</param>
    /// <param name="pageSize">The page size (<c>pageSize</c>); sent only when set.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The entries.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<AuditLogEntry> ListAsync(
        string? filter = null, DynatraceTime? from = null, DynatraceTime? to = null, string? sort = null, int? pageSize = null, CancellationToken cancellationToken = default)
        => _list.ListAsync(() => Query(filter, from, to, sort, pageSize), cancellationToken);

    /// <summary>Gets one page of audit log entries.</summary>
    /// <param name="filter">The filter (<c>filter</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="sort">The sort order (<c>sort</c>).</param>
    /// <param name="pageSize">The page size (<c>pageSize</c>).</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<AuditLogEntry>> GetPageAsync(
        string? filter = null,
        DynatraceTime? from = null,
        DynatraceTime? to = null,
        string? sort = null,
        int? pageSize = null,
        string? nextPageKey = null,
        CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, () => Query(filter, from, to, sort, pageSize), cancellationToken);

    /// <summary>Gets an audit log entry.</summary>
    /// <param name="logId">The entry identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The entry.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AuditLogEntry> GetAsync(string logId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{Path}/{RequestUri.Segment(logId, nameof(logId))}", "EnvironmentV2.AuditLogs.Get"), Ctx.Default.AuditLogEntry, cancellationToken);

    private static QueryBuilder Query(string? filter, DynatraceTime? from, DynatraceTime? to, string? sort, int? pageSize)
        => new QueryBuilder().Add("filter", filter).AddIso("from", from).AddIso("to", to).Add("sort", sort).Add("pageSize", pageSize);
}

/// <summary>Custom tags of monitored entities.</summary>
public sealed class CustomTagsClient
{
    private const string Path = "api/v2/tags";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<TagsPage<MeTag>, MeTag> _list;

    internal CustomTagsClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "EnvironmentV2.CustomTags.List", Ctx.Default.TagsPageMeTag);
    }

    /// <summary>Lists the custom tags of the selected entities, following all pages.</summary>
    /// <param name="entitySelector">The entity selector (<c>entitySelector</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The tags.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<MeTag> ListAsync(string entitySelector, DynatraceTime? from = null, DynatraceTime? to = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entitySelector);
        return _list.ListAsync(() => Selection(entitySelector, from, to), cancellationToken);
    }

    /// <summary>Gets one page of custom tags.</summary>
    /// <param name="entitySelector">The entity selector (<c>entitySelector</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<MeTag>> GetPageAsync(
        string entitySelector, DynatraceTime? from = null, DynatraceTime? to = null, string? nextPageKey = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entitySelector);
        return _list.GetPageAsync(nextPageKey, () => Selection(entitySelector, from, to), cancellationToken);
    }

    /// <summary>Adds custom tags to the selected entities (body <c>{"tags": [{key, value}]}</c>).</summary>
    /// <param name="entitySelector">The entity selector (<c>entitySelector</c>).</param>
    /// <param name="tags">The tags; a tag without value is sent with <c>key</c> only.</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The applied tags.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AddedEntityTags> AddAsync(
        string entitySelector, IEnumerable<AddEntityTag> tags, DynatraceTime? from = null, DynatraceTime? to = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entitySelector);
        ArgumentNullException.ThrowIfNull(tags);
        var body = new JsonObject
        {
            ["tags"] = JsonBody.Array(tags, tag => new JsonObject().Set("key", tag.Key).Set("value", tag.Value)),
        };
        return _transport.SendJsonAsync(
            OperationRequest.WithNode(HttpMethod.Post, Path, "EnvironmentV2.CustomTags.Add", body, Selection(entitySelector, from, to)),
            Ctx.Default.AddedEntityTags,
            cancellationToken);
    }

    /// <summary>Deletes custom tags from the selected entities.</summary>
    /// <param name="key">The tag key (<c>key</c>).</param>
    /// <param name="entitySelector">The entity selector (<c>entitySelector</c>).</param>
    /// <param name="value">Only tags with this value (<c>value</c>).</param>
    /// <param name="deleteAllWithKey">Whether to delete every tag with the key (<c>deleteAllWithKey</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The number of affected entities.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DeletedEntityTags> DeleteAsync(
        string key,
        string entitySelector,
        string? value = null,
        bool? deleteAllWithKey = null,
        DynatraceTime? from = null,
        DynatraceTime? to = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentException.ThrowIfNullOrWhiteSpace(entitySelector);
        var query = new QueryBuilder()
            .Add("key", key)
            .Add("entitySelector", entitySelector)
            .Add("deleteAllWithKey", deleteAllWithKey)
            .Add("value", value)
            .AddIso("from", from)
            .AddIso("to", to);
        return _transport.SendJsonAsync(OperationRequest.Delete(Path, "EnvironmentV2.CustomTags.Delete", query), Ctx.Default.DeletedEntityTags, cancellationToken);
    }

    private static QueryBuilder Selection(string entitySelector, DynatraceTime? from, DynatraceTime? to)
        => new QueryBuilder().Add("entitySelector", entitySelector).AddIso("from", from).AddIso("to", to);
}

/// <summary>A tag to add.</summary>
/// <param name="Key">The tag key.</param>
/// <param name="Value">The tag value.</param>
public sealed record AddEntityTag(string Key, string? Value = null);

/// <summary>Tenant token rotation.</summary>
public sealed class TenantTokensClient
{
    private readonly DynatraceTransport _transport;

    internal TenantTokensClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Cancels a tenant token rotation.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The tenant token configuration.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<TenantTokenConfig> CancelRotationAsync(CancellationToken cancellationToken = default) => PostAsync("cancel", cancellationToken);

    /// <summary>Starts a tenant token rotation.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The tenant token configuration.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<TenantTokenConfig> StartRotationAsync(CancellationToken cancellationToken = default) => PostAsync("start", cancellationToken);

    /// <summary>Finishes a tenant token rotation.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The tenant token configuration.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<TenantTokenConfig> FinishRotationAsync(CancellationToken cancellationToken = default) => PostAsync("finish", cancellationToken);

    private Task<TenantTokenConfig> PostAsync(string action, CancellationToken cancellationToken)
        => _transport.SendJsonAsync(
            OperationRequest.Send(HttpMethod.Post, $"api/v2/tenantTokenRotation/{action}", $"EnvironmentV2.TenantTokens.{char.ToUpperInvariant(action[0])}{action[1..]}Rotation"),
            Ctx.Default.TenantTokenConfig,
            cancellationToken);
}

/// <summary>Management zones as settings objects.</summary>
public sealed class ManagementZonesClient
{
    private readonly DynatraceTransport _transport;

    internal ManagementZonesClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Gets a management zone (<c>GET /api/v2/settings/managementZones/{objectId}</c>).</summary>
    /// <param name="objectId">The settings object identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The management zone.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ManagementZoneDetails> GetAsync(string objectId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"api/v2/settings/managementZones/{RequestUri.Segment(objectId, nameof(objectId))}", "EnvironmentV2.ManagementZones.Get"),
            Ctx.Default.ManagementZoneDetails,
            cancellationToken);
}

/// <summary>Monitoring state of process group instances.</summary>
public sealed class MonitoringStateClient
{
    private readonly PagedList<MonitoringStatesPage<MonitoredEntityState>, MonitoredEntityState> _list;

    internal MonitoringStateClient(DynatraceTransport transport)
        => _list = new(transport, "api/v2/monitoringstate", "EnvironmentV2.MonitoringState.List", Ctx.Default.MonitoringStatesPageMonitoredEntityState);

    /// <summary>Lists monitoring states, following all pages.</summary>
    /// <param name="entitySelector">The entity selector (<c>entitySelector</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="pageSize">The page size (<c>pageSize</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The states.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<MonitoredEntityState> ListAsync(
        string? entitySelector = null, DynatraceTime? from = null, DynatraceTime? to = null, int? pageSize = null, CancellationToken cancellationToken = default)
        => _list.ListAsync(() => Query(entitySelector, from, to, pageSize), cancellationToken);

    /// <summary>Gets one page of monitoring states.</summary>
    /// <param name="entitySelector">The entity selector (<c>entitySelector</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="pageSize">The page size (<c>pageSize</c>).</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<MonitoredEntityState>> GetPageAsync(
        string? entitySelector = null,
        DynatraceTime? from = null,
        DynatraceTime? to = null,
        int? pageSize = null,
        string? nextPageKey = null,
        CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, () => Query(entitySelector, from, to, pageSize), cancellationToken);

    /// <summary><c>from</c>/<c>to</c> text is sent unchanged; instants are sent as ISO text.</summary>
    private static QueryBuilder Query(string? entitySelector, DynatraceTime? from, DynatraceTime? to, int? pageSize)
        => new QueryBuilder().Add("pageSize", pageSize).Add("entitySelector", entitySelector).AddIso("from", from).AddIso("to", to);
}

/// <summary>Network zones.</summary>
public sealed class NetworkZonesClient
{
    private const string Path = "api/v2/networkZones";
    private const string SettingsPath = "api/v2/networkZoneSettings";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<NetworkZonesPage<NetworkZone>, NetworkZone> _list;

    internal NetworkZonesClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "EnvironmentV2.NetworkZones.List", Ctx.Default.NetworkZonesPageNetworkZone);
    }

    /// <summary>Lists network zones, following all pages.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The network zones.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<NetworkZone> ListAsync(CancellationToken cancellationToken = default)
        => _list.ListAsync(PagedList<NetworkZonesPage<NetworkZone>, NetworkZone>.NoQuery, cancellationToken);

    /// <summary>Gets a network zone.</summary>
    /// <param name="networkZoneId">The network zone identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The network zone.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<NetworkZone> GetAsync(string networkZoneId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(OperationRequest.Get(ItemPath(networkZoneId), "EnvironmentV2.NetworkZones.Get"), Ctx.Default.NetworkZone, cancellationToken);

    /// <summary>Gets the host connection statistics of a network zone.</summary>
    /// <param name="networkZoneId">The network zone identifier.</param>
    /// <param name="filter">The filter (<c>filter</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The statistics.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<NetworkZoneConnectionStatistics> GetHostStatisticsAsync(string networkZoneId, string? filter = null, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{ItemPath(networkZoneId)}/hostConnectionStatistics", "EnvironmentV2.NetworkZones.GetHostStatistics", new QueryBuilder().Add("filter", filter)),
            Ctx.Default.NetworkZoneConnectionStatistics,
            cancellationToken);

    /// <summary>Creates or updates a network zone (body <c>{alternativeZones, description}</c>, null members left out).</summary>
    /// <param name="networkZoneId">The network zone identifier.</param>
    /// <param name="alternativeZones">The alternative zones.</param>
    /// <param name="description">The description.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The identifier when Dynatrace created the zone, otherwise <see langword="null"/>.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<EntityShortRepresentation?> UpdateAsync(
        string networkZoneId, IEnumerable<string>? alternativeZones = null, string? description = null, CancellationToken cancellationToken = default)
        => _transport.SendOptionalJsonAsync(
            OperationRequest.WithNode(
                HttpMethod.Put,
                ItemPath(networkZoneId),
                "EnvironmentV2.NetworkZones.Update",
                new JsonObject().Set("alternativeZones", JsonBody.Strings(alternativeZones)).Set("description", description)),
            Ctx.Default.EntityShortRepresentation,
            cancellationToken);

    /// <summary>Deletes a network zone.</summary>
    /// <param name="networkZoneId">The network zone identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the zone has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string networkZoneId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(OperationRequest.Delete(ItemPath(networkZoneId), "EnvironmentV2.NetworkZones.Delete"), cancellationToken);

    /// <summary>Gets the global network zone settings.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The settings.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<NetworkZoneSettings> GetGlobalConfigurationAsync(CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(OperationRequest.Get(SettingsPath, "EnvironmentV2.NetworkZones.GetGlobalConfiguration"), Ctx.Default.NetworkZoneSettings, cancellationToken);

    /// <summary>Enables or disables network zones (body <c>{"networkZonesEnabled": …}</c>).</summary>
    /// <param name="networkZonesEnabled">Whether network zones are enabled.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the settings have been updated.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateGlobalConfigurationAsync(bool networkZonesEnabled, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.WithNode(
                HttpMethod.Put, SettingsPath, "EnvironmentV2.NetworkZones.UpdateGlobalConfiguration", new JsonObject { ["networkZonesEnabled"] = networkZonesEnabled }),
            cancellationToken);

    private static string ItemPath(string networkZoneId) => $"{Path}/{RequestUri.Segment(networkZoneId, nameof(networkZoneId))}";
}
