namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents a monitored entity state.</summary>
public sealed class MonitoredEntityState : DynatraceModel
{
    /// <summary>Gets <c>entityId</c>.</summary>
    public string? EntityId { get; init; }

    /// <summary>Gets <c>params</c>.</summary>
    public IReadOnlyList<MonitoredEntityStateParam> Params { get; set; } = [];

    /// <summary>Gets <c>severity</c>.</summary>
    public string? Severity { get; init; }

    /// <summary>Gets <c>state</c>.</summary>
    public string? State { get; init; }
}

/// <summary>Represents a monitored entity state param.</summary>
public sealed class MonitoredEntityStateParam : DynatraceModel
{
    /// <summary>Gets <c>key</c>.</summary>
    public string? Key { get; init; }

    /// <summary>Gets <c>values</c>.</summary>
    public string? Values { get; init; }
}
