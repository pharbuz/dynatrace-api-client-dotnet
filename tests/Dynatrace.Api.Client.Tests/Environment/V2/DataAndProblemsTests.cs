using System.Net;
using System.Text.Json;
using Dynatrace.Api.Client.Environment.V2;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;
using static Dynatrace.Api.Client.Tests.Infrastructure.EnvironmentTestHarness;

namespace Dynatrace.Api.Client.Tests.Environment.V2;

/// <summary>
/// Logs, metrics, problems and security problems (ENV2-14, 15, 19..21).
/// </summary>
public sealed class DataAndProblemsTests
{
    private const string ProblemId = "-1719139739592062093_1623004451641V2";
    private const string CommentId = "-7228967546616810529_1623004451641";
    private const string SecurityProblemId = "12544152654387159360";

    [Fact]
    [Trait("Matrix", "T-E2-85")]
    public async Task LogsExport()
    {
        using var harness = new EnvironmentTestHarness().Route(HttpMethod.Get, "/api/v2/logs/export", "GET_api_v2_logs_export_8b3579556e13525.json");

        var records = await harness.V2.Logs.ExportAsync(from: new DynatraceTime("now-10m"), cancellationToken: Ct).ToListAsync(Ct);

        Assert.Equal(18, records.Count);
        var first = records[0];
        Assert.Equal("python", first.AdditionalColumns!["dt.extension.ds"][0].GetString());
        Assert.StartsWith("Failed to assign", first.Content, StringComparison.Ordinal);
        Assert.Equal(LogEventTypeValues.Sfm, first.EventType);
        Assert.Equal(LogRecordStatusValues.Error, first.Status);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1683574915193), first.Timestamp);
    }

    [Fact]
    [Trait("Matrix", "T-E2-86")]
    public async Task LogsSearchFollowsSlices()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond("""{"results": [{"timestamp": 1683574915193, "content": "first slice", "eventType": "SFM", "status": "ERROR", "additionalColumns": {}}], "nextSliceKey": "slice-2"}""")
            .Respond("""{"results": [{"timestamp": 1683574915194, "content": "second slice", "eventType": "LOG", "status": "INFO", "additionalColumns": {}}]}""");

        var records = await harness.V2.Logs.SearchAsync("content:\"slice\"", limit: 1, cancellationToken: Ct);

        Assert.Equal(["first slice", "second slice"], records.Select(r => r.Content));
        Assert.Equal("/api/v2/logs/search", harness.Api.Requests[0].Path);
        Assert.Equal(["1"], harness.Api.Requests[0].QueryValues("limit"));
        Assert.Equal([new KeyValuePair<string, string>("nextSliceKey", "slice-2")], harness.Api.Requests[1].Query);
    }

    [Fact]
    public async Task LogsSearchRejectsARepeatedSliceKey()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond("""{"results": [], "nextSliceKey": "same"}""")
            .Respond("""{"results": [], "nextSliceKey": "same"}""");

        await Assert.ThrowsAsync<DynatraceProtocolException>(() => harness.V2.Logs.SearchAsync(cancellationToken: Ct));
    }

    [Fact]
    [Trait("Matrix", "T-E2-87")]
    public async Task LogsAggregate()
    {
        using var harness = new EnvironmentTestHarness().Respond("""{"aggregationResult": {"logLevel": {"1683574915": {"ERROR": 3, "INFO": 1}}}, "warnings": ""}""");

        var aggregate = await harness.V2.Logs.AggregateAsync("content:\"slice\"", timeBuckets: 1, groupBy: ["status", "loglevel"], cancellationToken: Ct);

        Assert.Equal(3, aggregate.AggregationResult!["logLevel"].GetProperty("1683574915").GetProperty("ERROR").GetInt32());
        Assert.Equal(["status", "loglevel"], harness.Request.QueryValues("groupBy"));
    }

    [Fact]
    [Trait("Matrix", "T-E2-88")]
    public async Task LogsIngestSendsJsonUtf8()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);
        using var payload = JsonDocument.Parse("""[{"content": "hello"}]""");

        await harness.V2.Logs.IngestAsync(payload.RootElement, Ct);

        Assert.Equal("/api/v2/logs/ingest", harness.Request.Path);
        Assert.Equal("application/json; charset=utf-8", harness.Request.ContentType);
        JsonAssert.Equivalent("""[{"content": "hello"}]""", harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-E2-91")]
    public async Task MetricsList()
    {
        using var harness = new EnvironmentTestHarness().RespondFixture("GET_api_v2_metrics_c2452ee3448e535.json");

        var metric = await harness.V2.Metrics.ListAsync(cancellationToken: Ct).FirstAsync(Ct);

        Assert.Equal(("builtin:apps.other.apdex.osAndGeo", "Apdex (by OS, geolocation) [mobile, custom]", "", "NotApplicable"),
            (metric.MetricId, metric.DisplayName, metric.Description, metric.Unit));
        Assert.Equal([new KeyValuePair<string, string>("pageSize", "100")], harness.Request.Query);
    }

    [Fact]
    [Trait("Matrix", "T-E2-91")]
    public async Task MetricsListWithFields()
    {
        using var harness = new EnvironmentTestHarness().RespondFixture("GET_api_v2_metrics_c1510d03fd2e55e.json");

        var metric = await harness.V2.Metrics.ListAsync(new MetricsQuery { Fields = "+tags,+lastWritten" }, Ct).FirstAsync(Ct);

        Assert.False(metric.DduBillable);
        Assert.Null(metric.Created);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1620514220905), metric.LastWritten);
        Assert.Equal(["CUSTOM_APPLICATION", "MOBILE_APPLICATION"], metric.EntityType);
        Assert.Equal([AggregationTypeValues.Auto, AggregationTypeValues.Value], metric.AggregationTypes);
        Assert.Contains(TransformationValues.Fold, metric.Transformations);
        Assert.Equal("value", metric.DefaultAggregation!.Type);
        Assert.Equal(3, metric.DimensionDefinitions.Count);
        var dimension = metric.DimensionDefinitions[0];
        Assert.Equal(("dt.entity.device_application", "Application", 0L, "ENTITY"), (dimension.Key, dimension.Name, dimension.Index, dimension.Type));
    }

    [Fact]
    [Trait("Matrix", "T-E2-91")]
    public async Task MetricsListWithParameters()
    {
        using var harness = new EnvironmentTestHarness().RespondFixture("GET_api_v2_metrics_b9525a59df51eee.json");

        var metric = await harness.V2.Metrics.ListAsync(
            new MetricsQuery { MetricSelector = "builtin:host.*", WrittenSince = DateTimeOffset.FromUnixTimeMilliseconds(1621029621), MetadataSelector = "unit(\"Percent\")" },
            Ct).FirstAsync(Ct);

        Assert.Equal(("builtin:host.cpu.idle", "CPU idle", "Percent"), (metric.MetricId, metric.DisplayName, metric.Unit));
        Assert.Equal("avg", metric.DefaultAggregation!.Type);
        Assert.Empty(metric.Tags!);
        Assert.Equal(["builtin:host.*"], harness.Request.QueryValues("metricSelector"));
        Assert.Equal(["1970-01-19T18:17:09.621"], harness.Request.QueryValues("writtenSince"));
    }

    [Fact]
    [Trait("Matrix", "T-E2-92")]
    public async Task MetricsGet()
    {
        using var harness = new EnvironmentTestHarness().Route(HttpMethod.Get, "/api/v2/metrics/builtin:host.cpu.idle", "GET_api_v2_metrics_builtin_host_cpu_idle.json");

        var metric = await harness.V2.Metrics.GetAsync("builtin:host.cpu.idle", Ct);

        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1621030565348), metric.LastWritten);
        Assert.Equal(["HOST"], metric.EntityType);
        Assert.Equal("dt.entity.host", metric.DimensionDefinitions[0].Key);
        Assert.Equal(ValueTypeValues.Score, metric.MetricValueType!.Type);
    }

    [Fact]
    public void MetricDescriptorTransformations()
    {
        var metric = ParseV2<MetricDescriptor>("""{"metricId": "custom:transformed.metric", "transformations": ["asGauge", "setUnit", "toUnit", "lastReal"]}""");

        Assert.Equal(["asGauge", "setUnit", "toUnit", "lastReal"], metric.Transformations);
    }

    [Fact]
    [Trait("Matrix", "T-E2-90")]
    public async Task MetricsQuery()
    {
        using var harness = new EnvironmentTestHarness().RespondFixture("GET_api_v2_metrics_query_4fa21773411125d.json");

        var result = await harness.V2.Metrics.QueryAsync(
            "builtin:host.cpu.idle", from: DateTimeOffset.FromUnixTimeMilliseconds(1621020000000), to: DateTimeOffset.FromUnixTimeMilliseconds(1621025000000), cancellationToken: Ct)
            .FirstAsync(Ct);

        Assert.Equal("builtin:host.cpu.idle", result.MetricId);
        var data = Assert.Single(result.Data);
        Assert.Equal("HOST-82F576674F19AC16", data.DimensionMap!["dt.entity.host"].GetString());
        Assert.Equal(["HOST-82F576674F19AC16"], data.Dimensions);
        Assert.Equal(3, data.Timestamps.Count);
        Assert.Equal(data.Timestamps.Count, data.Values.Count);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(3151435100000), data.Timestamps[0]);
        Assert.Equal(["builtin:host.cpu.idle"], harness.Request.QueryValues("metricSelector"));
    }

    [Fact]
    public void MetricSeriesDropsMissingTimestampsAndKeepsNullValues()
    {
        var series = ParseV2<MetricSeries>("""{"timestamps": [1000, null, 0, 2000], "values": [1.5, null]}""");

        Assert.Equal([DateTimeOffset.FromUnixTimeMilliseconds(1000), DateTimeOffset.FromUnixTimeMilliseconds(2000)], series.Timestamps);
        Assert.Equal([1.5, null], series.Values);
    }

    [Fact]
    [Trait("Matrix", "T-E2-93")]
    public async Task MetricsIngest()
    {
        using var harness = new EnvironmentTestHarness().Route(HttpMethod.Post, "/api/v2/metrics/ingest", "POST_api_v2_metrics_ingest.json");

        var result = await harness.V2.Metrics.IngestAsync(["a 1", "b 2"], Ct);

        Assert.Equal(1, result.GetProperty("linesOk").GetInt32());
        Assert.Equal(0, result.GetProperty("linesInvalid").GetInt32());
        Assert.Equal(JsonValueKind.Null, result.GetProperty("error").ValueKind);
        Assert.Equal("a 1\nb 2", harness.Request.BodyText);
        Assert.Equal("text/plain; charset=utf-8", harness.Request.ContentType);
    }

    [Fact]
    [Trait("Matrix", "T-E2-105")]
    public async Task ProblemsList()
    {
        using var harness = new EnvironmentTestHarness().Route(HttpMethod.Get, "/api/v2/problems", "GET_api_v2_problems_0d7ed4db1cd91c2.json");

        Assert.Equal(2, (await harness.V2.Problems.ListAsync(new ProblemsQuery { From = new DynatraceTime("now-3d") }, Ct).ToListAsync(Ct)).Count);
        Assert.Equal(["now-3d"], harness.Request.QueryValues("from"));
    }

    [Fact]
    [Trait("Matrix", "T-E2-106")]
    public async Task ProblemsGet()
    {
        using var harness = new EnvironmentTestHarness().Route(HttpMethod.Get, $"/api/v2/problems/{ProblemId}", $"GET_api_v2_problems_{ProblemId}_8913ec9c57d7960.json");

        var problem = await harness.V2.Problems.GetAsync(ProblemId, cancellationToken: Ct);

        Assert.Equal((ProblemId, "P-210617", "Multiple infrastructure problems"), (problem.ProblemId, problem.DisplayId, problem.Title));
        Assert.Equal(ImpactLevelValues.Infrastructure, problem.ImpactLevel);
        Assert.Equal(SeverityLevelValues.ResourceContention, problem.SeverityLevel);
        Assert.Equal(StatusValues.Closed, problem.Status);
        Assert.All(problem.AffectedEntities, e => Assert.Equal(("PROCESS_GROUP_INSTANCE-8092E71D6FBB914E", "PROCESS_GROUP_INSTANCE"), (e.EntityId!.Id, e.EntityId.Type)));
        Assert.All(problem.ImpactedEntities, e => Assert.Equal("easytravel.customer.frontend", e.Name));
        Assert.Equal(("PROCESS_GROUP-C44FB250621B8036", "PROCESS_GROUP"), (problem.RootCauseEntity!.EntityId!.Id, problem.RootCauseEntity.EntityId.Type));
        Assert.Equal(("8692695975020499402", "Operations Team"), (problem.ManagementZones[0].Id, problem.ManagementZones[0].Name));
        Assert.All(problem.EntityTags, tag => Assert.Equal("CONTEXTLESS", tag.Context));
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1622807640000), problem.StartTime);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1622807820000), problem.EndTime);
        Assert.Equal(4, problem.EvidenceDetails!.TotalCount);
        Assert.Equal(4, problem.EvidenceDetails.Details.Count);
        Assert.Equal(2, problem.RecentComments!.TotalCount);
        Assert.Equal(2, problem.RecentComments.Comments.Count);
    }

    [Fact]
    public void ProblemParsesEvidenceImpactsAndOpenEndTimes()
    {
        var problem = ParseV2<Problem>("""
            {
              "affectedEntities": [{"entityId": {"id": "SERVICE-123", "type": "SERVICE"}, "name": "Checkout service"}],
              "displayId": "P-1", "endTime": -1, "entityTags": [],
              "evidenceDetails": {"details": [
                {"data": {"eventId": "event-id", "eventType": "CUSTOM_ALERT", "startTime": 1602511312869, "endTime": -1},
                 "displayName": "Deployment event", "evidenceType": "EVENT", "eventId": "event-id", "eventType": "CUSTOM_ALERT",
                 "rootCauseRelevant": true, "startTime": 1602511312869, "endTime": -1},
                {"displayName": "x", "evidenceType": "FUTURE_TYPE", "rootCauseRelevant": false, "startTime": 1602511312869}
              ], "totalCount": 2},
              "impactAnalysis": {"impacts": [{"estimatedAffectedUsers": 1, "impactType": "SERVICE", "numberOfPotentiallyAffectedServiceCalls": 50}]},
              "impactLevel": "SERVICES", "impactedEntities": [], "k8s.cluster.name": ["prod"], "k8s.cluster.uid": ["uid-1"], "k8s.namespace.name": ["payments"],
              "managementZones": [], "problemFilters": [], "problemId": "problem-id",
              "recentComments": {"comments": [{"authorName": "user@example.com", "content": "Investigating", "context": "incident", "createdAtTimestamp": 1602511312869, "id": "comment-id"}],
                                 "nextPageKey": "AQAAABQBAAAABQ==", "pageSize": 1, "totalCount": 1},
              "severityLevel": "INFO", "startTime": 1602511312869, "status": "OPEN", "title": "Informational problem"
            }
            """);

        Assert.Null(problem.EndTime);
        Assert.Equal(SeverityLevelValues.Info, problem.SeverityLevel);
        Assert.Equal(["prod"], problem.K8sClusterName);
        Assert.Equal(["uid-1"], problem.K8sClusterUid);
        Assert.Equal(["payments"], problem.K8sNamespaceName);
        Assert.Equal(("AQAAABQBAAAABQ==", 1L), (problem.RecentComments!.NextPageKey, problem.RecentComments.PageSize));
        var evidence = Assert.IsType<EventEvidence>(problem.EvidenceDetails!.Details[0]);
        Assert.Null(evidence.EndTime);
        Assert.Equal("event-id", evidence.Data!.EventId);
        Assert.IsType<GenericEvidence>(problem.EvidenceDetails.Details[1]);
        Assert.Equal(50, Assert.IsType<ServiceImpact>(problem.ImpactAnalysis!.Impacts[0]).NumberOfPotentiallyAffectedServiceCalls);
    }

    [Fact]
    [Trait("Matrix", "T-E2-107")]
    public async Task ProblemsClose()
    {
        using var harness = new EnvironmentTestHarness().Route(
            HttpMethod.Post, $"/api/v2/problems/{ProblemId}/close", $"POST_api_v2_problems_{ProblemId}_close_91e97b2b99926eb.json");

        var result = await harness.V2.Problems.CloseAsync(ProblemId, "Closing this. 1234", Ct);

        Assert.Equal(ProblemId, result.ProblemId);
        AssertComment(result.Comment!);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1623047022173), result.CloseTimestamp);
        Assert.True(result.Closing);
        Assert.Equal("""{"message":"Closing this. 1234"}""", harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-E2-108..109")]
    public async Task ProblemComments()
    {
        using var harness = new EnvironmentTestHarness()
            .RespondFixture($"GET_api_v2_problems_{ProblemId}_comments_adba23bf24edbcc.json")
            .Route(HttpMethod.Get, $"/api/v2/problems/{ProblemId}/comments/{CommentId}", $"GET_api_v2_problems_{ProblemId}_comments_{CommentId}.json");

        var comments = await harness.V2.Problems.ListCommentsAsync(ProblemId, 20, Ct).Take(2).ToListAsync(Ct);
        var comment = await harness.V2.Problems.GetCommentAsync(ProblemId, CommentId, Ct);

        Assert.Equal(2, comments.Count);
        Assert.Equal(["20"], harness.Api.Requests[0].QueryValues("pageSize"));
        AssertComment(comment);
    }

    [Fact]
    [Trait("Matrix", "T-E2-109")]
    public async Task ProblemCommentWrites()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.Created).Respond(HttpStatusCode.NoContent).Respond(HttpStatusCode.NoContent);

        Assert.Null(await harness.V2.Problems.AddCommentAsync("p", "hello", "ctx", Ct));
        await harness.V2.Problems.UpdateCommentAsync("p", "c", "edited", cancellationToken: Ct);
        await harness.V2.Problems.DeleteCommentAsync("p", "c", Ct);

        var requests = harness.Api.Requests;
        Assert.Equal((HttpMethod.Post, "/api/v2/problems/p/comments", """{"message":"hello","context":"ctx"}"""), (requests[0].Method, requests[0].Path, requests[0].BodyText));
        Assert.Equal((HttpMethod.Put, "/api/v2/problems/p/comments/c", """{"message":"edited"}"""), (requests[1].Method, requests[1].Path, requests[1].BodyText));
        Assert.Equal((HttpMethod.Delete, "/api/v2/problems/p/comments/c"), (requests[2].Method, requests[2].Path));
    }

    [Fact]
    [Trait("Matrix", "T-E2-110..111")]
    public async Task SecurityProblemsListAndGet()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, "/api/v2/securityProblems", "GET_api_v2_securityProblems.json")
            .Route(HttpMethod.Get, $"/api/v2/securityProblems/{SecurityProblemId}", $"GET_api_v2_securityProblems_{SecurityProblemId}.json");

        var list = await harness.V2.SecurityProblems.ListAsync(new SecurityProblemsQuery { From = new DynatraceTime("now-30d") }, Ct).ToListAsync(Ct);
        var problem = await harness.V2.SecurityProblems.GetAsync(SecurityProblemId, "+riskAssessment", Ct);

        Assert.Equal(2, list.Count);
        Assert.Equal((SecurityProblemId, "S-1234"), (problem.SecurityProblemId, problem.DisplayId));
        Assert.Equal(SecurityProblemStatusValues.Open, problem.Status);
        Assert.Equal(SecurityProblemTechnologyValues.Python, problem.Technology);
        Assert.Equal(VulnerabilityTypeValues.CodeLevel, problem.VulnerabilityType);
        Assert.NotNull(problem.RiskAssessment!.BaseRiskLevel);
    }

    [Fact]
    [Trait("Matrix", "T-E2-112..120")]
    public async Task SecurityProblemEndpoints()
    {
        var p = $"/api/v2/securityProblems/{SecurityProblemId}";
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, $"{p}/events", $"GET_api_v2_securityProblems_{SecurityProblemId}_events.json")
            .Route(HttpMethod.Post, $"{p}/mute", $"POST_api_v2_securityProblems_{SecurityProblemId}_mute.json")
            .Route(HttpMethod.Post, $"{p}/unmute", $"POST_api_v2_securityProblems_{SecurityProblemId}_unmute.json")
            .Route(HttpMethod.Get, $"{p}/remediationItems", $"GET_api_v2_securityProblems_{SecurityProblemId}_remediationItems.json")
            .Route(HttpMethod.Get, $"{p}/remediationItems/ri-1", $"GET_api_v2_securityProblems_{SecurityProblemId}_remediationItems_ri-1.json")
            .Route(HttpMethod.Put, $"{p}/remediationItems/ri-1/muteState", $"PUT_api_v2_securityProblems_{SecurityProblemId}_remediationItems_ri-1_muteState.json")
            .Route(HttpMethod.Get, $"{p}/remediationItems/ri-1/remediationProgressEntities", $"GET_api_v2_securityProblems_{SecurityProblemId}_remediationItems_ri-1_remediationProgressEntities.json")
            .Route(HttpMethod.Post, $"{p}/remediationItems/mute", $"POST_api_v2_securityProblems_{SecurityProblemId}_remediationItems_mute.json")
            .Route(HttpMethod.Post, $"{p}/remediationItems/unmute", $"POST_api_v2_securityProblems_{SecurityProblemId}_remediationItems_unmute.json")
            .Route(HttpMethod.Post, $"{p}/remediationItems/trackingLinks", $"POST_api_v2_securityProblems_{SecurityProblemId}_remediationItems_trackingLinks.json")
            .Route(HttpMethod.Get, $"{p}/vulnerableFunctions", $"GET_api_v2_securityProblems_{SecurityProblemId}_vulnerableFunctions.json")
            .Route(HttpMethod.Post, "/api/v2/securityProblems/mute", "POST_api_v2_securityProblems_mute.json")
            .Route(HttpMethod.Post, "/api/v2/securityProblems/unmute", "POST_api_v2_securityProblems_unmute.json");
        var client = harness.V2.SecurityProblems;

        Assert.Single(await client.ListEventsAsync(SecurityProblemId, cancellationToken: Ct).ToListAsync(Ct));
        await client.MuteAsync(SecurityProblemId, MuteReasonValues.Ignore, "c", Ct);
        await client.UnmuteAsync(SecurityProblemId, MuteReasonValues.Affected, cancellationToken: Ct);
        Assert.Single(await client.ListRemediationItemsAsync(SecurityProblemId, cancellationToken: Ct));
        // The fixture names the item "remediationItemId" while this model reads "id".
        Assert.False((await client.GetRemediationItemAsync(SecurityProblemId, "ri-1", Ct)).MuteState!.Muted);
        await client.SetRemediationItemMuteStateAsync(SecurityProblemId, "ri-1", true, MuteReasonValues.Other, "comment", Ct);
        Assert.Single(await client.ListRemediationProgressEntitiesAsync(SecurityProblemId, "ri-1", cancellationToken: Ct));
        Assert.Single((await client.BulkMuteRemediationItemsAsync(SecurityProblemId, MuteReasonValues.Other, ["ri-1"], cancellationToken: Ct)).Summary);
        Assert.Single((await client.BulkUnmuteRemediationItemsAsync(SecurityProblemId, MuteReasonValues.Affected, ["ri-1"], cancellationToken: Ct)).Summary);
        await client.UpdateRemediationItemsTrackingLinksAsync(SecurityProblemId, deletes: ["ri-2"], cancellationToken: Ct);
        Assert.Single((await client.ListVulnerableFunctionsAsync(SecurityProblemId, groupBy: "PROCESS_GROUP", cancellationToken: Ct)).VulnerableFunctions!);
        Assert.Single((await client.BulkMuteAsync(MuteReasonValues.Ignore, [SecurityProblemId], cancellationToken: Ct)).Summary);
        Assert.Single((await client.BulkUnmuteAsync(MuteReasonValues.Affected, [SecurityProblemId], cancellationToken: Ct)).Summary);

        string? Body(string path, HttpMethod method) => harness.Api.Requests.Single(r => r.Path == path && r.Method == method).BodyText;
        Assert.Equal("""{"reason":"IGNORE","comment":"c"}""", Body($"{p}/mute", HttpMethod.Post));
        Assert.Equal("""{"reason":"AFFECTED"}""", Body($"{p}/unmute", HttpMethod.Post));
        Assert.Equal("""{"muted":true,"reason":"OTHER","comment":"comment"}""", Body($"{p}/remediationItems/ri-1/muteState", HttpMethod.Put));
        Assert.Equal("""{"reason":"OTHER","remediationItemIds":["ri-1"]}""", Body($"{p}/remediationItems/mute", HttpMethod.Post));
        Assert.Equal("""{"updates":[],"deletes":["ri-2"]}""", Body($"{p}/remediationItems/trackingLinks", HttpMethod.Post));
        Assert.Equal("""{"reason":"IGNORE","securityProblemIds":["12544152654387159360"]}""", Body("/api/v2/securityProblems/mute", HttpMethod.Post));
    }

    private static void AssertComment(Comment comment)
    {
        Assert.Equal(CommentId, comment.Id);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1623047022173), comment.CreatedAtTimestamp);
        Assert.Equal("Closing this. 1234", comment.Content);
        Assert.Equal("radu.stefan@dynatrace.com", comment.AuthorName);
        Assert.Equal("dynatrace-problem-close", comment.Context);
    }
}
