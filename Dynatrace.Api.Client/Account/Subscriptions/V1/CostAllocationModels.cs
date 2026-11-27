using System.Text.Json;

namespace Dynatrace.Api.Client.Account.Subscriptions.V1;

/// <summary>Cost allocation of a subscription.</summary>
public sealed class CostAllocationResponse : DynatraceModel
{
    /// <summary>Gets the environment identifier.</summary>
    public string? EnvironmentId { get; init; }

    /// <summary>Gets the allocation field; see <see cref="CostAllocationFieldValues"/>.</summary>
    public string? Field { get; init; }

    /// <summary>Gets the records as raw JSON.</summary>
    public IReadOnlyList<JsonElement> Records { get; set; } = [];

    /// <summary>Gets the key of the next page, if any.</summary>
    public string? NextPageKey { get; init; }
}

/// <summary>Allocation fields.</summary>
public static class CostAllocationFieldValues
{
    /// <summary>Cost center.</summary>
    public const string CostCenter = "COSTCENTER";

    /// <summary>Product.</summary>
    public const string Product = "PRODUCT";
}

/// <summary>Filters and paging for <see cref="CostAllocationClient.GetAsync"/>.</summary>
public sealed class CostAllocationQuery
{
    /// <summary>Gets the allocation field (<c>field</c>); see <see cref="CostAllocationFieldValues"/>.</summary>
    public string? Field { get; init; }

    /// <summary>Gets the environment identifier (<c>environment-id</c>).</summary>
    public string? EnvironmentId { get; init; }

    /// <summary>Gets the start date as the API expects it (<c>from</c>).</summary>
    public string? FromDate { get; init; }

    /// <summary>Gets the end date as the API expects it (<c>to</c>).</summary>
    public string? ToDate { get; init; }

    /// <summary>Gets the page size (<c>page-size</c>).</summary>
    public int? PageSize { get; init; }

    /// <summary>
    /// Gets the key of the page to read (<c>page-key</c>). When set, it is the only parameter sent.
    /// </summary>
    public string? PageKey { get; init; }
}
