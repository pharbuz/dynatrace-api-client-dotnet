namespace Dynatrace.Api.Client.Account.Iam;

/// <summary>A page of account limits.</summary>
public sealed class AccountLimitsPage : DynatraceModel
{
    /// <summary>Gets the page size.</summary>
    public int? PageSize { get; init; }

    /// <summary>Gets the page number.</summary>
    public int? PageNumber { get; init; }

    /// <summary>Gets the total number of limits.</summary>
    public int? Total { get; init; }

    /// <summary>Gets the limits.</summary>
    public IReadOnlyList<AccountLimit> Results { get; set; } = [];
}

/// <summary>One account limit.</summary>
public sealed class AccountLimit : DynatraceModel
{
    /// <summary>Gets the current value.</summary>
    public double? CurrentValue { get; init; }

    /// <summary>Gets the limit type.</summary>
    public string? LimitType { get; init; }

    /// <summary>Gets the limit value.</summary>
    public double? LimitValue { get; init; }
}
