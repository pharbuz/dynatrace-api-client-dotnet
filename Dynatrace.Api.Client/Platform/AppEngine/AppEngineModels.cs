using System.Text.Json;
using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Platform.AppEngine;

/// <summary>Represents a warning.</summary>
public sealed class Warning : DynatraceModel
{
    /// <summary>Gets <c>message</c>.</summary>
    public string? Message { get; init; }
}

/// <summary>Represents an app stub.</summary>
public sealed class AppStub : DynatraceModel
{
    /// <summary>Gets <c>warnings</c>.</summary>
    public IReadOnlyList<Warning> Warnings { get; set; } = [];

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }
}

/// <summary>Represents an app icon.</summary>
public sealed class AppIcon : DynatraceModel
{
    /// <summary>Gets <c>href</c>.</summary>
    public string? Href { get; init; }
}

/// <summary>Represents an app isolated uri.</summary>
public sealed class AppIsolatedUri : DynatraceModel
{
    /// <summary>Gets <c>url</c>.</summary>
    public string? Url { get; init; }

    /// <summary>Gets <c>baseUrl</c>.</summary>
    public string? BaseUrl { get; init; }

    /// <summary>Gets <c>widgetUrl</c>.</summary>
    public string? WidgetUrl { get; init; }
}

/// <summary>Represents an app signature info.</summary>
public sealed class AppSignatureInfo : DynatraceModel
{
    /// <summary>Gets <c>signed</c>.</summary>
    [JsonPropertyName("signed")]
    public bool? IsSigned { get; init; }

    /// <summary>Gets <c>publisher</c>.</summary>
    public string? Publisher { get; init; }
}

/// <summary>Represents a modification info.</summary>
public sealed class ModificationInfo : DynatraceModel
{
    /// <summary>Gets <c>createdBy</c>.</summary>
    public string? CreatedBy { get; init; }

    /// <summary>Gets <c>createdAt</c>.</summary>
    public string? CreatedAt { get; init; }

    /// <summary>Gets <c>lastModifiedBy</c>.</summary>
    public string? LastModifiedBy { get; init; }

    /// <summary>Gets <c>lastModifiedAt</c>.</summary>
    public string? LastModifiedAt { get; init; }
}

/// <summary>Represents a resource context.</summary>
public sealed class ResourceContext : DynatraceModel
{
    /// <summary>Gets <c>operations</c>.</summary>
    public IReadOnlyList<string> Operations { get; set; } = [];
}

/// <summary>Represents a sub resource constraint violation.</summary>
public sealed class SubResourceConstraintViolation : DynatraceModel
{
    /// <summary>Gets <c>path</c>.</summary>
    public string? Path { get; init; }

    /// <summary>Gets <c>message</c>.</summary>
    public string? Message { get; init; }
}

/// <summary>Represents a sub resource error.</summary>
public sealed class SubResourceError : DynatraceModel
{
    /// <summary>Gets <c>message</c>.</summary>
    public string? Message { get; init; }

    /// <summary>Gets <c>errorCode</c>.</summary>
    public string? ErrorCode { get; init; }

    /// <summary>Gets <c>errorRef</c>.</summary>
    public string? ErrorRef { get; init; }

    /// <summary>Gets <c>constraintViolations</c>.</summary>
    public IReadOnlyList<SubResourceConstraintViolation> ConstraintViolations { get; set; } = [];
}

/// <summary>Represents a sub resource status.</summary>
public sealed class SubResourceStatus : DynatraceModel
{
    /// <summary>Gets <c>subResourceType</c>.</summary>
    public string? SubResourceType { get; init; }

    /// <summary>Gets <c>status</c>.</summary>
    public string? Status { get; init; }

    /// <summary>Gets <c>error</c>.</summary>
    public SubResourceError? Error { get; init; }
}

/// <summary>Represents a resource status.</summary>
public sealed class ResourceStatus : DynatraceModel
{
    /// <summary>Gets <c>status</c>.</summary>
    public string? Status { get; init; }

    /// <summary>Gets <c>subResourceTypes</c>.</summary>
    public IReadOnlyList<string> SubResourceTypes { get; set; } = [];

    /// <summary>Gets <c>subResourceStatuses</c>.</summary>
    public IReadOnlyList<SubResourceStatus> SubResourceStatuses { get; set; } = [];

    /// <summary>Gets <c>pendingOperation</c>.</summary>
    public string? PendingOperation { get; init; }

    /// <summary>Gets <c>operationStateBeforeError</c>.</summary>
    public string? OperationStateBeforeError { get; init; }
}

/// <summary>Represents an app info.</summary>
public sealed class AppInfo : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>version</c>.</summary>
    public string? Version { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }

    /// <summary>Gets <c>manifest</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Manifest { get; init; }

    /// <summary>Gets <c>isBuiltin</c>.</summary>
    public bool? IsBuiltin { get; init; }

    /// <summary>Gets <c>resourceStatus</c>.</summary>
    public ResourceStatus? ResourceStatus { get; init; }

    /// <summary>Gets <c>appIcon</c>.</summary>
    public AppIcon? AppIcon { get; init; }

    /// <summary>Gets <c>isolatedUri</c>.</summary>
    public AppIsolatedUri? IsolatedUri { get; init; }

    /// <summary>Gets <c>signatureInfo</c>.</summary>
    public AppSignatureInfo? SignatureInfo { get; init; }

    /// <summary>Gets <c>modificationInfo</c>.</summary>
    public ModificationInfo? ModificationInfo { get; init; }

    /// <summary>Gets <c>deactivationReasons</c>.</summary>
    public IReadOnlyList<string>? DeactivationReasons { get; init; }

    /// <summary>Gets <c>resourceContext</c>.</summary>
    public ResourceContext? ResourceContext { get; init; }
}

/// <summary>Represents an app info list.</summary>
public sealed class AppInfoList : DynatraceModel
{
    /// <summary>Gets <c>apps</c>.</summary>
    public IReadOnlyList<AppInfo> Apps { get; set; } = [];
}

/// <summary>Represents a search app action item.</summary>
public sealed class SearchAppActionItem : DynatraceModel
{
    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }
}

/// <summary>Represents a search app action.</summary>
public sealed class SearchAppAction : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>actions</c>.</summary>
    public IReadOnlyList<SearchAppActionItem> Actions { get; set; } = [];
}

/// <summary>Represents a search app action list.</summary>
public sealed class SearchAppActionList : DynatraceModel
{
    /// <summary>Gets <c>apps</c>.</summary>
    public IReadOnlyList<SearchAppAction> Apps { get; set; } = [];

    /// <summary>Gets <c>totalCount</c>.</summary>
    public long? TotalCount { get; init; }
}

/// <summary>Represents an app default CSP.</summary>
public sealed class AppDefaultCsp : DynatraceModel
{
    /// <summary>Gets <c>policyDirectives</c>.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>>? PolicyDirectives { get; init; }
}
