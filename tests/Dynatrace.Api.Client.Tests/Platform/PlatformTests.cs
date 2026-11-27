using System.Net;
using System.Text;
using System.Text.Json;
using Dynatrace.Api.Client.Platform.DavisCopilot;
using Dynatrace.Api.Client.Platform.Grail;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Platform;

/// <summary>Platform API clients (PLT-01..06).</summary>
public sealed class PlatformTests : IDisposable
{
    private readonly RecordingHandler _api = new();
    private readonly RecordingHandler _sso = new();
    private readonly DynatracePlatformClient _client;

    public PlatformTests()
    {
        _sso.Route(HttpMethod.Post, ClientFactory.TokenEndpoint.AbsolutePath, () => ClientFactory.OAuthToken("platform-token"));
        _client = ClientFactory.Platform(_api, _sso);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private CapturedRequest Request => _api.SingleRequest;

    public void Dispose()
    {
        _client.Dispose();
        _api.Dispose();
        _sso.Dispose();
    }

    [Fact]
    [Trait("Difference", "I-02")]
    public void ServicesAreExposed()
    {
        Assert.NotNull(_client.AppEngineRegistry);
        Assert.NotNull(_client.DavisAnalyzers);
        Assert.NotNull(_client.DavisCopilot);
        Assert.NotNull(_client.GrailQueryAssistance);
        Assert.NotNull(_client.GrailQueryExecution);
        Assert.Equal(ClientFactory.PlatformEndpoint, _client.Endpoint);
    }

    [Fact]
    public void RequiresAnEndpointAndOwnsCreatedClients()
    {
        Assert.Throws<ArgumentException>(() => DynatracePlatformClient.Create(new DynatraceClientOptions(), ClientFactory.OAuthCredentials()));

        var owning = DynatracePlatformClient.Create(new DynatraceClientOptions { Endpoint = ClientFactory.PlatformEndpoint }, ClientFactory.OAuthCredentials());
        owning.Dispose();
        owning.Dispose();
    }

    [Fact]
    public async Task RequestsCarryTheOAuthToken()
    {
        _api.Enqueue(() => Fixture.Json("""{"skills": []}"""));

        await _client.DavisCopilot.ListSkillsAsync(Ct);

        Assert.Equal("Bearer platform-token", Request.Header("Authorization"));
    }

    [Fact]
    [Trait("Matrix", "T-PL-01..05")]
    public async Task AppEngineRegistryEndpoints()
    {
        const string apps = "/platform/app-engine/registry/v1/apps";
        _api.Route(HttpMethod.Get, apps, () => Fixture.Json("""
            {"apps": [{"id": "my.example.appid", "name": "Example app", "version": "1.0.0", "description": "Example description",
              "resourceStatus": {"status": "OK"}, "signatureInfo": {"signed": true, "publisher": "Dynatrace"},
              "modificationInfo": {"createdBy": "user-1", "createdAt": "2026-01-01T00:00:00.000Z", "lastModifiedBy": "user-1", "lastModifiedAt": "2026-01-01T00:00:00.000Z"}}]}
            """));
        _api.Route(HttpMethod.Post, apps, () => Fixture.Json("""{"id": "my.example.appid", "warnings": []}"""));
        _api.Route(HttpMethod.Get, "/platform/app-engine/registry/v1/apps:search-actions", () => Fixture.Json("""
            {"apps": [{"id": "my.example.appid", "name": "Example app", "actions": [{"name": "example-action", "description": "Description of an example action."}]}], "totalCount": 1}
            """));
        _api.Route(HttpMethod.Get, $"{apps}/my.example.appid", () => Fixture.Json("""
            {"id": "my.example.appid", "name": "Example app", "version": "1.0.0", "resourceStatus": {"status": "OK"}, "signatureInfo": {"signed": true},
             "resourceContext": {"operations": ["run", "update"]}}
            """));
        _api.Route(HttpMethod.Delete, $"{apps}/my.example.appid", () => new HttpResponseMessage(HttpStatusCode.Accepted) { Content = new StringContent("accepted") });
        _api.Route(HttpMethod.Get, "/platform/app-engine/registry/v1/app.manifest.schema.json", () => Fixture.Json("""{"$schema": "https://json-schema.org/draft-07/schema#"}"""));
        _api.Route(HttpMethod.Get, "/platform/app-engine/registry/v1/app.default.csp.json", () => Fixture.Json("""{"policyDirectives": {"default-src": ["'self'"]}}"""));
        var registry = _client.AppEngineRegistry;

        var list = await registry.ListAppsAsync(includeAllAppVersions: true, cancellationToken: Ct);
        var installed = await registry.InstallAppAsync(Encoding.ASCII.GetBytes("zip-bundle"), Ct);
        var actions = await registry.SearchActionsAsync("example", Ct);
        var app = await registry.GetAppAsync("my.example.appid", latestAppVersion: true, cancellationToken: Ct);
        await registry.UninstallAppAsync("my.example.appid", Ct);
        var schema = await registry.GetAppManifestSchemaAsync(Ct);
        var csp = await registry.GetDefaultCspPropertiesAsync(Ct);

        Assert.Equal("Example app", list.Apps[0].Name);
        Assert.True(list.Apps[0].SignatureInfo!.IsSigned);
        Assert.Equal("my.example.appid", installed.Id);
        Assert.Equal(1, actions.TotalCount);
        Assert.Equal(["run", "update"], app.ResourceContext!.Operations);
        Assert.Equal("https://json-schema.org/draft-07/schema#", schema.GetProperty("$schema").GetString());
        Assert.Equal(["'self'"], csp.PolicyDirectives!["default-src"]);

        var requests = _api.Requests;
        Assert.Equal(["true"], requests[0].QueryValues("include-all-app-versions"));
        Assert.Equal(("application/zip", "zip-bundle"), (requests[1].ContentType, requests[1].BodyText));
        Assert.Equal(["example"], requests[2].QueryValues("query"));
        Assert.Equal(["true"], requests[3].QueryValues("latest-app-version"));
    }

    [Fact]
    [Trait("Matrix", "T-PL-02")]
    public async Task InstallAppFromStreamAndFile()
    {
        _api.Enqueue(() => Fixture.Json("""{"id": "a"}"""));
        _api.Enqueue(() => Fixture.Json("""{"id": "b"}"""));
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.zip");
        await File.WriteAllTextAsync(path, "file-bundle", Ct);
        try
        {
            using var stream = new MemoryStream(Encoding.ASCII.GetBytes("stream-bundle"));
            Assert.Equal("a", (await _client.AppEngineRegistry.InstallAppAsync(stream, Ct)).Id);
            Assert.Equal("b", (await _client.AppEngineRegistry.InstallAppAsync(path, Ct)).Id);
        }
        finally
        {
            File.Delete(path);
        }

        Assert.Equal(["stream-bundle", "file-bundle"], _api.Requests.Select(r => r.BodyText));
    }

    [Fact]
    [Trait("Matrix", "T-PL-06..07")]
    public async Task DavisAnalyzers()
    {
        _api.Enqueue(() => Fixture.Json("""
            {"requestToken": "analyzer-token", "ttlInSeconds": 30, "result": {"resultId": "result-1", "resultStatus": "SUCCESS", "executionStatus": "DONE",
              "input": {"generalParameters": {"timeframe": {"startTime": "now-1h", "endTime": "now"}}, "query": "timeseries x"},
              "output": [{"system": {"logs": [{"level": "INFO", "message": "ok"}]}, "value": {"a": 1}}]}}
            """));
        _api.Enqueue(() => Fixture.Json("""{"requestToken": "analyzer-token", "result": {"resultId": "result-1"}}"""));
        using var payload = JsonDocument.Parse("""{"value": 1}""");

        var executed = await _client.DavisAnalyzers.ExecuteAsync("demo", payload.RootElement, timeoutSeconds: 10, enablePreview: true, Ct);
        var polled = await _client.DavisAnalyzers.PollAsync("demo", "analyzer-token", 5, Ct);

        Assert.Equal("analyzer-token", executed.RequestToken);
        Assert.Equal("result-1", executed.Result!.ResultId);
        Assert.Equal("now-1h", executed.Result.Input!.GeneralParameters!.Timeframe!.StartTime);
        Assert.Equal("timeseries x", executed.Result.Input.AdditionalProperties!["query"].GetString());
        Assert.Equal("ok", executed.Result.Output[0].System!.Logs[0].Message);
        Assert.Equal("result-1", polled.Result!.ResultId);
        var requests = _api.Requests;
        Assert.Equal((HttpMethod.Post, "/platform/davis/analyzers/v1/analyzers/demo:execute"), (requests[0].Method, requests[0].Path));
        Assert.Equal([new("timeout-seconds", "10"), new KeyValuePair<string, string>("enable-preview", "true")], requests[0].Query);
        Assert.Equal("""{"value":1}""", requests[0].BodyText);
        Assert.Equal((HttpMethod.Get, "/platform/davis/analyzers/v1/analyzers/demo:poll"), (requests[1].Method, requests[1].Path));
        Assert.Equal([new("request-token", "analyzer-token"), new KeyValuePair<string, string>("timeout-seconds", "5")], requests[1].Query);
    }

    [Fact]
    public async Task AnalyzerNameIsEscapedButTheActionSuffixIsNot()
    {
        _api.Enqueue(() => Fixture.Json("{}"));
        using var payload = JsonDocument.Parse("{}");

        await _client.DavisAnalyzers.ExecuteAsync("dt.statistics/Forecast", payload.RootElement, cancellationToken: Ct);

        Assert.Equal("/platform/davis/analyzers/v1/analyzers/dt.statistics%2FForecast:execute", Request.RequestUri.AbsolutePath);
    }

    [Fact]
    [Trait("Matrix", "T-PL-08, T-PL-10")]
    public async Task CopilotSkillsAndGeneration()
    {
        _api.Route(HttpMethod.Get, "/platform/davis/copilot/v1/skills", () => Fixture.Json("""{"skills": ["conversation", "nl2dql", "dql2nl", "documentSearch"]}"""));
        _api.Route(HttpMethod.Post, "/platform/davis/copilot/v1/skills/nl2dql:generate", () => Fixture.Json("""{"dql": "fetch logs", "messageToken": "token-1", "status": "SUCCESSFUL", "metadata": {}}"""));
        using var payload = JsonDocument.Parse("""{"query": "fetch logs"}""");

        var skills = await _client.DavisCopilot.ListSkillsAsync(Ct);
        var generated = await _client.DavisCopilot.GenerateDqlQueryAsync(payload.RootElement, Ct);

        Assert.Equal([SkillTypeValues.Conversation, SkillTypeValues.Nl2Dql, SkillTypeValues.Dql2Nl, SkillTypeValues.DocumentSearch], skills.Skills);
        Assert.Equal(("fetch logs", CopilotStatusValues.Successful), (generated.Dql, generated.Status));
        Assert.Equal("""{"query":"fetch logs"}""", _api.Requests[1].BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-PL-09..10")]
    public async Task CopilotConversationAndOtherSkills()
    {
        _api.Enqueue(() => Fixture.Json("""
            {"text": "Hi", "messageToken": "m", "status": "SUCCESSFUL", "metadata": {"sources": [{"title": "Doc"}]}, "state": {"conversationId": "c", "history": [{"role": "user", "text": "hello"}]}}
            """));
        _api.Enqueue(() => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"token\":\"a\"}\n{\"token\":\"b\"}\n") });
        _api.Enqueue(() => Fixture.Status(HttpStatusCode.NoContent));
        _api.Enqueue(() => Fixture.Json("""{"results": [{"documentId": "d1", "relevanceScore": 0.5, "documentMetadata": {"name": "Doc"}}]}"""));
        _api.Enqueue(() => Fixture.Json("""{"summary": "s", "explanation": "e"}"""));
        _api.Enqueue(() => Fixture.Status(HttpStatusCode.NoContent));
        _api.Enqueue(() => Fixture.Status(HttpStatusCode.NoContent));
        using var payload = JsonDocument.Parse("""{"text": "hello"}""");
        var copilot = _client.DavisCopilot;

        var response = await copilot.SendConversationMessageAsync(payload.RootElement, Ct);
        using (var raw = await copilot.SendConversationMessageRawAsync(payload.RootElement, cancellationToken: Ct))
        {
            using var reader = new StreamReader(raw.Content);
            Assert.Equal("{\"token\":\"a\"}", await reader.ReadLineAsync(Ct));
        }

        await copilot.SubmitConversationFeedbackAsync(payload.RootElement, Ct);
        var search = await copilot.DocumentSearchAsync(payload.RootElement, Ct);
        var explained = await copilot.ExplainDqlQueryAsync(payload.RootElement, Ct);
        await copilot.SubmitDql2NlFeedbackAsync(payload.RootElement, Ct);
        await copilot.SubmitNl2DqlFeedbackAsync(payload.RootElement, Ct);

        Assert.Equal(("Hi", "Doc", "c", "hello"), (response.Text, response.Metadata!.Sources[0].Title, response.State!.ConversationId, response.State.History[0].Text));
        Assert.Equal(("d1", 0.5, "Doc"), (search.Results[0].DocumentId, search.Results[0].RelevanceScore, search.Results[0].DocumentMetadata!.Name));
        Assert.Equal(("s", "e"), (explained.Summary, explained.Explanation));
        var requests = _api.Requests;
        Assert.Equal(
            [
                "conversations:message", "conversations:message", "conversations:feedback", "document-search:execute", "dql2nl:explain", "dql2nl:feedback", "nl2dql:feedback",
            ],
            requests.Select(r => r.Path["/platform/davis/copilot/v1/skills/".Length..]));
        Assert.Equal("application/json", requests[0].Header("Accept"));
        Assert.Equal("application/x-ndjson", requests[1].Header("Accept"));
    }

    [Fact]
    [Trait("Matrix", "T-PL-11")]
    public async Task QueryAssistanceParse()
    {
        _api.Enqueue(() => Fixture.Json("""
            {"nodeType": "CONTAINER", "type": "QUERY", "children": [
              {"nodeType": "TERMINAL", "isOptional": false, "canonicalString": "fetch logs", "type": "QUERY", "tokenPosition": {"start": {"column": 1, "index": 0, "line": 1}}},
              {"nodeType": "ALTERNATIVE", "alternatives": {"a": {"nodeType": "TERMINAL", "canonicalString": "x"}}},
              {"nodeType": "SOMETHING_NEW"}
            ]}
            """));

        var parsed = await _client.GrailQueryAssistance.ParseAsync("fetch logs", clientContext: "ctx", cancellationToken: Ct);

        var container = Assert.IsType<DQLContainerNode>(parsed);
        var terminal = Assert.IsType<DQLTerminalNode>(container.Children[0]);
        Assert.Equal("fetch logs", terminal.CanonicalString);
        Assert.Equal(1, terminal.TokenPosition!.Start!.Column);
        Assert.IsType<DQLTerminalNode>(Assert.IsType<DQLAlternativeNode>(container.Children[1]).Alternatives!["a"]);
        Assert.IsType<GenericDqlNode>(container.Children[2]);
        Assert.Equal("/platform/storage/query/v1/query:parse", Request.Path);
        Assert.Equal("ctx", Request.Header("dt-client-context"));
        Assert.Null(Request.Header("enforce-query-consumption-limit"));
        Assert.Equal("""{"query":"fetch logs"}""", Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-PL-11")]
    [Trait("Matrix", "T-INF-17")]
    public async Task QueryAssistanceAutocompleteAndVerify()
    {
        _api.Enqueue(() => Fixture.Json("""{"optional": false, "suggestedTtlSeconds": 10, "suggestions": [{"suggestion": "fetch", "parts": [{"type": "COMMAND"}]}]}"""));
        _api.Enqueue(() => Fixture.Json("""{"valid": true, "canonicalQuery": "fetch logs", "notifications": []}"""));

        var completion = await _client.GrailQueryAssistance.AutocompleteAsync(
            new AutocompleteRequest("fe") { CursorPosition = 2, EnforceQueryConsumptionLimitHeader = false }, Ct);
        var verified = await _client.GrailQueryAssistance.VerifyAsync("fetch logs", generateCanonicalQuery: true, cancellationToken: Ct);

        Assert.Equal("fetch", completion.Suggestions[0].Suggestion);
        Assert.True(verified.Valid);
        Assert.Equal("false", _api.Requests[0].Header("enforce-query-consumption-limit"));
        Assert.Equal("""{"query":"fe","cursorPosition":2}""", _api.Requests[0].BodyText);
        Assert.Equal("""{"query":"fetch logs","generateCanonicalQuery":true}""", _api.Requests[1].BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-PL-12..14")]
    [Trait("Matrix", "T-INF-17")]
    public async Task QueryExecution()
    {
        _api.Enqueue(() => Fixture.Json("""
            {"progress": 100, "requestToken": "request-token-1", "state": "SUCCESSFUL", "ttlSeconds": 60,
             "result": {"metadata": {"grail": {"queryId": "query-1"}, "metrics": [{"metric.key": "dt.cpu"}]}, "records": [{"message": "hello"}], "types": []}}
            """));
        _api.Enqueue(() => Fixture.Json("""{"progress": 50, "state": "RUNNING"}"""));
        _api.Enqueue(() => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("accepted") });
        _api.Enqueue(() => Fixture.Json("""{"state": "CANCELLED"}"""));
        var execution = _client.GrailQueryExecution;

        var started = await execution.ExecuteAsync(
            new QueryExecuteRequest("fetch logs") { MaxResultRecords = 10, Enrich = "metric-metadata", ClientContext = "ctx", EnforceQueryConsumptionLimitHeader = true }, Ct);
        var polled = await execution.PollAsync("request-token-1", 1000, cancellationToken: Ct);
        var cancelledText = await execution.CancelAsync("request-token-1", cancellationToken: Ct);
        var cancelledJson = await execution.CancelAsync("request-token-1", cancellationToken: Ct);

        Assert.Equal("request-token-1", started.RequestToken);
        Assert.Equal("query-1", started.Result!.Metadata!.Grail!.QueryId);
        Assert.Equal("dt.cpu", started.Result.Metadata.Metrics[0].MetricKey);
        Assert.Equal("hello", started.Result.Records[0].GetProperty("message").GetString());
        Assert.Equal(("RUNNING", 50L), (polled.State, polled.Progress));
        Assert.Null(cancelledText);
        Assert.Equal("CANCELLED", cancelledJson!.State);
        var requests = _api.Requests;
        Assert.Equal("""{"query":"fetch logs","maxResultRecords":10}""", requests[0].BodyText);
        Assert.Equal([new KeyValuePair<string, string>("enrich", "metric-metadata")], requests[0].Query);
        Assert.Equal(("ctx", "true"), (requests[0].Header("dt-client-context"), requests[0].Header("enforce-query-consumption-limit")));
        Assert.Equal([new("request-token", "request-token-1"), new KeyValuePair<string, string>("request-timeout-milliseconds", "1000")], requests[1].Query);
        Assert.Equal((HttpMethod.Post, "/platform/storage/query/v1/query:cancel"), (requests[2].Method, requests[2].Path));
        Assert.Null(requests[2].Body);
    }
}
