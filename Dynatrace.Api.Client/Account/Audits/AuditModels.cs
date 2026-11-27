using System.Text.Json;

namespace Dynatrace.Api.Client.Account.Audits;

/// <summary>Account audit events and warnings.</summary>
public sealed class AuditsByAccount : DynatraceModel
{
    /// <summary>Gets the audit events.</summary>
    public IReadOnlyList<Audit> Audits { get; set; } = [];

    /// <summary>Gets warnings, for example about a limited result.</summary>
    public IReadOnlyList<AuditWarning> Warnings { get; set; } = [];
}

/// <summary>One account audit event.</summary>
public sealed class Audit : DynatraceModel
{
    /// <summary>Gets the event identifier.</summary>
    public string? EventId { get; init; }

    /// <summary>Gets the event timestamp as returned by the API.</summary>
    public string? Timestamp { get; init; }

    /// <summary>Gets the acting user.</summary>
    public string? User { get; init; }

    /// <summary>Gets the affected resource type.</summary>
    public string? Resource { get; init; }

    /// <summary>Gets the affected resource name.</summary>
    public string? ResourceName { get; init; }

    /// <summary>Gets the event provider.</summary>
    public string? EventProvider { get; init; }

    /// <summary>Gets the event type.</summary>
    public string? EventType { get; init; }

    /// <summary>Gets the account UUID.</summary>
    public string? AccountUuid { get; init; }

    /// <summary>Gets the authentication client identifier.</summary>
    public string? AuthenticationClientId { get; init; }

    /// <summary>Gets the authentication grant type.</summary>
    public string? AuthenticationGrantType { get; init; }

    /// <summary>Gets the authentication token reference.</summary>
    public string? AuthenticationToken { get; init; }

    /// <summary>Gets the authentication type.</summary>
    public string? AuthenticationType { get; init; }

    /// <summary>Gets event details, such as <c>json_before</c> and <c>json_after</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Details { get; init; }

    /// <summary>Gets the event outcome.</summary>
    public string? EventOutcome { get; init; }

    /// <summary>Gets the event reason.</summary>
    public string? EventReason { get; init; }

    /// <summary>Gets the event version.</summary>
    public string? EventVersion { get; init; }

    /// <summary>Gets the origin address.</summary>
    public string? OriginAddress { get; init; }

    /// <summary>Gets the origin session.</summary>
    public string? OriginSession { get; init; }

    /// <summary>Gets the origin type.</summary>
    public string? OriginType { get; init; }

    /// <summary>Gets the forwarded-for origin.</summary>
    public string? OriginXForwardedFor { get; init; }

    /// <summary>Gets the resource identifier.</summary>
    public string? ResourceId { get; init; }

    /// <summary>Gets the environment UUID.</summary>
    public string? EnvironmentUuid { get; init; }

    /// <summary>Gets the user organization.</summary>
    public string? UserOrganization { get; init; }
}

/// <summary>A warning attached to an audit result.</summary>
public sealed class AuditWarning : DynatraceModel
{
    /// <summary>Gets the warning message.</summary>
    public string? Message { get; init; }
}
