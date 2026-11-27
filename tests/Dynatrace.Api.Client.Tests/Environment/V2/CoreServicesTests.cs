using System.Net;
using Dynatrace.Api.Client.Environment.V2;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;
using static Dynatrace.Api.Client.Tests.Infrastructure.EnvironmentTestHarness;

namespace Dynatrace.Api.Client.Tests.Environment.V2;

/// <summary>
/// Audit logs, credentials, custom tags, entities, events, management zones, monitoring state, network zones, API
/// tokens and tenant tokens (ENV2-06..09, 16..18, 25, 26).
/// </summary>
public sealed class CoreServicesTests
{
    private const string Host = "HOST-82F576674F19AC16";

    [Fact]
    [Trait("Matrix", "T-E2-27")]
    public async Task AuditLogsList()
    {
        using var harness = new EnvironmentTestHarness().Route(HttpMethod.Get, "/api/v2/auditlogs", "GET_api_v2_auditlogs_cc1c21092884f6e.json");

        var logs = await harness.V2.AuditLogs.ListAsync(cancellationToken: Ct).ToListAsync(Ct);

        Assert.Equal(6, logs.Count);
        AssertAuditLog(logs[0]);
    }

    [Fact]
    [Trait("Matrix", "T-E2-28")]
    public async Task AuditLogsGet()
    {
        using var harness = new EnvironmentTestHarness().Route(
            HttpMethod.Get, "/api/v2/auditlogs/162100314800090003", "GET_api_v2_auditlogs_162100314800090003.json");

        AssertAuditLog(await harness.V2.AuditLogs.GetAsync("162100314800090003", Ct));
    }

    [Fact]
    public void AuditLogEntryParsesSettingsFields()
    {
        var entry = ParseV2<AuditLogEntry>("""
            {"category": "CONFIG", "dt.settings.key": "builtin:example", "dt.settings.object_id": "object-id",
             "dt.settings.object_summary": "summary", "dt.settings.schema_id": "schema-id", "dt.settings.scope_id": "environment",
             "dt.settings.scope_name": "Environment", "environmentId": "env-id", "eventType": "REORDER", "logId": "197425568800060000",
             "patch": {"op": "replace", "path": "/value"}, "success": true, "timestamp": 1974255688445, "user": "test.user@company.com", "userType": "USER_NAME"}
            """);

        Assert.Equal(AuditLogEventTypeValues.Reorder, entry.EventType);
        JsonAssert.Equivalent("""{"op": "replace", "path": "/value"}""", entry.Patch!.Value.GetRawText());
        Assert.Equal("builtin:example", entry.DtSettingsKey);
        Assert.Equal("object-id", entry.DtSettingsObjectId);
        Assert.Equal("summary", entry.DtSettingsObjectSummary);
        Assert.Equal("schema-id", entry.DtSettingsSchemaId);
        Assert.Equal("environment", entry.DtSettingsScopeId);
        Assert.Equal("Environment", entry.DtSettingsScopeName);
    }

    [Fact]
    public async Task AuditLogsQuery()
    {
        using var harness = new EnvironmentTestHarness().Respond("""{"auditLogs": [], "totalCount": 0}""");

        await harness.V2.AuditLogs.ListAsync(sort: "timestamp", pageSize: 5000, cancellationToken: Ct).ToListAsync(Ct);

        Assert.Equal([new("sort", "timestamp"), new KeyValuePair<string, string>("pageSize", "5000")], harness.Request.Query);
    }

    [Fact]
    [Trait("Matrix", "T-E2-29..30")]
    public async Task CredentialsListAndGet()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, "/api/v2/credentials", "GET_api_v2_credentials_5ff15d91dcae2f9.json")
            .Route(HttpMethod.Get, "/api/v2/credentials/CREDENTIALS_VAULT-123", "GET_api_v2_credentials_CREDENTIALS_VAULT-123.json");

        Assert.Equal(2, (await harness.V2.CredentialVault.ListAsync(cancellationToken: Ct).ToListAsync(Ct)).Count);
        Assert.Equal("CREDENTIALS_VAULT-123", (await harness.V2.CredentialVault.GetAsync("CREDENTIALS_VAULT-123", Ct)).Id);
    }

    [Fact]
    [Trait("Matrix", "T-E2-31..33")]
    public async Task CredentialsWrites()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Post, "/api/v2/credentials", "POST_api_v2_credentials_d6a6f433eeff0dc.json")
            .Route(HttpMethod.Put, "/api/v2/credentials/CREDENTIALS_VAULT-123", "PUT_api_v2_credentials_CREDENTIALS_VAULT-123_cb9cb7fe737e1e6.json");
        harness.Api.Enqueue(() => Fixture.Status(HttpStatusCode.NoContent));

        var created = await harness.V2.CredentialVault.CreateAsync(
            new UserPasswordCredentials("New user-pass credentials", ["SYNTHETIC"], "john.doe@example.com", "test-pass"), Ct);
        var updated = await harness.V2.CredentialVault.UpdateAsync(
            "CREDENTIALS_VAULT-123", new UserPasswordCredentials("Updated user-pass credentials", ["SYNTHETIC"], "john.doe@example.com", "changed-pass"), Ct);
        await harness.V2.CredentialVault.DeleteAsync("CREDENTIALS_VAULT-123", Ct);

        Assert.Equal("CREDENTIALS_VAULT-CREATED", created.Id);
        Assert.Equal("CREDENTIALS_VAULT-UPDATED", updated!.Id);
        JsonAssert.Equivalent(
            """
            {"name": "New user-pass credentials", "scopes": ["SYNTHETIC"], "type": "USERNAME_PASSWORD", "ownerAccessOnly": false,
             "user": "john.doe@example.com", "password": "test-pass"}
            """,
            harness.Api.Requests[0].BodyText);
        Assert.Equal(HttpMethod.Delete, harness.Api.Requests[2].Method);
    }

    public static TheoryData<Credentials, string> CredentialBodies { get; } = new()
    {
        {
            new CertificateCredentials("c", null, "CERT", "pw", "PEM", scope: "SYNTHETIC") { Description = "d", AllowedEntities = [new CredentialAccessData { Id = "u", Type = "USER" }] },
            """{"name": "c", "scopes": ["SYNTHETIC"], "scope": "SYNTHETIC", "type": "CERTIFICATE", "description": "d", "ownerAccessOnly": false, "allowedEntities": [{"id": "u", "type": "USER"}], "certificate": "Q0VSVA==", "password": "cHc=", "certificateFormat": "PEM"}"""
        },
        {
            new CertificateCredentials("c", ["A"], "CERT", "pw", "PEM", encodeValues: false),
            """{"name": "c", "scopes": ["A"], "type": "CERTIFICATE", "ownerAccessOnly": false, "certificate": "CERT", "password": "pw", "certificateFormat": "PEM"}"""
        },
        {
            new PublicCertificateCredentials("p", ["A"], "CERT", "pw", "DER"),
            """{"name": "p", "scopes": ["A"], "type": "PUBLIC_CERTIFICATE", "ownerAccessOnly": false, "certificate": "Q0VSVA==", "password": "pw", "certificateFormat": "DER"}"""
        },
        {
            new TokenCredentials("t", ["A"], "secret") { OwnerAccessOnly = null, AllowContextlessRequests = true },
            """{"name": "t", "scopes": ["A"], "type": "TOKEN", "allowContextlessRequests": true, "token": "secret"}"""
        },
        {
            new SnmpV3Credentials("s", ["A"], "user", "AUTH_PRIV") { AuthenticationProtocol = "SHA", AuthenticationPassword = "ap" },
            """{"name": "s", "scopes": ["A"], "type": "SNMPV3", "ownerAccessOnly": false, "username": "user", "securityLevel": "AUTH_PRIV", "authenticationProtocol": "SHA", "authenticationPassword": "ap"}"""
        },
        {
            new AwsKeyBasedCredentials("k", ["A"], "AKIA", "secret", "AWS_DEFAULT"),
            """{"name": "k", "scopes": ["A"], "type": "AWS_MONITORING_KEY_BASED", "ownerAccessOnly": false, "accessKeyID": "AKIA", "secretKey": "secret", "awsPartition": "AWS_DEFAULT"}"""
        },
        {
            new AwsRoleBasedCredentials("r", null, "123", "role"),
            """{"name": "r", "scopes": [], "type": "AWS_MONITORING_ROLE_BASED", "ownerAccessOnly": false, "accountID": "123", "iamRole": "role"}"""
        },
    };

    [Theory]
    [Trait("Matrix", "T-E2-31")]
    [MemberData(nameof(CredentialBodies))]
    public async Task CredentialSubtypeBodies(Credentials credentials, string expected)
    {
        using var harness = new EnvironmentTestHarness().Respond("""{"id": "x"}""");

        await harness.V2.CredentialVault.CreateAsync(credentials, Ct);

        JsonAssert.Equivalent(expected, harness.Request.BodyText);
        Assert.DoesNotContain("secret", credentials.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Matrix", "T-E2-34")]
    public async Task CustomTagsList()
    {
        using var harness = new EnvironmentTestHarness().Route(HttpMethod.Get, "/api/v2/tags", "GET_api_v2_tags_3d3d3b0ff3c48c2.json");

        var tags = await harness.V2.CustomTags.ListAsync("bilalhosts", cancellationToken: Ct).ToListAsync(Ct);

        Assert.Equal(2, tags.Count);
        Assert.Equal(("mainApp", "mainApp", "CONTEXTLESS"), (tags[0].Key, tags[0].StringRepresentation, tags[0].Context));
        Assert.Equal(["bilalhosts"], harness.Request.QueryValues("entitySelector"));
    }

    [Theory]
    [Trait("Matrix", "T-E2-35")]
    [InlineData("test-tag-no-value", null, "POST_api_v2_tags_fe7d869df4dac8b.json", "test-tag-no-value")]
    [InlineData("test-tag-value", "tag-value", "POST_api_v2_tags_4f8375bfcb42058.json", "test-tag-value:tag-value")]
    public async Task CustomTagsAdd(string key, string? value, string fixture, string representation)
    {
        using var harness = new EnvironmentTestHarness().RespondFixture(fixture);

        var added = await harness.V2.CustomTags.AddAsync("entityId(CUSTOM_DEVICE-3B7788FE910B0F42)", [new AddEntityTag(key, value)], cancellationToken: Ct);

        var tag = added.AppliedTags[0];
        Assert.Equal(("CONTEXTLESS", key, value, representation), (tag.Context, tag.Key, tag.Value, tag.StringRepresentation));
        Assert.Equal(["entityId(CUSTOM_DEVICE-3B7788FE910B0F42)"], harness.Request.QueryValues("entitySelector"));
        JsonAssert.Equivalent(value is null ? $$"""{"tags": [{"key": "{{key}}"}]}""" : $$"""{"tags": [{"key": "{{key}}", "value": "{{value}}"}]}""", harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-E2-36")]
    public async Task CustomTagsDelete()
    {
        using var harness = new EnvironmentTestHarness().RespondFixture("DELETE_api_v2_tags_bfb7a4f8c7f839c.json");

        var deleted = await harness.V2.CustomTags.DeleteAsync("test-tag-value", "entityId(CUSTOM_DEVICE-3B7788FE910B0F42)", deleteAllWithKey: true, cancellationToken: Ct);

        Assert.Equal(1, deleted.MatchedEntitiesCount);
        Assert.Equal(
            ["key=test-tag-value", "entitySelector=entityId(CUSTOM_DEVICE-3B7788FE910B0F42)", "deleteAllWithKey=true"],
            harness.Request.Query.Select(p => $"{p.Key}={p.Value}"));
    }

    [Fact]
    [Trait("Matrix", "T-E2-94")]
    public async Task EntitiesList()
    {
        using var harness = new EnvironmentTestHarness().Route(HttpMethod.Get, "/api/v2/entities", "GET_api_v2_entities_64b5e3b6872892e.json");

        Assert.Single(await harness.V2.Entities.ListAsync("type(\"HOST\")", fields: "+tags", cancellationToken: Ct).ToListAsync(Ct));
    }

    [Fact]
    [Trait("Matrix", "T-E2-95")]
    public async Task EntitiesGet()
    {
        using var harness = new EnvironmentTestHarness().Route(HttpMethod.Get, $"/api/v2/entities/{Host}", $"GET_api_v2_entities_{Host}_eeb2d99e8563a18.json");

        var entity = await harness.V2.Entities.GetAsync(
            Host, DateTimeOffset.FromUnixTimeSeconds(1618585701), DateTimeOffset.FromUnixTimeSeconds(1621177701), "+properties", Ct);

        Assert.Equal(Host, entity.EntityId);
        Assert.Equal("arch-david", entity.DisplayName);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1620821456242), entity.FirstSeenTms);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1621177614119), entity.LastSeenTms);
        Assert.Equal("64", entity.Properties!["bitness"].GetString());
        Assert.Equal("citrix-prod", Assert.Single(entity.Tags).Key);
        Assert.Equal("MANAGEMENT-ZONE-8E2ED64F4F19AC15", Assert.Single(entity.ManagementZones).Id);
        Assert.Equal("linux", entity.Icon!.PrimaryIconType);
        Assert.Equal("DOCKER_CONTAINER_GROUP_INSTANCE-8E2ED6F4E2AFDD89", entity.FromRelationships!["isHostOfContainer"][0].Id);
        Assert.Equal("PROCESS_GROUP-3AD9FB79C914520C", entity.ToRelationships!["runsOn"][0].Id);
        Assert.Equal(["2021-04-16T15:08:21.000"], harness.Request.QueryValues("from"));
    }

    [Fact]
    [Trait("Matrix", "T-E2-99")]
    public async Task EntityTypes()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, "/api/v2/entityTypes", "GET_api_v2_entityTypes_e0d8c23ec365525.json")
            .Route(HttpMethod.Get, "/api/v2/entityTypes/DISK", "GET_api_v2_entityTypes_DISK.json");

        Assert.Equal(2, (await harness.V2.Entities.ListTypesAsync(3, Ct).ToListAsync(Ct)).Count);
        var type = await harness.V2.Entities.GetTypeAsync("DISK", Ct);

        Assert.Equal(("DISK", "Disk", "dt.entity.disk"), (type.Type, type.DisplayName, type.DimensionKey));
        Assert.False(type.EntityLimitExceeded);
        Assert.Equal(("awsNameTag", "String", "awsNameTag"), (type.Properties[0].Id, type.Properties[0].Type, type.Properties[0].DisplayName));
        Assert.Equal(("List", "List"), (type.Tags, type.ManagementZones));
        Assert.Equal("isDiskOf", type.FromRelationships[0].Id);
        Assert.Equal("isEbsVolumeOf", type.ToRelationships[0].Id);
    }

    [Fact]
    [Trait("Matrix", "T-E2-96")]
    public async Task CreateCustomDevice()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);
        var device = new CustomDeviceCreation
        {
            CustomDeviceId = "device-one",
            DisplayName = "Test Device",
            Group = "group-one",
            Type = "IoT Beacon",
            IpAddresses = ["10.20.0.0", "192.168.0.1"],
            ListenPorts = [80, 8080],
            FaviconUrl = "https://awesome-pics.img.com/icon",
            ConfigUrl = "http://www.dashboard.com/device-one",
            DnsNames = ["testdevice.testnet.net"],
            Properties = new Dictionary<string, string> { ["this"] = "that", ["lorem"] = "ipsum" },
            MessageType = MessageTypeValues.CustomDevice,
        };

        await harness.V2.Entities.CreateCustomDeviceAsync(device, uiBased: true, Ct);

        Assert.Equal("/api/v2/entities/custom", harness.Api.Requests[0].Path);
        Assert.Equal(["true"], harness.Api.Requests[0].QueryValues("uiBased"));
        JsonAssert.Equivalent(
            """
            {"customDeviceId": "device-one", "displayName": "Test Device", "group": "group-one", "ipAddresses": ["10.20.0.0", "192.168.0.1"],
             "listenPorts": [80, 8080], "type": "IoT Beacon", "faviconUrl": "https://awesome-pics.img.com/icon",
             "configUrl": "http://www.dashboard.com/device-one", "properties": {"this": "that", "lorem": "ipsum"},
             "dnsNames": ["testdevice.testnet.net"], "messageType": "CUSTOM_DEVICE"}
            """,
            harness.Api.Requests[0].BodyText);
    }

    [Fact]
    public async Task CreateCustomDeviceLeavesOutEmptyMembers()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);

        await harness.V2.Entities.CreateCustomDeviceAsync(new CustomDeviceCreation { CustomDeviceId = "d", DisplayName = "D", Group = "", DnsNames = [] }, cancellationToken: Ct);

        Assert.Equal("""{"customDeviceId":"d","displayName":"D"}""", harness.Request.BodyText);
        Assert.Empty(harness.Request.Query);
    }

    [Fact]
    [Trait("Matrix", "T-E2-97..98")]
    public async Task SecurityContext()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond("""{"entityIds": ["HOST-1"], "managementZoneIds": [7]}""")
            .Respond("""{"entityIds": ["HOST-2"], "managementZoneIds": []}""");

        var set = await harness.V2.Entities.SetSecurityContextAsync("type(\"HOST\")", ["Production"], new DynatraceTime("now-1h"), cancellationToken: Ct);
        var deleted = await harness.V2.Entities.DeleteSecurityContextAsync("type(\"HOST\")", cancellationToken: Ct);

        Assert.Equal(["HOST-1"], set.EntityIds);
        Assert.Equal([7L], set.ManagementZoneIds);
        Assert.Equal(["HOST-2"], deleted.EntityIds);
        var requests = harness.Api.Requests;
        Assert.Equal((HttpMethod.Post, "/api/v2/entities/securityContext"), (requests[0].Method, requests[0].Path));
        Assert.Equal("""{"securityContext":["Production"]}""", requests[0].BodyText);
        Assert.Equal([new("entitySelector", "type(\"HOST\")"), new KeyValuePair<string, string>("from", "now-1h")], requests[0].Query);
        Assert.Equal((HttpMethod.Delete, "/api/v2/entities/securityContext"), (requests[1].Method, requests[1].Path));
        Assert.Null(requests[1].Body);
    }

    [Fact]
    [Trait("Matrix", "T-E2-37..38")]
    public async Task EventsListAndGet()
    {
        const string id = "4578933396576863909_1631255744265";
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, "/api/v2/events", "GET_api_v2_events_92a68db488c79f5.json")
            .Route(HttpMethod.Get, $"/api/v2/events/{id}", $"GET_api_v2_events_{id}.json");

        var events = await harness.V2.Events.ListAsync(from: DateTimeOffset.FromUnixTimeSeconds(1599913748), to: new DynatraceTime("1631258989895"), pageSize: 100, cancellationToken: Ct)
            .ToListAsync(Ct);
        var single = await harness.V2.Events.GetAsync(id, Ct);

        Assert.Equal(3, events.Count);
        Assert.Equal(id, single.EventId);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1631255744265), single.StartTime);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1631255744265), single.EndTime);
        Assert.Equal(("CUSTOM_DEPLOYMENT", "Deployment"), (single.EventType, single.Title));
        Assert.Equal(("dt.event.group_label", "Deployment"), (single.Properties[0].Key, single.Properties[0].Value));
        Assert.Equal(EventStatusValues.Closed, single.Status);
        Assert.False(single.UnderMaintenance);
        Assert.False(single.SuppressAlert);
        Assert.False(single.SuppressProblem);
        Assert.False(single.FrequentEvent);
    }

    [Fact]
    public void OpenEventEndTimeIsNull()
    {
        Assert.Null(ParseV2<Event>("""{"eventId": "e", "eventType": "CUSTOM_INFO", "startTime": 1631255744265, "endTime": -1}""").EndTime);
    }

    [Fact]
    [Trait("Matrix", "T-E2-39..42")]
    public async Task EventPropertiesAndTypes()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, "/api/v2/eventProperties", "GET_api_v2_eventProperties.json")
            .Route(HttpMethod.Get, "/api/v2/eventProperties/dt.event.description", "GET_api_v2_eventProperties_dt_event_description.json")
            .Route(HttpMethod.Get, "/api/v2/eventTypes", "GET_api_v2_eventTypes_3540f77a223c618.json")
            .Route(HttpMethod.Get, "/api/v2/eventTypes/APPLICATION_OVERLOAD_PREVENTION", "GET_api_v2_eventTypes_APPLICATION_OVERLOAD_PREVENTION.json");
        var events = harness.V2.Events;

        var properties = await events.ListPropertiesAsync(cancellationToken: Ct).ToListAsync(Ct);
        var property = await events.GetPropertyAsync("dt.event.description", Ct);
        var types = await events.ListTypesAsync(cancellationToken: Ct).ToListAsync(Ct);
        var type = await events.GetTypeAsync("APPLICATION_OVERLOAD_PREVENTION", Ct);

        Assert.Equal(2, properties.Count);
        Assert.Equal("dt.event.description", properties[0].Key);
        Assert.Equal(("dt.event.description", "Custom description"), (property.Key, property.DisplayName));
        Assert.True(property.Filterable);
        Assert.True(property.Writable);
        Assert.Equal(5, types.Count);
        Assert.Equal(("APPLICATION_OVERLOAD_PREVENTION", "Application overload prevention"), (type.Type, type.DisplayName));
        Assert.Equal(EventSeverityValues.Info, type.SeverityLevel);
        Assert.Equal("Max user actions per minute exceeded", type.Description);
    }

    [Fact]
    [Trait("Matrix", "T-E2-43")]
    public async Task EventsIngest()
    {
        using var harness = new EnvironmentTestHarness().Route(HttpMethod.Post, "/api/v2/events/ingest", "POST_api_v2_events_ingest_3dfc47521cd78f3.json");

        var result = await harness.V2.Events.IngestAsync(
            new EventIngest("CUSTOM_ALERT", "Dt API Test")
            {
                Properties = new Dictionary<string, string> { ["test"] = "test" },
                EntitySelector = "type(HOST)",
                StartTime = DateTimeOffset.FromUnixTimeMilliseconds(1000),
                EndTime = new DynatraceTime("now"),
            },
            Ct);

        Assert.Equal("OK", result.GetProperty("eventIngestResults")[0].GetProperty("status").GetString());
        JsonAssert.Equivalent(
            """{"eventType": "CUSTOM_ALERT", "title": "Dt API Test", "startTime": 1000, "endTime": "now", "timeout": 15, "entitySelector": "type(HOST)", "properties": {"test": "test"}}""",
            harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-E2-89")]
    public async Task ManagementZonesGet()
    {
        using var harness = new EnvironmentTestHarness().Route(
            HttpMethod.Get, "/api/v2/settings/managementZones/MANAGEMENT-ZONE-SETTING-ID", "GET_api_v2_settings_managementZones_MANAGEMENT-ZONE-SETTING-ID.json");

        Assert.Equal("MANAGEMENT-ZONE-8E2ED64F4F19AC15", (await harness.V2.ManagementZones.GetAsync("MANAGEMENT-ZONE-SETTING-ID", Ct)).Id);
    }

    [Fact]
    [Trait("Matrix", "T-E2-100")]
    public async Task MonitoringStates()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond("""
                {"monitoringStates": [{"entityId": "PROCESS_GROUP_INSTANCE-123", "params": [{"key": "pids", "values": "111,222"}], "severity": "warning", "state": "restart_required"}],
                 "nextPageKey": "next-page", "pageSize": 1, "totalCount": 2}
                """)
            .Respond("""{"monitoringStates": [{"entityId": "PROCESS_GROUP_INSTANCE-456", "params": [], "severity": "ok", "state": "ok"}], "pageSize": 1, "totalCount": 2}""");

        var states = await harness.V2.MonitoringState.ListAsync(
            "type(\"PROCESS_GROUP_INSTANCE\")", new DynatraceTime("now-2h"), new DynatraceTime("now"), 1, Ct).ToListAsync(Ct);

        Assert.Equal(2, states.Count);
        Assert.Equal(("PROCESS_GROUP_INSTANCE-123", "warning", "restart_required"), (states[0].EntityId, states[0].Severity, states[0].State));
        Assert.Equal(("pids", "111,222"), (states[0].Params[0].Key, states[0].Params[0].Values));
        Assert.Equal(
            ["pageSize=1", "entitySelector=type(\"PROCESS_GROUP_INSTANCE\")", "from=now-2h", "to=now"],
            harness.Api.Requests[0].Query.Select(p => $"{p.Key}={p.Value}"));
        Assert.Equal([new KeyValuePair<string, string>("nextPageKey", "next-page")], harness.Api.Requests[1].Query);
    }

    [Fact]
    [Trait("Matrix", "T-E2-101")]
    public async Task NetworkZonesListAndGet()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, "/api/v2/networkZones", "GET_api_v2_networkZones.json")
            .Route(HttpMethod.Get, "/api/v2/networkZones/default", "GET_api_v2_networkZones_default.json");

        Assert.Equal(2, (await harness.V2.NetworkZones.ListAsync(Ct).ToListAsync(Ct)).Count);
        var zone = await harness.V2.NetworkZones.GetAsync("default", Ct);

        Assert.StartsWith("The default network zone.", zone.Description, StringComparison.Ordinal);
        Assert.Equal("default", zone.Id);
        Assert.Equal((0L, 141L, 141L, 0L), (zone.NumOfConfiguredActiveGates, zone.NumOfConfiguredOneAgents, zone.NumOfOneAgentsUsing, zone.NumOfOneAgentsFromOtherZones));
    }

    [Fact]
    [Trait("Matrix", "T-E2-102, T-E2-104")]
    public async Task NetworkZoneSettingsAndStatistics()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond("""{"networkZonesEnabled": true}""")
            .Respond("""
                {"hostsConfiguredButNotConnected": ["host-1"], "hostsConnectedAsAlternative": ["host-2"], "hostsConnectedAsFailover": ["host-3"],
                 "hostsConnectedAsFailoverWithoutActiveGates": ["host-4"]}
                """);

        var settings = await harness.V2.NetworkZones.GetGlobalConfigurationAsync(Ct);
        var statistics = await harness.V2.NetworkZones.GetHostStatisticsAsync("default", "all", Ct);

        Assert.True(settings.NetworkZonesEnabled);
        Assert.Equal(["host-1"], statistics.HostsConfiguredButNotConnected);
        Assert.Equal(["host-4"], statistics.HostsConnectedAsFailoverWithoutActiveGates);
        Assert.Equal("/api/v2/networkZoneSettings", harness.Api.Requests[0].Path);
        Assert.Equal("/api/v2/networkZones/default/hostConnectionStatistics", harness.Api.Requests[1].Path);
        Assert.Equal(["all"], harness.Api.Requests[1].QueryValues("filter"));
    }

    [Fact]
    [Trait("Matrix", "T-E2-103..104")]
    public async Task NetworkZoneWrites()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent).Respond(HttpStatusCode.NoContent).Respond(HttpStatusCode.NoContent);

        Assert.Null(await harness.V2.NetworkZones.UpdateAsync("zone", ["alt"], cancellationToken: Ct));
        await harness.V2.NetworkZones.DeleteAsync("zone", Ct);
        await harness.V2.NetworkZones.UpdateGlobalConfigurationAsync(false, Ct);

        Assert.Equal("""{"alternativeZones":["alt"]}""", harness.Api.Requests[0].BodyText);
        Assert.Equal(HttpMethod.Delete, harness.Api.Requests[1].Method);
        Assert.Equal("""{"networkZonesEnabled":false}""", harness.Api.Requests[2].BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-E2-136")]
    public async Task ApiTokensParseBothDateFormats()
    {
        using var harness = new EnvironmentTestHarness().Route(HttpMethod.Get, "/api/v2/apiTokens", "GET_api_v2_apiTokens_ca4f773d77d3bb7.json");

        var tokens = await harness.V2.ApiTokens.ListAsync(cancellationToken: Ct).ToListAsync(Ct);

        Assert.Equal(2, tokens.Count);
        Assert.All(tokens, token => Assert.NotNull(token.CreationDate));
    }

    [Fact]
    [Trait("Matrix", "T-E2-137..139")]
    public async Task ApiTokenWrites()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond("""{"id": "dt0c01.ABC", "token": "dt0c01.ABC.SECRET", "expirationDate": "2026-02-01T00:00:00.000Z"}""")
            .Respond(HttpStatusCode.NoContent)
            .Respond("""{"id": "dt0c01.ABC", "name": "n"}""")
            .Respond(HttpStatusCode.NoContent);
        var tokens = harness.V2.ApiTokens;

        var created = await tokens.CreateAsync("n", ["metrics.read"], personalAccessToken: false, expirationDate: new DateTimeOffset(2026, 2, 1, 0, 0, 0, TimeSpan.Zero), Ct);
        await tokens.UpdateAsync("dt0c01.ABC", new ApiTokenUpdate { Enabled = false }, Ct);
        var looked = await tokens.LookupAsync("dt0c01.ABC.SECRET", Ct);
        await tokens.DeleteAsync("dt0c01.ABC", Ct);

        Assert.Equal(new DateTimeOffset(2026, 2, 1, 0, 0, 0, TimeSpan.Zero), created.ExpirationDate);
        Assert.Equal("n", looked.Name);
        var requests = harness.Api.Requests;
        JsonAssert.Equivalent("""{"personalAccessToken": false, "expirationDate": "2026-02-01T00:00:00.000", "name": "n", "scopes": ["metrics.read"]}""", requests[0].BodyText);
        Assert.Equal("""{"enabled":false}""", requests[1].BodyText);
        Assert.Equal(("/api/v2/apiTokens/lookup", """{"token":"dt0c01.ABC.SECRET"}"""), (requests[2].Path, requests[2].BodyText));
        Assert.Equal((HttpMethod.Delete, "/api/v2/apiTokens/dt0c01.ABC"), (requests[3].Method, requests[3].Path));
    }

    [Theory]
    [Trait("Matrix", "T-E2-140")]
    [InlineData("start", "hRCnr6Yd3BFrtxaF", "prv0bYw93v8sU9b1")]
    [InlineData("cancel", "prv0bYw93v8sU9b1", null)]
    [InlineData("finish", "prv0bYw93v8sU9b1", null)]
    public async Task TenantTokenRotation(string action, string active, string? old)
    {
        using var harness = new EnvironmentTestHarness().Route(HttpMethod.Post, $"/api/v2/tenantTokenRotation/{action}", $"POST_api_v2_tenantTokenRotation_{action}.json");
        var tokens = harness.V2.TenantTokens;

        var config = action switch
        {
            "start" => await tokens.StartRotationAsync(Ct),
            "cancel" => await tokens.CancelRotationAsync(Ct),
            _ => await tokens.FinishRotationAsync(Ct),
        };

        Assert.Equal(active, config.Active!.Value);
        Assert.Equal(old, config.Old!.Value);
        Assert.Null(harness.Request.Body);
    }

    private static void AssertAuditLog(AuditLogEntry entry)
    {
        Assert.Equal("162100314800090003", entry.LogId);
        Assert.Equal(AuditLogEventTypeValues.Delete, entry.EventType);
        Assert.Equal("CONFIG", entry.Category);
        Assert.Equal("builtin:alerting.profile (tenant): d89472d3-f9f4-420d-9398-768bb3351e85: test", entry.EntityId);
        Assert.Equal("eaa50379", entry.EnvironmentId);
        Assert.Equal("Dynatrace support user #649982176", entry.User);
        Assert.Equal(UserTypeValues.UserName, entry.UserType);
        Assert.Equal("webui (xxx.xxx.xxx.xxx)", entry.UserOrigin);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1621003148800), entry.Timestamp);
        Assert.True(entry.Success);
    }
}
