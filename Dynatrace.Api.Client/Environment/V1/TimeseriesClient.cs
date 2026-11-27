using System.Text.Json.Nodes;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Environment.V1;

/// <summary>Custom metric registration.</summary>
public sealed class TimeseriesClient
{
    private readonly DynatraceTransport _transport;

    internal TimeseriesClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Registers a custom metric (<c>PUT /api/v1/timeseries/{metricId}</c>).</summary>
    /// <param name="metricId">The metric identifier, for example <c>custom:host.temperature</c>.</param>
    /// <param name="registration">The metric definition.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the metric has been registered.</returns>
    /// <exception cref="ArgumentException">The unit is not one of <see cref="TimeseriesUnitValues"/>.</exception>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task RegisterAsync(string metricId, TimeseriesRegistration registration, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(registration);
        var path = $"api/v1/timeseries/{RequestUri.Segment(metricId, nameof(metricId))}";
        var unit = string.IsNullOrEmpty(registration.Unit) ? null : registration.Unit;
        if (unit is not null && !TimeseriesUnitValues.All.Contains(unit))
        {
            throw new ArgumentException($"'{unit}' is not a valid timeseries unit.", nameof(registration));
        }

        var body = new JsonObject()
            .Set("displayName", registration.DisplayName)
            .Set("unit", unit)
            .Set("dimensions", JsonBody.Strings(registration.Dimensions))
            .Set("types", JsonBody.Strings(registration.Technologies));
        return _transport.SendAsync(
            new DynatraceRequest(HttpMethod.Put, path, "EnvironmentV1.Timeseries.Register") { Content = ModelBody.Content(body) },
            cancellationToken);
    }
}
