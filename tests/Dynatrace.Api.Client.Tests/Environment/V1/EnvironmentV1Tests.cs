using System.Net;
using Dynatrace.Api.Client.Environment.V1;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;
using static Dynatrace.Api.Client.Tests.Infrastructure.EnvironmentTestHarness;

namespace Dynatrace.Api.Client.Tests.Environment.V1;

/// <summary>Environment API v1 scaffold, cluster time, events and timeseries (ENV1-01, ENV1-05, ENV1-10).</summary>
public sealed class EnvironmentV1Tests
{
    [Fact]
    public void SubClientsAreExposed()
    {
        using var harness = new EnvironmentTestHarness();
        var v1 = harness.V1;

        Assert.Same(v1, harness.Client.EnvironmentV1);
        Assert.NotNull(v1.ClusterTime);
        Assert.NotNull(v1.CustomDevices);
        Assert.NotNull(v1.Deployment);
        Assert.NotNull(v1.Events);
        Assert.NotNull(v1.OneAgents);
        Assert.NotNull(v1.SmartscapeHosts);
        Assert.NotNull(v1.SyntheticMonitors);
        Assert.NotNull(v1.ThirdPartySynthetic);
        Assert.NotNull(v1.Timeseries);
    }

    [Fact]
    public void OAuthClientsCannotUseEnvironmentV1()
    {
        using var api = new RecordingHandler();
        using var sso = new RecordingHandler();
        using var client = ClientFactory.OAuthEnvironment(api, sso);

        var exception = Assert.Throws<InvalidOperationException>(() => client.EnvironmentV1);

        Assert.Contains("'EnvironmentV1' is not available with OAuth credentials", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [Trait("Matrix", "T-E1-01")]
    [InlineData("1621240000000")]
    [InlineData("1621240000000.0")]
    [InlineData(" 1621240000000\n")]
    public async Task ClusterTimeParsesMilliseconds(string body)
    {
        using var harness = new EnvironmentTestHarness();
        harness.Api.Enqueue(() => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) });

        var time = await harness.V1.ClusterTime.GetTimeAsync(Ct);

        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1621240000000), time);
        Assert.Equal("/api/v1/time", harness.Request.Path);
        Assert.Equal("*/*", harness.Request.Header("Accept"));
    }

    [Fact]
    public async Task ClusterTimeRejectsANonNumber()
    {
        using var harness = new EnvironmentTestHarness();
        harness.Api.Enqueue(() => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("soon") });

        await Assert.ThrowsAsync<DynatraceProtocolException>(() => harness.V1.ClusterTime.GetTimeAsync(Ct));
    }

    [Fact]
    [Trait("Matrix", "T-E1-18")]
    public async Task CreateEventTruncatesTimesToSecondsAndAttachesTheEntity()
    {
        using var harness = new EnvironmentTestHarness().Respond("""{"storedEventIds": [1]}""");
        var creation = new EventCreation(EventTypeValues.CustomInfo, "HOST-1", "unit test")
        {
            Start = DateTimeOffset.FromUnixTimeMilliseconds(1_620_000_000_999),
            End = DateTimeOffset.FromUnixTimeMilliseconds(1_620_000_060_500),
            TimeoutMinutes = 15,
            Title = "Deploy",
            CustomProperties = new Dictionary<string, string> { ["version"] = "1.2" },
            AllowDavisMerge = false,
        };

        await harness.V1.Events.CreateEventAsync(creation, Ct);

        Assert.Equal(HttpMethod.Post, harness.Request.Method);
        Assert.Equal("/api/v1/events", harness.Request.Path);
        JsonAssert.Equivalent(
            """
            {
              "eventType": "CUSTOM_INFO", "start": 1620000000000, "end": 1620000060000, "timeoutMinutes": 15, "source": "unit test",
              "attachRules": {"entityIds": ["HOST-1"]}, "title": "Deploy", "customProperties": {"version": "1.2"}, "allowDavisMerge": false
            }
            """,
            harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-E1-18")]
    public async Task CreateEventConvenienceOverloadSendsTheRequiredMembers()
    {
        using var harness = new EnvironmentTestHarness().Respond("{}");

        await harness.V1.Events.CreateEventAsync(EventTypeValues.CustomAnnotation, "HOST-1", "src", Ct);

        Assert.Equal(
            """{"eventType":"CUSTOM_ANNOTATION","source":"src","attachRules":{"entityIds":["HOST-1"]}}""",
            harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-E1-26")]
    public async Task RegisterTimeseries()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.Created);

        await harness.V1.Timeseries.RegisterAsync(
            "custom:host.temperature",
            new TimeseriesRegistration
            {
                DisplayName = "Temperature",
                Unit = TimeseriesUnitValues.Count,
                Dimensions = ["sensor"],
                Technologies = ["Linux"],
            },
            Ct);

        Assert.Equal(HttpMethod.Put, harness.Request.Method);
        Assert.Equal("/api/v1/timeseries/custom:host.temperature", harness.Request.Path);
        JsonAssert.Equivalent(
            """{"displayName": "Temperature", "unit": "Count(count)", "dimensions": ["sensor"], "types": ["Linux"]}""",
            harness.Request.BodyText);
    }

    [Fact]
    public async Task RegisterTimeseriesRejectsUnknownUnits()
    {
        using var harness = new EnvironmentTestHarness();

        await Assert.ThrowsAsync<ArgumentException>(() => harness.V1.Timeseries.RegisterAsync(
            "custom:x", new TimeseriesRegistration { Unit = "Parsecs" }, Ct));
        Assert.Empty(harness.Api.Requests);
    }
}
