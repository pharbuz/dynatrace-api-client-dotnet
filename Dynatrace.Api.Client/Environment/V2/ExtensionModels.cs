using System.Text.Json;
using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents schema files.</summary>
public sealed class SchemaFiles : DynatraceModel
{
    /// <summary>Gets <c>files</c>.</summary>
    public IReadOnlyList<string> Files { get; set; } = [];
}

/// <summary>Represents a registered extension result.</summary>
public sealed class RegisteredExtensionResult : DynatraceModel
{
    /// <summary>Gets <c>extensionName</c>.</summary>
    public string? ExtensionName { get; init; }

    /// <summary>Gets <c>extensionVersion</c>.</summary>
    public string? ExtensionVersion { get; init; }
}

/// <summary>Represents an extension info.</summary>
public sealed class ExtensionInfo : DynatraceModel
{
    /// <summary>Gets <c>extensionName</c>.</summary>
    [JsonRequired]
    public string? ExtensionName { get; init; }

    /// <summary>Gets <c>version</c>.</summary>
    [JsonRequired]
    public string? Version { get; init; }

    /// <summary>Gets <c>activeVersion</c>.</summary>
    public string? ActiveVersion { get; init; }

    /// <summary>Gets <c>keywords</c>.</summary>
    public IReadOnlyList<string> Keywords { get; set; } = [];
}

/// <summary>Represents extension assets.</summary>
public sealed class ExtensionAssets : DynatraceModel
{
    /// <summary>Gets <c>assets</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<AssetInfo>? Assets { get; init; }

    /// <summary>Gets <c>errors</c>.</summary>
    public IReadOnlyList<string> Errors { get; set; } = [];

    /// <summary>Gets <c>status</c>.</summary>
    [JsonRequired]
    public string? Status { get; init; }

    /// <summary>Gets <c>version</c>.</summary>
    [JsonRequired]
    public string? Version { get; init; }
}

/// <summary>Represents an alert template.</summary>
public sealed class AlertTemplate : DynatraceModel
{
    /// <summary>Gets <c>templateJson</c>.</summary>
    public string? TemplateJson { get; init; }
}

/// <summary>Represents an asset info.</summary>
public sealed class AssetInfo : DynatraceModel
{
    /// <summary>Gets <c>assetSchemaDetails</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AssetSchemaDetails { get; init; }

    /// <summary>Gets <c>displayName</c>.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

/// <summary>Represents a java process container list.</summary>
public sealed class JavaProcessContainerList : DynatraceModel
{
    /// <summary>Gets <c>items</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<JavaProcessContainer>? Items { get; init; }
}

/// <summary>Represents a java process container.</summary>
public sealed class JavaProcessContainer : DynatraceModel
{
    /// <summary>Gets <c>agentVersion</c>.</summary>
    public string? AgentVersion { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>properties</c>.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>>? Properties { get; init; }
}

/// <summary>Represents java process details.</summary>
public sealed class JavaProcessDetails : DynatraceModel
{
}

/// <summary>Represents PMI process details.</summary>
public sealed class PmiProcessDetails : DynatraceModel
{
}

/// <summary>Represents an extension.</summary>
public class Extension : DynatraceModel
{
    /// <summary>Gets <c>version</c>.</summary>
    [JsonRequired]
    public string? Version { get; init; }

    /// <summary>Gets <c>extensionName</c>.</summary>
    [JsonRequired]
    public string? ExtensionName { get; init; }

    /// <summary>Gets <c>minDynatraceVersion</c>.</summary>
    [JsonRequired]
    public string? MinDynatraceVersion { get; init; }

    /// <summary>Gets <c>minEECVersion</c>.</summary>
    public string? MinEECVersion { get; init; }

    /// <summary>Gets <c>fileHash</c>.</summary>
    [JsonRequired]
    public string? FileHash { get; init; }

    /// <summary>Gets <c>author</c>.</summary>
    [JsonRequired]
    public AuthorDTO? Author { get; init; }

    /// <summary>Gets <c>dataSources</c>.</summary>
    public IReadOnlyList<string> DataSources { get; set; } = [];

    /// <summary>Gets <c>variables</c>.</summary>
    public IReadOnlyList<string> Variables { get; set; } = [];

    /// <summary>Gets <c>featureSets</c>.</summary>
    public IReadOnlyList<string> FeatureSets { get; set; } = [];

    /// <summary>Gets <c>assetsInfo</c>.</summary>
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>> AssetsInfo { get; set; } = [];

    /// <summary>Gets <c>featureSetsDetails</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? FeatureSetsDetails { get; init; }
}

/// <summary>Represents an extension upload response.</summary>
public sealed class ExtensionUploadResponse : Extension
{
}

/// <summary>Represents an author DTO.</summary>
public sealed class AuthorDTO : DynatraceModel
{
    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }
}

/// <summary>Represents an extension event DTO.</summary>
public sealed class ExtensionEventDTO : DynatraceModel
{
    /// <summary>Gets <c>timestamp</c>.</summary>
    public string? Timestamp { get; init; }

    /// <summary>Gets <c>severity</c>.</summary>
    public string? Severity { get; init; }

    /// <summary>Gets <c>message</c>.</summary>
    public string? Message { get; init; }
}

/// <summary>Represents an extension environment configuration version.</summary>
public sealed class ExtensionEnvironmentConfigurationVersion : DynatraceModel
{
    /// <summary>Gets <c>version</c>.</summary>
    [JsonRequired]
    public string? Version { get; init; }
}

/// <summary>Represents a minimal extension.</summary>
public sealed class MinimalExtension : DynatraceModel
{
    /// <summary>Gets <c>version</c>.</summary>
    [JsonRequired]
    public string? Version { get; init; }

    /// <summary>Gets <c>extensionName</c>.</summary>
    [JsonRequired]
    public string? ExtensionName { get; init; }
}

/// <summary>Represents an extension monitoring configuration.</summary>
public sealed class ExtensionMonitoringConfiguration : DynatraceModel
{
    /// <summary>Gets <c>objectId</c>.</summary>
    [JsonRequired]
    public string? ObjectId { get; init; }

    /// <summary>Gets <c>scope</c>.</summary>
    [JsonRequired]
    public string? Scope { get; init; }

    /// <summary>Gets <c>value</c>.</summary>
    [JsonRequired]
    public IReadOnlyDictionary<string, JsonElement>? Value { get; init; }
}

/// <summary>Represents a monitoring configuration response.</summary>
public sealed class MonitoringConfigurationResponse : DynatraceModel
{
    /// <summary>Gets <c>objectId</c>.</summary>
    [JsonRequired]
    public string? ObjectId { get; init; }

    /// <summary>Gets <c>code</c>.</summary>
    [JsonRequired]
    public long? Code { get; init; }
}

/// <summary>Represents an extension status.</summary>
public class ExtensionStatus : DynatraceModel
{
    /// <summary>Gets <c>status</c>.</summary>
    [JsonRequired]
    public string? Status { get; init; }

    /// <summary>Gets <c>timestamp</c>.</summary>
    public long? Timestamp { get; init; }
}

/// <summary>Represents an extension status with ID.</summary>
public sealed class ExtensionStatusWithId : ExtensionStatus
{
    /// <summary>Gets <c>configurationId</c>.</summary>
    [JsonRequired]
    public string? ConfigurationId { get; init; }
}

/// <summary>Represents an execute actions response.</summary>
public sealed class ExecuteActionsResponse : DynatraceModel
{
    /// <summary>Gets <c>agId</c>.</summary>
    public string? AgId { get; init; }

    /// <summary>Gets <c>agIds</c>.</summary>
    public IReadOnlyList<string> AgIds { get; set; } = [];

    /// <summary>Gets <c>agName</c>.</summary>
    public string? AgName { get; init; }
}

/// <summary>Represents an ActiveGate groups info.</summary>
public sealed class ActiveGateGroupsInfo : DynatraceModel
{
    /// <summary>Gets <c>activeGateGroups</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<ActiveGateGroupInfo>? ActiveGateGroups { get; init; }
}

/// <summary>Represents an ActiveGate group info.</summary>
public sealed class ActiveGateGroupInfo : DynatraceModel
{
    /// <summary>Gets <c>activeGates</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<ActiveGateInfo>? ActiveGates { get; init; }

    /// <summary>Gets <c>availableActiveGates</c>.</summary>
    [JsonRequired]
    public long? AvailableActiveGates { get; init; }

    /// <summary>Gets <c>groupName</c>.</summary>
    [JsonRequired]
    public string? GroupName { get; init; }
}

/// <summary>Represents an ActiveGate info.</summary>
public sealed class ActiveGateInfo : DynatraceModel
{
    /// <summary>Gets <c>errors</c>.</summary>
    public IReadOnlyList<string> Errors { get; set; } = [];

    /// <summary>Gets <c>id</c>.</summary>
    [JsonRequired]
    public long? Id { get; init; }
}

/// <summary>Represents an extension monitoring configuration audit log entry.</summary>
public sealed class ExtensionMonitoringConfigurationAuditLogEntry : DynatraceModel
{
}
