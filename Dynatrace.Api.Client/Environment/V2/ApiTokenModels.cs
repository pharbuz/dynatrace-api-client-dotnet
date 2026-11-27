namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents an API token.</summary>
public sealed class ApiToken : DynatraceModel
{
    /// <summary>Gets <c>lastUsedDate</c> (ISO-8601).</summary>
    public DateTimeOffset? LastUsedDate { get; init; }

    /// <summary>Gets <c>lastUsedIpAddress</c>.</summary>
    public string? LastUsedIpAddress { get; init; }

    /// <summary>Gets <c>personalAccessToken</c>.</summary>
    public bool? PersonalAccessToken { get; init; }

    /// <summary>Gets <c>expirationDate</c> (ISO-8601).</summary>
    public DateTimeOffset? ExpirationDate { get; init; }

    /// <summary>Gets <c>creationDate</c> (ISO-8601).</summary>
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>owner</c>.</summary>
    public string? Owner { get; init; }

    /// <summary>Gets <c>scopes</c>.</summary>
    public IReadOnlyList<string> Scopes { get; set; } = [];

    /// <summary>Gets <c>enabled</c>.</summary>
    public bool? Enabled { get; init; }
}

/// <summary>Represents an API token created.</summary>
public sealed class ApiTokenCreated : DynatraceModel
{
    /// <summary>Gets <c>token</c>.</summary>
    public string? Token { get; init; }

    /// <summary>Gets <c>expirationDate</c> (ISO-8601).</summary>
    public DateTimeOffset? ExpirationDate { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }
}
