namespace Dynatrace.Api.Client.Account.Iam;

/// <summary>Users of the account.</summary>
public sealed class UserList : DynatraceModel
{
    /// <summary>Gets the number of users.</summary>
    public int? Count { get; init; }

    /// <summary>Gets the users.</summary>
    public IReadOnlyList<User> Items { get; set; } = [];
}

/// <summary>A user.</summary>
public sealed class User : DynatraceModel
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

    /// <summary>Gets login statistics, when returned.</summary>
    public UserLoginMetadata? UserLoginMetadata { get; init; }
}

/// <summary>Login statistics of a user.</summary>
public sealed class UserLoginMetadata : DynatraceModel
{
    /// <summary>Gets the number of successful logins.</summary>
    public int? SuccessfulLoginCounter { get; init; }

    /// <summary>Gets the number of failed logins.</summary>
    public int? FailedLoginCounter { get; init; }

    /// <summary>Gets the last successful login time.</summary>
    public string? LastSuccessfulLogin { get; init; }

    /// <summary>Gets the last failed login time.</summary>
    public string? LastFailedLogin { get; init; }

    /// <summary>Gets the creation time.</summary>
    public string? CreatedAt { get; init; }

    /// <summary>Gets the last update time.</summary>
    public string? UpdatedAt { get; init; }
}

/// <summary>The result of creating a user.</summary>
public sealed class UserCreationResponse : DynatraceModel
{
    /// <summary>Gets the new user's UUID.</summary>
    public string? UserUuid { get; init; }
}

/// <summary>A user and the groups they belong to.</summary>
public sealed class UserGroups : DynatraceModel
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

    /// <summary>Gets the user's groups.</summary>
    public IReadOnlyList<UserGroup> Groups { get; set; } = [];
}

/// <summary>A group as listed for a user.</summary>
public sealed class UserGroup : DynatraceModel
{
    /// <summary>Gets the group name.</summary>
    public string? GroupName { get; init; }

    /// <summary>Gets the group UUID.</summary>
    public string? Uuid { get; init; }

    /// <summary>Gets the owner.</summary>
    public string? Owner { get; init; }

    /// <summary>Gets the account UUID (JSON <c>accountUUID</c>).</summary>
    [System.Text.Json.Serialization.JsonPropertyName("accountUUID")]
    public string? AccountUuid { get; init; }

    /// <summary>Gets the account name.</summary>
    public string? AccountName { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the creation time.</summary>
    public string? CreatedAt { get; init; }

    /// <summary>Gets the last update time.</summary>
    public string? UpdatedAt { get; init; }
}

internal sealed record UserCreateBody(string Email);
