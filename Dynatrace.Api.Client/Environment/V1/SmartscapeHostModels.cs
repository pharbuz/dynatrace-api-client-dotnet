using System.Text.Json;

namespace Dynatrace.Api.Client.Environment.V1;

/// <summary>Represents an agent version.</summary>
public sealed class AgentVersion : DynatraceModel
{
    /// <summary>Gets <c>major</c>.</summary>
    public long? Major { get; init; }

    /// <summary>Gets <c>minor</c>.</summary>
    public long? Minor { get; init; }

    /// <summary>Gets <c>revision</c>.</summary>
    public long? Revision { get; init; }

    /// <summary>Gets <c>timestamp</c>.</summary>
    public string? Timestamp { get; init; }

    /// <summary>Gets <c>sourceRevision</c>.</summary>
    public string? SourceRevision { get; init; }
}

/// <summary>Represents a Smartscape host.</summary>
public sealed class SmartscapeHost : DynatraceModel
{
    /// <summary>Gets <c>entityId</c>.</summary>
    public string? EntityId { get; init; }

    /// <summary>Gets <c>displayName</c>.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Gets <c>customizedName</c>.</summary>
    public string? CustomizedName { get; init; }

    /// <summary>Gets <c>discoveredName</c>.</summary>
    public string? DiscoveredName { get; init; }

    /// <summary>Gets <c>firstSeenTimestamp</c>.</summary>
    public long? FirstSeenTimestamp { get; init; }

    /// <summary>Gets <c>lastSeenTimestamp</c>.</summary>
    public long? LastSeenTimestamp { get; init; }

    /// <summary>Gets <c>tags</c>.</summary>
    public IReadOnlyList<TagInfo> Tags { get; set; } = [];

    /// <summary>Gets <c>osType</c>.</summary>
    public string? OsType { get; init; }

    /// <summary>Gets <c>consumedHostUnits</c>: a JSON string or number.</summary>
    public JsonElement? ConsumedHostUnits { get; init; }

    /// <summary>Gets <c>agentVersion</c>.</summary>
    public AgentVersion? AgentVersion { get; init; }

    /// <summary>Gets <c>monitoringMode</c>.</summary>
    public string? MonitoringMode { get; init; }

    /// <summary>Gets <c>networkZoneId</c>.</summary>
    public string? NetworkZoneId { get; init; }

    /// <summary>Gets <c>hostGroup</c>.</summary>
    public HostGroupReference? HostGroup { get; init; }

    /// <summary>Gets <c>osArchitecture</c>.</summary>
    public string? OsArchitecture { get; init; }

    /// <summary>Gets <c>cpuCores</c>.</summary>
    public long? CpuCores { get; init; }

    /// <summary>Gets <c>osVersion</c>.</summary>
    public string? OsVersion { get; init; }
}
