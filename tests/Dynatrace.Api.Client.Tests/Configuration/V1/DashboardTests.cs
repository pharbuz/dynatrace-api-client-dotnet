using System.Net;
using System.Text.Json;
using Dynatrace.Api.Client.Configuration.V1;
using Dynatrace.Api.Client.Internal.Serialization;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;
using static Dynatrace.Api.Client.Tests.Infrastructure.EnvironmentTestHarness;

namespace Dynatrace.Api.Client.Tests.Configuration.V1;

/// <summary>Dashboards, their tiles and dashboard operations (CFG-05).</summary>
public sealed class DashboardTests
{
    private const string Bounds = """ "bounds": {"top": 0, "left": 0, "width": 304, "height": 152} """;

    public static TheoryData<string, Type> TileTypes { get; } = new()
    {
        { "DATA_EXPLORER", typeof(DataExplorerTile) },
        { "CUSTOM_CHARTING", typeof(CustomChartingTile) },
        { "DTAQL", typeof(UserSessionQueryTile) },
        { "MARKDOWN", typeof(MarkdownTile) },
        { "IMAGE", typeof(ImageTile) },
        { "SYNTHETIC_SINGLE_WEBCHECK", typeof(SyntheticSingleWebcheckTile) },
        { "SCALABLE_LIST", typeof(ScalableListTile) },
        { "OPEN_PROBLEMS", typeof(ProblemTile) },
        { "HOSTS", typeof(FilterableEntityTile) },
        { "APPLICATIONS", typeof(FilterableEntityTile) },
        { "SERVICES", typeof(FilterableEntityTile) },
        { "DATABASES_OVERVIEW", typeof(FilterableEntityTile) },
        { "SYNTHETIC_TESTS", typeof(FilterableEntityTile) },
        { "APPLICATION_WORLDMAP", typeof(AssignedEntitiesWithMetricTile) },
        { "RESOURCES", typeof(AssignedEntitiesWithMetricTile) },
        { "THIRD_PARTY_MOST_ACTIVE", typeof(AssignedEntitiesWithMetricTile) },
        { "UEM_CONVERSIONS_PER_GOAL", typeof(AssignedEntitiesWithMetricTile) },
        { "HOST", typeof(AssignedEntitiesWithMetricTile) },
        { "PROCESS_GROUPS_ONE", typeof(AssignedEntitiesWithMetricTile) },
        { "SLO", typeof(AssignedEntitiesWithMetricTile) },
        { "APPLICATION", typeof(AssignedEntitiesTile) },
        { "VIRTUALIZATION", typeof(AssignedEntitiesTile) },
        { "AWS", typeof(AssignedEntitiesTile) },
        { "SERVICE_VERSATILE", typeof(AssignedEntitiesTile) },
        { "SESSION_METRICS", typeof(AssignedEntitiesTile) },
        { "USERS", typeof(AssignedEntitiesTile) },
        { "UEM_KEY_USER_ACTIONS", typeof(AssignedEntitiesTile) },
        { "BOUNCE_RATE", typeof(AssignedEntitiesTile) },
        { "UEM_CONVERSIONS_OVERALL", typeof(AssignedEntitiesTile) },
        { "UEM_JSERRORS_OVERALL", typeof(AssignedEntitiesTile) },
        { "MOBILE_APPLICATION", typeof(AssignedEntitiesTile) },
        { "SYNTHETIC_SINGLE_EXT_TEST", typeof(AssignedEntitiesTile) },
        { "SYNTHETIC_HTTP_MONITOR", typeof(AssignedEntitiesTile) },
        { "DATABASE", typeof(AssignedEntitiesTile) },
        { "CUSTOM_APPLICATION", typeof(AssignedEntitiesTile) },
        { "APPLICATION_METHOD", typeof(AssignedEntitiesTile) },
        { "LOG_ANALYTICS", typeof(AssignedEntitiesTile) },
        { "OPENSTACK", typeof(AssignedEntitiesTile) },
        { "OPENSTACK_PROJECT", typeof(AssignedEntitiesTile) },
        { "OPENSTACK_AV_ZONE", typeof(AssignedEntitiesTile) },
        { "DEVICE_APPLICATION_METHOD", typeof(AssignedEntitiesTile) },
        { "DEM_KEY_USER_ACTION", typeof(AssignedEntitiesTile) },
        { "SOMETHING_NEW", typeof(GenericTile) },
    };

    [Fact]
    public void DashboardMetadataParsesDynamicFilters()
    {
        var metadata = Parse<DashboardMetadata>("""
            {
              "name": "Example Dashboard", "owner": "Example Owner", "shared": true,
              "dashboardFilter": {"timeframe": "l_72_HOURS"},
              "dynamicFilters": {
                "filters": ["SERVICE_TYPE", "HOST_TAG_KEY:env"],
                "genericTagFilters": [{"displayName": "Environment", "entityTypes": ["HOST", "SERVICE"], "suggestionsFromEntityType": "HOST", "tagKey": "env"}]
              },
              "hasConsistentColors": true, "tags": ["team-a"], "preset": false, "tilesNameSize": "medium"
            }
            """);

        Assert.Equal("Example Dashboard", metadata.Name);
        Assert.Equal("Example Owner", metadata.Owner);
        Assert.True(metadata.Shared);
        Assert.Equal("l_72_HOURS", metadata.DashboardFilter!.Timeframe);
        Assert.Equal(["SERVICE_TYPE", "HOST_TAG_KEY:env"], metadata.DynamicFilters!.Filters);
        var generic = Assert.Single(metadata.DynamicFilters.GenericTagFilters);
        Assert.Equal("Environment", generic.DisplayName);
        Assert.Equal(["HOST", "SERVICE"], generic.EntityTypes);
        Assert.Equal("HOST", generic.SuggestionsFromEntityType);
        Assert.Equal("env", generic.TagKey);
        Assert.True(metadata.HasConsistentColors);
        Assert.Equal(["team-a"], metadata.Tags!);
        Assert.False(metadata.Preset);
        Assert.Equal("medium", metadata.TilesNameSize);
    }

    [Fact]
    [Trait("Matrix", "T-C1-26")]
    public void DashboardParsesTiles()
    {
        var dashboard = Parse<Dashboard>($$"""
            {
              "id": "dashboard-id",
              "dashboardMetadata": {"name": "Example Dashboard", "owner": "Example Owner"},
              "metadata": {"clusterVersion": "1.0.0", "configurationVersions": [1]},
              "tiles": [{"name": "Notes", "tileType": "MARKDOWN", {{Bounds}}, "markdown": "# Notes"}]
            }
            """);

        Assert.Equal("dashboard-id", dashboard.Id);
        Assert.Equal("Example Dashboard", dashboard.DashboardMetadata!.Name);
        Assert.Equal("1.0.0", dashboard.Metadata!.ClusterVersion);
        Assert.Equal("# Notes", Assert.IsType<MarkdownTile>(Assert.Single(dashboard.Tiles)).Markdown);
    }

    [Fact]
    public void DashboardStubParsesFields()
    {
        var stub = Parse<DashboardStub>("""
            {"created": 1776772474839, "id": "dashboard-id", "lastModified": 1776858899692, "lastViewed": 1776945274839,
             "name": "Home dashboard", "owner": "admin", "popularity": 5}
            """);

        Assert.Equal(1776772474839, stub.Created);
        Assert.Equal("dashboard-id", stub.Id);
        Assert.Equal(1776858899692, stub.LastModified);
        Assert.Equal(1776945274839, stub.LastViewed);
        Assert.Equal("Home dashboard", stub.Name);
        Assert.Equal("admin", stub.Owner);
        Assert.Equal(5, stub.Popularity);
    }

    [Fact]
    public void DashboardSharingParses()
    {
        var sharing = Parse<DashboardSharing>("""
            {
              "enabled": true, "id": "dashboard-id",
              "permissions": [{"permission": "VIEW", "type": "ALL"}, {"id": "group-id", "permission": "EDIT", "type": "GROUP"}],
              "preset": false,
              "publicAccess": {"managementZoneIds": ["default"], "urls": {"default": "https://example.com/dashboard"}}
            }
            """);

        Assert.True(sharing.Enabled);
        Assert.Equal("dashboard-id", sharing.Id);
        Assert.Equal(2, sharing.Permissions.Count);
        Assert.Equal("group-id", sharing.Permissions[1].Id);
        Assert.Equal(["default"], sharing.PublicAccess!.ManagementZoneIds);
        Assert.Equal("https://example.com/dashboard", sharing.PublicAccess.Urls!["default"]);
    }

    [Fact]
    public void TileBuildsBoundsAndFilter()
    {
        var tile = Parse<Tile>("""
            {
              "name": "Markdown", "tileType": "MARKDOWN", "configured": true,
              "bounds": {"top": 1, "left": 2, "width": 3, "height": 4},
              "tileFilter": {"timeframe": "now-2h", "managementZone": {"id": "123", "name": "Production", "description": "Production zone"}},
              "markdown": "# Status"
            }
            """);

        var markdown = Assert.IsType<MarkdownTile>(tile);
        Assert.Equal(TileTypeValues.Markdown, markdown.TileType);
        Assert.Equal((1L, 2L, 3L, 4L), (markdown.Bounds!.Top, markdown.Bounds.Left, markdown.Bounds.Width, markdown.Bounds.Height));
        Assert.Equal("now-2h", markdown.TileFilter!.Timeframe);
        Assert.Equal("123", markdown.TileFilter.ManagementZone!.Id);
        Assert.Equal("# Status", markdown.Markdown);
    }

    [Fact]
    public void TileBuildsDataExplorer()
    {
        var tile = Assert.IsType<DataExplorerTile>(Parse<Tile>($$$"""
            {
              "name": "Explorer", "tileType": "DATA_EXPLORER", {{{Bounds}}},
              "customName": "Latency", "metricExpressions": ["builtin:service.response.time"],
              "queries": [{"enabled": true, "filterBy": {"filterType": "NAME", "filter": "frontend"}, "id": "A",
                           "metric": "builtin:service.response.time", "spaceAggregation": "AVG", "splitBy": ["dt.entity.service"], "timeAggregation": "AVG"}],
              "queriesSettings": {"resolution": "Inf"},
              "visualConfig": {"rules": [{"matcher": "A", "properties": {"color": "BLUE"}}], "type": "GRAPH_CHART"}
            }
            """));

        Assert.Equal(TileTypeValues.DataExplorer, tile.TileType);
        Assert.Equal("Latency", tile.CustomName);
        Assert.Equal(["builtin:service.response.time"], tile.MetricExpressions!);
        Assert.Equal("A", tile.Queries![0].Id);
        Assert.Equal("NAME", tile.Queries[0].FilterBy!.FilterType);
        Assert.Equal("Inf", tile.QueriesSettings!.Resolution);
        Assert.Equal("GRAPH_CHART", tile.VisualConfig!.Type);
        Assert.Equal("BLUE", tile.VisualConfig.Rules![0].Properties!.Color);
    }

    [Fact]
    public void TileBuildsCustomCharting()
    {
        var tile = Assert.IsType<CustomChartingTile>(Parse<Tile>($$$"""
            {
              "name": "CPU", "tileType": "CUSTOM_CHARTING", {{{Bounds}}},
              "filterConfig": {
                "customName": "CPU", "defaultName": "Custom chart", "filtersPerEntityType": {}, "type": "MIXED",
                "chartConfig": {
                  "resultMetadata": {"builtin:host.cpu.usage": {"customColor": "#008cdb"}},
                  "series": [{"aggregation": "AVG", "dimensions": [{"id": "dt.entity.host", "values": ["HOST-1"]}],
                              "entityType": "HOST", "metric": "builtin:host.cpu.usage", "type": "LINE"}],
                  "type": "TIMESERIES"
                }
              }
            }
            """));

        var chart = tile.FilterConfig!.ChartConfig!;
        Assert.Equal("builtin:host.cpu.usage", chart.Series![0].Metric);
        Assert.Equal("#008cdb", chart.ResultMetadata!["builtin:host.cpu.usage"].CustomColor);
    }

    [Fact]
    public void TileBuildsUserSessionQuery()
    {
        var tile = Assert.IsType<UserSessionQueryTile>(Parse<Tile>($$$"""
            {"name": "Sessions", "tileType": "DTAQL", {{{Bounds}}}, "customName": "Sessions", "query": "SELECT * FROM usersession",
             "type": "TABLE", "visualizationConfig": {"hasAxisBucketing": true}}
            """));

        Assert.True(tile.VisualizationConfig!.HasAxisBucketing);
    }

    [Theory]
    [MemberData(nameof(TileTypes))]
    [Trait("Matrix", "T-C1-26")]
    public void TileTypeSelectsTheClassAndRoundTrips(string tileType, Type expected)
    {
        var json = $$$"""
            {"name": "T", "tileType": "{{{tileType}}}", "configured": true, {{{Bounds}}},
             "tileFilter": {"timeframe": "-2h"}, "assignedEntities": ["HOST-1"], "metric": "m", "unknownMember": {"kept": [1, 2]}}
            """;

        var tile = Parse<Tile>(json);

        Assert.IsType(expected, tile);
        Assert.Equal(tileType, tile.TileType);
        JsonAssert.Equivalent(json, JsonSerializer.Serialize(tile, ConfigurationV1JsonContext.Default.Tile));
    }

    [Fact]
    [Trait("Matrix", "T-C1-18")]
    public async Task ListSendsOwnerAndRepeatedTagsAndReadsDashboards()
    {
        using var harness = new EnvironmentTestHarness().Respond("""
            {"dashboards": [{"id": "d1", "name": "One", "owner": "admin"}, {"id": "d2", "name": "Two", "owner": "admin"}]}
            """);

        var dashboards = await harness.Config.Dashboards.ListAsync("admin", ["a", "b"], Ct).ToListAsync(Ct);

        Assert.Equal(["d1", "d2"], dashboards.Select(d => d.Id));
        Assert.Equal("/api/config/v1/dashboards", harness.Request.Path);
        Assert.Equal(["admin"], harness.Request.QueryValues("owner"));
        Assert.Equal(["a", "b"], harness.Request.QueryValues("tags"));
    }

    [Fact]
    public async Task ListWithoutFiltersSendsNoQuery()
    {
        using var harness = new EnvironmentTestHarness().Respond("""{"dashboards": []}""");

        Assert.Empty(await harness.Config.Dashboards.ListAsync(cancellationToken: Ct).ToListAsync(Ct));
        Assert.Empty(harness.Request.Query);
    }

    [Fact]
    [Trait("Matrix", "T-C1-19")]
    public async Task GetReadsTilesPolymorphically()
    {
        using var harness = new EnvironmentTestHarness().Respond($$"""
            {"id": "d1", "dashboardMetadata": {"name": "One", "owner": "admin"},
             "tiles": [{"name": "Notes", "tileType": "MARKDOWN", {{Bounds}}, "markdown": "x"}, {"name": "Hosts", "tileType": "HOSTS", {{Bounds}}, "chartVisible": true}]}
            """);

        var dashboard = await harness.Config.Dashboards.GetAsync("d1", Ct);

        Assert.Equal("/api/config/v1/dashboards/d1", harness.Request.Path);
        Assert.IsType<MarkdownTile>(dashboard.Tiles[0]);
        Assert.True(Assert.IsType<FilterableEntityTile>(dashboard.Tiles[1]).ChartVisible);
    }

    [Fact]
    [Trait("Matrix", "T-C1-20")]
    public async Task CreateSendsTheJsonUnchanged()
    {
        using var harness = new EnvironmentTestHarness().Respond("""{"id": "new", "name": "N"}""", HttpStatusCode.Created);
        using var body = JsonDocument.Parse("""{"dashboardMetadata": {"name": "N", "owner": "me"}, "tiles": [], "custom": null}""");

        var created = await harness.Config.Dashboards.CreateAsync(body.RootElement, Ct);

        Assert.Equal("new", created.Id);
        Assert.Equal(HttpMethod.Post, harness.Request.Method);
        Assert.Equal("""{"dashboardMetadata":{"name":"N","owner":"me"},"tiles":[],"custom":null}""", harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-C1-21")]
    public async Task UpdateFromModelWritesConcreteTiles()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);
        var dashboard = new Dashboard
        {
            Id = "d1",
            DashboardMetadata = new DashboardMetadata { Name = "One" },
            Tiles = [new MarkdownTile { Name = "Notes", TileType = TileTypeValues.Markdown, Markdown = "x" }],
        };

        var result = await harness.Config.Dashboards.UpdateAsync("d1", dashboard, Ct);

        Assert.Null(result);
        Assert.Equal(HttpMethod.Put, harness.Request.Method);
        Assert.Equal("/api/config/v1/dashboards/d1", harness.Request.Path);
        JsonAssert.Equivalent(
            """{"id": "d1", "dashboardMetadata": {"name": "One"}, "tiles": [{"name": "Notes", "tileType": "MARKDOWN", "markdown": "x"}]}""",
            harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-C1-22..24")]
    public async Task ShareSettingsGetUpdateAndValidate()
    {
        const string sharingJson = """
            {"enabled": true, "id": "d1", "permissions": [{"permission": "VIEW", "type": "ALL"}], "preset": false,
             "publicAccess": {"managementZoneIds": ["default"], "urls": {"default": "https://example.com/d1"}}}
            """;
        using var harness = new EnvironmentTestHarness()
            .Respond(sharingJson)
            .Respond(HttpStatusCode.NoContent)
            .Respond(HttpStatusCode.NoContent);

        var sharing = await harness.Config.Dashboards.GetShareSettingsAsync("d1", Ct);
        await harness.Config.Dashboards.UpdateShareSettingsAsync("d1", sharing, Ct);
        await harness.Config.Dashboards.ValidateShareSettingsAsync("d1", sharing, Ct);

        var requests = harness.Api.Requests;
        Assert.Equal(
            [
                (HttpMethod.Get, "/api/config/v1/dashboards/d1/shareSettings"),
                (HttpMethod.Put, "/api/config/v1/dashboards/d1/shareSettings"),
                (HttpMethod.Post, "/api/config/v1/dashboards/d1/shareSettings/validator"),
            ],
            requests.Select(r => (r.Method, r.Path)));
        JsonAssert.Equivalent(sharingJson, requests[1].BodyText);
        JsonAssert.Equivalent(sharingJson, requests[2].BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-C1-25")]
    public async Task Delete()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);

        await harness.Config.Dashboards.DeleteAsync("d1", Ct);

        Assert.Equal(HttpMethod.Delete, harness.Request.Method);
        Assert.Equal("/api/config/v1/dashboards/d1", harness.Request.Path);
    }
}
