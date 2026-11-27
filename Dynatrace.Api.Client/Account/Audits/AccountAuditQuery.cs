namespace Dynatrace.Api.Client.Account.Audits;

/// <summary>Filters for <see cref="AccountAuditsClient.ListAsync"/>.</summary>
public sealed class AccountAuditQuery
{
    /// <summary>Gets the start of the time range (<c>startTime</c>).</summary>
    public DynatraceTime? StartTime { get; init; }

    /// <summary>Gets the end of the time range (<c>endTime</c>).</summary>
    public DynatraceTime? EndTime { get; init; }

    /// <summary>Gets additional fields to return; sent comma-joined as <c>addFields</c> when not empty.</summary>
    public IReadOnlyList<string>? AddFields { get; init; }

    /// <summary>Gets the filter expression (<c>filter</c>).</summary>
    public string? Filter { get; init; }

    /// <summary>Gets the maximum number of events (<c>limit</c>).</summary>
    public int? Limit { get; init; }

    /// <summary>Gets the scan limit in gigabytes (<c>scanLimitGigabyte</c>).</summary>
    public int? ScanLimitGigabyte { get; init; }

    /// <summary>Gets the result size limit in megabytes (<c>resultSizeLimitMegabyte</c>).</summary>
    public int? ResultSizeLimitMegabyte { get; init; }
}
