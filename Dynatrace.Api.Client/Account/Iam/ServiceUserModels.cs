namespace Dynatrace.Api.Client.Account.Iam;

/// <summary>A service user.</summary>
public sealed class ServiceUser : DynatraceModel
{
    /// <summary>Gets the service user UUID.</summary>
    public string? UserUuid { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the creation time.</summary>
    public string? CreatedAt { get; init; }

    /// <summary>Gets the creator.</summary>
    public string? CreatedBy { get; init; }

    /// <summary>Gets the last update time.</summary>
    public string? UpdatedAt { get; init; }

    /// <summary>Gets who last updated the service user.</summary>
    public string? UpdatedBy { get; init; }

    /// <summary>Gets the group UUIDs.</summary>
    public IReadOnlyList<string> GroupUuids { get; set; } = [];
}

/// <summary>A page of service users.</summary>
public sealed class ServiceUsersPage : DynatraceModel
{
    /// <summary>Gets the service users.</summary>
    public IReadOnlyList<ServiceUser> Items { get; set; } = [];

    /// <summary>Gets the key of the next page, if any.</summary>
    public string? NextPageKey { get; init; }

    /// <summary>Gets the page size.</summary>
    public int? PageSize { get; init; }
}

internal sealed class ServiceUserBody
{
    public string? Name { get; init; }

    public string? Description { get; init; }
}
