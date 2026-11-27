namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Represents an update windows config.</summary>
public sealed class UpdateWindowsConfig : DynatraceModel
{
    /// <summary>Gets <c>windows</c>.</summary>
    public IReadOnlyList<UpdateWindow> Windows { get; set; } = [];
}

/// <summary>Represents an update window.</summary>
public sealed class UpdateWindow : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }
}

/// <summary>Represents a tech monitoring list.</summary>
public sealed class TechMonitoringList : DynatraceModel
{
    /// <summary>Gets <c>technologies</c>.</summary>
    public IReadOnlyList<Technology> Technologies { get; set; } = [];

    /// <summary>Gets <c>metadata</c>.</summary>
    public ConfigurationMetadata? Metadata { get; init; }
}

/// <summary>Represents a technology.</summary>
public sealed class Technology : DynatraceModel
{
    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets <c>monitoringEnabled</c>.</summary>
    public bool? MonitoringEnabled { get; init; }

    /// <summary>Gets <c>scope</c>.</summary>
    public string? Scope { get; init; }
}
