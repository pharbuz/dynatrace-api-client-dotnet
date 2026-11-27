using System.Text.Json.Serialization.Metadata;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.ConfigurationV1JsonContext;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>
/// OneAgent configuration operations: environment-wide, per host group and per host.
/// </summary>
public sealed class OneAgentClient
{
    private const string EnvironmentAutoUpdatePath = "api/config/v1/hosts/autoupdate";
    private const string HostGroupsPath = "api/config/v1/hostgroups";
    private const string HostsPath = "api/config/v1/hosts";
    private static readonly string[] AutoUpdateKeys = ["setting", "version", "updateWindows", "effectiveVersion"];
    private readonly DynatraceTransport _transport;

    internal OneAgentClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Gets the environment-wide OneAgent auto-update configuration.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The configuration.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<EnvironmentAutoUpdateConfig> GetEnvironmentAutoUpdateAsync(CancellationToken cancellationToken = default)
        => Get(EnvironmentAutoUpdatePath, "ConfigurationV1.OneAgent.GetEnvironmentAutoUpdate", Ctx.Default.EnvironmentAutoUpdateConfig, cancellationToken);

    /// <summary>Gets the environment-wide technology monitoring settings (<c>GET /api/config/v1/technologies</c>).</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The technologies.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<TechMonitoringList> GetEnvironmentTechnologiesAsync(CancellationToken cancellationToken = default)
        => Get("api/config/v1/technologies", "ConfigurationV1.OneAgent.GetEnvironmentTechnologies", Ctx.Default.TechMonitoringList, cancellationToken);

    /// <summary>Updates the environment-wide OneAgent auto-update configuration.</summary>
    /// <param name="configuration">The configuration; <c>setting</c>, <c>version</c> and <c>updateWindows</c> are sent.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the configuration has been updated.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateEnvironmentAutoUpdateAsync(EnvironmentAutoUpdateConfig configuration, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            Write(HttpMethod.Put, EnvironmentAutoUpdatePath, "ConfigurationV1.OneAgent.UpdateEnvironmentAutoUpdate", EnvironmentBody(configuration)),
            cancellationToken);

    /// <summary>Validates an environment-wide auto-update configuration.</summary>
    /// <param name="configuration">The configuration to validate.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns><see langword="true"/> when Dynatrace accepts it; <see langword="false"/> when it returns an error status.</returns>
    public Task<bool> IsValidEnvironmentAutoUpdateAsync(EnvironmentAutoUpdateConfig configuration, CancellationToken cancellationToken = default)
        => IsValidAsync(
            Write(HttpMethod.Post, $"{EnvironmentAutoUpdatePath}/validator", "ConfigurationV1.OneAgent.ValidateEnvironmentAutoUpdate", EnvironmentBody(configuration)),
            cancellationToken);

    /// <summary>Gets the OneAgent configuration of a host group.</summary>
    /// <param name="hostGroupId">The host group identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The configuration.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<OneAgentHostGroupConfig> GetHostGroupAsync(string hostGroupId, CancellationToken cancellationToken = default)
        => Get(HostGroupPath(hostGroupId), "ConfigurationV1.OneAgent.GetHostGroup", Ctx.Default.OneAgentHostGroupConfig, cancellationToken);

    /// <summary>Gets the OneAgent auto-update configuration of a host group.</summary>
    /// <param name="hostGroupId">The host group identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The configuration.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<HostGroupAutoUpdateConfig> GetHostGroupAutoUpdateAsync(string hostGroupId, CancellationToken cancellationToken = default)
        => Get($"{HostGroupPath(hostGroupId)}/autoupdate", "ConfigurationV1.OneAgent.GetHostGroupAutoUpdate", Ctx.Default.HostGroupAutoUpdateConfig, cancellationToken);

    /// <summary>Updates the OneAgent auto-update configuration of a host group.</summary>
    /// <param name="hostGroupId">The host group identifier.</param>
    /// <param name="configuration">The configuration; <c>setting</c>, <c>version</c>, <c>updateWindows</c> and <c>effectiveVersion</c> are sent.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the configuration has been updated.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateHostGroupAutoUpdateAsync(string hostGroupId, HostGroupAutoUpdateConfig configuration, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            Write(
                HttpMethod.Put,
                $"{HostGroupPath(hostGroupId)}/autoupdate",
                "ConfigurationV1.OneAgent.UpdateHostGroupAutoUpdate",
                ModelBody.From(configuration, Ctx.Default.HostGroupAutoUpdateConfig, node => ModelBody.KeepOnly(node, AutoUpdateKeys))),
            cancellationToken);

    /// <summary>Validates an auto-update configuration for a host group.</summary>
    /// <param name="hostGroupId">The host group identifier.</param>
    /// <param name="configuration">The configuration to validate.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns><see langword="true"/> when Dynatrace accepts it; <see langword="false"/> when it returns an error status.</returns>
    public Task<bool> IsValidHostGroupAutoUpdateAsync(string hostGroupId, HostGroupAutoUpdateConfig configuration, CancellationToken cancellationToken = default)
        => IsValidAsync(
            Write(
                HttpMethod.Post,
                $"{HostGroupPath(hostGroupId)}/autoupdate/validator",
                "ConfigurationV1.OneAgent.ValidateHostGroupAutoUpdate",
                ModelBody.From(configuration, Ctx.Default.HostGroupAutoUpdateConfig, node => ModelBody.KeepOnly(node, AutoUpdateKeys))),
            cancellationToken);

    /// <summary>Gets the OneAgent configuration of a host.</summary>
    /// <param name="hostId">The host identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The configuration.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<HostConfig> GetHostAsync(string hostId, CancellationToken cancellationToken = default)
        => Get(HostPath(hostId), "ConfigurationV1.OneAgent.GetHost", Ctx.Default.HostConfig, cancellationToken);

    /// <summary>Gets the OneAgent auto-update configuration of a host.</summary>
    /// <param name="hostId">The host identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The configuration.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<HostAutoUpdateConfig> GetHostAutoUpdateAsync(string hostId, CancellationToken cancellationToken = default)
        => Get($"{HostPath(hostId)}/autoupdate", "ConfigurationV1.OneAgent.GetHostAutoUpdate", Ctx.Default.HostAutoUpdateConfig, cancellationToken);

    /// <summary>Gets the OneAgent monitoring configuration of a host.</summary>
    /// <param name="hostId">The host identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The configuration.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<MonitoringConfig> GetHostMonitoringAsync(string hostId, CancellationToken cancellationToken = default)
        => Get($"{HostPath(hostId)}/monitoring", "ConfigurationV1.OneAgent.GetHostMonitoring", Ctx.Default.MonitoringConfig, cancellationToken);

    /// <summary>Gets the technology monitoring settings of a host.</summary>
    /// <param name="hostId">The host identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The technologies.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<TechMonitoringList> GetHostTechnologiesAsync(string hostId, CancellationToken cancellationToken = default)
        => Get($"{HostPath(hostId)}/technologies", "ConfigurationV1.OneAgent.GetHostTechnologies", Ctx.Default.TechMonitoringList, cancellationToken);

    /// <summary>Updates the OneAgent auto-update configuration of a host.</summary>
    /// <param name="hostId">The host identifier.</param>
    /// <param name="configuration">The configuration; <c>setting</c>, <c>version</c>, <c>updateWindows</c> and <c>effectiveVersion</c> are sent.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the configuration has been updated.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateHostAutoUpdateAsync(string hostId, HostAutoUpdateConfig configuration, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            Write(HttpMethod.Put, $"{HostPath(hostId)}/autoupdate", "ConfigurationV1.OneAgent.UpdateHostAutoUpdate", HostAutoUpdateBody(configuration)),
            cancellationToken);

    /// <summary>Updates the OneAgent monitoring configuration of a host.</summary>
    /// <param name="hostId">The host identifier.</param>
    /// <param name="configuration">The configuration; <c>monitoringEnabled</c> (as a JSON boolean) and <c>monitoringMode</c> are sent.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the configuration has been updated.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateHostMonitoringAsync(string hostId, MonitoringConfig configuration, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            Write(HttpMethod.Put, $"{HostPath(hostId)}/monitoring", "ConfigurationV1.OneAgent.UpdateHostMonitoring", MonitoringBody(configuration)),
            cancellationToken);

    /// <summary>Validates an auto-update configuration for a host.</summary>
    /// <param name="hostId">The host identifier.</param>
    /// <param name="configuration">The configuration to validate.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns><see langword="true"/> when Dynatrace accepts it; <see langword="false"/> when it returns an error status.</returns>
    public Task<bool> IsValidHostAutoUpdateAsync(string hostId, HostAutoUpdateConfig configuration, CancellationToken cancellationToken = default)
        => IsValidAsync(
            Write(HttpMethod.Post, $"{HostPath(hostId)}/autoupdate/validator", "ConfigurationV1.OneAgent.ValidateHostAutoUpdate", HostAutoUpdateBody(configuration)),
            cancellationToken);

    /// <summary>Validates a monitoring configuration for a host.</summary>
    /// <param name="hostId">The host identifier.</param>
    /// <param name="configuration">The configuration to validate.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns><see langword="true"/> when Dynatrace accepts it; <see langword="false"/> when it returns an error status.</returns>
    public Task<bool> IsValidHostMonitoringAsync(string hostId, MonitoringConfig configuration, CancellationToken cancellationToken = default)
        => IsValidAsync(
            Write(HttpMethod.Post, $"{HostPath(hostId)}/monitoring/validator", "ConfigurationV1.OneAgent.ValidateHostMonitoring", MonitoringBody(configuration)),
            cancellationToken);

    private static Func<HttpContent> EnvironmentBody(EnvironmentAutoUpdateConfig configuration)
        => ModelBody.From(configuration, Ctx.Default.EnvironmentAutoUpdateConfig, node => ModelBody.KeepOnly(node, "setting", "version", "updateWindows"));

    private static Func<HttpContent> HostAutoUpdateBody(HostAutoUpdateConfig configuration)
        => ModelBody.From(configuration, Ctx.Default.HostAutoUpdateConfig, node => ModelBody.KeepOnly(node, AutoUpdateKeys));

    private static Func<HttpContent> MonitoringBody(MonitoringConfig configuration)
        => ModelBody.From(configuration, Ctx.Default.MonitoringConfig, node => ModelBody.KeepOnly(node, "monitoringEnabled", "monitoringMode"));

    private static DynatraceRequest Write(HttpMethod method, string path, string operation, Func<HttpContent> content)
        => new(method, path, operation) { Content = content };

    private static string HostGroupPath(string hostGroupId) => $"{HostGroupsPath}/{RequestUri.Segment(hostGroupId, nameof(hostGroupId))}";

    private static string HostPath(string hostId) => $"{HostsPath}/{RequestUri.Segment(hostId, nameof(hostId))}";

    private Task<T> Get<T>(string path, string operation, JsonTypeInfo<T> typeInfo, CancellationToken cancellationToken)
        => _transport.SendJsonAsync(OperationRequest.Get(path, operation), typeInfo, cancellationToken);

    /// <summary>Any error status means "not valid"; cancellation and transport failures still throw.</summary>
    private async Task<bool> IsValidAsync(DynatraceRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await _transport.SendAsync(request, cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (DynatraceApiException)
        {
            return false;
        }
    }
}
