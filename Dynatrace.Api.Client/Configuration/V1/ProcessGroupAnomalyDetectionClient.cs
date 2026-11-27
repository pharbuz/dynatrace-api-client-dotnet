using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.ConfigurationV1JsonContext;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Process group anomaly detection operations.</summary>
public sealed class ProcessGroupAnomalyDetectionClient
{
    private const string Path = "api/config/v1/anomalyDetection/processGroups";
    private readonly DynatraceTransport _transport;

    internal ProcessGroupAnomalyDetectionClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Gets the anomaly detection configuration of a process group.</summary>
    /// <param name="processGroupId">The process group identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The configuration.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AnomalyDetectionPG> GetAsync(string processGroupId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(ItemPath(processGroupId), "ConfigurationV1.ProcessGroupAnomalyDetection.Get"),
            Ctx.Default.AnomalyDetectionPG,
            cancellationToken);

    /// <summary>Updates the anomaly detection configuration of a process group.</summary>
    /// <param name="processGroupId">The process group identifier.</param>
    /// <param name="configuration">The configuration; only <c>availabilityMonitoring</c> is sent.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the configuration has been updated.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateAsync(string processGroupId, AnomalyDetectionPG configuration, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            new DynatraceRequest(HttpMethod.Put, ItemPath(processGroupId), "ConfigurationV1.ProcessGroupAnomalyDetection.Update")
            {
                Content = Body(configuration),
            },
            cancellationToken);

    /// <summary>Validates an anomaly detection configuration for a process group.</summary>
    /// <param name="processGroupId">The process group identifier.</param>
    /// <param name="configuration">The configuration to validate.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the configuration is valid.</returns>
    /// <exception cref="DynatraceApiException">The configuration is invalid or Dynatrace returned another error status.</exception>
    public Task ValidateAsync(string processGroupId, AnomalyDetectionPG configuration, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            new DynatraceRequest(HttpMethod.Post, $"{ItemPath(processGroupId)}/validator", "ConfigurationV1.ProcessGroupAnomalyDetection.Validate")
            {
                Content = Body(configuration),
            },
            cancellationToken);

    /// <summary>Deletes the anomaly detection configuration of a process group (turns availability monitoring off).</summary>
    /// <param name="processGroupId">The process group identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the configuration has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string processGroupId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.Delete(ItemPath(processGroupId), "ConfigurationV1.ProcessGroupAnomalyDetection.Delete"), cancellationToken);

    private static Func<HttpContent> Body(AnomalyDetectionPG configuration)
        => ModelBody.From(configuration, Ctx.Default.AnomalyDetectionPG, node => ModelBody.KeepOnly(node, "availabilityMonitoring"));

    private static string ItemPath(string processGroupId) => $"{Path}/{RequestUri.Segment(processGroupId, nameof(processGroupId))}";
}
