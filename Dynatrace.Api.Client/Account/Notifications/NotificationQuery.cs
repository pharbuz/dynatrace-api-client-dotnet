namespace Dynatrace.Api.Client.Account.Notifications;

/// <summary>Filters, sorting and paging for <see cref="AccountNotificationsClient.ListAsync"/>; sent as the JSON request body.</summary>
public sealed class NotificationQuery
{
    /// <summary>Gets the start of the time range (<c>startDateTime</c>).</summary>
    public DynatraceTime? StartDateTime { get; init; }

    /// <summary>Gets the end of the time range (<c>endDateTime</c>).</summary>
    public DynatraceTime? EndDateTime { get; init; }

    /// <summary>Gets the notification types; see <see cref="NotificationTypeValues"/>.</summary>
    public IReadOnlyList<string>? Types { get; init; }

    /// <summary>Gets the severities; see <see cref="NotificationSeverityValues"/>.</summary>
    public IReadOnlyList<string>? Severities { get; init; }

    /// <summary>Gets the capabilities.</summary>
    public IReadOnlyList<string>? Capabilities { get; init; }

    /// <summary>Gets the environment identifiers.</summary>
    public IReadOnlyList<string>? Environments { get; init; }

    /// <summary>Gets the page number.</summary>
    public int? Page { get; init; }

    /// <summary>Gets the page size.</summary>
    public int? PageSize { get; init; }

    /// <summary>Gets the sort fields; see <see cref="NotificationSortFieldValues"/>.</summary>
    public IReadOnlyList<string>? Sorts { get; init; }
}
