using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.EnvironmentV1JsonContext;

namespace Dynatrace.Api.Client.Environment.V1;

/// <summary>OneAgents on hosts.</summary>
public sealed class OneAgentsClient
{
    private readonly PagedList<HostsPage<HostAgentInfo>, HostAgentInfo> _list;

    internal OneAgentsClient(DynatraceTransport transport)
        => _list = new(transport, "api/v1/oneagents", "EnvironmentV1.OneAgents.List", Ctx.Default.HostsPageHostAgentInfo);

    /// <summary>Lists the OneAgents on hosts, following all pages.</summary>
    /// <param name="query">The filters; sent with the first page only.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The hosts and their OneAgents.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<HostAgentInfo> ListAsync(OneAgentsQuery? query = null, CancellationToken cancellationToken = default)
        => _list.ListAsync((query ?? new OneAgentsQuery()).ToQuery, cancellationToken);

    /// <summary>Gets one page of OneAgents on hosts.</summary>
    /// <param name="query">The filters; sent with the first page only.</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<HostAgentInfo>> GetPageAsync(
        OneAgentsQuery? query = null, string? nextPageKey = null, CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, (query ?? new OneAgentsQuery()).ToQuery, cancellationToken);
}

/// <summary>Filters of <see cref="OneAgentsClient.ListAsync"/>.</summary>
public sealed class OneAgentsQuery
{
    /// <summary>Gets <c>includeDetails</c>.</summary>
    public bool? IncludeDetails { get; init; }

    /// <summary>Gets <c>startTimestamp</c>; instants are sent as epoch milliseconds, text verbatim.</summary>
    public DynatraceTime? StartTimestamp { get; init; }

    /// <summary>Gets <c>endTimestamp</c>; instants are sent as epoch milliseconds, text verbatim.</summary>
    public DynatraceTime? EndTimestamp { get; init; }

    /// <summary>Gets <c>relativeTime</c>; see <see cref="RelativeTimeValues"/>.</summary>
    public string? RelativeTime { get; init; }

    /// <summary>Gets the tags (repeated <c>tag</c>).</summary>
    public IReadOnlyList<string>? Tags { get; init; }

    /// <summary>Gets the host entity identifiers (repeated <c>entity</c>).</summary>
    public IReadOnlyList<string>? Entities { get; init; }

    /// <summary>Gets <c>managementZoneId</c>.</summary>
    public string? ManagementZoneId { get; init; }

    /// <summary>Gets <c>managementZone</c> (name).</summary>
    public string? ManagementZone { get; init; }

    /// <summary>Gets <c>networkZoneId</c>.</summary>
    public string? NetworkZoneId { get; init; }

    /// <summary>Gets <c>hostGroupId</c>.</summary>
    public string? HostGroupId { get; init; }

    /// <summary>Gets <c>hostGroupName</c>.</summary>
    public string? HostGroupName { get; init; }

    /// <summary>Gets <c>osType</c>; see <see cref="OsTypeValues"/>.</summary>
    public string? OsType { get; init; }

    /// <summary>Gets <c>availabilityState</c>; see <see cref="AvailabilityStateValues"/>.</summary>
    public string? AvailabilityState { get; init; }

    /// <summary>Gets <c>monitoringType</c>; see <see cref="MonitoringTypeValues"/>.</summary>
    public string? MonitoringType { get; init; }

    /// <summary>Gets <c>autoUpdateSetting</c>; see <see cref="AutoUpdateValues"/>.</summary>
    public string? AutoUpdateSetting { get; init; }

    /// <summary>Gets <c>updateStatus</c>; see <see cref="UpdateStatusValues"/>.</summary>
    public string? UpdateStatus { get; init; }

    internal QueryBuilder ToQuery()
        => new QueryBuilder()
            .Add("includeDetails", IncludeDetails)
            .AddUnixMilliseconds("startTimestamp", StartTimestamp)
            .AddUnixMilliseconds("endTimestamp", EndTimestamp)
            .Add("relativeTime", RelativeTime)
            .Add("tag", Tags)
            .Add("entity", Entities)
            .Add("managementZoneId", ManagementZoneId)
            .Add("managementZone", ManagementZone)
            .Add("networkZoneId", NetworkZoneId)
            .Add("hostGroupId", HostGroupId)
            .Add("hostGroupName", HostGroupName)
            .Add("osType", Empty(OsType))
            .Add("availabilityState", Empty(AvailabilityState))
            .Add("monitoringType", Empty(MonitoringType))
            .Add("autoUpdateSetting", Empty(AutoUpdateSetting))
            .Add("updateStatus", Empty(UpdateStatus));

    /// <summary>Enum filters are sent only when not empty.</summary>
    private static string? Empty(string? value) => string.IsNullOrEmpty(value) ? null : value;
}
