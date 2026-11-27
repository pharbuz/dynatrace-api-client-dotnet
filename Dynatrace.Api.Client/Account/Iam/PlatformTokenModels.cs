namespace Dynatrace.Api.Client.Account.Iam;

/// <summary>A platform token.</summary>
public sealed class PlatformToken : DynatraceModel
{
    /// <summary>Gets the token identifier.</summary>
    public string? TokenId { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the creator.</summary>
    public string? CreatedBy { get; init; }

    /// <summary>Gets the creation time.</summary>
    public string? CreatedAt { get; init; }

    /// <summary>Gets the time of last use.</summary>
    public string? LastUsedAt { get; init; }

    /// <summary>Gets the expiration date.</summary>
    public string? ExpirationDate { get; init; }

    /// <summary>Gets the scopes.</summary>
    public IReadOnlyList<string> Scopes { get; set; } = [];
}

/// <summary>A page of platform tokens.</summary>
public sealed class PlatformTokenPage : DynatraceModel
{
    /// <summary>Gets the tokens.</summary>
    public IReadOnlyList<PlatformToken> Items { get; set; } = [];

    /// <summary>Gets the page size.</summary>
    public int? PageSize { get; init; }

    /// <summary>Gets the total number of tokens.</summary>
    public int? TotalItems { get; init; }
}

/// <summary>A newly created platform token, including its secret.</summary>
public sealed class PlatformTokenSecret : DynatraceModel
{
    /// <summary>Gets the token identifier.</summary>
    public string? TokenId { get; init; }

    /// <summary>Gets the secret. It is returned only once.</summary>
    public string? Secret { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the scopes.</summary>
    public IReadOnlyList<string> Scopes { get; set; } = [];

    /// <summary>Gets the expiration date.</summary>
    public string? ExpirationDate { get; init; }

    /// <summary>Gets the creation time.</summary>
    public string? CreatedAt { get; init; }

    /// <summary>Returns a description that does not reveal the secret.</summary>
    /// <returns>A redacted description.</returns>
    public override string ToString() => $"PlatformTokenSecret {{ TokenId = {TokenId}, Name = {Name}, Secret = *** }}";
}

internal sealed class PlatformTokenCreateBody
{
    public required string Name { get; init; }

    public required IReadOnlyList<string> Scopes { get; init; }

    public string? ExpirationDate { get; init; }
}

internal sealed record PlatformTokenExpirationBody(string ExpirationDate);

internal sealed record PlatformTokenStatusBody(string Status);
