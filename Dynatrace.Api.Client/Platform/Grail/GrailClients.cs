using System.Text.Json;
using System.Text.Json.Nodes;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.PlatformJsonContext;

namespace Dynatrace.Api.Client.Platform.Grail;

/// <summary>The optional Grail request headers.</summary>
internal static class GrailHeaders
{
    internal static IReadOnlyList<KeyValuePair<string, string>> Build(string? clientContext, bool? enforceQueryConsumptionLimit)
    {
        var headers = new List<KeyValuePair<string, string>>();
        if (clientContext is not null)
        {
            headers.Add(new("dt-client-context", clientContext));
        }

        if (enforceQueryConsumptionLimit is { } enforce)
        {
            headers.Add(new("enforce-query-consumption-limit", enforce ? "true" : "false"));
        }

        return headers;
    }
}

/// <summary>DQL autocomplete, parsing and verification.</summary>
public sealed class GrailQueryAssistanceClient
{
    private const string BasePath = "platform/storage/query/v1";
    private readonly DynatraceTransport _transport;

    internal GrailQueryAssistanceClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Gets autocomplete suggestions for a DQL query.</summary>
    /// <param name="request">The query and options.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The suggestions.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AutocompleteResponse> AutocompleteAsync(AutocompleteRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var body = new JsonObject { ["query"] = request.Query }
            .Set("cursorPosition", request.CursorPosition)
            .Set("enforceQueryConsumptionLimit", request.EnforceQueryConsumptionLimit)
            .Set("locale", request.Locale)
            .Set("maxDataSuggestions", request.MaxDataSuggestions)
            .Set("queryOptions", JsonBody.Map(request.QueryOptions))
            .Set("timezone", request.Timezone);
        return _transport.SendJsonAsync(
            Request("query:autocomplete", "Platform.GrailQueryAssistance.Autocomplete", body, request.ClientContext, request.EnforceQueryConsumptionLimitHeader),
            Ctx.Default.AutocompleteResponse,
            cancellationToken);
    }

    /// <summary>Parses a DQL query into a node tree; each node is the class for its <c>nodeType</c>.</summary>
    /// <param name="query">The DQL query.</param>
    /// <param name="locale">The locale.</param>
    /// <param name="queryOptions">The query options.</param>
    /// <param name="timezone">The time zone.</param>
    /// <param name="clientContext">The <c>dt-client-context</c> header.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The root node.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DQLNode> ParseAsync(
        string query,
        string? locale = null,
        IReadOnlyDictionary<string, string>? queryOptions = null,
        string? timezone = null,
        string? clientContext = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var body = new JsonObject { ["query"] = query }.Set("locale", locale).Set("queryOptions", JsonBody.Map(queryOptions)).Set("timezone", timezone);
        return _transport.SendJsonAsync(Request("query:parse", "Platform.GrailQueryAssistance.Parse", body, clientContext, null), Ctx.Default.DQLNode, cancellationToken);
    }

    /// <summary>Verifies a DQL query.</summary>
    /// <param name="query">The DQL query.</param>
    /// <param name="generateCanonicalQuery">Whether to return the canonical query.</param>
    /// <param name="locale">The locale.</param>
    /// <param name="queryOptions">The query options.</param>
    /// <param name="timezone">The time zone.</param>
    /// <param name="clientContext">The <c>dt-client-context</c> header.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The verification result.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<VerifyResponse> VerifyAsync(
        string query,
        bool? generateCanonicalQuery = null,
        string? locale = null,
        IReadOnlyDictionary<string, string>? queryOptions = null,
        string? timezone = null,
        string? clientContext = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var body = new JsonObject { ["query"] = query }
            .Set("generateCanonicalQuery", generateCanonicalQuery)
            .Set("locale", locale)
            .Set("queryOptions", JsonBody.Map(queryOptions))
            .Set("timezone", timezone);
        return _transport.SendJsonAsync(Request("query:verify", "Platform.GrailQueryAssistance.Verify", body, clientContext, null), Ctx.Default.VerifyResponse, cancellationToken);
    }

    private static DynatraceRequest Request(string action, string operation, JsonObject body, string? clientContext, bool? enforce)
        => new(HttpMethod.Post, $"{BasePath}/{action}", operation)
        {
            Content = ModelBody.Content(body),
            Headers = GrailHeaders.Build(clientContext, enforce),
        };
}

/// <summary>The arguments of <see cref="GrailQueryAssistanceClient.AutocompleteAsync"/>.</summary>
/// <param name="Query">The DQL query.</param>
public sealed record AutocompleteRequest(string Query)
{
    /// <summary>Gets <c>cursorPosition</c>.</summary>
    public int? CursorPosition { get; init; }

    /// <summary>Gets the <c>enforceQueryConsumptionLimit</c> body member.</summary>
    public bool? EnforceQueryConsumptionLimit { get; init; }

    /// <summary>Gets <c>locale</c>.</summary>
    public string? Locale { get; init; }

    /// <summary>Gets <c>maxDataSuggestions</c>.</summary>
    public int? MaxDataSuggestions { get; init; }

    /// <summary>Gets <c>queryOptions</c>.</summary>
    public IReadOnlyDictionary<string, string>? QueryOptions { get; init; }

    /// <summary>Gets <c>timezone</c>.</summary>
    public string? Timezone { get; init; }

    /// <summary>Gets the <c>dt-client-context</c> header.</summary>
    public string? ClientContext { get; init; }

    /// <summary>Gets the <c>enforce-query-consumption-limit</c> header.</summary>
    public bool? EnforceQueryConsumptionLimitHeader { get; init; }
}

/// <summary>DQL query execution.</summary>
public sealed class GrailQueryExecutionClient
{
    private const string BasePath = "platform/storage/query/v1";
    private readonly DynatraceTransport _transport;

    internal GrailQueryExecutionClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Starts a DQL query (<c>POST …/query:execute</c>).</summary>
    /// <param name="request">The query and options.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The result, or a request token to poll.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<QueryStartResponse> ExecuteAsync(QueryExecuteRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var body = new JsonObject { ["query"] = request.Query }
            .Set("defaultSamplingRatio", request.DefaultSamplingRatio)
            .Set("defaultScanLimitGbytes", request.DefaultScanLimitGbytes)
            .Set("defaultTimeframeStart", request.DefaultTimeframeStart)
            .Set("defaultTimeframeEnd", request.DefaultTimeframeEnd)
            .Set("enablePreview", request.EnablePreview)
            .Set("enforceQueryConsumptionLimit", request.EnforceQueryConsumptionLimit)
            .Set("fetchTimeoutSeconds", request.FetchTimeoutSeconds)
            .Set("filterSegments", JsonBody.Array(request.FilterSegments, segment => JsonNode.Parse(segment.GetRawText())))
            .Set("includeTypes", request.IncludeTypes)
            .Set("locale", request.Locale)
            .Set("maxResultBytes", request.MaxResultBytes)
            .Set("maxResultRecords", request.MaxResultRecords)
            .Set("queryOptions", JsonBody.Map(request.QueryOptions))
            .Set("requestTimeoutMilliseconds", request.RequestTimeoutMilliseconds)
            .Set("timezone", request.Timezone);
        return _transport.SendJsonAsync(
            new DynatraceRequest(HttpMethod.Post, $"{BasePath}/query:execute", "Platform.GrailQueryExecution.Execute")
            {
                Content = ModelBody.Content(body),
                Query = new QueryBuilder().Add("enrich", request.Enrich),
                Headers = GrailHeaders.Build(request.ClientContext, request.EnforceQueryConsumptionLimitHeader),
            },
            Ctx.Default.QueryStartResponse,
            cancellationToken);
    }

    /// <summary>Polls a running query (<c>GET …/query:poll</c>).</summary>
    /// <param name="requestToken">The request token (<c>request-token</c>).</param>
    /// <param name="requestTimeoutMilliseconds">How long to wait (<c>request-timeout-milliseconds</c>).</param>
    /// <param name="enrich">Enrichment (<c>enrich</c>).</param>
    /// <param name="clientContext">The <c>dt-client-context</c> header.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The state and, when done, the result.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<QueryPollResponse> PollAsync(
        string requestToken, int? requestTimeoutMilliseconds = null, string? enrich = null, string? clientContext = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(requestToken);
        return _transport.SendJsonAsync(
            new DynatraceRequest(HttpMethod.Get, $"{BasePath}/query:poll", "Platform.GrailQueryExecution.Poll")
            {
                Query = new QueryBuilder().Add("request-token", requestToken).Add("request-timeout-milliseconds", requestTimeoutMilliseconds).Add("enrich", enrich),
                Headers = GrailHeaders.Build(clientContext, null),
            },
            Ctx.Default.QueryPollResponse,
            cancellationToken);
    }

    /// <summary>Cancels a running query (<c>POST …/query:cancel</c>).</summary>
    /// <param name="requestToken">The request token (<c>request-token</c>).</param>
    /// <param name="enrich">Enrichment (<c>enrich</c>).</param>
    /// <param name="clientContext">The <c>dt-client-context</c> header.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The final state when Dynatrace returned one, otherwise <see langword="null"/> (empty or non-JSON body).</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public async Task<QueryPollResponse?> CancelAsync(string requestToken, string? enrich = null, string? clientContext = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(requestToken);
        var text = await _transport.SendTextAsync(
                new DynatraceRequest(HttpMethod.Post, $"{BasePath}/query:cancel", "Platform.GrailQueryExecution.Cancel")
                {
                    Query = new QueryBuilder().Add("request-token", requestToken).Add("enrich", enrich),
                    Headers = GrailHeaders.Build(clientContext, null),
                },
                cancellationToken)
            .ConfigureAwait(false);
        try
        {
            return string.IsNullOrWhiteSpace(text) ? null : JsonSerializer.Deserialize(text, Ctx.Default.QueryPollResponse);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}

/// <summary>A DQL query to execute.</summary>
/// <param name="Query">The DQL query.</param>
public sealed record QueryExecuteRequest(string Query)
{
    /// <summary>Gets <c>defaultSamplingRatio</c>.</summary>
    public double? DefaultSamplingRatio { get; init; }

    /// <summary>Gets <c>defaultScanLimitGbytes</c>.</summary>
    public long? DefaultScanLimitGbytes { get; init; }

    /// <summary>Gets <c>defaultTimeframeStart</c>.</summary>
    public string? DefaultTimeframeStart { get; init; }

    /// <summary>Gets <c>defaultTimeframeEnd</c>.</summary>
    public string? DefaultTimeframeEnd { get; init; }

    /// <summary>Gets <c>enablePreview</c>.</summary>
    public bool? EnablePreview { get; init; }

    /// <summary>Gets the <c>enforceQueryConsumptionLimit</c> body member.</summary>
    public bool? EnforceQueryConsumptionLimit { get; init; }

    /// <summary>Gets <c>fetchTimeoutSeconds</c>.</summary>
    public int? FetchTimeoutSeconds { get; init; }

    /// <summary>Gets <c>filterSegments</c>, sent unchanged.</summary>
    public IReadOnlyList<JsonElement>? FilterSegments { get; init; }

    /// <summary>Gets <c>includeTypes</c>.</summary>
    public bool? IncludeTypes { get; init; }

    /// <summary>Gets <c>locale</c>.</summary>
    public string? Locale { get; init; }

    /// <summary>Gets <c>maxResultBytes</c>.</summary>
    public long? MaxResultBytes { get; init; }

    /// <summary>Gets <c>maxResultRecords</c>.</summary>
    public long? MaxResultRecords { get; init; }

    /// <summary>Gets <c>queryOptions</c>.</summary>
    public IReadOnlyDictionary<string, string>? QueryOptions { get; init; }

    /// <summary>Gets <c>requestTimeoutMilliseconds</c>.</summary>
    public long? RequestTimeoutMilliseconds { get; init; }

    /// <summary>Gets <c>timezone</c>.</summary>
    public string? Timezone { get; init; }

    /// <summary>Gets the <c>enrich</c> query parameter.</summary>
    public string? Enrich { get; init; }

    /// <summary>Gets the <c>dt-client-context</c> header.</summary>
    public string? ClientContext { get; init; }

    /// <summary>Gets the <c>enforce-query-consumption-limit</c> header.</summary>
    public bool? EnforceQueryConsumptionLimitHeader { get; init; }
}

/// <summary>Reads DQL nodes as the class for their <c>nodeType</c>.</summary>
internal sealed class DqlNodeJsonConverter : DiscriminatorJsonConverter<DQLNode>
{
    protected override string DiscriminatorProperty => "nodeType";

    protected override Type FallbackType => typeof(GenericDqlNode);

    protected override Type? Resolve(string discriminator) => discriminator switch
    {
        "TERMINAL" => typeof(DQLTerminalNode),
        "CONTAINER" => typeof(DQLContainerNode),
        "ALTERNATIVE" => typeof(DQLAlternativeNode),
        _ => null,
    };
}
