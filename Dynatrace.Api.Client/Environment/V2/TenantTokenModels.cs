namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents a tenant token config.</summary>
public sealed class TenantTokenConfig : DynatraceModel
{
    /// <summary>Gets <c>active</c>.</summary>
    public TenantToken? Active { get; init; }

    /// <summary>Gets <c>old</c>.</summary>
    public TenantToken? Old { get; init; }
}

/// <summary>Represents a tenant token.</summary>
public sealed class TenantToken : DynatraceModel
{
    /// <summary>Gets <c>value</c>.</summary>
    public string? Value { get; init; }
}
