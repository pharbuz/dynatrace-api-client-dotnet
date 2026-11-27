namespace Dynatrace.Api.Client.Account.Notifications;

/// <summary>A page of account notifications.</summary>
public sealed class NotificationList : DynatraceModel
{
    /// <summary>Gets the notifications.</summary>
    public IReadOnlyList<Notification> Records { get; set; } = [];

    /// <summary>Gets the total number of matching notifications.</summary>
    public int? TotalRecordCount { get; init; }

    /// <summary>Gets a value indicating whether another page exists.</summary>
    public bool? HasNextPage { get; init; }
}

/// <summary>One account notification.</summary>
public sealed class Notification : DynatraceModel
{
    /// <summary>Gets the notification key.</summary>
    public string? Key { get; init; }

    /// <summary>Gets the account UUID.</summary>
    public string? AccountUuid { get; init; }

    /// <summary>Gets the message.</summary>
    public string? Message { get; init; }

    /// <summary>Gets the severity; see <see cref="NotificationSeverityValues"/>.</summary>
    public string? Severity { get; init; }

    /// <summary>Gets the notification type as returned by the API.</summary>
    public string? Type { get; init; }

    /// <summary>Gets type-specific details.</summary>
    public NotificationDetails? Details { get; init; }

    /// <summary>Gets the notification date as returned by the API.</summary>
    public string? Date { get; init; }
}

/// <summary>Type-specific notification details.</summary>
public sealed class NotificationDetails : DynatraceModel
{
    /// <summary>Gets the affected environments.</summary>
    public IReadOnlyList<string>? Environments { get; init; }

    /// <summary>Gets the affected capabilities.</summary>
    public IReadOnlyList<string>? Capabilities { get; init; }

    /// <summary>Gets a value indicating whether all environments are affected.</summary>
    public bool? AllEnvironments { get; init; }

    /// <summary>Gets a value indicating whether all capabilities are affected.</summary>
    public bool? AllCapabilities { get; init; }

    /// <summary>Gets the environment UUID (key events).</summary>
    public string? EnvironmentUuid { get; init; }

    /// <summary>Gets the key name (key events).</summary>
    public string? KeyName { get; init; }
}

/// <summary>Notification types.</summary>
public static class NotificationTypeValues
{
    /// <summary>Forecast notification.</summary>
    public const string Forecast = "FORECAST";

    /// <summary>Budget notification.</summary>
    public const string Budget = "BUDGET";

    /// <summary>Cost notification.</summary>
    public const string Cost = "COST";

    /// <summary>Customer-managed key revoked.</summary>
    public const string ByokRevoked = "BYOK_REVOKED";

    /// <summary>Customer-managed key activated.</summary>
    public const string ByokActivated = "BYOK_ACTIVATED";
}

/// <summary>Notification severities.</summary>
public static class NotificationSeverityValues
{
    /// <summary>Severe.</summary>
    public const string Severe = "SEVERE";

    /// <summary>Warning.</summary>
    public const string Warn = "WARN";

    /// <summary>Information.</summary>
    public const string Info = "INFO";
}

/// <summary>Notification sort fields.</summary>
public static class NotificationSortFieldValues
{
    /// <summary>By type, ascending.</summary>
    public const string Type = "type";

    /// <summary>By type, descending.</summary>
    public const string TypeDescending = "-type";

    /// <summary>By date, ascending.</summary>
    public const string Date = "date";

    /// <summary>By date, descending.</summary>
    public const string DateDescending = "-date";
}
