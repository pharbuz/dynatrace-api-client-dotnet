namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents an ActiveGate global auto update config.</summary>
public sealed class ActiveGateGlobalAutoUpdateConfig : DynatraceModel
{
    /// <summary>Gets <c>globalSetting</c>.</summary>
    public string? GlobalSetting { get; init; }

    /// <summary>Gets <c>metadata</c>.</summary>
    public ConfigurationMetadata? Metadata { get; init; }
}

/// <summary>Represents an ActiveGate auto update config.</summary>
public sealed class ActiveGateAutoUpdateConfig : DynatraceModel
{
    /// <summary>Gets <c>setting</c>.</summary>
    public string? Setting { get; init; }

    /// <summary>Gets <c>effectiveSetting</c>.</summary>
    public string? EffectiveSetting { get; init; }
}
