using System.Net;
using System.Text;
using System.Text.Json;
using Dynatrace.Api.Client.Environment.V2;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;
using static Dynatrace.Api.Client.Tests.Infrastructure.EnvironmentTestHarness;

namespace Dynatrace.Api.Client.Tests.Environment.V2;

/// <summary>
/// Extensions 2.0, the Hub, Settings 2.0, SLOs and synthetic monitors (v2) (ENV2-10..13, 22..24).
/// </summary>
public sealed class ExtensionsSettingsAndMoreTests
{
    private const string Snmp = "com.dynatrace.extension.snmp-generic";
    private const string ObjectId = "vu9U3hXa3q0AAAABACdidWlsdGluOmFub21hbHktZGV0ZWN0aW9uLm1ldHJpYy1ldmVudHMABnRlbmFudAAGdGVuYW50ACRiYmYzZWNhNy0zMmZmLTM2ZTEtOTFiOS05Y2QxZjE3OTc0YjC-71TeFdrerQ";

    [Fact]
    [Trait("Matrix", "T-E2-44, T-E2-45, T-E2-48")]
    public async Task ExtensionsCatalog()
    {
        using var harness = new EnvironmentTestHarness()
            .RespondFixture("GET_api_v2_extensions_094e243469d892d.json")
            .RespondFixture("GET_api_v2_extensions_1b00aa5e4518062.json")
            .Route(HttpMethod.Get, $"/api/v2/extensions/{Snmp}", "GET_api_v2_extensions_com_dynatrace_extension_snmp-generic.json")
            .Route(HttpMethod.Get, $"/api/v2/extensions/{Snmp}/0.2.5", "GET_api_v2_extensions_com_dynatrace_extension_snmp-generic_0_2_5.json");
        var extensions = harness.V2.Extensions;

        var all = await extensions.ListAsync(cancellationToken: Ct).ToListAsync(Ct);
        var custom = await extensions.ListAsync("custom", Ct).ToListAsync(Ct);
        var versions = await extensions.ListVersionsAsync(Snmp, Ct).ToListAsync(Ct);
        var extension = await extensions.GetAsync(Snmp, "0.2.5", Ct);

        Assert.Equal(2, all.Count);
        Assert.Equal((Snmp, "0.2.5"), (all[0].ExtensionName, all[0].Version));
        Assert.Equal(("custom:dynatrace.cisco.asa", "0.1.0"), (Assert.Single(custom).ExtensionName, custom[0].Version));
        Assert.Equal(["custom"], harness.Api.Requests[1].QueryValues("name"));
        Assert.Single(versions);
        Assert.Equal((Snmp, "Dynatrace", "0.2.5", "ext.activationtag"), (extension.ExtensionName, extension.Author!.Name, extension.Version, extension.Variables[0]));
    }

    [Fact]
    [Trait("Matrix", "T-E2-57")]
    public async Task EnvironmentConfiguration()
    {
        using var harness = new EnvironmentTestHarness().Route(
            HttpMethod.Get, "/api/v2/extensions/ibmmq/environmentConfiguration", "GET_api_v2_extensions_ibmmq_environmentConfiguration.json");

        Assert.Equal("1.2.3", (await harness.V2.Extensions.GetEnvironmentConfigurationAsync("ibmmq", Ct)).Version);
    }

    [Fact]
    [Trait("Matrix", "T-E2-46..75")]
    public async Task ExtensionEndpointsUseExpectedRequests()
    {
        const string extension = """
            {"author": {"name": "Dynatrace"}, "dataSources": [], "extensionName": "ext", "featureSets": [], "featureSetsDetails": {}, "fileHash": "hash",
             "minDynatraceVersion": "1.0.0", "minEECVersion": "1.0.0", "variables": [], "version": "1.0.0"}
            """;
        using var harness = new EnvironmentTestHarness();
        harness.Api.Enqueue(request => Task.FromResult(Answer(request, extension)));
        for (var i = 0; i < 30; i++)
        {
            harness.Api.Enqueue(request => Task.FromResult(Answer(request, extension)));
        }

        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.zip");
        await File.WriteAllBytesAsync(path, Encoding.ASCII.GetBytes("zip"), Ct);
        var x = harness.V2.Extensions;
        using var empty = JsonDocument.Parse("{}");
        try
        {
            Assert.Equal("1.0.0", (await x.InstallAsync("ext", "1.0.0", Ct)).ExtensionVersion);
            Assert.Equal(["keyword"], (await x.ListInfosAsync(cancellationToken: Ct).ToListAsync(Ct))[0].Keywords);
            await x.UploadAsync(path, validateOnly: true, Ct);
            await x.DeleteAsync("ext", "1.0.0", Ct);
            await x.GetContentAsync("ext", "1.0.0", "application/octet-stream", Ct);
            await x.CreateEnvironmentConfigurationAsync("ext", "1.0.0", Ct);
            await x.UpdateEnvironmentConfigurationAsync("ext", "1.0.0", Ct);
            await x.DeleteEnvironmentConfigurationAsync("ext", Ct);
            Assert.Equal("asset", (await x.GetEnvironmentConfigurationAssetsAsync("ext", Ct)).Assets![0].Id);
            await x.GetAlertTemplateAsync("ext", "asset", Ct);
            Assert.Equal("process", (await x.ListJmxProcessesAsync(cancellationToken: Ct))[0].Items![0].Id);
            await x.GetJmxProcessAsync("process", cancellationToken: Ct);
            Assert.Equal("process", (await x.ListPmiProcessesAsync("HOST-1", Ct))[0].Items![0].Id);
            await x.GetPmiProcessAsync("process", cancellationToken: Ct);
            await x.CreateMonitoringConfigurationsAsync("ext", [new MonitoringConfigurationDto("environment", empty.RootElement)], Ct);
            await x.ListMonitoringConfigurationsAsync("ext", cancellationToken: Ct).ToListAsync(Ct);
            await x.GetMonitoringConfigurationAsync("ext", "configuration", Ct);
            await x.UpdateMonitoringConfigurationAsync("ext", "configuration", empty.RootElement, Ct);
            await x.DeleteMonitoringConfigurationAsync("ext", "configuration", Ct);
            Assert.Equal("OK", (await x.ListMonitoringConfigurationStatusesAsync("ext", Ct))[0].Status);
            await x.GetMonitoringConfigurationStatusAsync("ext", "configuration", Ct);
            await x.ExecuteMonitoringConfigurationActionsAsync("ext", "configuration", empty.RootElement, Ct);
            await x.ListMonitoringConfigurationAuditLogsAsync("ext", "configuration", cancellationToken: Ct).ToListAsync(Ct);
            Assert.Equal("default", (await x.GetActiveGateGroupsAsync("ext", "1.0.0", Ct)).ActiveGateGroups![0].GroupName);
            Assert.Equal("schema", (await x.GetConfigurationSchemaAsync("ext", "1.0.0", Ct)).GetProperty("schemaId").GetString());
        }
        finally
        {
            File.Delete(path);
        }

        var requests = harness.Api.Requests;
        CapturedRequest Find(HttpMethod method, string p) => requests.First(r => r.Method == method && r.Path == p);
        Assert.Equal([new KeyValuePair<string, string>("version", "1.0.0")], Find(HttpMethod.Post, "/api/v2/extensions/ext").Query);
        Assert.Null(Find(HttpMethod.Post, "/api/v2/extensions/ext").Body);
        var upload = Find(HttpMethod.Post, "/api/v2/extensions");
        Assert.Equal(("application/octet-stream", "zip"), (upload.ContentType, upload.BodyText));
        Assert.Equal(["true"], upload.QueryValues("validateOnly"));
        Assert.Equal("application/octet-stream", Find(HttpMethod.Get, "/api/v2/extensions/ext/1.0.0").Header("Accept"));
        Assert.Equal("""{"version":"1.0.0"}""", Find(HttpMethod.Put, "/api/v2/extensions/ext/environmentConfiguration").BodyText);
        Assert.Equal("""[{"scope":"environment","value":{}}]""", Find(HttpMethod.Post, "/api/v2/extensions/ext/monitoringConfigurations").BodyText);
        Assert.Equal("""{"value":{}}""", Find(HttpMethod.Put, "/api/v2/extensions/ext/monitoringConfigurations/configuration").BodyText);
        Assert.Equal("""{"actions":{}}""", Find(HttpMethod.Put, "/api/v2/extensions/ext/monitoringConfigurations/configuration/actions").BodyText);
        Assert.Empty(Find(HttpMethod.Get, "/api/v2/extensions/discovery/jmx/processes").Query);
        Assert.Equal(["HOST-1"], Find(HttpMethod.Get, "/api/v2/extensions/discovery/pmi/processes").QueryValues("hostId"));
    }

    [Fact]
    public async Task UploadSendsValidateOnlyFalseByDefault()
    {
        using var harness = new EnvironmentTestHarness().Respond("""{"extensionName": "ext", "version": "1.0.0", "author": {"name": "a"}, "fileHash": "h", "minDynatraceVersion": "1.0"}""");
        using var stream = new MemoryStream([1, 2]);

        await harness.V2.Extensions.UploadAsync(stream, cancellationToken: Ct);

        Assert.Equal(["false"], harness.Request.QueryValues("validateOnly"));
    }

    [Fact]
    [Trait("Matrix", "T-E2-76..84")]
    public async Task HubEndpoints()
    {
        using var harness = new EnvironmentTestHarness();
        harness.Api.Enqueue(() => new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent("image"u8.ToArray()) });
        harness.Respond("""{"items": [{"id": "cloud", "name": "Cloud"}]}""")
            .Respond("""{"itemId": "extension1"}""");
        harness.Api.Enqueue(() => new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent("artifact"u8.ToArray()) });
        harness.Respond("""{"itemId": "extension2"}""")
            .Respond("""{"extensionName": "ext", "extensionVersion": "1.0"}""")
            .Respond("""{"extensionName": "ext", "extensionVersion": "2.0"}""")
            .Respond(HttpStatusCode.NoContent)
            .Respond(HttpStatusCode.NoContent)
            .Respond("""{"items": [{"itemId": "item"}], "totalCount": 1}""")
            .Respond("""{"itemId": "technology"}""");
        var hub = harness.V2.Hub;

        Assert.Equal("image"u8.ToArray(), await hub.GetImageAsync("image-url", Ct));
        Assert.Equal("Cloud", (await hub.ListCategoriesAsync(Ct)).Items[0].Name);
        Assert.Equal("extension1", (await hub.GetExtension1DetailsAsync("extension1", Ct)).ItemId);
        Assert.Equal("artifact"u8.ToArray(), await hub.GetExtension1ArtifactAsync("extension1", "1.0", Ct));
        Assert.Equal("extension2", (await hub.GetExtension2DetailsAsync("extension2", Ct)).ItemId);
        Assert.Equal("1.0", (await hub.AddExtension2ToEnvironmentAsync("ext", cancellationToken: Ct)).ExtensionVersion);
        Assert.Equal("2.0", (await hub.UpdateExtension2Async("ext", "2.0", Ct)).ExtensionVersion);
        await hub.UploadExtension2MetadataAsync("ext", new HubExtensionMetadata { Description = "Description" }, Ct);
        await hub.UpdateExtension2ReleaseNotesAsync("ext", "2.0", "# Notes", Ct);
        Assert.Equal("item", (await hub.ListItemsAsync(new HubItemsQuery { PageSize = 10, ItemType = "EXTENSION2" }, Ct)).Items[0].ItemId);
        Assert.Equal("technology", (await hub.GetTechnologyDetailsAsync("technology", Ct)).ItemId);

        var requests = harness.Api.Requests;
        Assert.Equal(
            [
                "/api/v2/hub/assets/images/image-url", "/api/v2/hub/categories", "/api/v2/hub/extensions1/extension1",
                "/api/v2/hub/extensions1/extension1/releases/1.0", "/api/v2/hub/extensions2/extension2",
                "/api/v2/hub/extensions2/ext/actions/addToEnvironment", "/api/v2/hub/extensions2/ext/actions/update",
                "/api/v2/hub/extensions2/ext/metadata", "/api/v2/hub/extensions2/ext/releases/2.0/releaseNotes", "/api/v2/hub/items",
                "/api/v2/hub/technologies/technology",
            ],
            requests.Select(r => r.Path));
        Assert.Empty(requests[5].Query);
        Assert.Equal(["2.0"], requests[6].QueryValues("extensionVersion"));
        Assert.StartsWith("multipart/form-data", requests[7].ContentType, StringComparison.Ordinal);
        Assert.Contains("name=description", requests[7].BodyText, StringComparison.Ordinal);
        Assert.DoesNotContain("name=name", requests[7].BodyText, StringComparison.Ordinal);
        Assert.Equal("""{"markdown":"# Notes"}""", requests[8].BodyText);
        Assert.Equal([new("pageSize", "10"), new KeyValuePair<string, string>("itemType", "EXTENSION2")], requests[9].Query);
    }

    [Fact]
    [Trait("Matrix", "T-E2-126, T-E2-127, T-E2-130")]
    public async Task SettingsReads()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, "/api/v2/settings/schemas", "GET_api_v2_settings_schemas.json")
            .Route(HttpMethod.Get, "/api/v2/settings/objects", "GET_api_v2_settings_objects_accb155250dbcbb.json")
            .Route(HttpMethod.Get, $"/api/v2/settings/objects/{ObjectId}", $"GET_api_v2_settings_objects_{ObjectId}.json");

        Assert.Equal(3, (await harness.V2.Settings.ListSchemasAsync(cancellationToken: Ct).ToListAsync(Ct)).Count);
        Assert.Equal(2, (await harness.V2.Settings.ListObjectsAsync(new SettingsObjectsQuery { SchemaIds = "builtin:anomaly-detection.metric-events" }, Ct).ToListAsync(Ct)).Count);
        Assert.Equal("1.0.16", (await harness.V2.Settings.GetObjectAsync(ObjectId, adminAccess: true, Ct)).SchemaVersion);
        Assert.Equal(["builtin:anomaly-detection.metric-events"], harness.Api.Requests[1].QueryValues("schemaIds"));
        Assert.Equal(["true"], harness.Api.Requests[2].QueryValues("adminAccess"));
    }

    [Fact]
    [Trait("Matrix", "T-E2-128")]
    public async Task SettingsEffectiveValues()
    {
        using var harness = new EnvironmentTestHarness().Respond("""
            {"items": [{"author": "Alice", "created": 1710000000000, "schemaId": "builtin:anomaly-detection.metric-events", "value": {"enabled": true}}], "totalCount": 1}
            """);

        var values = await harness.V2.Settings.ListEffectiveValuesAsync("environment", cancellationToken: Ct).ToListAsync(Ct);

        Assert.Equal("builtin:anomaly-detection.metric-events", Assert.Single(values).SchemaId);
        Assert.True(values[0].Value!.Value.GetProperty("enabled").GetBoolean());
        Assert.Equal("/api/v2/settings/effectiveValues", harness.Request.Path);
        Assert.Equal(["environment"], harness.Request.QueryValues("scope"));
    }

    [Fact]
    [Trait("Matrix", "T-E2-129, T-E2-131, T-E2-132")]
    public async Task SettingsWrites()
    {
        using var value = JsonDocument.Parse("""{"enabled": true, "summary": "DT API TEST 22"}""");
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Post, "/api/v2/settings/objects", "POST_api_v2_settings_objects_48f5d7ab33b29d3.json")
            .Route(HttpMethod.Put, $"/api/v2/settings/objects/{ObjectId}", $"PUT_api_v2_settings_objects_{ObjectId}_193f82b398660c4.json");
        harness.Api.Enqueue(() => Fixture.Status(HttpStatusCode.NoContent));

        var created = await harness.V2.Settings.CreateObjectsAsync(
            [new SettingsObjectCreate("builtin:anomaly-detection.metric-events", value.RootElement, "environment") { ExternalId = "" }], cancellationToken: Ct);
        await harness.V2.Settings.UpdateObjectAsync(ObjectId, new SettingsObjectUpdate(value.RootElement) { UpdateToken = "t" }, cancellationToken: Ct);
        await harness.V2.Settings.DeleteObjectAsync("o", "token", true, Ct);

        Assert.Equal(200, created[0].GetProperty("code").GetInt32());
        var requests = harness.Api.Requests;
        Assert.Equal([new("validateOnly", "false")], requests[0].Query);
        JsonAssert.Equivalent(
            """[{"schemaId": "builtin:anomaly-detection.metric-events", "value": {"enabled": true, "summary": "DT API TEST 22"}, "scope": "environment"}]""",
            requests[0].BodyText);
        JsonAssert.Equivalent("""{"value": {"enabled": true, "summary": "DT API TEST 22"}, "updateToken": "t"}""", requests[1].BodyText);
        Assert.Empty(requests[1].Query);
        Assert.Equal([new("updateToken", "token"), new KeyValuePair<string, string>("adminAccess", "true")], requests[2].Query);
    }

    [Fact]
    [Trait("Matrix", "T-E2-121..122")]
    public async Task SlosListAndGet()
    {
        const string id = "88991da4-be17-3d57-aada-cfb3977767f4";
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, "/api/v2/slo", "GET_api_v2_slo_711a4ada1bbd672.json")
            .Route(HttpMethod.Get, $"/api/v2/slo/{id}", $"GET_api_v2_slo_{id}_a3b5130244d7cfb.json");

        Assert.Equal(4, (await harness.V2.Slos.ListAsync(cancellationToken: Ct).ToListAsync(Ct)).Count);
        var slo = await harness.V2.Slos.GetAsync(id, cancellationToken: Ct);

        Assert.Equal(
            ["pageSize=10", "from=now-2w", "sort=name", "timeFrame=CURRENT", "pageIdx=1", "demo=false", "evaluate=false", "enabledSlos=all"],
            harness.Api.Requests[0].Query.Select(p => $"{p.Key}={p.Value}"));
        Assert.Equal(["from=now-2w", "timeFrame=CURRENT"], harness.Api.Requests[1].Query.Select(p => $"{p.Key}={p.Value}"));
        Assert.Equal((id, true, "test123", "test"), (slo.Id, slo.Enabled, slo.Name, slo.Description));
        Assert.Equal((100.0, 2.0), (slo.EvaluatedPercentage, slo.ErrorBudget));
        Assert.Equal((SloStatusValues.Success, "NONE"), (slo.Status, slo.Error));
        Assert.Equal(("", "", ""), (slo.MetricRate, slo.MetricNumerator, slo.MetricDenominator));
        Assert.Equal((98.0, 99.0, SloEvaluationTypeValues.Aggregate, "now-1h", "", 0L), (slo.Target, slo.Warning, slo.EvaluationType, slo.Timeframe, slo.Filter, slo.RelatedOpenProblems));
    }

    [Fact]
    [Trait("Matrix", "T-E2-123..125")]
    public async Task SloWrites()
    {
        using var harness = new EnvironmentTestHarness();
        harness.Api.Enqueue(() =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.Created);
            response.Headers.Location = new Uri("https://abc12345.live.dynatrace.test/api/v2/slo/new-id");
            return response;
        });
        harness.Respond(HttpStatusCode.OK).Respond(HttpStatusCode.NoContent);
        var slo = SloFactory.Create("Availability", 99.5, 99.9, "-1d", useRateMetric: true, metricRate: "builtin:service.successes.server.rate", filter: "type(SERVICE)");

        var id = await harness.V2.Slos.CreateAsync(slo, Ct);
        await harness.V2.Slos.UpdateAsync(new Slo { Id = id, Name = "n", Target = 1, Warning = 2, Timeframe = "-1d", Status = "SUCCESS" }, Ct);
        await harness.V2.Slos.DeleteAsync(id!, Ct);

        Assert.Equal("new-id", id);
        JsonAssert.Equivalent(
            """
            {"name": "Availability", "target": 99.5, "warning": 99.9, "timeframe": "-1d", "evaluationType": "AGGREGATE", "enabled": false,
             "useRateMetric": true, "metricRate": "builtin:service.successes.server.rate", "metricNumerator": "", "metricDenominator": "", "filter": "type(SERVICE)"}
            """,
            harness.Api.Requests[0].BodyText);
        Assert.Equal((HttpMethod.Put, "/api/v2/slo/new-id"), (harness.Api.Requests[1].Method, harness.Api.Requests[1].Path));
        Assert.DoesNotContain("status", harness.Api.Requests[1].BodyText, StringComparison.Ordinal);
        Assert.Equal(HttpMethod.Delete, harness.Api.Requests[2].Method);
    }

    [Fact]
    public void SloFactoryBlanksTheUnusedMetrics()
    {
        var slo = SloFactory.Create("n", 1, 2, "-1d", metricRate: "rate", metricNumerator: "num", metricDenominator: "den");

        Assert.Equal(("", "num", "den"), (slo.MetricRate, slo.MetricNumerator, slo.MetricDenominator));
    }

    [Fact]
    [Trait("Matrix", "T-E2-133..135")]
    public async Task SyntheticMonitors()
    {
        const string multi = "MULTIPROTOCOL_MONITOR-63653CB579F573D1";
        const string browser = "SYNTHETIC_TEST-3724112C5023ADB4";
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, "/api/v2/synthetic/monitors", "GET_api_v2_synthetic_monitors.json")
            .Route(HttpMethod.Get, $"/api/v2/synthetic/monitors/{multi}", $"GET_api_v2_synthetic_monitors_{multi}.json")
            .Route(HttpMethod.Get, $"/api/v2/synthetic/monitors/{browser}", $"GET_api_v2_synthetic_monitors_{browser}.json")
            .Route(HttpMethod.Post, "/api/v2/synthetic/monitors", "POST_api_v2_synthetic_monitors_0086c5a16efc6ec.json")
            .Route(HttpMethod.Put, $"/api/v2/synthetic/monitors/{multi}", $"PUT_api_v2_synthetic_monitors_{multi}_93e0ff5a3ec143b.json")
            .Route(HttpMethod.Delete, $"/api/v2/synthetic/monitors/{multi}", $"DELETE_api_v2_synthetic_monitors_{multi}.json");
        var monitors = harness.V2.SyntheticMonitors;
        using var body = JsonDocument.Parse("""{"name": "Test Monitor", "type": "MULTI_PROTOCOL", "locations": ["SYNTHETIC_LOCATION-123"]}""");

        var list = await monitors.ListAsync(cancellationToken: Ct);
        var multiMonitor = Assert.IsType<SyntheticMultiProtocolMonitor>(await monitors.GetAsync(multi, Ct));
        var browserMonitor = Assert.IsType<SyntheticBrowserMonitor>(await monitors.GetAsync(browser, Ct));
        var created = await monitors.CreateAsync(body.RootElement, Ct);
        await monitors.UpdateAsync(multi, body.RootElement, Ct);
        await monitors.DeleteAsync(multi, Ct);

        Assert.Equal(2, list.Count);
        Assert.Equal((multi, "My network availability monitor", "MULTI_PROTOCOL", true), (list[0].EntityId, list[0].Name, list[0].Type, list[0].Enabled));
        Assert.Equal((browser, "BROWSER", false), (list[1].EntityId, list[1].Type, list[1].Enabled));
        Assert.Equal((multi, 60L), (multiMonitor.EntityId, multiMonitor.FrequencyMin));
        Assert.Equal((browser, "My browser monitor", true, 15L), (browserMonitor.EntityId, browserMonitor.Name, browserMonitor.Enabled, browserMonitor.FrequencyMin));
        Assert.Equal("MULTIPROTOCOL_MONITOR-NEW1234567890ABCDEF", created.EntityId);
        JsonAssert.Equivalent(body.RootElement.GetRawText(), harness.Api.Requests[3].BodyText);
    }

    private static HttpResponseMessage Answer(HttpRequestMessage request, string extension)
    {
        var path = request.RequestUri!.AbsolutePath;
        var method = request.Method;
        string json = path switch
        {
            "/api/v2/extensions/info" => """{"extensions": [{"extensionName": "ext", "version": "1.0.0", "keywords": ["keyword"]}], "totalCount": 1}""",
            _ when path.EndsWith("/audit", StringComparison.Ordinal) => """{"auditLogs": [{"logId": "1"}], "totalCount": 1}""",
            _ when path.EndsWith("/monitoringConfigurations", StringComparison.Ordinal) && method == HttpMethod.Get => """{"items": [], "totalCount": 0}""",
            _ when path.EndsWith("/discovery/jmx/processes", StringComparison.Ordinal) || path.EndsWith("/discovery/pmi/processes", StringComparison.Ordinal)
                => """[{"items": [{"id": "process"}]}]""",
            _ when path.Contains("/discovery/", StringComparison.Ordinal) => """{"attribute": "value"}""",
            _ when path.EndsWith("/assets", StringComparison.Ordinal) => """{"assets": [{"id": "asset", "type": "ALERT_TEMPLATE"}], "errors": [], "status": "READY", "version": "1.0.0"}""",
            _ when path.Contains("/alertTemplates/", StringComparison.Ordinal) => """{"templateJson": "{}"}""",
            _ when path.EndsWith("monitoringConfigurations/status", StringComparison.Ordinal) => """[{"configurationId": "configuration", "status": "OK"}]""",
            _ when path.EndsWith("/status", StringComparison.Ordinal) => """{"status": "OK"}""",
            _ when path.EndsWith("/actions", StringComparison.Ordinal) => """{"agIds": ["ag"]}""",
            _ when path.EndsWith("/activeGateGroups", StringComparison.Ordinal)
                => """{"activeGateGroups": [{"activeGates": [{"id": 1, "errors": []}], "availableActiveGates": 1, "groupName": "default"}]}""",
            _ when path.EndsWith("/schema", StringComparison.Ordinal) => """{"schemaId": "schema"}""",
            _ when path.EndsWith("/environmentConfiguration", StringComparison.Ordinal) => """{"version": "1.0.0"}""",
            _ when path.EndsWith("/monitoringConfigurations/configuration", StringComparison.Ordinal) && method == HttpMethod.Get
                => """{"objectId": "configuration", "scope": "environment", "value": {}}""",
            _ when path.EndsWith("/monitoringConfigurations/configuration", StringComparison.Ordinal) && method == HttpMethod.Put => """{"objectId": "configuration", "code": 200}""",
            _ when path.EndsWith("/monitoringConfigurations/configuration", StringComparison.Ordinal) => "",
            _ when path.EndsWith("/monitoringConfigurations", StringComparison.Ordinal) => """[{"objectId": "configuration", "code": 200}]""",
            "/api/v2/extensions/ext" when method == HttpMethod.Post => """{"extensionName": "ext", "extensionVersion": "1.0.0"}""",
            _ => extension,
        };
        return json.Length == 0 ? Fixture.Status(HttpStatusCode.NoContent) : Fixture.Json(json);
    }
}
