using System.Text.Json.Nodes;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Environment.V1;

/// <summary>Third-party synthetic tests and events.</summary>
public sealed class ThirdPartySyntheticClient
{
    private readonly DynatraceTransport _transport;

    internal ThirdPartySyntheticClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>
    /// Reports one run of a third-party test at one location (<c>POST /api/v1/synthetic/ext/tests</c>).
    /// </summary>
    /// <param name="report">The run.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when Dynatrace has accepted the report.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task ReportSimpleTestAsync(ThirdPartySyntheticTestReport report, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(report);
        return _transport.SendAsync(
            new DynatraceRequest(HttpMethod.Post, "api/v1/synthetic/ext/tests", "EnvironmentV1.ThirdPartySynthetic.ReportTest")
            {
                Content = ModelBody.Content(TestBody(report)),
            },
            cancellationToken);
    }

    /// <summary>
    /// Reports an event of a third-party test (<c>POST /api/v1/synthetic/ext/events</c>): an open event when <paramref name="state"/> is <c>open</c>, otherwise
    /// a resolved event. The event identifier is <c>{testId}_event</c>.
    /// </summary>
    /// <param name="testId">The test identifier.</param>
    /// <param name="name">The event name (open events).</param>
    /// <param name="locationId">The location (open events).</param>
    /// <param name="timestamp">The start (open) or end (resolved) time.</param>
    /// <param name="state"><c>open</c> opens the event; any other value resolves it.</param>
    /// <param name="eventType">The event type (open events); see <see cref="ThirdPartySyntheticEventTypeValues"/>.</param>
    /// <param name="reason">The reason (open events).</param>
    /// <param name="engineName">The synthetic engine name.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when Dynatrace has accepted the event.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task ReportSimpleTestEventAsync(
        string testId,
        string name,
        string locationId,
        DateTimeOffset timestamp,
        string state,
        string eventType,
        string reason,
        string engineName,
        CancellationToken cancellationToken = default)
    {
        var eventId = $"{testId}_event";
        var body = new JsonObject { ["syntheticEngineName"] = engineName };
        if (state == "open")
        {
            body["open"] = new JsonArray(new JsonObject()
                .Set("testId", testId)
                .Set("eventId", eventId)
                .Set("name", name)
                .Set("eventType", eventType)
                .Set("reason", reason)
                .Set("startTimestamp", JsonBody.Milliseconds(timestamp))
                .Set("locationIds", new JsonArray(JsonValue.Create(locationId))));
        }
        else
        {
            body["resolved"] = new JsonArray(new JsonObject()
                .Set("testId", testId)
                .Set("eventId", eventId)
                .Set("endTimestamp", JsonBody.Milliseconds(timestamp)));
        }

        return _transport.SendAsync(
            new DynatraceRequest(HttpMethod.Post, "api/v1/synthetic/ext/events", "EnvironmentV1.ThirdPartySynthetic.ReportEvent")
            {
                Content = ModelBody.Content(body),
            },
            cancellationToken);
    }

    /// <summary>The request body: one location, one monitor, one result with one location result.</summary>
    internal static JsonObject TestBody(ThirdPartySyntheticTestReport report)
    {
        var steps = report.DetailedSteps ?? [new SyntheticTestStep(1, report.StepTitle)];
        var stepResults = report.DetailedStepResults ?? [new SyntheticMonitorStepResult(1, report.Timestamp, report.ResponseTimeMillis)];
        var monitor = new JsonObject()
            .Set("id", report.TestId)
            .Set("title", report.TestTitle)
            .Set("editLink", report.EditLink)
            .Set("locations", new JsonArray(new JsonObject { ["id"] = report.LocationId }))
            .Set("steps", steps.Count == 0 ? null : JsonBody.Array(steps, step => new JsonObject().Set("id", step.Id).Set("title", step.Title)))
            .Set("scheduleIntervalInSeconds", report.ScheduleIntervalSeconds);
        var locationResult = new JsonObject()
            .Set("id", report.LocationId)
            .Set("startTimestamp", JsonBody.Milliseconds(report.Timestamp))
            .Set("success", report.Success)
            .Set("stepResults", stepResults.Count == 0 ? null : JsonBody.Array(stepResults, StepResult));
        var result = new JsonObject()
            .Set("id", report.TestId)
            .Set("totalStepCount", steps.Count)
            .Set("locationResults", new JsonArray(locationResult));
        return new JsonObject()
            .Set("syntheticEngineName", report.EngineName)
            .Set("syntheticEngineIconUrl", report.IconUrl)
            .Set("messageTimestamp", JsonBody.Milliseconds(report.Timestamp))
            .Set("locations", new JsonArray(new JsonObject { ["id"] = report.LocationId, ["name"] = report.LocationName }))
            .Set("tests", new JsonArray(monitor))
            .Set("testResults", new JsonArray(result));
    }

    private static JsonObject StepResult(SyntheticMonitorStepResult result)
        => new JsonObject()
            .Set("id", result.Id)
            .Set("startTimestamp", JsonBody.Milliseconds(result.StartTimestamp))
            .Set("responseTimeMillis", result.ResponseTimeMillis)
            .Set("error", result.Error is null ? null : new JsonObject { ["code"] = result.Error.Code, ["message"] = result.Error.Message });
}
