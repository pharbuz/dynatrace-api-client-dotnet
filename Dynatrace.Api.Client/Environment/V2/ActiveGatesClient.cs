using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.EnvironmentV2JsonContext;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>ActiveGates.</summary>
public sealed class ActiveGatesClient
{
    private const string Path = "api/v2/activeGates";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<ActiveGatesPage<ActiveGate>, ActiveGate> _list;

    internal ActiveGatesClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "EnvironmentV2.ActiveGates.List", Ctx.Default.ActiveGatesPageActiveGate);
    }

    /// <summary>Lists ActiveGates, following all pages.</summary>
    /// <param name="query">The filters; sent with the first page only.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The ActiveGates.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<ActiveGate> ListAsync(ActiveGatesQuery? query = null, CancellationToken cancellationToken = default)
        => _list.ListAsync((query ?? new ActiveGatesQuery()).ToQuery, cancellationToken);

    /// <summary>Gets one page of ActiveGates.</summary>
    /// <param name="query">The filters; sent with the first page only.</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<ActiveGate>> GetPageAsync(ActiveGatesQuery? query = null, string? nextPageKey = null, CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, (query ?? new ActiveGatesQuery()).ToQuery, cancellationToken);

    /// <summary>Gets an ActiveGate.</summary>
    /// <param name="activeGateId">The ActiveGate identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The ActiveGate.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ActiveGate> GetAsync(string activeGateId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{Path}/{RequestUri.Segment(activeGateId, nameof(activeGateId))}", "EnvironmentV2.ActiveGates.Get"),
            Ctx.Default.ActiveGate,
            cancellationToken);
}

/// <summary>Filters of <see cref="ActiveGatesClient.ListAsync"/>.</summary>
public sealed class ActiveGatesQuery
{
    /// <summary>Gets <c>hostname</c>.</summary>
    public string? Hostname { get; init; }

    /// <summary>Gets <c>osType</c>; see <see cref="OsTypeValues"/>.</summary>
    public string? OsType { get; init; }

    /// <summary>Gets <c>networkAddress</c>.</summary>
    public string? NetworkAddress { get; init; }

    /// <summary>Gets the ActiveGate type, sent as <c>ActivegateType</c>; see <see cref="ActivegateTypeValues"/>.</summary>
    public string? ActiveGateType { get; init; }

    /// <summary>Gets <c>networkZone</c>.</summary>
    public string? NetworkZone { get; init; }

    /// <summary>Gets <c>updateStatus</c>; see <see cref="UpdateStatusValues"/>.</summary>
    public string? UpdateStatus { get; init; }

    /// <summary>Gets <c>versionCompareType</c>; see <see cref="VersionCompareTypeValues"/>.</summary>
    public string? VersionCompareType { get; init; }

    /// <summary>Gets <c>version</c>.</summary>
    public string? Version { get; init; }

    /// <summary>Gets <c>autoUpdate</c>; see <see cref="AutoUpdateValues"/>.</summary>
    public string? AutoUpdate { get; init; }

    /// <summary>Gets <c>group</c>.</summary>
    public string? Group { get; init; }

    /// <summary>Gets <c>online</c>.</summary>
    public bool? Online { get; init; }

    /// <summary>Gets the enabled modules (repeated <c>enabledModule</c>); see <see cref="ModuleValues"/>.</summary>
    public IReadOnlyList<string>? EnabledModules { get; init; }

    /// <summary>Gets the disabled modules (repeated <c>disabledModule</c>); see <see cref="ModuleValues"/>.</summary>
    public IReadOnlyList<string>? DisabledModules { get; init; }

    internal QueryBuilder ToQuery()
        => new QueryBuilder()
            .Add("hostname", Hostname)
            .Add("osType", OsType)
            .Add("networkAddress", NetworkAddress)
            .Add("ActivegateType", ActiveGateType)
            .Add("networkZone", NetworkZone)
            .Add("updateStatus", UpdateStatus)
            .Add("versionCompareType", VersionCompareType)
            .Add("version", Version)
            .Add("autoUpdate", AutoUpdate)
            .Add("group", Group)
            .Add("online", Online)
            .Add("enabledModule", EnabledModules)
            .Add("disabledModule", DisabledModules);
}
