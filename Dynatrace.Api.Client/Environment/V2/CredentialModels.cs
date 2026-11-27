using System.Text.Json;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents a credential access data.</summary>
public sealed class CredentialAccessData : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

/// <summary>Represents a credential usage handler.</summary>
public sealed class CredentialUsageHandler : DynatraceModel
{
    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets <c>count</c>.</summary>
    public long? Count { get; init; }
}

/// <summary>Represents a credentials ID.</summary>
public sealed class CredentialsId : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }
}

/// <summary>Represents a credentials response element.</summary>
public sealed class CredentialsResponseElement : DynatraceModel
{
    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }

    /// <summary>Gets <c>owner</c>.</summary>
    public string? Owner { get; init; }

    /// <summary>Gets <c>ownerAccessOnly</c>.</summary>
    public bool? OwnerAccessOnly { get; init; }

    /// <summary>Gets <c>allowContextlessRequests</c>.</summary>
    public bool? AllowContextlessRequests { get; init; }

    /// <summary>Gets <c>scope</c>.</summary>
    public string? Scope { get; init; }

    /// <summary>Gets <c>scopes</c>.</summary>
    public IReadOnlyList<string> Scopes { get; set; } = [];

    /// <summary>Gets <c>externalVault</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ExternalVault { get; init; }

    /// <summary>Gets <c>allowedEntities</c>.</summary>
    public IReadOnlyList<CredentialAccessData> AllowedEntities { get; set; } = [];

    /// <summary>Gets <c>credentialUsageSummary</c>.</summary>
    public IReadOnlyList<CredentialUsageHandler> CredentialUsageSummary { get; set; } = [];
}
