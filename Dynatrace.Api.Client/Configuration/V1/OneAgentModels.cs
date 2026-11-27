namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Represents an environment auto update config.</summary>
public sealed class EnvironmentAutoUpdateConfig : DynatraceModel
{
    /// <summary>Gets <c>metadata</c>.</summary>
    public ConfigurationMetadata? Metadata { get; init; }

    /// <summary>Gets <c>setting</c>.</summary>
    public string? Setting { get; init; }

    /// <summary>Gets <c>version</c>.</summary>
    public string? Version { get; init; }

    /// <summary>Gets <c>updateWindows</c>.</summary>
    public UpdateWindowsConfig? UpdateWindows { get; init; }
}

/// <summary>Represents a OneAgent host group config.</summary>
public sealed class OneAgentHostGroupConfig : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>autoUpdateConfig</c>.</summary>
    public HostGroupAutoUpdateConfig? AutoUpdateConfig { get; init; }
}

/// <summary>Represents a host group auto update config.</summary>
public sealed class HostGroupAutoUpdateConfig : DynatraceModel
{
    /// <summary>Gets <c>metadata</c>.</summary>
    public ConfigurationMetadata? Metadata { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>setting</c>.</summary>
    public string? Setting { get; init; }

    /// <summary>Gets <c>updateWindows</c>.</summary>
    public UpdateWindowsConfig? UpdateWindows { get; init; }

    /// <summary>Gets <c>version</c>.</summary>
    public string? Version { get; init; }

    /// <summary>Gets <c>effectiveVersion</c>.</summary>
    public string? EffectiveVersion { get; init; }

    /// <summary>Gets <c>effectiveSetting</c>.</summary>
    public string? EffectiveSetting { get; init; }
}

/// <summary>Represents a host config.</summary>
public sealed class HostConfig : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>monitoringConfig</c>.</summary>
    public MonitoringConfig? MonitoringConfig { get; init; }

    /// <summary>Gets <c>autoUpdateConfig</c>.</summary>
    public HostAutoUpdateConfig? AutoUpdateConfig { get; init; }

    /// <summary>Gets <c>techMonitoringConfigList</c>.</summary>
    public TechMonitoringList? TechMonitoringConfigList { get; init; }
}

/// <summary>Represents a monitoring config.</summary>
public sealed class MonitoringConfig : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>monitoringEnabled</c>.</summary>
    public bool? MonitoringEnabled { get; init; }

    /// <summary>Gets <c>monitoringMode</c>.</summary>
    public string? MonitoringMode { get; init; }

    /// <summary>Gets <c>metadata</c>.</summary>
    public ConfigurationMetadata? Metadata { get; init; }
}

/// <summary>Represents a host auto update config.</summary>
public sealed class HostAutoUpdateConfig : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>setting</c>.</summary>
    public string? Setting { get; init; }

    /// <summary>Gets <c>version</c>.</summary>
    public string? Version { get; init; }

    /// <summary>Gets <c>updateWindows</c>.</summary>
    public UpdateWindowsConfig? UpdateWindows { get; init; }

    /// <summary>Gets <c>effectiveVersion</c>.</summary>
    public string? EffectiveVersion { get; init; }

    /// <summary>Gets <c>metadata</c>.</summary>
    public ConfigurationMetadata? Metadata { get; init; }

    /// <summary>Gets <c>effectiveSetting</c>.</summary>
    public string? EffectiveSetting { get; init; }
}
