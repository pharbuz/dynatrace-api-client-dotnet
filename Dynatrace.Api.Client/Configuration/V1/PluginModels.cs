namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Represents a plugin state.</summary>
public sealed class PluginState : DynatraceModel
{
    /// <summary>Gets <c>pluginId</c>.</summary>
    public string? PluginId { get; init; }

    /// <summary>Gets <c>version</c>.</summary>
    public string? Version { get; init; }

    /// <summary>Gets <c>endpointId</c>.</summary>
    public string? EndpointId { get; init; }

    /// <summary>Gets <c>state</c>.</summary>
    public string? State { get; init; }

    /// <summary>Gets <c>stateDescription</c>.</summary>
    public string? StateDescription { get; init; }

    /// <summary>Gets <c>timestamp</c>.</summary>
    public string? Timestamp { get; init; }

    /// <summary>Gets <c>hostId</c>.</summary>
    public string? HostId { get; init; }

    /// <summary>Gets <c>processId</c>.</summary>
    public string? ProcessId { get; init; }
}
