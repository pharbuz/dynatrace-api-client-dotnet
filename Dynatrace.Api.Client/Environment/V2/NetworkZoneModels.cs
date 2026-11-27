namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents a network zone.</summary>
public sealed class NetworkZone : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }

    /// <summary>Gets <c>alternativeZones</c>.</summary>
    public IReadOnlyList<string> AlternativeZones { get; set; } = [];

    /// <summary>Gets <c>numOfOneAgentsUsing</c>.</summary>
    public long? NumOfOneAgentsUsing { get; init; }

    /// <summary>Gets <c>numOfConfiguredOneAgents</c>.</summary>
    public long? NumOfConfiguredOneAgents { get; init; }

    /// <summary>Gets <c>numOfOneAgentsFromOtherZones</c>.</summary>
    public long? NumOfOneAgentsFromOtherZones { get; init; }

    /// <summary>Gets <c>numOfConfiguredActiveGates</c>.</summary>
    public long? NumOfConfiguredActiveGates { get; init; }
}

/// <summary>Represents network zone settings.</summary>
public sealed class NetworkZoneSettings : DynatraceModel
{
    /// <summary>Gets <c>networkZonesEnabled</c>.</summary>
    public bool? NetworkZonesEnabled { get; init; }
}

/// <summary>Represents network zone connection statistics.</summary>
public sealed class NetworkZoneConnectionStatistics : DynatraceModel
{
    /// <summary>Gets <c>hostsConfiguredButNotConnected</c>.</summary>
    public IReadOnlyList<string>? HostsConfiguredButNotConnected { get; init; }

    /// <summary>Gets <c>hostsConnectedAsAlternative</c>.</summary>
    public IReadOnlyList<string>? HostsConnectedAsAlternative { get; init; }

    /// <summary>Gets <c>hostsConnectedAsFailover</c>.</summary>
    public IReadOnlyList<string>? HostsConnectedAsFailover { get; init; }

    /// <summary>Gets <c>hostsConnectedAsFailoverWithoutActiveGates</c>.</summary>
    public IReadOnlyList<string> HostsConnectedAsFailoverWithoutActiveGates { get; set; } = [];
}
