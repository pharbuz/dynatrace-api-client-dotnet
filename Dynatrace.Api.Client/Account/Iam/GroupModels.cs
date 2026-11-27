using System.Text.Json;
using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Account.Iam;

/// <summary>Groups of the account.</summary>
public sealed class GroupList : DynatraceModel
{
    /// <summary>Gets the number of groups.</summary>
    public int? Count { get; init; }

    /// <summary>Gets the groups.</summary>
    public IReadOnlyList<Group> Items { get; set; } = [];
}

/// <summary>A group.</summary>
public sealed class Group : DynatraceModel
{
    /// <summary>Gets the group UUID.</summary>
    public string? Uuid { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the federated attribute values.</summary>
    public IReadOnlyList<string> FederatedAttributeValues { get; set; } = [];

    /// <summary>Gets the owner.</summary>
    public string? Owner { get; init; }

    /// <summary>Gets the creation time.</summary>
    public string? CreatedAt { get; init; }

    /// <summary>Gets the last update time.</summary>
    public string? UpdatedAt { get; init; }
}

/// <summary>Members of a group.</summary>
public sealed class GroupMembers : DynatraceModel
{
    /// <summary>Gets the number of members.</summary>
    public int? Count { get; init; }

    /// <summary>Gets the members.</summary>
    public IReadOnlyList<GroupUser> Items { get; set; } = [];
}

/// <summary>A member of a group.</summary>
public sealed class GroupUser : DynatraceModel
{
    /// <summary>Gets the user identifier.</summary>
    public string? Uid { get; init; }

    /// <summary>Gets the email address.</summary>
    public string? Email { get; init; }

    /// <summary>Gets the first name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the surname.</summary>
    public string? Surname { get; init; }

    /// <summary>Gets the user status.</summary>
    public string? UserStatus { get; init; }

    /// <summary>Gets a value indicating whether the user is an emergency contact.</summary>
    public bool? EmergencyContact { get; init; }
}

/// <summary>
/// A group to create. Properties not declared here can be sent
/// through <see cref="AdditionalProperties"/>.
/// </summary>
public sealed class GroupCreateRequest
{
    /// <summary>Gets the group name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the federated attribute values.</summary>
    public IReadOnlyList<string>? FederatedAttributeValues { get; init; }

    /// <summary>Gets further properties to send with the group.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}

/// <summary>The new state of a group.</summary>
public sealed class GroupUpdateRequest
{
    /// <summary>Gets the group name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the federated attribute values; sent as an empty array when not set.</summary>
    public IReadOnlyList<string> FederatedAttributeValues { get; set; } = [];
}
