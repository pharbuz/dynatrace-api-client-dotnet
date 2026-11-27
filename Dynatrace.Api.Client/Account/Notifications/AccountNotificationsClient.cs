using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Account.Notifications;

/// <summary>Account notification operations.</summary>
public sealed class AccountNotificationsClient
{
    private readonly DynatraceTransport _transport;
    private readonly string _path;

    internal AccountNotificationsClient(DynatraceTransport transport, string accountId)
    {
        _transport = transport;
        _path = $"v1/accounts/{accountId}/notifications";
    }

    /// <summary>Lists account notifications. The filters are sent as a JSON body with <c>POST</c>, as the API requires.</summary>
    /// <param name="query">Filters, sorting and paging; <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The notifications.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<NotificationList> ListAsync(NotificationQuery? query = null, CancellationToken cancellationToken = default)
    {
        query ??= new NotificationQuery();
        var body = new NotificationQueryBody
        {
            StartDateTime = query.StartDateTime,
            EndDateTime = query.EndDateTime,
            Types = NullIfEmpty(query.Types),
            Severities = NullIfEmpty(query.Severities),
            Capabilities = query.Capabilities,
            Environments = query.Environments,
            Page = query.Page,
            PageSize = query.PageSize,
            Sorts = NullIfEmpty(query.Sorts),
        };
        return _transport.SendJsonAsync(
            OperationRequest.WithJson(HttpMethod.Post, _path, "Account.Notifications.List", AccountJsonContext.Default.NotificationQueryBody, body),
            AccountJsonContext.Default.NotificationList,
            cancellationToken);
    }

    // Empty type, severity and sort lists are left out.
    private static IReadOnlyList<string>? NullIfEmpty(IReadOnlyList<string>? values) => values is { Count: > 0 } ? values : null;
}

internal sealed class NotificationQueryBody
{
    public DynatraceTime? StartDateTime { get; init; }

    public DynatraceTime? EndDateTime { get; init; }

    public IReadOnlyList<string>? Types { get; init; }

    public IReadOnlyList<string>? Severities { get; init; }

    public IReadOnlyList<string>? Capabilities { get; init; }

    public IReadOnlyList<string>? Environments { get; init; }

    public int? Page { get; init; }

    public int? PageSize { get; init; }

    public IReadOnlyList<string>? Sorts { get; init; }
}
