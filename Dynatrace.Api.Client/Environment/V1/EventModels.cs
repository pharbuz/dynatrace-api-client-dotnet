namespace Dynatrace.Api.Client.Environment.V1;

/// <summary>An event to push.</summary>
public sealed class EventCreation
{
    /// <summary>Initializes an event attached to one entity.</summary>
    /// <param name="eventType">The event type; see <see cref="EventTypeValues"/>.</param>
    /// <param name="entityId">The entity the event is attached to (<c>attachRules.entityIds</c>).</param>
    /// <param name="source">The event source.</param>
    public EventCreation(string eventType, string entityId, string source)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(eventType);
        ArgumentException.ThrowIfNullOrWhiteSpace(entityId);
        ArgumentNullException.ThrowIfNull(source);
        EventType = eventType;
        EntityId = entityId;
        Source = source;
    }

    /// <summary>Gets <c>eventType</c>.</summary>
    public string EventType { get; }

    /// <summary>Gets the entity the event is attached to.</summary>
    public string EntityId { get; }

    /// <summary>Gets <c>source</c>.</summary>
    public string Source { get; }

    /// <summary>Gets or sets <c>start</c>; sent truncated to whole seconds.</summary>
    public DateTimeOffset? Start { get; set; }

    /// <summary>Gets or sets <c>end</c>; sent truncated to whole seconds.</summary>
    public DateTimeOffset? End { get; set; }

    /// <summary>Gets or sets <c>timeoutMinutes</c>.</summary>
    public int? TimeoutMinutes { get; set; }

    /// <summary>Gets or sets <c>annotationType</c>.</summary>
    public string? AnnotationType { get; set; }

    /// <summary>Gets or sets <c>annotationDescription</c>.</summary>
    public string? AnnotationDescription { get; set; }

    /// <summary>Gets or sets <c>description</c>.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets <c>title</c>.</summary>
    public string? Title { get; set; }

    /// <summary>Gets or sets <c>customProperties</c>.</summary>
    public IReadOnlyDictionary<string, string>? CustomProperties { get; set; }

    /// <summary>Gets or sets <c>allowDavisMerge</c>.</summary>
    public bool? AllowDavisMerge { get; set; }
}

/// <summary>The Environment API v1 event types.</summary>
public static class EventTypeValues
{
    /// <summary><c>AVAILABILITY_EVENT</c>.</summary>
    public const string AvailabilityEvent = "AVAILABILITY_EVENT";

    /// <summary><c>CUSTOM_ALERT</c>.</summary>
    public const string CustomAlert = "CUSTOM_ALERT";

    /// <summary><c>CUSTOM_ANNOTATION</c>.</summary>
    public const string CustomAnnotation = "CUSTOM_ANNOTATION";

    /// <summary><c>CUSTOM_CONFIGURATION</c>.</summary>
    public const string CustomConfiguration = "CUSTOM_CONFIGURATION";

    /// <summary><c>CUSTOM_DEPLOYMENT</c>.</summary>
    public const string CustomDeployment = "CUSTOM_DEPLOYMENT";

    /// <summary><c>CUSTOM_INFO</c>.</summary>
    public const string CustomInfo = "CUSTOM_INFO";

    /// <summary><c>ERROR_EVENT</c>.</summary>
    public const string ErrorEvent = "ERROR_EVENT";

    /// <summary><c>MARKED_FOR_TERMINATION</c>.</summary>
    public const string MarkedForTermination = "MARKED_FOR_TERMINATION";

    /// <summary><c>PERFORMANCE_EVENT</c>.</summary>
    public const string PerformanceEvent = "PERFORMANCE_EVENT";

    /// <summary><c>RESOURCE_CONTENTION</c>.</summary>
    public const string ResourceContention = "RESOURCE_CONTENTION";
}
