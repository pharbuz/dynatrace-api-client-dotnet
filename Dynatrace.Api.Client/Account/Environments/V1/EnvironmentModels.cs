namespace Dynatrace.Api.Client.Account.Environments.V1;

/// <summary>Environments and management zones of an account.</summary>
public sealed class AccountEnvironmentsWithZones : DynatraceModel
{
    /// <summary>Gets the environments (tenants).</summary>
    public IReadOnlyList<TenantResource> TenantResources { get; set; } = [];

    /// <summary>Gets the management zones.</summary>
    public IReadOnlyList<ManagementZoneResource> ManagementZoneResources { get; set; } = [];
}

/// <summary>An environment.</summary>
public sealed class TenantResource : DynatraceModel
{
    /// <summary>Gets the environment name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the environment identifier.</summary>
    public string? Id { get; init; }
}

/// <summary>A management zone.</summary>
public sealed class ManagementZoneResource : DynatraceModel
{
    /// <summary>Gets the environment the zone belongs to.</summary>
    public string? Parent { get; init; }

    /// <summary>Gets the zone name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the zone identifier.</summary>
    public string? Id { get; init; }
}

/// <summary>The IP allowlist of an environment.</summary>
public sealed class IpAllowlistConfig : DynatraceModel
{
    /// <summary>Gets a value indicating whether the allowlist is enforced.</summary>
    public bool? Enabled { get; init; }

    /// <summary>Gets a value indicating whether webhooks may bypass the allowlist.</summary>
    public bool? AllowWebhookOverride { get; init; }

    /// <summary>Gets the allowed ranges.</summary>
    public IReadOnlyList<IpAllowlistEntry> Allowlist { get; set; } = [];
}

/// <summary>An allowed IP range.</summary>
public sealed class IpAllowlistEntry : DynatraceModel
{
    /// <summary>Gets the entry name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the IP range, for example <c>10.0.0.0/24</c>.</summary>
    public string? IpRange { get; init; }
}

/// <summary>The request body of an IP allowlist configuration.</summary>
internal sealed class IpAllowlistConfigBody
{
    public bool? Enabled { get; init; }

    public bool? AllowWebhookOverride { get; init; }

    public IReadOnlyList<IpAllowlistEntryBody> Allowlist { get; set; } = [];
}

internal sealed class IpAllowlistEntryBody
{
    public string? Name { get; init; }

    public string? IpRange { get; init; }
}
