using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Represents an IP address mapping.</summary>
public sealed class IPAddressMapping : DynatraceModel
{
    /// <summary>Gets <c>ipAddressMappingRules</c>.</summary>
    [JsonPropertyName("ipAddressMappingRules")]
    public IReadOnlyList<IPAddressMappingRule>? Rules { get; init; }
}

/// <summary>Represents an IP address mapping rule.</summary>
public sealed class IPAddressMappingRule : DynatraceModel
{
    /// <summary>Gets <c>location</c>.</summary>
    public IPAddressMappingLocation? Location { get; init; }

    /// <summary>Gets <c>ipRange</c>.</summary>
    public IPAddressRange? IpRange { get; init; }
}

/// <summary>Represents an IP address mapping location.</summary>
public sealed class IPAddressMappingLocation : DynatraceModel
{
    /// <summary>Gets <c>countryCode</c>.</summary>
    public string? CountryCode { get; init; }

    /// <summary>Gets <c>city</c>.</summary>
    public string? City { get; init; }

    /// <summary>Gets <c>regionCode</c>.</summary>
    public string? RegionCode { get; init; }

    /// <summary>Gets <c>latitude</c>.</summary>
    public double? Latitude { get; init; }

    /// <summary>Gets <c>longitude</c>.</summary>
    public double? Longitude { get; init; }
}

/// <summary>Represents an IP address range.</summary>
public sealed class IPAddressRange : DynatraceModel
{
    /// <summary>Gets <c>address</c>.</summary>
    public string? Address { get; init; }

    /// <summary>Gets <c>subnetMask</c>.</summary>
    public long? SubnetMask { get; init; }

    /// <summary>Gets <c>addressTo</c>.</summary>
    public string? AddressTo { get; init; }
}
