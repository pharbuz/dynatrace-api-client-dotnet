using System.Net;
using Dynatrace.Api.Client.Environment.V1;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;
using static Dynatrace.Api.Client.Tests.Infrastructure.EnvironmentTestHarness;

namespace Dynatrace.Api.Client.Tests.Environment.V1;

/// <summary>
/// Third-party synthetic reports (ENV1-09). The golden bodies are written by hand:
/// <c>report_simple_thirdparty_synthetic_test</c> composes one location, one monitor (one default step) and one result
/// with one location result; <c>None</c> members are left out (D-08).
/// </summary>
public sealed class ThirdPartySyntheticTests
{
    private static readonly DateTimeOffset Timestamp = DateTimeOffset.FromUnixTimeMilliseconds(1_767_225_600_123);

    [Fact]
    [Trait("Matrix", "T-E1-23")]
    public async Task ReportSimpleTestComposesTheBody()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);

        await harness.V1.ThirdPartySynthetic.ReportSimpleTestAsync(Report(), Ct);

        Assert.Equal(HttpMethod.Post, harness.Request.Method);
        Assert.Equal("/api/v1/synthetic/ext/tests", harness.Request.Path);
        JsonAssert.Equivalent(
            """
            {
              "syntheticEngineName": "Engine", "messageTimestamp": 1767225600123,
              "locations": [{"id": "L1", "name": "Vienna"}],
              "tests": [{"id": "T1", "title": "Login", "locations": [{"id": "L1"}], "steps": [{"id": 1, "title": "Open"}], "scheduleIntervalInSeconds": 60}],
              "testResults": [{"id": "T1", "totalStepCount": 1, "locationResults": [{
                "id": "L1", "startTimestamp": 1767225600123, "success": true,
                "stepResults": [{"id": 1, "startTimestamp": 1767225600123, "responseTimeMillis": 250}]
              }]}]
            }
            """,
            harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-E1-24")]
    public async Task ReportSimpleTestWithDetailedStepsIconAndEditLink()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);
        var report = new ThirdPartySyntheticTestReport
        {
            EngineName = "Engine",
            Timestamp = Timestamp,
            LocationId = "L1",
            LocationName = "Vienna",
            TestId = "T1",
            TestTitle = "Login",
            ScheduleIntervalSeconds = 60,
            Success = false,
            ResponseTimeMillis = 250,
            IconUrl = "https://icon",
            EditLink = "https://edit",
            DetailedSteps = [new SyntheticTestStep(1, "Open"), new SyntheticTestStep(2, "Submit")],
            DetailedStepResults =
            [
                new SyntheticMonitorStepResult(1, Timestamp, 100),
                new SyntheticMonitorStepResult(2, Timestamp.AddSeconds(1), Error: new SyntheticMonitorError(500, "Server error")),
            ],
        };

        await harness.V1.ThirdPartySynthetic.ReportSimpleTestAsync(report, Ct);

        JsonAssert.Equivalent(
            """
            {
              "syntheticEngineName": "Engine", "syntheticEngineIconUrl": "https://icon", "messageTimestamp": 1767225600123,
              "locations": [{"id": "L1", "name": "Vienna"}],
              "tests": [{"id": "T1", "title": "Login", "editLink": "https://edit", "locations": [{"id": "L1"}],
                         "steps": [{"id": 1, "title": "Open"}, {"id": 2, "title": "Submit"}], "scheduleIntervalInSeconds": 60}],
              "testResults": [{"id": "T1", "totalStepCount": 2, "locationResults": [{
                "id": "L1", "startTimestamp": 1767225600123, "success": false,
                "stepResults": [
                  {"id": 1, "startTimestamp": 1767225600123, "responseTimeMillis": 100},
                  {"id": 2, "startTimestamp": 1767225601123, "error": {"code": 500, "message": "Server error"}}
                ]
              }]}]
            }
            """,
            harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-E1-25")]
    public async Task OpenEvent()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);

        await harness.V1.ThirdPartySynthetic.ReportSimpleTestEventAsync(
            "T1", "Login down", "L1", Timestamp, "open", ThirdPartySyntheticEventTypeValues.Outage, "timeout", "Engine", Ct);

        Assert.Equal("/api/v1/synthetic/ext/events", harness.Request.Path);
        JsonAssert.Equivalent(
            """
            {"syntheticEngineName": "Engine", "open": [{
              "testId": "T1", "eventId": "T1_event", "name": "Login down", "eventType": "testOutage", "reason": "timeout",
              "startTimestamp": 1767225600123, "locationIds": ["L1"]
            }]}
            """,
            harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-E1-25")]
    public async Task AnyOtherStateResolvesTheEvent()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);

        await harness.V1.ThirdPartySynthetic.ReportSimpleTestEventAsync(
            "T1", "Login down", "L1", Timestamp, "closed", ThirdPartySyntheticEventTypeValues.Outage, "timeout", "Engine", Ct);

        JsonAssert.Equivalent(
            """{"syntheticEngineName": "Engine", "resolved": [{"testId": "T1", "eventId": "T1_event", "endTimestamp": 1767225600123}]}""",
            harness.Request.BodyText);
    }

    private static ThirdPartySyntheticTestReport Report() => new()
    {
        EngineName = "Engine",
        Timestamp = Timestamp,
        LocationId = "L1",
        LocationName = "Vienna",
        TestId = "T1",
        TestTitle = "Login",
        ScheduleIntervalSeconds = 60,
        Success = true,
        ResponseTimeMillis = 250,
        StepTitle = "Open",
    };
}
