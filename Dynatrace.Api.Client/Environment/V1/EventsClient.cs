using System.Text.Json.Nodes;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Environment.V1;

/// <summary>Environment API v1 events.</summary>
public sealed class EventsClient
{
    private readonly DynatraceTransport _transport;

    internal EventsClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Pushes an event attached to one entity.</summary>
    /// <param name="eventType">The event type; see <see cref="EventTypeValues"/>.</param>
    /// <param name="entityId">The entity the event is attached to.</param>
    /// <param name="source">The event source.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when Dynatrace has accepted the event.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task CreateEventAsync(string eventType, string entityId, string source, CancellationToken cancellationToken = default)
        => CreateEventAsync(new EventCreation(eventType, entityId, source), cancellationToken);

    /// <summary>Pushes an event.</summary>
    /// <param name="creation">The event.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when Dynatrace has accepted the event.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task CreateEventAsync(EventCreation creation, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(creation);
        return _transport.SendAsync(
            new DynatraceRequest(HttpMethod.Post, "api/v1/events", "EnvironmentV1.Events.Create") { Content = ModelBody.Content(Body(creation)) },
            cancellationToken);
    }

    internal static JsonObject Body(EventCreation creation)
        => new JsonObject()
            .Set("eventType", creation.EventType)
            .Set("start", Seconds(creation.Start))
            .Set("end", Seconds(creation.End))
            .Set("timeoutMinutes", creation.TimeoutMinutes)
            .Set("source", creation.Source)
            .Set("annotationType", creation.AnnotationType)
            .Set("annotationDescription", creation.AnnotationDescription)
            .Set("attachRules", new JsonObject { ["entityIds"] = new JsonArray(JsonValue.Create(creation.EntityId)) })
            .Set("description", creation.Description)
            .Set("title", creation.Title)
            .Set("customProperties", JsonBody.Map(creation.CustomProperties))
            .Set("allowDavisMerge", creation.AllowDavisMerge);

    /// <summary>Whole seconds (B-09).</summary>
    private static long? Seconds(DateTimeOffset? instant) => instant?.ToUnixTimeSeconds() * 1000;
}
