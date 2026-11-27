using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.ConfigurationV1JsonContext;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Problem notification operations.</summary>
public sealed class NotificationsClient
{
    private const string Path = "api/config/v1/notifications";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<ValuesPage<NotificationConfigStub>, NotificationConfigStub> _list;

    internal NotificationsClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "ConfigurationV1.Notifications.List", Ctx.Default.ValuesPageNotificationConfigStub);
    }

    /// <summary>Lists every notification configuration, following all pages.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The notification configurations' identifiers, names and types.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<NotificationConfigStub> ListAsync(CancellationToken cancellationToken = default)
        => _list.ListAsync(PagedList<ValuesPage<NotificationConfigStub>, NotificationConfigStub>.NoQuery, cancellationToken);

    /// <summary>Gets one page of notification configurations.</summary>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<NotificationConfigStub>> GetPageAsync(string? nextPageKey = null, CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, PagedList<ValuesPage<NotificationConfigStub>, NotificationConfigStub>.NoQuery, cancellationToken);

    /// <summary>
    /// Gets a notification configuration as the class for its <c>type</c> (for example
    /// <see cref="EmailNotificationConfig"/>); unknown types are read as <see cref="GenericNotificationConfig"/>.
    /// </summary>
    /// <param name="notificationId">The notification configuration identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The notification configuration.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<NotificationConfig> GetAsync(string notificationId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{Path}/{RequestUri.Segment(notificationId, nameof(notificationId))}", "ConfigurationV1.Notifications.Get"),
            Ctx.Default.NotificationConfig,
            cancellationToken);

    /// <summary>Deletes a notification configuration.</summary>
    /// <param name="notificationId">The notification configuration identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the configuration has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string notificationId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.Delete($"{Path}/{RequestUri.Segment(notificationId, nameof(notificationId))}", "ConfigurationV1.Notifications.Delete"),
            cancellationToken);
}
