namespace Dynatrace.Api.Client.Account.Subscriptions.V3;

/// <summary>A page of cost per environment.</summary>
public sealed class EnvironmentCostResponse : DynatraceModel
{
    /// <summary>Gets the environments' cost.</summary>
    public IReadOnlyList<EnvironmentCost> Data { get; set; } = [];

    /// <summary>Gets the last modification time.</summary>
    public string? LastModifiedTime { get; init; }

    /// <summary>Gets the key of the next page, if any.</summary>
    public string? NextPageKey { get; init; }
}

/// <summary>Cost of one environment.</summary>
public sealed class EnvironmentCost : DynatraceModel
{
    /// <summary>Gets the cluster identifier.</summary>
    public string? ClusterId { get; init; }

    /// <summary>Gets the environment identifier.</summary>
    public string? EnvironmentId { get; init; }

    /// <summary>Gets the cost entries.</summary>
    public IReadOnlyList<EnvironmentCostEntry> Cost { get; set; } = [];
}

/// <summary>A cost entry.</summary>
public sealed class EnvironmentCostEntry : DynatraceModel
{
    /// <summary>Gets the start time.</summary>
    public string? StartTime { get; init; }

    /// <summary>Gets the end time.</summary>
    public string? EndTime { get; init; }

    /// <summary>Gets the value.</summary>
    public double? Value { get; init; }

    /// <summary>Gets the currency code.</summary>
    public string? CurrencyCode { get; init; }

    /// <summary>Gets the capability key.</summary>
    public string? CapabilityKey { get; init; }

    /// <summary>Gets the capability name.</summary>
    public string? CapabilityName { get; init; }

    /// <summary>Gets the booking date.</summary>
    public string? BookingDate { get; init; }
}

/// <summary>A page of usage per environment.</summary>
public sealed class EnvironmentUsageResponse : DynatraceModel
{
    /// <summary>Gets the environments' usage.</summary>
    public IReadOnlyList<EnvironmentUsage> Data { get; set; } = [];

    /// <summary>Gets the last modification time.</summary>
    public string? LastModifiedTime { get; init; }

    /// <summary>Gets the key of the next page, if any.</summary>
    public string? NextPageKey { get; init; }
}

/// <summary>Usage of one environment.</summary>
public sealed class EnvironmentUsage : DynatraceModel
{
    /// <summary>Gets the cluster identifier.</summary>
    public string? ClusterId { get; init; }

    /// <summary>Gets the environment identifier.</summary>
    public string? EnvironmentId { get; init; }

    /// <summary>Gets the usage entries.</summary>
    public IReadOnlyList<EnvironmentUsageEntry> Usage { get; set; } = [];
}

/// <summary>A usage entry.</summary>
public sealed class EnvironmentUsageEntry : DynatraceModel
{
    /// <summary>Gets the capability key.</summary>
    public string? CapabilityKey { get; init; }

    /// <summary>Gets the capability name.</summary>
    public string? CapabilityName { get; init; }

    /// <summary>Gets the start time.</summary>
    public string? StartTime { get; init; }

    /// <summary>Gets the end time.</summary>
    public string? EndTime { get; init; }

    /// <summary>Gets the value.</summary>
    public double? Value { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public string? UnitMeasure { get; init; }
}

/// <summary>Time range, filters and paging for the version 3 environment cost and usage operations.</summary>
public sealed class EnvironmentSubscriptionQuery
{
    /// <summary>Gets the start of the time range (<c>startTime</c>).</summary>
    public required DynatraceTime StartTime { get; init; }

    /// <summary>Gets the end of the time range (<c>endTime</c>).</summary>
    public required DynatraceTime EndTime { get; init; }

    /// <summary>Gets the environments to include (repeated <c>environmentIds</c>).</summary>
    public IReadOnlyList<string>? EnvironmentIds { get; init; }

    /// <summary>Gets the capabilities to include (repeated <c>capabilityKeys</c>).</summary>
    public IReadOnlyList<string>? CapabilityKeys { get; init; }

    /// <summary>Gets the clusters to include (repeated <c>clusterIds</c>).</summary>
    public IReadOnlyList<string>? ClusterIds { get; init; }

    /// <summary>Gets the key of the page to read (<c>page-key</c>).</summary>
    public string? PageKey { get; init; }

    /// <summary>Gets the page size (<c>page-size</c>).</summary>
    public int? PageSize { get; init; }
}
