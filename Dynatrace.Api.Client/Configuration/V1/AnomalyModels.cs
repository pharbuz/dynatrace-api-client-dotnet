using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Represents an availability monitoring process group.</summary>
public sealed class AvailabilityMonitoringPG : DynatraceModel
{
    /// <summary>Gets <c>method</c>.</summary>
    [JsonRequired]
    public string? Method { get; init; }

    /// <summary>Gets <c>minimumThreshold</c>.</summary>
    public long? MinimumThreshold { get; init; }
}

/// <summary>Represents an anomaly detection process group.</summary>
public sealed class AnomalyDetectionPG : DynatraceModel
{
    /// <summary>Gets <c>availabilityMonitoring</c>.</summary>
    public AvailabilityMonitoringPG? AvailabilityMonitoring { get; init; }

    /// <summary>
    /// Creates a configuration: the minimum threshold is used only with
    /// <c>MINIMUM_THRESHOLD</c>.
    /// </summary>
    /// <param name="method">The method; see <see cref="AvailabilityMonitoringMethodValues"/>.</param>
    /// <param name="minimumThreshold">The minimum number of processes for <c>MINIMUM_THRESHOLD</c>.</param>
    /// <returns>The configuration.</returns>
    public static AnomalyDetectionPG Create(string method, long? minimumThreshold = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(method);
        return new()
        {
            AvailabilityMonitoring = new AvailabilityMonitoringPG
            {
                Method = method,
                MinimumThreshold = method == AvailabilityMonitoringMethodValues.MinimumThreshold ? minimumThreshold : null,
            },
        };
    }
}
