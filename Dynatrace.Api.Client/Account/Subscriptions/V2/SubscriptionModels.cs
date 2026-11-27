namespace Dynatrace.Api.Client.Account.Subscriptions.V2;

/// <summary>A subscription in a list.</summary>
public sealed class SubscriptionSummary : DynatraceModel
{
    /// <summary>Gets the subscription UUID (required).</summary>
    public required string Uuid { get; init; }

    /// <summary>Gets the type.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the sub-type.</summary>
    public string? SubType { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the start time.</summary>
    public string? StartTime { get; init; }

    /// <summary>Gets the end time.</summary>
    public string? EndTime { get; init; }
}

/// <summary>
/// A subscription with budget and periods; <c>account</c>, <c>budget</c> and <c>currentPeriod</c> are nested objects.
/// </summary>
public sealed class SubscriptionDetail : DynatraceModel
{
    /// <summary>Gets the subscription UUID (required).</summary>
    public required string Uuid { get; init; }

    /// <summary>Gets the type.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the sub-type.</summary>
    public string? SubType { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the start time.</summary>
    public string? StartTime { get; init; }

    /// <summary>Gets the end time.</summary>
    public string? EndTime { get; init; }

    /// <summary>Gets the owning account.</summary>
    public SubscriptionAccount? Account { get; init; }

    /// <summary>Gets the budget.</summary>
    public SubscriptionBudget? Budget { get; init; }

    /// <summary>Gets the current period.</summary>
    public SubscriptionCurrentPeriod? CurrentPeriod { get; init; }

    /// <summary>Gets the periods.</summary>
    public IReadOnlyList<SubscriptionPeriod> Periods { get; set; } = [];

    /// <summary>Gets the capabilities.</summary>
    public IReadOnlyList<SubscriptionCapability> Capabilities { get; set; } = [];
}

/// <summary>The account of a subscription.</summary>
public sealed class SubscriptionAccount : DynatraceModel
{
    /// <summary>Gets the account UUID.</summary>
    public string? Uuid { get; init; }
}

/// <summary>The budget of a subscription.</summary>
public sealed class SubscriptionBudget : DynatraceModel
{
    /// <summary>Gets the total budget.</summary>
    public double? Total { get; init; }

    /// <summary>Gets the used budget.</summary>
    public double? Used { get; init; }

    /// <summary>Gets the currency code.</summary>
    public string? CurrencyCode { get; init; }
}

/// <summary>The current period of a subscription.</summary>
public sealed class SubscriptionCurrentPeriod : DynatraceModel
{
    /// <summary>Gets the start time.</summary>
    public string? StartTime { get; init; }

    /// <summary>Gets the end time.</summary>
    public string? EndTime { get; init; }

    /// <summary>Gets the days remaining.</summary>
    public int? DaysRemaining { get; init; }
}

/// <summary>A subscription period.</summary>
public sealed class SubscriptionPeriod : DynatraceModel
{
    /// <summary>Gets the start time.</summary>
    public string? StartTime { get; init; }

    /// <summary>Gets the end time.</summary>
    public string? EndTime { get; init; }
}

/// <summary>A subscription capability.</summary>
public sealed class SubscriptionCapability : DynatraceModel
{
    /// <summary>Gets the key.</summary>
    public string? Key { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }
}

/// <summary>Usage of a subscription.</summary>
public sealed class SubscriptionUsageResponse : DynatraceModel
{
    /// <summary>Gets the usage items.</summary>
    public IReadOnlyList<SubscriptionUsageItem> Data { get; set; } = [];

    /// <summary>Gets the last modification time.</summary>
    public string? LastModifiedTime { get; init; }
}

/// <summary>A usage item.</summary>
public sealed class SubscriptionUsageItem : DynatraceModel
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

/// <summary>Cost of a subscription.</summary>
public sealed class SubscriptionCostResponse : DynatraceModel
{
    /// <summary>Gets the cost items.</summary>
    public IReadOnlyList<SubscriptionCostItem> Data { get; set; } = [];

    /// <summary>Gets the last modification time.</summary>
    public string? LastModifiedTime { get; init; }
}

/// <summary>A cost item.</summary>
public sealed class SubscriptionCostItem : DynatraceModel
{
    /// <summary>Gets the start time.</summary>
    public string? StartTime { get; init; }

    /// <summary>Gets the end time.</summary>
    public string? EndTime { get; init; }

    /// <summary>Gets the value.</summary>
    public double? Value { get; init; }

    /// <summary>Gets the currency code.</summary>
    public string? CurrencyCode { get; init; }

    /// <summary>Gets the last booking date.</summary>
    public string? LastBookingDate { get; init; }
}

/// <summary>Usage per environment.</summary>
public sealed class SubscriptionEnvironmentUsageResponse : DynatraceModel
{
    /// <summary>Gets the environments' usage.</summary>
    public IReadOnlyList<SubscriptionEnvironmentUsage> Data { get; set; } = [];

    /// <summary>Gets the last modification time.</summary>
    public string? LastModifiedTime { get; init; }
}

/// <summary>Usage of one environment.</summary>
public sealed class SubscriptionEnvironmentUsage : DynatraceModel
{
    /// <summary>Gets the environment identifier.</summary>
    public string? EnvironmentId { get; init; }

    /// <summary>Gets the usage items.</summary>
    public IReadOnlyList<SubscriptionUsageItem> Usage { get; set; } = [];
}

/// <summary>Cost per environment.</summary>
public sealed class SubscriptionEnvironmentCostResponse : DynatraceModel
{
    /// <summary>Gets the environments' cost.</summary>
    public IReadOnlyList<SubscriptionEnvironmentCost> Data { get; set; } = [];

    /// <summary>Gets the last modification time.</summary>
    public string? LastModifiedTime { get; init; }
}

/// <summary>Cost of one environment.</summary>
public sealed class SubscriptionEnvironmentCost : DynatraceModel
{
    /// <summary>Gets the environment identifier.</summary>
    public string? EnvironmentId { get; init; }

    /// <summary>Gets the cost items.</summary>
    public IReadOnlyList<SubscriptionEnvironmentCostItem> Cost { get; set; } = [];
}

/// <summary>An environment cost item.</summary>
public sealed class SubscriptionEnvironmentCostItem : DynatraceModel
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
}

/// <summary>A subscription event.</summary>
public sealed class SubscriptionEvent : DynatraceModel
{
    /// <summary>Gets the environment UUID.</summary>
    public string? EnvironmentUuid { get; init; }

    /// <summary>Gets the capability.</summary>
    public string? Capability { get; init; }

    /// <summary>Gets the date.</summary>
    public string? Date { get; init; }

    /// <summary>Gets the creation time.</summary>
    public string? CreatedAt { get; init; }

    /// <summary>Gets the severity.</summary>
    public string? Severity { get; init; }

    /// <summary>Gets the message.</summary>
    public string? Message { get; init; }

    /// <summary>Gets the event type; see <see cref="SubscriptionEventTypeValues"/>.</summary>
    public string? EventType { get; init; }

    /// <summary>Gets the notification level.</summary>
    public string? NotificationLevel { get; init; }
}

/// <summary>The cost forecast.</summary>
public sealed class SubscriptionForecast : DynatraceModel
{
    /// <summary>Gets the median forecast.</summary>
    public double? ForecastMedian { get; init; }

    /// <summary>Gets the lower bound.</summary>
    public double? ForecastLower { get; init; }

    /// <summary>Gets the upper bound.</summary>
    public double? ForecastUpper { get; init; }

    /// <summary>Gets the budget.</summary>
    public double? Budget { get; init; }

    /// <summary>Gets the forecast as a percentage of the budget.</summary>
    public double? ForecastBudgetPct { get; init; }

    /// <summary>Gets the date the budget is forecast to be reached.</summary>
    public string? ForecastBudgetDate { get; init; }

    /// <summary>Gets the time the forecast was created.</summary>
    public string? ForecastCreatedAt { get; init; }
}

/// <summary>Subscription event types.</summary>
public static class SubscriptionEventTypeValues
{
    /// <summary>Cost events.</summary>
    public const string Cost = "cost";

    /// <summary>Forecast events.</summary>
    public const string Forecast = "forecast";

    /// <summary>Budget events.</summary>
    public const string Budget = "budget";
}

internal sealed class SubscriptionListBody
{
    public IReadOnlyList<SubscriptionSummary> Data { get; set; } = [];
}
