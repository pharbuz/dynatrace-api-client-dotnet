using System.Net;
using System.Text;
using System.Text.Json;
using Dynatrace.Api.Client.Configuration.V1;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;
using static Dynatrace.Api.Client.Tests.Infrastructure.EnvironmentTestHarness;

namespace Dynatrace.Api.Client.Tests.Configuration.V1;

/// <summary>Extension operations (CFG-06).</summary>
public sealed class ExtensionsTests
{
    private const string Citrix = "custom.python.citrixAgent";
    private const string Salesforce = "custom.remote.python.salesforce_eventstream";

    [Fact]
    [Trait("Matrix", "T-C1-27")]
    public async Task List()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, "/api/config/v1/extensions", "GET_api_config_v1_extensions_76f44b03d6ff371.json");

        var extensions = await harness.Config.Extensions.ListAsync(cancellationToken: Ct).ToListAsync(Ct);

        Assert.Equal(35, extensions.Count);
        Assert.Equal("custom.remote.python.certificates", extensions[0].Id);
        Assert.Equal("Certificates Plugin", extensions[0].Name);
        Assert.Equal(ExtensionTypeValues.Activegate, extensions[0].Type);
        Assert.Equal(["200"], harness.Request.QueryValues("pageSize"));
    }

    [Fact]
    [Trait("Matrix", "T-C1-28")]
    public async Task Get()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, $"/api/config/v1/extensions/{Citrix}", "GET_api_config_v1_extensions_custom_python_citrixAgent.json");

        var extension = await harness.Config.Extensions.GetAsync(Citrix, Ct);

        Assert.Equal(Citrix, extension.Id);
        Assert.Equal("Citrix Virtual Apps & Virtual Desktops", extension.Name);
        Assert.Equal("2.034", extension.Version);
        Assert.Equal(ExtensionTypeValues.Oneagent, extension.Type);
        Assert.Equal("tech.Citrix", extension.MetricGroup);
        Assert.Equal("openkit_verify_certificates", extension.Properties![0].Key);
        Assert.Equal("BOOLEAN", extension.Properties[0].Type);
    }

    [Fact]
    [Trait("Matrix", "T-C1-37")]
    public async Task GetGlobalConfiguration()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, $"/api/config/v1/extensions/{Citrix}/global", "GET_api_config_v1_extensions_custom_python_citrixAgent_global.json");

        var global = await harness.Config.Extensions.GetGlobalConfigurationAsync(Citrix, Ct);

        Assert.Equal(Citrix, global.ExtensionId);
        Assert.True(global.Enabled);
        Assert.False(global.InfraOnlyEnabled);
        Assert.Equal("INFO", global.Properties!["log_level"].GetString());
    }

    [Fact]
    [Trait("Matrix", "T-C1-40")]
    public async Task ListStates()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, $"/api/config/v1/extensions/{Salesforce}/states", "GET_api_config_v1_extensions_custom_remote_python_salesforce_eventstream_states.json");

        var state = (await harness.Config.Extensions.ListStatesAsync(Salesforce, Ct).ToListAsync(Ct))[0];

        Assert.Equal(Salesforce, state.ExtensionId);
        Assert.Equal("", state.Version);
        Assert.Equal("5649014104314746667", state.EndpointId);
        Assert.Equal(ExtensionStateValues.ErrorConfig, state.State);
        Assert.Equal("Extension doesn't exist on given host", state.StateDescription);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1620943873929), state.Timestamp);
        Assert.Null(state.HostId);
        Assert.Null(state.ProcessId);
    }

    [Fact]
    [Trait("Matrix", "T-C1-32")]
    public async Task GetInstance()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(
                HttpMethod.Get,
                $"/api/config/v1/extensions/{Salesforce}/instances/5649014104314746667",
                "GET_api_config_v1_extensions_custom_remote_python_salesforce_eventstream_instances_5649014104314746667.json");

        var config = await harness.Config.Extensions.GetInstanceAsync(Salesforce, "5649014104314746667", Ct);

        Assert.Equal(Salesforce, config.ExtensionId);
        Assert.True(config.Enabled);
        Assert.Equal("-7885258652650793909", config.ActiveGate!.Id);
        Assert.Equal("arch-david", config.ActiveGate.Name);
        Assert.Equal("5649014104314746667", config.EndpointId);
        Assert.Equal("curious-hawk", config.EndpointName);
        Assert.Equal("87eee414-9338-446b-988b-bbdbf495c4f4", config.Properties!["openkit_application_id"].GetString());
    }

    [Fact]
    [Trait("Matrix", "T-C1-35")]
    public async Task UpdateInstance()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);
        var config = ExtensionConfigurationDto.Create(
            "custom.remote.python.demo",
            properties: new Dictionary<string, JsonElement> { ["serverIp"] = JsonDocument.Parse("\"127.0.0.1\"").RootElement.Clone() },
            enabled: true,
            useGlobal: false,
            activeGate: new EntityShortRepresentation { Id = "7835970235169136995", Name = "ActiveGate Host Name" },
            endpointId: "endpoint-id",
            endpointName: "endpoint-name");

        var result = await harness.Config.Extensions.UpdateInstanceAsync("configuration-id", config, Ct);

        Assert.Null(result);
        Assert.Equal(HttpMethod.Put, harness.Request.Method);
        Assert.Equal("/api/config/v1/extensions/custom.remote.python.demo/instances/configuration-id", harness.Request.Path);
        JsonAssert.Equivalent(
            """
            {
              "extensionId": "custom.remote.python.demo", "enabled": true, "useGlobal": false,
              "properties": {"serverIp": "127.0.0.1"}, "hostId": null,
              "activeGate": {"id": "7835970235169136995", "name": "ActiveGate Host Name", "description": null},
              "endpointId": "endpoint-id", "endpointName": "endpoint-name"
            }
            """,
            harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-C1-33")]
    public async Task CreateInstanceUsesDefaults()
    {
        using var harness = new EnvironmentTestHarness().Respond("""{"id": "cfg-1", "name": "demo"}""", HttpStatusCode.Created);

        var created = await harness.Config.Extensions.CreateInstanceAsync(ExtensionConfigurationDto.Create("custom.remote.python.demo"), Ct);

        Assert.Equal("cfg-1", created.Id);
        Assert.Equal(HttpMethod.Post, harness.Request.Method);
        Assert.Equal("/api/config/v1/extensions/custom.remote.python.demo/instances", harness.Request.Path);
        Assert.Equal(
            """{"extensionId":"custom.remote.python.demo","enabled":true,"useGlobal":true,"activeGate":{}}""",
            harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-C1-34")]
    public async Task ValidateInstance()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);

        await harness.Config.Extensions.ValidateInstanceAsync(ExtensionConfigurationDto.Create("custom.remote.python.demo"), Ct);

        Assert.Equal(HttpMethod.Post, harness.Request.Method);
        Assert.Equal("/api/config/v1/extensions/custom.remote.python.demo/instances/validator", harness.Request.Path);
    }

    [Fact]
    [Trait("Matrix", "T-C1-36")]
    public async Task DeleteInstance()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);

        await harness.Config.Extensions.DeleteInstanceAsync(Salesforce, "5649014104314746667", Ct);

        Assert.Equal(HttpMethod.Delete, harness.Request.Method);
        Assert.Equal($"/api/config/v1/extensions/{Salesforce}/instances/5649014104314746667", harness.Request.Path);
    }

    [Fact]
    [Trait("Matrix", "T-C1-31")]
    public async Task ListInstancesReadsConfigurationsList()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond("""{"configurationsList": [{"id": "1", "name": "one"}], "nextPageKey": "k"}""")
            .Respond("""{"configurationsList": [{"id": "2", "name": "two"}]}""");

        var instances = await harness.Config.Extensions.ListInstancesAsync(Salesforce, pageSize: 50, Ct).ToListAsync(Ct);

        Assert.Equal(["1", "2"], instances.Select(i => i.Id));
        Assert.Equal($"/api/config/v1/extensions/{Salesforce}/instances", harness.Api.Requests[0].Path);
        Assert.Equal(["50"], harness.Api.Requests[0].QueryValues("pageSize"));
        Assert.Equal(["k"], harness.Api.Requests[1].QueryValues("nextPageKey"));
    }

    [Fact]
    [Trait("Matrix", "T-C1-38")]
    public async Task UpdateGlobalConfiguration()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);
        var config = Parse<GlobalExtensionConfiguration>("""
            {"enabled": true, "extensionId": "custom.remote.python.demo", "infraOnlyEnabled": false, "properties": {"serverIp": "127.0.0.1"}, "extra": 1}
            """);

        await harness.Config.Extensions.UpdateGlobalConfigurationAsync(config, Ct);

        Assert.Equal(HttpMethod.Put, harness.Request.Method);
        Assert.Equal("/api/config/v1/extensions/custom.remote.python.demo/global", harness.Request.Path);
        JsonAssert.Equivalent(
            """{"enabled": true, "extensionId": "custom.remote.python.demo", "infraOnlyEnabled": false, "properties": {"serverIp": "127.0.0.1"}}""",
            harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-C1-41")]
    public async Task ListActiveGateExtensionModules()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, "/api/config/v1/extensions/activeGateExtensionModules", "GET_api_config_v1_extensions_activeGateExtensionModules.json");

        var first = await harness.Config.Extensions.ListActiveGateExtensionModulesAsync(Ct).FirstAsync(Ct);

        Assert.Equal("-7885258652650793909", first.Id);
        Assert.Equal("arch-david", first.Name);
    }

    [Fact]
    [Trait("Matrix", "T-C1-29")]
    public async Task UploadSendsMultipartFile()
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.zip");
        await File.WriteAllBytesAsync(path, [0x50, 0x4B, 0x03, 0x04], Ct);
        try
        {
            using var harness = new EnvironmentTestHarness().Respond("""{"id": "custom.python.demo", "name": "Demo"}""", HttpStatusCode.Created);

            var uploaded = await harness.Config.Extensions.UploadAsync(path, Ct);

            Assert.Equal("custom.python.demo", uploaded.Id);
            Assert.Equal(HttpMethod.Post, harness.Request.Method);
            Assert.Equal("/api/config/v1/extensions", harness.Request.Path);
            Assert.StartsWith("multipart/form-data", harness.Request.ContentType, StringComparison.Ordinal);
            var body = Encoding.Latin1.GetString(harness.Request.Body!);
            Assert.Contains("name=file", body, StringComparison.Ordinal);
            Assert.Contains($"filename={Path.GetFileName(path)}", body, StringComparison.Ordinal);
            Assert.Contains("Content-Type: application/zip", body, StringComparison.Ordinal);
            Assert.Contains("PK\u0003\u0004", body, StringComparison.Ordinal);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    [Trait("Matrix", "T-C1-30")]
    public async Task ValidateUploadFromStream()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);
        using var stream = new MemoryStream([1, 2, 3]);

        await harness.Config.Extensions.ValidateUploadAsync(stream, "demo.zip", Ct);

        Assert.Equal("/api/config/v1/extensions/validator", harness.Request.Path);
        Assert.Contains("filename=demo.zip", Encoding.Latin1.GetString(harness.Request.Body!), StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Matrix", "T-C1-39")]
    public async Task GetBinaryReturnsBytes()
    {
        using var harness = new EnvironmentTestHarness();
        harness.Api.Enqueue(() => new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([9, 8, 7]) });

        var bytes = await harness.Config.Extensions.GetBinaryAsync(Citrix, Ct);

        Assert.Equal([9, 8, 7], bytes);
        Assert.Equal($"/api/config/v1/extensions/{Citrix}/binary", harness.Request.Path);
    }

    [Fact]
    [Trait("Matrix", "T-C1-42")]
    public async Task Delete()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);

        await harness.Config.Extensions.DeleteAsync(Citrix, Ct);

        Assert.Equal(HttpMethod.Delete, harness.Request.Method);
        Assert.Equal($"/api/config/v1/extensions/{Citrix}", harness.Request.Path);
    }
}
