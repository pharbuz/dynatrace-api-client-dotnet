namespace Dynatrace.Api.Client.Account.ReferenceData;

/// <summary>A time zone.</summary>
public sealed class AccountTimeZone : DynatraceModel
{
    /// <summary>Gets the display name.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Gets the IANA name.</summary>
    public string? Name { get; init; }
}

/// <summary>A region.</summary>
public sealed class AccountRegion : DynatraceModel
{
    /// <summary>Gets the region name.</summary>
    public string? Name { get; init; }
}

/// <summary>An account permission.</summary>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix", Justification = "Dynatrace domain term.")]
public sealed class AccountPermission : DynatraceModel
{
    /// <summary>Gets the permission identifier.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }
}
