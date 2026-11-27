using System.Net;
using Dynatrace.Api.Client.Environment.V1;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;
using static Dynatrace.Api.Client.Tests.Infrastructure.EnvironmentTestHarness;

namespace Dynatrace.Api.Client.Tests.Environment.V1;

/// <summary>Custom device push and the retry on too-old data points (ENV1-02).</summary>
public sealed class CustomDeviceTests
{
    private static readonly DateTimeOffset T0 = DateTimeOffset.FromUnixTimeMilliseconds(1_767_225_600_000); // 2026-01-01T00:00Z

    [Fact]
    [Trait("Matrix", "T-E1-02")]
    public async Task PushSendsTheBody()
    {
        using var harness = new EnvironmentTestHarness().Respond("""{"entityId": "CUSTOM_DEVICE-1"}""");
        var message = new CustomDevicePushMessage("my-device")
        {
            DisplayName = "My device",
            Group = "lab",
            IpAddresses = ["10.0.0.1"],
            ListenPorts = [8080],
            Technology = "Python",
            ConfigUrl = "http://device",
            Properties = new Dictionary<string, string> { ["owner"] = "me" },
            Tags = ["lab"],
            HostNames = ["device.local"],
        };
        message.AddAbsolute("custom:temp", 21.5, T0, new Dictionary<string, string> { ["sensor"] = "a" });

        await harness.V1.CustomDevices.PushAsync(message, cancellationToken: Ct);

        Assert.Equal(HttpMethod.Post, harness.Request.Method);
        Assert.Equal("/api/v1/entity/infrastructure/custom/my-device", harness.Request.Path);
        JsonAssert.Equivalent(
            """
            {
              "displayName": "My device", "group": "lab", "ipAddresses": ["10.0.0.1"], "listenPorts": [8080], "type": "Python",
              "configUrl": "http://device", "properties": {"owner": "me"}, "tags": ["lab"], "hostNames": ["device.local"],
              "series": [{"timeseriesId": "custom:temp", "dimensions": {"sensor": "a"}, "dataPoints": [[1767225600000, 21.5]]}]
            }
            """,
            harness.Request.BodyText);
    }

    [Fact]
    public async Task EmptySeriesIsLeftOut()
    {
        using var harness = new EnvironmentTestHarness().Respond("{}");

        await harness.V1.CustomDevices.PushAsync(new CustomDevicePushMessage("d"), cancellationToken: Ct);

        Assert.Equal("{}", harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-E1-03")]
    public void SeriesWithEqualIdAndDimensionsAreMerged()
    {
        var message = new CustomDevicePushMessage("d");

        message.AddAbsolute("m", 1, T0, new Dictionary<string, string> { ["a"] = "1" });
        message.AddAbsolute("m", 2, T0.AddMinutes(1), new Dictionary<string, string> { ["a"] = "1" });
        message.AddAbsolute("m", 3, T0, new Dictionary<string, string> { ["a"] = "2" });
        message.AddAbsolute("m", 4, T0);
        message.AddAbsolute("m", 5, T0.AddMinutes(1));
        message.AddAbsolute("other", 6, T0);

        Assert.Equal(4, message.Series.Count);
        Assert.Equal([1d, 2d], message.Series[0].DataPoints.Select(p => p.Value));
        Assert.Equal([3d], message.Series[1].DataPoints.Select(p => p.Value));
        Assert.Equal([4d, 5d], message.Series[2].DataPoints.Select(p => p.Value));
        Assert.Equal("other", message.Series[3].TimeseriesId);
    }

    [Fact]
    [Trait("Matrix", "T-E1-02")]
    public async Task CreationTimestampErrorDropsOlderPointsAndPushesAgain()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond(
                """{"error": {"code": 400, "message": "Invalid data points: configuration.Creation timestamp is: 1767225660000"}}""",
                HttpStatusCode.BadRequest)
            .Respond("{}");
        var message = Message(T0, T0.AddMinutes(1), T0.AddMinutes(2));

        await harness.V1.CustomDevices.PushAsync(message, onlyValidDataPoints: true, Ct);

        var requests = harness.Api.Requests;
        Assert.Equal(2, requests.Count);
        Assert.Contains("[1767225600000,", requests[0].BodyText, StringComparison.Ordinal);
        JsonAssert.Equivalent(
            """{"series": [{"timeseriesId": "m", "dataPoints": [[1767225660000, 2], [1767225720000, 3]]}]}""",
            requests[1].BodyText);
        Assert.Equal(2, message.Series[0].DataPoints.Count);
    }

    [Fact]
    [Trait("Matrix", "T-E1-02")]
    public async Task TooFarInThePastErrorKeepsTheLast59Minutes()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond("""{"error": {"code": 400, "message": "Data point timestamp is too far in the past"}}""", HttpStatusCode.BadRequest)
            .Respond("{}");
        var now = new ManualTimeProvider().GetUtcNow();
        var message = Message(now.AddMinutes(-120), now.AddMinutes(-59), now.AddMinutes(-10));

        await harness.V1.CustomDevices.PushAsync(message, onlyValidDataPoints: true, Ct);

        Assert.Equal([2d, 3d], message.Series[0].DataPoints.Select(p => p.Value));
        Assert.Equal(2, harness.Api.Requests.Count);
    }

    [Fact]
    public async Task WithoutOnlyValidDataPointsTheErrorPropagates()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond("""{"error": {"code": 400, "message": "Data point timestamp is too far in the past"}}""", HttpStatusCode.BadRequest);

        var exception = await Assert.ThrowsAsync<DynatraceApiException>(
            () => harness.V1.CustomDevices.PushAsync(Message(T0), cancellationToken: Ct));

        Assert.Equal(HttpStatusCode.BadRequest, exception.StatusCode);
        Assert.Single(harness.Api.Requests);
    }

    [Fact]
    public async Task OtherErrorsAndASecondFailurePropagate()
    {
        using var other = new EnvironmentTestHarness().Respond("""{"error": {"code": 400, "message": "bad"}}""", HttpStatusCode.BadRequest);
        await Assert.ThrowsAsync<DynatraceApiException>(() => other.V1.CustomDevices.PushAsync(Message(T0), true, Ct));
        Assert.Single(other.Api.Requests);

        using var twice = new EnvironmentTestHarness()
            .Respond("""{"error": {"message": "Data point timestamp is too far in the past"}}""", HttpStatusCode.BadRequest)
            .Respond("""{"error": {"message": "Data point timestamp is too far in the past"}}""", HttpStatusCode.BadRequest);
        await Assert.ThrowsAsync<DynatraceApiException>(() => twice.V1.CustomDevices.PushAsync(Message(T0), true, Ct));
        Assert.Equal(2, twice.Api.Requests.Count);
    }

    private static CustomDevicePushMessage Message(params DateTimeOffset[] times)
    {
        var message = new CustomDevicePushMessage("d");
        for (var i = 0; i < times.Length; i++)
        {
            message.AddAbsolute("m", i + 1, times[i]);
        }

        return message;
    }
}
