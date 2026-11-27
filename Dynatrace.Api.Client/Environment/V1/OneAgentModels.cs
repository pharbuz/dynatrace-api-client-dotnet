using System.Text.Json;
using System.Text.Json.Serialization;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Environment.V1;

/// <summary>Represents a module instance.</summary>
public sealed class ModuleInstance : DynatraceModel
{
    /// <summary>Gets <c>active</c>.</summary>
    public bool? Active { get; init; }

    /// <summary>Gets <c>faultyVersion</c>.</summary>
    public bool? FaultyVersion { get; init; }

    /// <summary>Gets <c>instanceName</c>.</summary>
    public string? InstanceName { get; init; }

    /// <summary>Gets <c>moduleVersion</c>.</summary>
    public string? ModuleVersion { get; init; }
}

/// <summary>Represents a module info.</summary>
public sealed class ModuleInfo : DynatraceModel
{
    /// <summary>Gets <c>instances</c>.</summary>
    public IReadOnlyList<ModuleInstance> Instances { get; set; } = [];

    /// <summary>Gets <c>moduleType</c>.</summary>
    public string? ModuleType { get; init; }
}

/// <summary>Represents a plugin instance.</summary>
public sealed class PluginInstance : DynatraceModel
{
    /// <summary>Gets <c>pluginVersion</c>.</summary>
    public string? PluginVersion { get; init; }

    /// <summary>Gets <c>state</c>.</summary>
    public string? State { get; init; }
}

/// <summary>Represents a plugin info.</summary>
public sealed class PluginInfo : DynatraceModel
{
    /// <summary>Gets <c>instances</c>.</summary>
    public IReadOnlyList<PluginInstance> Instances { get; set; } = [];

    /// <summary>Gets <c>pluginName</c>.</summary>
    public string? PluginName { get; init; }
}

/// <summary>Represents a host agent info.</summary>
public sealed class HostAgentInfo : DynatraceModel
{
    /// <summary>Gets <c>hostInfo</c>.</summary>
    public HostInfo? HostInfo { get; init; }

    /// <summary>Gets <c>faultyVersion</c>.</summary>
    public bool? FaultyVersion { get; init; }

    /// <summary>Gets <c>active</c>.</summary>
    public bool? Active { get; init; }

    /// <summary>Gets <c>configuredMonitoringMode</c>.</summary>
    public string? ConfiguredMonitoringMode { get; init; }

    /// <summary>Gets <c>monitoringType</c>.</summary>
    public string? MonitoringType { get; init; }

    /// <summary>Gets <c>autoUpdateSetting</c>.</summary>
    public string? AutoUpdateSetting { get; init; }

    /// <summary>Gets <c>updateStatus</c>.</summary>
    public string? UpdateStatus { get; init; }

    /// <summary>Gets <c>availableVersions</c>.</summary>
    public IReadOnlyList<string> AvailableVersions { get; set; } = [];

    /// <summary>Gets <c>configuredMonitoringEnabled</c>.</summary>
    public bool? ConfiguredMonitoringEnabled { get; init; }

    /// <summary>Gets <c>availabilityState</c>.</summary>
    public string? AvailabilityState { get; init; }

    /// <summary>Gets <c>currentActiveGateId</c>.</summary>
    public long? CurrentActiveGateId { get; init; }

    /// <summary>Gets <c>currentActiveGateIds</c>.</summary>
    public IReadOnlyList<string> CurrentActiveGateIds { get; set; } = [];

    /// <summary>Gets <c>currentNetworkZoneId</c>.</summary>
    public string? CurrentNetworkZoneId { get; init; }

    /// <summary>Gets <c>detailedAvailabilityState</c>.</summary>
    public string? DetailedAvailabilityState { get; init; }

    /// <summary>Gets <c>modules</c>.</summary>
    public IReadOnlyList<ModuleInfo> Modules { get; set; } = [];

    /// <summary>Gets <c>plugins</c>.</summary>
    public IReadOnlyList<PluginInfo> Plugins { get; set; } = [];

    /// <summary>Gets <c>unlicensed</c>.</summary>
    public bool? Unlicensed { get; init; }
}

/// <summary>Represents a host info.</summary>
public sealed class HostInfo : DynatraceModel
{
    /// <summary>Gets <c>entityId</c>.</summary>
    public string? EntityId { get; init; }

    /// <summary>Gets <c>displayName</c>.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Gets <c>discoveredName</c>.</summary>
    public string? DiscoveredName { get; init; }

    /// <summary>Gets <c>consumedHostUnits</c>: a JSON string or number.</summary>
    public JsonElement? ConsumedHostUnits { get; init; }

    /// <summary>Gets <c>customizedName</c>.</summary>
    public string? CustomizedName { get; init; }

    /// <summary>Gets <c>firstSeenTimestamp</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? FirstSeenTimestamp { get; init; }

    /// <summary>Gets <c>lastSeenTimestamp</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? LastSeenTimestamp { get; init; }

    /// <summary>Gets <c>ipAddresses</c>.</summary>
    public IReadOnlyList<string> IpAddresses { get; set; } = [];

    /// <summary>Gets <c>cpuCores</c>.</summary>
    public long? CpuCores { get; init; }

    /// <summary>Gets <c>logicalCpuCores</c>.</summary>
    public long? LogicalCpuCores { get; init; }

    /// <summary>Gets <c>bitness</c>.</summary>
    public string? Bitness { get; init; }

    /// <summary>Gets <c>cloudType</c>.</summary>
    public string? CloudType { get; init; }

    /// <summary>Gets <c>monitoringMode</c>.</summary>
    public string? MonitoringMode { get; init; }

    /// <summary>Gets <c>networkZoneId</c>.</summary>
    public string? NetworkZoneId { get; init; }

    /// <summary>Gets <c>osVersion</c>.</summary>
    public string? OsVersion { get; init; }

    /// <summary>Gets <c>hostGroup</c>.</summary>
    public HostGroupReference? HostGroup { get; init; }

    /// <summary>Gets <c>managementZones</c>.</summary>
    public IReadOnlyList<EntityShortRepresentation> ManagementZones { get; set; } = [];

    /// <summary>Gets <c>tags</c>.</summary>
    public IReadOnlyList<TagInfo> Tags { get; set; } = [];

    /// <summary>Gets <c>osType</c>.</summary>
    public string? OsType { get; init; }
}

/// <summary>Represents a host group reference.</summary>
public sealed class HostGroupReference : DynatraceModel
{
    /// <summary>Gets <c>meId</c>.</summary>
    public string? MeId { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }
}

/// <summary>Represents a tag info.</summary>
public sealed class TagInfo : DynatraceModel
{
    /// <summary>Gets <c>context</c>.</summary>
    [JsonRequired]
    public string? Context { get; init; }

    /// <summary>Gets <c>key</c>.</summary>
    [JsonRequired]
    public string? Key { get; init; }

    /// <summary>Gets <c>value</c>.</summary>
    public string? Value { get; init; }
}
