using Dynatrace.Api.Client.Configuration.V1;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;
using static Dynatrace.Api.Client.Tests.Infrastructure.EnvironmentTestHarness;

namespace Dynatrace.Api.Client.Tests.Configuration.V1;

/// <summary>Configuration API v1 scaffold: exposure, credentials, paging and shared models (CFG-01).</summary>
public sealed class ConfigurationClientTests
{
    [Fact]
    [Trait("Difference", "I-02")]
    public void SubClientsAreExposed()
    {
        using var harness = new EnvironmentTestHarness();
        var config = harness.Config;

        Assert.Same(config, harness.Client.ConfigurationV1);
        Assert.NotNull(config.AlertingProfiles);
        Assert.NotNull(config.ProcessGroupAnomalyDetection);
        Assert.NotNull(config.MetricEvents);
        Assert.NotNull(config.AutoTags);
        Assert.NotNull(config.ManagementZones);
        Assert.NotNull(config.Dashboards);
        Assert.NotNull(config.Extensions);
        Assert.NotNull(config.GeographicRegions);
        Assert.NotNull(config.Notifications);
        Assert.NotNull(config.MaintenanceWindows);
        Assert.NotNull(config.OneAgent);
        Assert.NotNull(config.Plugins);
    }

    [Fact]
    public void OAuthClientsCannotUseConfigurationV1()
    {
        using var api = new RecordingHandler();
        using var sso = new RecordingHandler();
        using var client = ClientFactory.OAuthEnvironment(api, sso);

        var exception = Assert.Throws<InvalidOperationException>(() => client.ConfigurationV1);

        Assert.Contains("'ConfigurationV1' is not available with OAuth credentials", exception.Message, StringComparison.Ordinal);
        Assert.Empty(api.Requests);
    }

    [Fact]
    public void DisposedClientRejectsConfigurationV1()
    {
        var harness = new EnvironmentTestHarness();
        harness.Dispose();

        Assert.Throws<ObjectDisposedException>(() => harness.Client.ConfigurationV1);
    }

    [Fact]
    public async Task ListFollowsNextPageKeyAndSendsFiltersOnlyOnTheFirstPage()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond("""{"values": [{"id": "a", "name": "A"}], "nextPageKey": "cursor-2", "totalCount": 2, "pageSize": 1}""")
            .Respond("""{"values": [{"id": "b", "name": "B"}]}""");

        var tags = await harness.Config.AutoTags.ListAsync(pageSize: 1, Ct).ToListAsync(Ct);

        Assert.Equal(["a", "b"], tags.Select(tag => tag.Id));
        var requests = harness.Api.Requests;
        Assert.Equal(2, requests.Count);
        Assert.Equal("/api/config/v1/autoTags", requests[0].Path);
        Assert.Equal([new KeyValuePair<string, string>("pageSize", "1")], requests[0].Query);
        Assert.Equal([new KeyValuePair<string, string>("nextPageKey", "cursor-2")], requests[1].Query);
    }

    [Fact]
    [Trait("Matrix", "T-INF-19")]
    [Trait("Difference", "I-05, I-16")]
    public async Task GetPageReturnsItemsCursorAndCounts()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond("""{"values": [{"id": "a", "name": "A"}], "nextPageKey": "cursor-2", "totalCount": 7, "pageSize": 1, "extra": true}""");

        var page = await harness.Config.ManagementZones.GetPageAsync(pageSize: 1, cancellationToken: Ct);

        Assert.Equal("A", Assert.Single(page.Items).Name);
        Assert.Equal("cursor-2", page.NextPageKey);
        Assert.Equal(7, page.TotalCount);
        Assert.Equal(1, page.PageSize);
        Assert.True(page.AdditionalProperties!["extra"].GetBoolean());
        Assert.Equal("1", Assert.Single(harness.Request.QueryValues("pageSize")));
    }

    [Fact]
    public async Task GetPageWithCursorSendsOnlyTheCursor()
    {
        using var harness = new EnvironmentTestHarness().Respond("""{"values": []}""");

        var page = await harness.Config.ManagementZones.GetPageAsync(nextPageKey: "abc", cancellationToken: Ct);

        Assert.Empty(page.Items);
        Assert.Null(page.NextPageKey);
        Assert.Equal([new KeyValuePair<string, string>("nextPageKey", "abc")], harness.Request.Query);
    }

    [Fact]
    public async Task ListWithoutListKeyYieldsNothing()
    {
        using var harness = new EnvironmentTestHarness().Respond("{}");

        Assert.Empty(await harness.Config.Notifications.ListAsync(Ct).ToListAsync(Ct));
    }

    [Fact]
    public async Task IdentifiersAreEscapedAsPathSegments()
    {
        using var harness = new EnvironmentTestHarness().Respond(System.Net.HttpStatusCode.NoContent);

        await harness.Config.ManagementZones.DeleteAsync("a/b c", Ct);

        Assert.Equal("/api/config/v1/managementZones/a%2Fb%20c", harness.Request.RequestUri.AbsolutePath);
    }

    [Fact]
    public async Task EmptyIdentifiersAreRejectedBeforeSending()
    {
        using var harness = new EnvironmentTestHarness();

        await Assert.ThrowsAnyAsync<ArgumentException>(() => harness.Config.AlertingProfiles.GetAsync(" ", Ct));
        await Assert.ThrowsAnyAsync<ArgumentException>(() => harness.Config.AlertingProfiles.UpdateAsync(new AlertingProfile(), Ct));
        Assert.Empty(harness.Api.Requests);
    }
}
