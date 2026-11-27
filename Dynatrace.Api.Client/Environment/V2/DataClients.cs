using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Dynatrace.Api.Client.Internal.Serialization;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.EnvironmentV2JsonContext;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Credential vault.</summary>
public sealed class CredentialVaultClient
{
    private const string Path = "api/v2/credentials";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<CredentialsPage<CredentialsResponseElement>, CredentialsResponseElement> _list;

    internal CredentialVaultClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "EnvironmentV2.CredentialVault.List", Ctx.Default.CredentialsPageCredentialsResponseElement);
    }

    /// <summary>Lists credentials (metadata only), following all pages.</summary>
    /// <param name="type">The credential type (<c>type</c>).</param>
    /// <param name="name">The name filter (<c>name</c>).</param>
    /// <param name="user">The user filter (<c>user</c>).</param>
    /// <param name="scope">The scope filter (<c>scope</c>).</param>
    /// <param name="pageSize">The page size (<c>pageSize</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The credentials.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<CredentialsResponseElement> ListAsync(
        string? type = null, string? name = null, string? user = null, string? scope = null, int? pageSize = null, CancellationToken cancellationToken = default)
        => _list.ListAsync(() => Query(type, name, user, scope, pageSize), cancellationToken);

    /// <summary>Gets one page of credentials.</summary>
    /// <param name="type">The credential type (<c>type</c>).</param>
    /// <param name="name">The name filter (<c>name</c>).</param>
    /// <param name="user">The user filter (<c>user</c>).</param>
    /// <param name="scope">The scope filter (<c>scope</c>).</param>
    /// <param name="pageSize">The page size (<c>pageSize</c>).</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<CredentialsResponseElement>> GetPageAsync(
        string? type = null,
        string? name = null,
        string? user = null,
        string? scope = null,
        int? pageSize = null,
        string? nextPageKey = null,
        CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, () => Query(type, name, user, scope, pageSize), cancellationToken);

    /// <summary>Gets a credential's metadata.</summary>
    /// <param name="credentialId">The credential identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The credential.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<CredentialsResponseElement> GetAsync(string credentialId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(OperationRequest.Get(ItemPath(credentialId), "EnvironmentV2.CredentialVault.Get"), Ctx.Default.CredentialsResponseElement, cancellationToken);

    /// <summary>Stores a credential.</summary>
    /// <param name="credentials">The credential.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The new credential's identifier.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<CredentialsId> CreateAsync(Credentials credentials, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(credentials);
        return _transport.SendJsonAsync(
            OperationRequest.WithNode(HttpMethod.Post, Path, "EnvironmentV2.CredentialVault.Create", credentials.ToJson()), Ctx.Default.CredentialsId, cancellationToken);
    }

    /// <summary>Replaces a credential.</summary>
    /// <param name="credentialId">The credential identifier.</param>
    /// <param name="credentials">The credential.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The identifier when Dynatrace created the credential, or <see langword="null"/> for an empty response.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<CredentialsId?> UpdateAsync(string credentialId, Credentials credentials, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(credentials);
        return _transport.SendOptionalJsonAsync(
            OperationRequest.WithNode(HttpMethod.Put, ItemPath(credentialId), "EnvironmentV2.CredentialVault.Update", credentials.ToJson()),
            Ctx.Default.CredentialsId,
            cancellationToken);
    }

    /// <summary>Deletes a credential.</summary>
    /// <param name="credentialId">The credential identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the credential has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string credentialId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(OperationRequest.Delete(ItemPath(credentialId), "EnvironmentV2.CredentialVault.Delete"), cancellationToken);

    private static QueryBuilder Query(string? type, string? name, string? user, string? scope, int? pageSize)
        => new QueryBuilder().Add("type", type).Add("name", name).Add("user", user).Add("scope", scope).Add("pageSize", pageSize);

    private static string ItemPath(string credentialId) => $"{Path}/{RequestUri.Segment(credentialId, nameof(credentialId))}";
}

/// <summary>Events v2.</summary>
public sealed class EventsClient
{
    private const string EventsPath = "api/v2/events";
    private const string PropertiesPath = "api/v2/eventProperties";
    private const string TypesPath = "api/v2/eventTypes";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<EventsPage<Event>, Event> _events;

    internal EventsClient(DynatraceTransport transport)
    {
        _transport = transport;
        _events = new(transport, EventsPath, "EnvironmentV2.Events.List", Ctx.Default.EventsPageEvent);
    }

    /// <summary>Lists events, following all pages.</summary>
    /// <param name="eventSelector">The event selector (<c>eventSelector</c>).</param>
    /// <param name="entitySelector">The entity selector (<c>entitySelector</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="pageSize">The page size (<c>pageSize</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The events.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<Event> ListAsync(
        string? eventSelector = null,
        string? entitySelector = null,
        DynatraceTime? from = null,
        DynatraceTime? to = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default)
        => _events.ListAsync(() => EventsQuery(eventSelector, entitySelector, from, to, pageSize), cancellationToken);

    /// <summary>Gets one page of events.</summary>
    /// <param name="eventSelector">The event selector (<c>eventSelector</c>).</param>
    /// <param name="entitySelector">The entity selector (<c>entitySelector</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="pageSize">The page size (<c>pageSize</c>).</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<Event>> GetPageAsync(
        string? eventSelector = null,
        string? entitySelector = null,
        DynatraceTime? from = null,
        DynatraceTime? to = null,
        int? pageSize = null,
        string? nextPageKey = null,
        CancellationToken cancellationToken = default)
        => _events.GetPageAsync(nextPageKey, () => EventsQuery(eventSelector, entitySelector, from, to, pageSize), cancellationToken);

    /// <summary>Gets an event.</summary>
    /// <param name="eventId">The event identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The event.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<Event> GetAsync(string eventId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{EventsPath}/{RequestUri.Segment(eventId, nameof(eventId))}", "EnvironmentV2.Events.Get"), Ctx.Default.Event, cancellationToken);

    /// <summary>Lists the event properties, following all pages.</summary>
    /// <param name="pageSize">The page size (<c>pageSize</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The properties.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<EventPropertyDetails> ListPropertiesAsync(int? pageSize = null, CancellationToken cancellationToken = default)
        => new PagedList<EventPropertiesPage<EventPropertyDetails>, EventPropertyDetails>(
                _transport, PropertiesPath, "EnvironmentV2.Events.ListProperties", Ctx.Default.EventPropertiesPageEventPropertyDetails)
            .ListAsync(() => new QueryBuilder().Add("pageSize", pageSize), cancellationToken);

    /// <summary>Gets an event property.</summary>
    /// <param name="propertyKey">The property key.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The property.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<EventPropertyDetails> GetPropertyAsync(string propertyKey, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{PropertiesPath}/{RequestUri.Segment(propertyKey, nameof(propertyKey))}", "EnvironmentV2.Events.GetProperty"),
            Ctx.Default.EventPropertyDetails,
            cancellationToken);

    /// <summary>Lists the event types, following all pages.</summary>
    /// <param name="pageSize">The page size (<c>pageSize</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The event types.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<EventTypeInfo> ListTypesAsync(int? pageSize = null, CancellationToken cancellationToken = default)
        => new PagedList<EventTypeInfosPage<EventTypeInfo>, EventTypeInfo>(
                _transport, TypesPath, "EnvironmentV2.Events.ListTypes", Ctx.Default.EventTypeInfosPageEventTypeInfo)
            .ListAsync(() => new QueryBuilder().Add("pageSize", pageSize), cancellationToken);

    /// <summary>Gets an event type.</summary>
    /// <param name="eventType">The event type.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The event type.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<EventTypeInfo> GetTypeAsync(string eventType, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{TypesPath}/{RequestUri.Segment(eventType, nameof(eventType))}", "EnvironmentV2.Events.GetType"),
            Ctx.Default.EventTypeInfo,
            cancellationToken);

    /// <summary>Ingests a custom event.</summary>
    /// <param name="ingest">The event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The ingest report, as returned.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<JsonElement> IngestAsync(EventIngest ingest, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ingest);
        var body = new JsonObject()
            .Set("eventType", ingest.EventType)
            .Set("title", ingest.Title)
            .Set("startTime", Milliseconds(ingest.StartTime))
            .Set("endTime", Milliseconds(ingest.EndTime))
            .Set("timeout", ingest.Timeout)
            .Set("entitySelector", ingest.EntitySelector)
            .Set("properties", JsonBody.Map(ingest.Properties));
        return _transport.SendJsonAsync(
            OperationRequest.WithNode(HttpMethod.Post, $"{EventsPath}/ingest", "EnvironmentV2.Events.Ingest", body), Ctx.Default.JsonElement, cancellationToken);
    }

    /// <summary>Instants as epoch milliseconds, text verbatim.</summary>
    internal static JsonNode? Milliseconds(DynatraceTime? time)
        => time is not { } value ? null
            : value.Instant is { } instant ? JsonValue.Create(instant.ToUnixTimeMilliseconds())
            : JsonValue.Create(value.Text);

    private static QueryBuilder EventsQuery(string? eventSelector, string? entitySelector, DynatraceTime? from, DynatraceTime? to, int? pageSize)
        => new QueryBuilder().Add("pageSize", pageSize).AddIso("from", from).AddIso("to", to).Add("eventSelector", eventSelector).Add("entitySelector", entitySelector);
}

/// <summary>A custom event to ingest.</summary>
/// <param name="EventType">The event type (<c>eventType</c>), for example <c>CUSTOM_INFO</c>.</param>
/// <param name="Title">The title.</param>
public sealed record EventIngest(string EventType, string Title)
{
    /// <summary>Gets <c>startTime</c>; instants are sent as epoch milliseconds.</summary>
    public DynatraceTime? StartTime { get; init; }

    /// <summary>Gets <c>endTime</c>; instants are sent as epoch milliseconds.</summary>
    public DynatraceTime? EndTime { get; init; }

    /// <summary>Gets <c>timeout</c> in minutes (default 15, always sent).</summary>
    public int Timeout { get; init; } = 15;

    /// <summary>Gets <c>entitySelector</c>.</summary>
    public string? EntitySelector { get; init; }

    /// <summary>Gets <c>properties</c>.</summary>
    public IReadOnlyDictionary<string, string>? Properties { get; init; }
}

/// <summary>Logs.</summary>
public sealed class LogsClient
{
    private const string Path = "api/v2/logs";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<ResultsPage<LogRecord>, LogRecord> _export;

    internal LogsClient(DynatraceTransport transport)
    {
        _transport = transport;
        _export = new(transport, $"{Path}/export", "EnvironmentV2.Logs.Export", Ctx.Default.ResultsPageLogRecord);
    }

    /// <summary>Exports log records, following all pages (<c>GET /api/v2/logs/export</c>).</summary>
    /// <param name="query">The log query (<c>query</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="sort">The sort order (<c>sort</c>).</param>
    /// <param name="pageSize">The page size (<c>pageSize</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The records.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<LogRecord> ExportAsync(
        string? query = null, DynatraceTime? from = null, DynatraceTime? to = null, string? sort = null, int? pageSize = null, CancellationToken cancellationToken = default)
        => _export.ListAsync(() => ExportQuery(query, from, to, sort, pageSize), cancellationToken);

    /// <summary>Gets one page of exported log records.</summary>
    /// <param name="query">The log query (<c>query</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="sort">The sort order (<c>sort</c>).</param>
    /// <param name="pageSize">The page size (<c>pageSize</c>).</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<LogRecord>> GetExportPageAsync(
        string? query = null,
        DynatraceTime? from = null,
        DynatraceTime? to = null,
        string? sort = null,
        int? pageSize = null,
        string? nextPageKey = null,
        CancellationToken cancellationToken = default)
        => _export.GetPageAsync(nextPageKey, () => ExportQuery(query, from, to, sort, pageSize), cancellationToken);

    /// <summary>
    /// Searches log records and returns all of them, following every <c>nextSliceKey</c> (later requests send only the
    /// slice key).
    /// </summary>
    /// <param name="query">The log query (<c>query</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="sort">The sort order (<c>sort</c>).</param>
    /// <param name="limit">The maximum number of records (<c>limit</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The records.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    /// <exception cref="DynatraceProtocolException">Dynatrace returned a slice key it had already returned.</exception>
    public async Task<IReadOnlyList<LogRecord>> SearchAsync(
        string? query = null, DynatraceTime? from = null, DynatraceTime? to = null, string? sort = null, int? limit = null, CancellationToken cancellationToken = default)
    {
        const string operation = "EnvironmentV2.Logs.Search";
        var records = new List<LogRecord>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var parameters = new QueryBuilder().AddIso("from", from).AddIso("to", to).Add("query", query).Add("sort", sort).Add("limit", limit);
        while (true)
        {
            var slice = await _transport.SendJsonAsync(OperationRequest.Get($"{Path}/search", operation, parameters), Ctx.Default.LogSearchSlice, cancellationToken)
                .ConfigureAwait(false);
            records.AddRange(slice.Results ?? []);
            if (string.IsNullOrEmpty(slice.NextSliceKey))
            {
                return records;
            }

            if (!seen.Add(slice.NextSliceKey))
            {
                throw new DynatraceProtocolException(operation, "the server returned a slice key it had already returned.");
            }

            parameters = new QueryBuilder().Add("nextSliceKey", slice.NextSliceKey);
        }
    }

    /// <summary>Aggregates log records.</summary>
    /// <param name="query">The log query (<c>query</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="timeBuckets">The number of time buckets (<c>timeBuckets</c>).</param>
    /// <param name="maxGroupValues">The maximum number of group values (<c>maxGroupValues</c>).</param>
    /// <param name="groupBy">The fields to group by (repeated <c>groupBy</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The aggregation.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AggregatedLog> AggregateAsync(
        string? query = null,
        DynatraceTime? from = null,
        DynatraceTime? to = null,
        int? timeBuckets = null,
        int? maxGroupValues = null,
        IEnumerable<string>? groupBy = null,
        CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(
                $"{Path}/aggregate",
                "EnvironmentV2.Logs.Aggregate",
                new QueryBuilder()
                    .AddIso("from", from)
                    .AddIso("to", to)
                    .Add("query", query)
                    .Add("timeBuckets", timeBuckets)
                    .Add("maxGroupValues", maxGroupValues)
                    .Add("groupBy", groupBy)),
            Ctx.Default.AggregatedLog,
            cancellationToken);

    /// <summary>Ingests log records (<c>Content-Type: application/json; charset=utf-8</c>).</summary>
    /// <param name="payload">A JSON object (one record) or array of records, sent unchanged.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when Dynatrace has accepted the records.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task IngestAsync(JsonElement payload, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            new DynatraceRequest(HttpMethod.Post, $"{Path}/ingest", "EnvironmentV2.Logs.Ingest") { Content = Contents.Json(payload, "application/json; charset=utf-8") },
            cancellationToken);

    private static QueryBuilder ExportQuery(string? query, DynatraceTime? from, DynatraceTime? to, string? sort, int? pageSize)
        => new QueryBuilder().Add("query", query).Add("pageSize", pageSize).AddIso("from", from).AddIso("to", to).Add("sort", sort);
}

/// <summary>One slice of a log search.</summary>
internal sealed class LogSearchSlice : DynatraceModel
{
    public IReadOnlyList<LogRecord>? Results { get; set; }

    public string? NextSliceKey { get; set; }
}

/// <summary>Metrics.</summary>
public sealed class MetricsClient
{
    private const string Path = "api/v2/metrics";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<ResultPage<MetricSeriesCollection>, MetricSeriesCollection> _query;
    private readonly PagedList<MetricsPage<MetricDescriptor>, MetricDescriptor> _list;

    internal MetricsClient(DynatraceTransport transport)
    {
        _transport = transport;
        _query = new(transport, $"{Path}/query", "EnvironmentV2.Metrics.Query", Ctx.Default.ResultPageMetricSeriesCollection);
        _list = new(transport, Path, "EnvironmentV2.Metrics.List", Ctx.Default.MetricsPageMetricDescriptor);
    }

    /// <summary>Queries metric data, following all pages.</summary>
    /// <param name="metricSelector">The metric selector (<c>metricSelector</c>).</param>
    /// <param name="resolution">The resolution (<c>resolution</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="entitySelector">The entity selector (<c>entitySelector</c>).</param>
    /// <param name="mzSelector">The management zone selector (<c>mzSelector</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>One collection per metric.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<MetricSeriesCollection> QueryAsync(
        string metricSelector,
        string? resolution = null,
        DynatraceTime? from = null,
        DynatraceTime? to = null,
        string? entitySelector = null,
        string? mzSelector = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(metricSelector);
        return _query.ListAsync(() => DataQuery(metricSelector, resolution, from, to, entitySelector, mzSelector), cancellationToken);
    }

    /// <summary>Gets one page of metric data.</summary>
    /// <param name="metricSelector">The metric selector (<c>metricSelector</c>).</param>
    /// <param name="resolution">The resolution (<c>resolution</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="entitySelector">The entity selector (<c>entitySelector</c>).</param>
    /// <param name="mzSelector">The management zone selector (<c>mzSelector</c>).</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<MetricSeriesCollection>> GetQueryPageAsync(
        string metricSelector,
        string? resolution = null,
        DynatraceTime? from = null,
        DynatraceTime? to = null,
        string? entitySelector = null,
        string? mzSelector = null,
        string? nextPageKey = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(metricSelector);
        return _query.GetPageAsync(nextPageKey, () => DataQuery(metricSelector, resolution, from, to, entitySelector, mzSelector), cancellationToken);
    }

    /// <summary>Lists metric descriptors, following all pages.</summary>
    /// <param name="query">The filters; sent with the first page only.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The descriptors.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<MetricDescriptor> ListAsync(MetricsQuery? query = null, CancellationToken cancellationToken = default)
        => _list.ListAsync((query ?? new MetricsQuery()).ToQuery, cancellationToken);

    /// <summary>Gets one page of metric descriptors.</summary>
    /// <param name="query">The filters; sent with the first page only.</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<MetricDescriptor>> GetPageAsync(MetricsQuery? query = null, string? nextPageKey = null, CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, (query ?? new MetricsQuery()).ToQuery, cancellationToken);

    /// <summary>Gets a metric descriptor.</summary>
    /// <param name="metricId">The metric key.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The descriptor.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<MetricDescriptor> GetAsync(string metricId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(OperationRequest.Get(ItemPath(metricId), "EnvironmentV2.Metrics.Get"), Ctx.Default.MetricDescriptor, cancellationToken);

    /// <summary>Deletes a custom metric.</summary>
    /// <param name="metricId">The metric key.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the metric has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string metricId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(OperationRequest.Delete(ItemPath(metricId), "EnvironmentV2.Metrics.Delete"), cancellationToken);

    /// <summary>Ingests metric lines (joined with <c>\n</c>, <c>text/plain; charset=utf-8</c>).</summary>
    /// <param name="lines">The lines in the metric ingestion protocol.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The ingest report, as returned.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<JsonElement> IngestAsync(IEnumerable<string> lines, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return _transport.SendJsonAsync(
            new DynatraceRequest(HttpMethod.Post, $"{Path}/ingest", "EnvironmentV2.Metrics.Ingest")
            {
                Content = Contents.Bytes(Encoding.UTF8.GetBytes(string.Join('\n', lines)), "text/plain; charset=utf-8"),
            },
            Ctx.Default.JsonElement,
            cancellationToken);
    }

    private static QueryBuilder DataQuery(string metricSelector, string? resolution, DynatraceTime? from, DynatraceTime? to, string? entitySelector, string? mzSelector)
        => new QueryBuilder()
            .Add("metricSelector", metricSelector)
            .Add("resolution", resolution)
            .AddIso("from", from)
            .AddIso("to", to)
            .Add("entitySelector", entitySelector)
            .Add("mzSelector", mzSelector);

    private static string ItemPath(string metricId) => $"{Path}/{RequestUri.Segment(metricId, nameof(metricId))}";
}

/// <summary>Filters of <see cref="MetricsClient.ListAsync"/>.</summary>
public sealed class MetricsQuery
{
    /// <summary>Gets <c>pageSize</c> (default 100).</summary>
    public int PageSize { get; init; } = 100;

    /// <summary>Gets <c>metricSelector</c>.</summary>
    public string? MetricSelector { get; init; }

    /// <summary>Gets <c>text</c>.</summary>
    public string? Text { get; init; }

    /// <summary>Gets <c>fields</c>.</summary>
    public string? Fields { get; init; }

    /// <summary>Gets <c>writtenSince</c>.</summary>
    public DynatraceTime? WrittenSince { get; init; }

    /// <summary>Gets <c>metadataSelector</c>.</summary>
    public string? MetadataSelector { get; init; }

    internal QueryBuilder ToQuery()
        => new QueryBuilder()
            .Add("pageSize", PageSize.ToString(CultureInfo.InvariantCulture))
            .Add("metricSelector", MetricSelector)
            .Add("text", Text)
            .Add("fields", Fields)
            .AddIso("writtenSince", WrittenSince)
            .Add("metadataSelector", MetadataSelector);
}
