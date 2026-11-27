using System.Text.Json.Nodes;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Dynatrace.Api.Client.Internal.Serialization;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.ConfigurationV1JsonContext;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Maintenance window operations.</summary>
public sealed class MaintenanceWindowsClient
{
    private const string Path = "api/config/v1/maintenanceWindows";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<ValuesPage<MaintenanceWindowStub>, MaintenanceWindowStub> _list;

    internal MaintenanceWindowsClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "ConfigurationV1.MaintenanceWindows.List", Ctx.Default.ValuesPageMaintenanceWindowStub);
    }

    /// <summary>Lists every maintenance window, following all pages.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The maintenance windows' identifiers and names.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<MaintenanceWindowStub> ListAsync(CancellationToken cancellationToken = default)
        => _list.ListAsync(PagedList<ValuesPage<MaintenanceWindowStub>, MaintenanceWindowStub>.NoQuery, cancellationToken);

    /// <summary>Gets one page of maintenance windows.</summary>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<MaintenanceWindowStub>> GetPageAsync(string? nextPageKey = null, CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, PagedList<ValuesPage<MaintenanceWindowStub>, MaintenanceWindowStub>.NoQuery, cancellationToken);

    /// <summary>Gets a maintenance window.</summary>
    /// <param name="maintenanceWindowId">The maintenance window identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The maintenance window.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<MaintenanceWindow> GetAsync(string maintenanceWindowId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(ItemPath(maintenanceWindowId, nameof(maintenanceWindowId)), "ConfigurationV1.MaintenanceWindows.Get"),
            Ctx.Default.MaintenanceWindow,
            cancellationToken);

    /// <summary>Creates a maintenance window (POST); its metadata is not sent.</summary>
    /// <param name="maintenanceWindow">The maintenance window.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The new maintenance window's identifier and name.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<EntityShortRepresentation> CreateAsync(MaintenanceWindow maintenanceWindow, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            new DynatraceRequest(HttpMethod.Post, Path, "ConfigurationV1.MaintenanceWindows.Create") { Content = Body(maintenanceWindow) },
            Ctx.Default.EntityShortRepresentation,
            cancellationToken);

    /// <summary>Creates a maintenance window from its parts.</summary>
    /// <param name="name">The name.</param>
    /// <param name="description">The description.</param>
    /// <param name="windowType">The type, <c>PLANNED</c> or <c>UNPLANNED</c>.</param>
    /// <param name="suppression">The suppression, for example <c>DETECT_PROBLEMS_AND_ALERT</c>.</param>
    /// <param name="schedule">The schedule, for example from <see cref="Schedule.Create"/>.</param>
    /// <param name="maintenanceWindowId">An identifier to create the window with, or <see langword="null"/>.</param>
    /// <param name="suppressSyntheticMonitorsExecution">Whether synthetic monitors stop running during the window.</param>
    /// <param name="scope">The scope, or <see langword="null"/> for the whole environment.</param>
    /// <param name="recurrence">A recurrence that replaces the schedule's own, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created maintenance window.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<MaintenanceWindowCreated> CreateAsync(
        string name,
        string description,
        string windowType,
        string suppression,
        Schedule schedule,
        string? maintenanceWindowId = null,
        bool suppressSyntheticMonitorsExecution = false,
        Scope? scope = null,
        Recurrence? recurrence = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(schedule);
        var window = new MaintenanceWindow
        {
            Id = maintenanceWindowId,
            Name = name,
            Description = description,
            Type = windowType,
            Suppression = suppression,
            SuppressSyntheticMonitorsExecution = suppressSyntheticMonitorsExecution,
            Schedule = recurrence is null
                ? schedule
                : new Schedule
                {
                    RecurrenceType = schedule.RecurrenceType,
                    Recurrence = recurrence,
                    StartTime = schedule.StartTime,
                    EndTime = schedule.EndTime,
                    ZoneId = schedule.ZoneId,
                },
            Scope = scope,
        };
        return _transport.SendJsonAsync(
            new DynatraceRequest(HttpMethod.Post, Path, "ConfigurationV1.MaintenanceWindows.Create") { Content = Body(window) },
            Ctx.Default.MaintenanceWindowCreated,
            cancellationToken);
    }

    /// <summary>Updates the maintenance window with the identifier of <paramref name="maintenanceWindow"/> (PUT).</summary>
    /// <param name="maintenanceWindow">The maintenance window; <see cref="MaintenanceWindow.Id"/> is required.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The identifier and name when Dynatrace created the window, otherwise <see langword="null"/>.</returns>
    /// <exception cref="ArgumentException">The maintenance window has no identifier.</exception>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<EntityShortRepresentation?> UpdateAsync(MaintenanceWindow maintenanceWindow, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(maintenanceWindow);
        return _transport.SendOptionalJsonAsync(
            new DynatraceRequest(HttpMethod.Put, ItemPath(maintenanceWindow.Id!, nameof(maintenanceWindow)), "ConfigurationV1.MaintenanceWindows.Update")
            {
                Content = Body(maintenanceWindow),
            },
            Ctx.Default.EntityShortRepresentation,
            cancellationToken);
    }

    /// <summary>
    /// Validates a maintenance window: against <c>…/{id}/validator</c> when it has an identifier, otherwise against
    /// <c>…/validator</c>.
    /// </summary>
    /// <param name="maintenanceWindow">The maintenance window to validate.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the maintenance window is valid.</returns>
    /// <exception cref="DynatraceApiException">The window is invalid or Dynatrace returned another error status.</exception>
    public Task ValidateAsync(MaintenanceWindow maintenanceWindow, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(maintenanceWindow);
        var path = string.IsNullOrEmpty(maintenanceWindow.Id)
            ? $"{Path}/validator"
            : $"{ItemPath(maintenanceWindow.Id, nameof(maintenanceWindow))}/validator";
        return _transport.SendAsync(
            new DynatraceRequest(HttpMethod.Post, path, "ConfigurationV1.MaintenanceWindows.Validate") { Content = Body(maintenanceWindow) },
            cancellationToken);
    }

    /// <summary>Deletes a maintenance window.</summary>
    /// <param name="maintenanceWindowId">The maintenance window identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the maintenance window has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string maintenanceWindowId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.Delete(ItemPath(maintenanceWindowId, nameof(maintenanceWindowId)), "ConfigurationV1.MaintenanceWindows.Delete"),
            cancellationToken);

    /// <summary>
    /// The request body: no metadata and no recurrence for <c>ONCE</c> schedules; an unset
    /// <c>tagCombination</c> is left out like every null member.
    /// </summary>
    internal static Func<HttpContent> Body(MaintenanceWindow maintenanceWindow)
        => ModelBody.From(maintenanceWindow, Ctx.Default.MaintenanceWindow, node =>
        {
            ModelBody.KeepOnly(node, "id", "name", "description", "type", "suppression", "suppressSyntheticMonitorsExecution", "schedule", "scope");
            if (node["schedule"] is JsonObject schedule && schedule["recurrenceType"]?.GetValue<string>() == "ONCE")
            {
                schedule.Remove("recurrence");
            }
        });

    private static string ItemPath(string id, string parameterName) => $"{Path}/{RequestUri.Segment(id, parameterName)}";
}
