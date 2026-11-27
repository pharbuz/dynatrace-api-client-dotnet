namespace Dynatrace.Api.Client.Account.Subscriptions.V1;

/// <summary>A rate card.</summary>
public sealed class RateCard : DynatraceModel
{
    /// <summary>Gets the quote number.</summary>
    public string? QuoteNumber { get; init; }

    /// <summary>Gets the start time.</summary>
    public string? StartTime { get; init; }

    /// <summary>Gets the end time.</summary>
    public string? EndTime { get; init; }

    /// <summary>Gets the currency code.</summary>
    public string? CurrencyCode { get; init; }

    /// <summary>Gets the priced capabilities.</summary>
    public IReadOnlyList<RateCardCapability> Capabilities { get; set; } = [];
}

/// <summary>A priced capability.</summary>
public sealed class RateCardCapability : DynatraceModel
{
    /// <summary>Gets the capability key.</summary>
    public string? Key { get; init; }

    /// <summary>Gets the capability name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the quoted price.</summary>
    public string? QuotedPrice { get; init; }

    /// <summary>Gets the quoted unit of measure.</summary>
    public string? QuotedUnitOfMeasure { get; init; }

    /// <summary>Gets the price.</summary>
    public string? Price { get; init; }
}
