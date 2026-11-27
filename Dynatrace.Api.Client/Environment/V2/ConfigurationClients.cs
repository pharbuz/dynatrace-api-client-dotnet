using System.Text.Json;
using System.Text.Json.Nodes;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Dynatrace.Api.Client.Internal.Serialization;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.EnvironmentV2JsonContext;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Monitored entities and entity types.</summary>
public sealed class EntitiesClient
{
    private const string Path = "api/v2/entities";
    private const string TypesPath = "api/v2/entityTypes";
    private static readonly string[] CustomDeviceStringKeys = ["group", "type", "faviconUrl", "configUrl", "messageType"];
    private static readonly string[] CustomDeviceListKeys = ["ipAddresses", "listenPorts", "dnsNames"];
    private readonly DynatraceTransport _transport;
    private readonly PagedList<EntitiesPage<Entity>, Entity> _list;

    internal EntitiesClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "EnvironmentV2.Entities.List", Ctx.Default.EntitiesPageEntity);
    }

    /// <summary>Lists entities, following all pages.</summary>
    /// <param name="entitySelector">The entity selector (<c>entitySelector</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="fields">The fields to include (<c>fields</c>).</param>
    /// <param name="sort">The sort order (<c>sort</c>).</param>
    /// <param name="pageSize">The page size (<c>pageSize</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The entities.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<Entity> ListAsync(
        string entitySelector,
        DynatraceTime? from = null,
        DynatraceTime? to = null,
        string? fields = null,
        string? sort = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entitySelector);
        return _list.ListAsync(() => Query(entitySelector, from, to, fields, sort, pageSize), cancellationToken);
    }

    /// <summary>Gets one page of entities.</summary>
    /// <param name="entitySelector">The entity selector (<c>entitySelector</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="fields">The fields to include (<c>fields</c>).</param>
    /// <param name="sort">The sort order (<c>sort</c>).</param>
    /// <param name="pageSize">The page size (<c>pageSize</c>).</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<Entity>> GetPageAsync(
        string entitySelector,
        DynatraceTime? from = null,
        DynatraceTime? to = null,
        string? fields = null,
        string? sort = null,
        int? pageSize = null,
        string? nextPageKey = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entitySelector);
        return _list.GetPageAsync(nextPageKey, () => Query(entitySelector, from, to, fields, sort, pageSize), cancellationToken);
    }

    /// <summary>Gets an entity.</summary>
    /// <param name="entityId">The entity identifier.</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="fields">The fields to include (<c>fields</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The entity.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<Entity> GetAsync(
        string entityId, DynatraceTime? from = null, DynatraceTime? to = null, string? fields = null, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(
                $"{Path}/{RequestUri.Segment(entityId, nameof(entityId))}",
                "EnvironmentV2.Entities.Get",
                new QueryBuilder().AddIso("from", from).AddIso("to", to).Add("fields", fields)),
            Ctx.Default.Entity,
            cancellationToken);

    /// <summary>
    /// Creates or updates a custom device; members that are empty
    /// are left out, as in <c>CustomDeviceCreation.to_json</c>.
    /// </summary>
    /// <param name="device">The device; <c>customDeviceId</c> and <c>displayName</c> are always sent.</param>
    /// <param name="uiBased">Whether the device is created as UI based (<c>uiBased</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when Dynatrace has accepted the device.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task CreateCustomDeviceAsync(CustomDeviceCreation device, bool? uiBased = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(device);
        var body = ModelBody.Node(device, Ctx.Default.CustomDeviceCreation, node =>
        {
            ModelBody.KeepOnly(
                node, "customDeviceId", "displayName", "group", "ipAddresses", "listenPorts", "type", "faviconUrl", "configUrl", "properties", "dnsNames", "messageType");
            foreach (var key in CustomDeviceStringKeys)
            {
                if (node[key] is JsonValue value && value.GetValue<string>().Length == 0)
                {
                    node.Remove(key);
                }
            }

            foreach (var key in CustomDeviceListKeys)
            {
                ModelBody.RemoveIfEmptyArray(node, key);
            }

            if (node["properties"] is JsonObject { Count: 0 })
            {
                node.Remove("properties");
            }
        });
        return _transport.SendAsync(
            OperationRequest.WithNode(HttpMethod.Post, $"{Path}/custom", "EnvironmentV2.Entities.CreateCustomDevice", body, new QueryBuilder().Add("uiBased", uiBased)),
            cancellationToken);
    }

    /// <summary>Sets the security context of the selected entities (body <c>{"securityContext": [...]}</c>).</summary>
    /// <param name="entitySelector">The entity selector (<c>entitySelector</c>).</param>
    /// <param name="securityContext">The security context values.</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The affected entities.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<SecurityContextResult> SetSecurityContextAsync(
        string entitySelector, IEnumerable<string> securityContext, DynatraceTime? from = null, DynatraceTime? to = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entitySelector);
        ArgumentNullException.ThrowIfNull(securityContext);
        return _transport.SendJsonAsync(
            OperationRequest.WithNode(
                HttpMethod.Post,
                $"{Path}/securityContext",
                "EnvironmentV2.Entities.SetSecurityContext",
                new JsonObject { ["securityContext"] = JsonBody.Strings(securityContext) },
                Selection(entitySelector, from, to)),
            Ctx.Default.SecurityContextResult,
            cancellationToken);
    }

    /// <summary>Deletes the security context of the selected entities.</summary>
    /// <param name="entitySelector">The entity selector (<c>entitySelector</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The affected entities.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<SecurityContextResult> DeleteSecurityContextAsync(
        string entitySelector, DynatraceTime? from = null, DynatraceTime? to = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entitySelector);
        return _transport.SendJsonAsync(
            OperationRequest.Delete($"{Path}/securityContext", "EnvironmentV2.Entities.DeleteSecurityContext", Selection(entitySelector, from, to)),
            Ctx.Default.SecurityContextResult,
            cancellationToken);
    }

    /// <summary>Lists entity types, following all pages.</summary>
    /// <param name="pageSize">The page size (<c>pageSize</c>, default 50).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The entity types.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<EntityType> ListTypesAsync(int? pageSize = 50, CancellationToken cancellationToken = default)
        => new PagedList<TypesPage<EntityType>, EntityType>(_transport, TypesPath, "EnvironmentV2.Entities.ListTypes", Ctx.Default.TypesPageEntityType)
            .ListAsync(() => new QueryBuilder().Add("pageSize", pageSize), cancellationToken);

    /// <summary>Gets an entity type.</summary>
    /// <param name="entityType">The entity type.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The entity type.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<EntityType> GetTypeAsync(string entityType, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{TypesPath}/{RequestUri.Segment(entityType, nameof(entityType))}", "EnvironmentV2.Entities.GetType"), Ctx.Default.EntityType, cancellationToken);

    private static QueryBuilder Query(string entitySelector, DynatraceTime? from, DynatraceTime? to, string? fields, string? sort, int? pageSize)
        => new QueryBuilder().Add("pageSize", pageSize).Add("entitySelector", entitySelector).AddIso("from", from).AddIso("to", to).Add("fields", fields).Add("sort", sort);

    private static QueryBuilder Selection(string entitySelector, DynatraceTime? from, DynatraceTime? to)
        => new QueryBuilder().Add("entitySelector", entitySelector).AddIso("from", from).AddIso("to", to);
}

/// <summary>Settings 2.0.</summary>
public sealed class SettingsClient
{
    private const string ObjectsPath = "api/v2/settings/objects";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<ItemsPage<SettingsObject>, SettingsObject> _objects;

    internal SettingsClient(DynatraceTransport transport)
    {
        _transport = transport;
        _objects = new(transport, ObjectsPath, "EnvironmentV2.Settings.ListObjects", Ctx.Default.ItemsPageSettingsObject);
    }

    /// <summary>Lists the settings schemas, following all pages.</summary>
    /// <param name="fields">The fields to include (<c>fields</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The schemas.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<SchemaStub> ListSchemasAsync(string? fields = null, CancellationToken cancellationToken = default)
        => new PagedList<ItemsPage<SchemaStub>, SchemaStub>(_transport, "api/v2/settings/schemas", "EnvironmentV2.Settings.ListSchemas", Ctx.Default.ItemsPageSchemaStub)
            .ListAsync(() => new QueryBuilder().Add("fields", fields), cancellationToken);

    /// <summary>Lists settings objects, following all pages.</summary>
    /// <param name="query">The filters; sent with the first page only.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The objects.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<SettingsObject> ListObjectsAsync(SettingsObjectsQuery? query = null, CancellationToken cancellationToken = default)
        => _objects.ListAsync((query ?? new SettingsObjectsQuery()).ToQuery, cancellationToken);

    /// <summary>Gets one page of settings objects.</summary>
    /// <param name="query">The filters; sent with the first page only.</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<SettingsObject>> GetObjectsPageAsync(SettingsObjectsQuery? query = null, string? nextPageKey = null, CancellationToken cancellationToken = default)
        => _objects.GetPageAsync(nextPageKey, (query ?? new SettingsObjectsQuery()).ToQuery, cancellationToken);

    /// <summary>Lists the effective settings values of a scope, following all pages.</summary>
    /// <param name="scope">The scope (<c>scope</c>).</param>
    /// <param name="schemaIds">The schemas (<c>schemaIds</c>).</param>
    /// <param name="fields">The fields to include (<c>fields</c>).</param>
    /// <param name="pageSize">The page size (<c>pageSize</c>).</param>
    /// <param name="adminAccess">Whether to use admin access (<c>adminAccess</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The values.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<EffectiveSettingsValue> ListEffectiveValuesAsync(
        string scope, string? schemaIds = null, string? fields = null, int? pageSize = null, bool? adminAccess = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scope);
        return new PagedList<ItemsPage<EffectiveSettingsValue>, EffectiveSettingsValue>(
                _transport, "api/v2/settings/effectiveValues", "EnvironmentV2.Settings.ListEffectiveValues", Ctx.Default.ItemsPageEffectiveSettingsValue)
            .ListAsync(
                () => new QueryBuilder().Add("schemaIds", schemaIds).Add("scope", scope).Add("fields", fields).Add("pageSize", pageSize).Add("adminAccess", adminAccess),
                cancellationToken);
    }

    /// <summary>Creates settings objects (body: JSON array; <c>validateOnly</c> always sent).</summary>
    /// <param name="objects">The objects to create.</param>
    /// <param name="validateOnly">Whether to only validate (<c>validateOnly</c>, default <see langword="false"/>).</param>
    /// <param name="adminAccess">Whether to use admin access (<c>adminAccess</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>One result per object, as returned.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<IReadOnlyList<JsonElement>> CreateObjectsAsync(
        IEnumerable<SettingsObjectCreate> objects, bool validateOnly = false, bool? adminAccess = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(objects);
        var body = JsonBody.Array(objects, item => item.ToJson())!;
        return _transport.SendJsonAsync(
            OperationRequest.WithNode(
                HttpMethod.Post, ObjectsPath, "EnvironmentV2.Settings.CreateObjects", body, new QueryBuilder().Add("validateOnly", validateOnly).Add("adminAccess", adminAccess)),
            Ctx.Default.IReadOnlyListJsonElement,
            cancellationToken);
    }

    /// <summary>Gets a settings object.</summary>
    /// <param name="objectId">The object identifier.</param>
    /// <param name="adminAccess">Whether to use admin access (<c>adminAccess</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The object.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<SettingsObject> GetObjectAsync(string objectId, bool? adminAccess = null, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(ItemPath(objectId), "EnvironmentV2.Settings.GetObject", new QueryBuilder().Add("adminAccess", adminAccess)),
            Ctx.Default.SettingsObject,
            cancellationToken);

    /// <summary>Updates a settings object.</summary>
    /// <param name="objectId">The object identifier.</param>
    /// <param name="update">The new value and options.</param>
    /// <param name="validateOnly">Whether to only validate (<c>validateOnly</c>).</param>
    /// <param name="adminAccess">Whether to use admin access (<c>adminAccess</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the object has been updated.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateObjectAsync(
        string objectId, SettingsObjectUpdate update, bool? validateOnly = null, bool? adminAccess = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(update);
        return _transport.SendAsync(
            OperationRequest.WithNode(
                HttpMethod.Put,
                ItemPath(objectId),
                "EnvironmentV2.Settings.UpdateObject",
                update.ToJson(),
                new QueryBuilder().Add("validateOnly", validateOnly).Add("adminAccess", adminAccess)),
            cancellationToken);
    }

    /// <summary>Deletes a settings object.</summary>
    /// <param name="objectId">The object identifier.</param>
    /// <param name="updateToken">The update token for optimistic locking (<c>updateToken</c>).</param>
    /// <param name="adminAccess">Whether to use admin access (<c>adminAccess</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the object has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteObjectAsync(string objectId, string? updateToken = null, bool? adminAccess = null, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.Delete(
                ItemPath(objectId), "EnvironmentV2.Settings.DeleteObject", new QueryBuilder().Add("updateToken", updateToken).Add("adminAccess", adminAccess)),
            cancellationToken);

    private static string ItemPath(string objectId) => $"{ObjectsPath}/{RequestUri.Segment(objectId, nameof(objectId))}";
}

/// <summary>Filters of <see cref="SettingsClient.ListObjectsAsync"/>.</summary>
public sealed class SettingsObjectsQuery
{
    /// <summary>Gets <c>schemaIds</c>.</summary>
    public string? SchemaIds { get; init; }

    /// <summary>Gets <c>scopes</c>.</summary>
    public string? Scopes { get; init; }

    /// <summary>Gets <c>externalIds</c>.</summary>
    public string? ExternalIds { get; init; }

    /// <summary>Gets <c>fields</c>.</summary>
    public string? Fields { get; init; }

    /// <summary>Gets <c>filter</c>.</summary>
    public string? Filter { get; init; }

    /// <summary>Gets <c>sort</c>.</summary>
    public string? Sort { get; init; }

    /// <summary>Gets <c>pageSize</c>.</summary>
    public int? PageSize { get; init; }

    /// <summary>Gets <c>adminAccess</c>.</summary>
    public bool? AdminAccess { get; init; }

    internal QueryBuilder ToQuery()
        => new QueryBuilder()
            .Add("schemaIds", SchemaIds)
            .Add("scopes", Scopes)
            .Add("fields", Fields)
            .Add("externalIds", ExternalIds)
            .Add("filter", Filter)
            .Add("sort", Sort)
            .Add("pageSize", PageSize)
            .Add("adminAccess", AdminAccess);
}

/// <summary>A settings object to create; empty optional members are not sent.</summary>
/// <param name="SchemaId">The schema identifier.</param>
/// <param name="Value">The value.</param>
/// <param name="Scope">The scope.</param>
public sealed record SettingsObjectCreate(string SchemaId, JsonElement Value, string Scope)
{
    /// <summary>Gets <c>externalId</c>.</summary>
    public string? ExternalId { get; init; }

    /// <summary>Gets <c>insertAfter</c>.</summary>
    public string? InsertAfter { get; init; }

    /// <summary>Gets <c>objectId</c>.</summary>
    public string? ObjectId { get; init; }

    /// <summary>Gets <c>schemaVersion</c>.</summary>
    public string? SchemaVersion { get; init; }

    internal JsonObject ToJson()
        => new JsonObject { ["schemaId"] = SchemaId, ["value"] = JsonNode.Parse(Value.GetRawText()), ["scope"] = Scope }
            .Set("externalId", Empty(ExternalId))
            .Set("insertAfter", Empty(InsertAfter))
            .Set("objectId", Empty(ObjectId))
            .Set("schemaVersion", Empty(SchemaVersion));

    internal static string? Empty(string? value) => string.IsNullOrEmpty(value) ? null : value;
}

/// <summary>A settings object update; empty optional members are not sent.</summary>
/// <param name="Value">The new value.</param>
public sealed record SettingsObjectUpdate(JsonElement Value)
{
    /// <summary>Gets <c>insertAfter</c>.</summary>
    public string? InsertAfter { get; init; }

    /// <summary>Gets <c>insertBefore</c>.</summary>
    public string? InsertBefore { get; init; }

    /// <summary>Gets <c>schemaVersion</c>.</summary>
    public string? SchemaVersion { get; init; }

    /// <summary>Gets <c>updateToken</c>.</summary>
    public string? UpdateToken { get; init; }

    internal JsonObject ToJson()
        => new JsonObject { ["value"] = JsonNode.Parse(Value.GetRawText()) }
            .Set("insertAfter", SettingsObjectCreate.Empty(InsertAfter))
            .Set("insertBefore", SettingsObjectCreate.Empty(InsertBefore))
            .Set("schemaVersion", SettingsObjectCreate.Empty(SchemaVersion))
            .Set("updateToken", SettingsObjectCreate.Empty(UpdateToken));
}

/// <summary>Synthetic monitors v2.</summary>
public sealed class SyntheticMonitorsClient
{
    private const string Path = "api/v2/synthetic/monitors";
    private readonly DynatraceTransport _transport;

    internal SyntheticMonitorsClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Lists synthetic monitors (the <c>monitors</c> list of one response; no paging).</summary>
    /// <param name="monitorSelector">The monitor selector (<c>monitorSelector</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The monitors.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public async Task<IReadOnlyList<SyntheticMonitorSummary>> ListAsync(string? monitorSelector = null, CancellationToken cancellationToken = default)
    {
        var page = await _transport.SendJsonAsync(
                OperationRequest.Get(Path, "EnvironmentV2.SyntheticMonitors.List", new QueryBuilder().Add("monitorSelector", monitorSelector)),
                Ctx.Default.MonitorsPageSyntheticMonitorSummary,
                cancellationToken)
            .ConfigureAwait(false);
        return page.Monitors ?? [];
    }

    /// <summary>Gets a monitor: <see cref="SyntheticBrowserMonitor"/> for <c>BROWSER</c>, otherwise <see cref="SyntheticMultiProtocolMonitor"/>.</summary>
    /// <param name="monitorId">The monitor identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The monitor.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<SyntheticMonitor> GetAsync(string monitorId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(OperationRequest.Get(ItemPath(monitorId), "EnvironmentV2.SyntheticMonitors.Get"), Ctx.Default.SyntheticMonitor, cancellationToken);

    /// <summary>Creates a monitor from a JSON definition, sent unchanged.</summary>
    /// <param name="monitor">The monitor JSON object.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The new monitor's identifier.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<MonitorEntityId> CreateAsync(JsonElement monitor, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            new DynatraceRequest(HttpMethod.Post, Path, "EnvironmentV2.SyntheticMonitors.Create") { Content = Contents.Json(monitor) },
            Ctx.Default.MonitorEntityId,
            cancellationToken);

    /// <summary>Updates a monitor from a JSON definition, sent unchanged.</summary>
    /// <param name="monitorId">The monitor identifier.</param>
    /// <param name="monitor">The monitor JSON object.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the monitor has been updated.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateAsync(string monitorId, JsonElement monitor, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            new DynatraceRequest(HttpMethod.Put, ItemPath(monitorId), "EnvironmentV2.SyntheticMonitors.Update") { Content = Contents.Json(monitor) },
            cancellationToken);

    /// <summary>Deletes a monitor.</summary>
    /// <param name="monitorId">The monitor identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the monitor has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string monitorId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(OperationRequest.Delete(ItemPath(monitorId), "EnvironmentV2.SyntheticMonitors.Delete"), cancellationToken);

    private static string ItemPath(string monitorId) => $"{Path}/{RequestUri.Segment(monitorId, nameof(monitorId))}";
}

/// <summary>Service-level objectives.</summary>
public sealed class SlosClient
{
    private const string Path = "api/v2/slo";
    private static readonly string[] BodyKeys =
    [
        "name", "target", "warning", "timeframe", "evaluationType", "enabled", "useRateMetric", "metricRate", "metricNumerator",
        "metricDenominator", "metricExpression", "metricName", "filter", "description", "errorBudgetBurnRate",
    ];

    private readonly DynatraceTransport _transport;
    private readonly PagedList<SloPage<Slo>, Slo> _list;

    internal SlosClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "EnvironmentV2.Slos.List", Ctx.Default.SloPageSlo);
    }

    /// <summary>Lists SLOs, following all pages.</summary>
    /// <param name="query">The filters; sent with the first page only.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The SLOs.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<Slo> ListAsync(SlosQuery? query = null, CancellationToken cancellationToken = default)
        => _list.ListAsync((query ?? new SlosQuery()).ToQuery, cancellationToken);

    /// <summary>Gets one page of SLOs.</summary>
    /// <param name="query">The filters; sent with the first page only.</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<Slo>> GetPageAsync(SlosQuery? query = null, string? nextPageKey = null, CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, (query ?? new SlosQuery()).ToQuery, cancellationToken);

    /// <summary>Gets an SLO.</summary>
    /// <param name="sloId">The SLO identifier.</param>
    /// <param name="from">The start of the timeframe (<c>from</c>, default <c>now-2w</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="timeFrame">The timeframe (<c>timeFrame</c>, default <c>CURRENT</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The SLO.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<Slo> GetAsync(string sloId, DynatraceTime? from = null, DynatraceTime? to = null, string? timeFrame = "CURRENT", CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(
                ItemPath(sloId),
                "EnvironmentV2.Slos.Get",
                new QueryBuilder().AddIso("from", from ?? new DynatraceTime("now-2w")).AddIso("to", to).Add("timeFrame", timeFrame)),
            Ctx.Default.Slo,
            cancellationToken);

    /// <summary>Creates an SLO.</summary>
    /// <param name="slo">The SLO, for example from <see cref="SloFactory.Create"/>.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The new SLO's identifier, from the <c>Location</c> header, or <see langword="null"/> when there is none.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public async Task<string?> CreateAsync(Slo slo, CancellationToken cancellationToken = default)
    {
        var location = await _transport.SendForLocationAsync(
                OperationRequest.WithNode(HttpMethod.Post, Path, "EnvironmentV2.Slos.Create", Body(slo)), cancellationToken)
            .ConfigureAwait(false);
        return location is null ? null : location[(location.LastIndexOf('/') + 1)..].Trim();
    }

    /// <summary>Updates the SLO with the identifier of <paramref name="slo"/>.</summary>
    /// <param name="slo">The SLO; <see cref="Slo.Id"/> is required.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the SLO has been updated.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateAsync(Slo slo, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(slo);
        return _transport.SendAsync(OperationRequest.WithNode(HttpMethod.Put, ItemPath(slo.Id!), "EnvironmentV2.Slos.Update", Body(slo)), cancellationToken);
    }

    /// <summary>Deletes an SLO.</summary>
    /// <param name="sloId">The SLO identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the SLO has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string sloId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(OperationRequest.Delete(ItemPath(sloId), "EnvironmentV2.Slos.Delete"), cancellationToken);

    /// <summary>Builds the request body of an SLO.</summary>
    internal static JsonObject Body(Slo slo) => ModelBody.Node(slo, Ctx.Default.Slo, node => ModelBody.KeepOnly(node, BodyKeys));

    private static string ItemPath(string sloId) => $"{Path}/{RequestUri.Segment(sloId, nameof(sloId))}";
}

/// <summary>Builds SLO definitionslike <c>SloService.create</c>.</summary>
public static class SloFactory
{
    /// <summary>
    /// Creates an SLO definition: with a rate metric, numerator and denominator are blank; otherwise the rate is blank,
    ///.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="target">The target percentage.</param>
    /// <param name="warning">The warning percentage.</param>
    /// <param name="timeframe">The timeframe, for example <c>-1d</c>.</param>
    /// <param name="useRateMetric">Whether a rate metric is used.</param>
    /// <param name="metricRate">The rate metric.</param>
    /// <param name="metricNumerator">The numerator metric.</param>
    /// <param name="metricDenominator">The denominator metric.</param>
    /// <param name="metricExpression">The metric expression.</param>
    /// <param name="metricName">The metric name.</param>
    /// <param name="filter">The entity filter.</param>
    /// <param name="evaluationType">The evaluation type (default <c>AGGREGATE</c>).</param>
    /// <param name="description">The description.</param>
    /// <param name="enabled">Whether the SLO is enabled (default <see langword="false"/>).</param>
    /// <returns>The SLO definition.</returns>
    public static Slo Create(
        string name,
        double target,
        double warning,
        string timeframe,
        bool? useRateMetric = null,
        string? metricRate = null,
        string? metricNumerator = null,
        string? metricDenominator = null,
        string? metricExpression = null,
        string? metricName = null,
        string? filter = null,
        string? evaluationType = "AGGREGATE",
        string? description = null,
        bool? enabled = false)
        => new()
        {
            Name = name,
            Target = target,
            Warning = warning,
            Timeframe = timeframe,
            UseRateMetric = useRateMetric,
            MetricRate = useRateMetric == true ? metricRate : string.Empty,
            MetricNumerator = useRateMetric == true ? string.Empty : metricNumerator,
            MetricDenominator = useRateMetric == true ? string.Empty : metricDenominator,
            MetricExpression = metricExpression,
            MetricName = metricName,
            Filter = filter,
            EvaluationType = evaluationType,
            Description = description,
            Enabled = enabled,
        };
}

/// <summary>Filters of <see cref="SlosClient.ListAsync"/> with their default values.</summary>
public sealed class SlosQuery
{
    /// <summary>Gets <c>pageSize</c> (default 10).</summary>
    public int? PageSize { get; init; } = 10;

    /// <summary>Gets <c>from</c> (default <c>now-2w</c>).</summary>
    public DynatraceTime? From { get; init; } = new DynatraceTime("now-2w");

    /// <summary>Gets <c>to</c>.</summary>
    public DynatraceTime? To { get; init; }

    /// <summary>Gets <c>sloSelector</c>.</summary>
    public string? SloSelector { get; init; }

    /// <summary>Gets <c>sort</c> (default <c>name</c>).</summary>
    public string? Sort { get; init; } = "name";

    /// <summary>Gets <c>timeFrame</c> (default <c>CURRENT</c>).</summary>
    public string? TimeFrame { get; init; } = "CURRENT";

    /// <summary>Gets <c>pageIdx</c> (default 1).</summary>
    public int? PageIndex { get; init; } = 1;

    /// <summary>Gets <c>demo</c> (default <see langword="false"/>).</summary>
    public bool? Demo { get; init; } = false;

    /// <summary>Gets <c>evaluate</c> (default <see langword="false"/>).</summary>
    public bool? Evaluate { get; init; } = false;

    /// <summary>Gets <c>enabledSlos</c> (default <c>all</c>).</summary>
    public string? EnabledSlos { get; init; } = "all";

    /// <summary>Gets <c>showGlobalSlos</c>.</summary>
    public bool? ShowGlobalSlos { get; init; }

    internal QueryBuilder ToQuery()
        => new QueryBuilder()
            .Add("pageSize", PageSize)
            .AddIso("from", From)
            .AddIso("to", To)
            .Add("sloSelector", SloSelector)
            .Add("sort", Sort)
            .Add("timeFrame", TimeFrame)
            .Add("pageIdx", PageIndex)
            .Add("demo", Demo)
            .Add("evaluate", Evaluate)
            .Add("enabledSlos", EnabledSlos)
            .Add("showGlobalSlos", ShowGlobalSlos);
}
