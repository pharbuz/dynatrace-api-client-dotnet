using System.Globalization;
using System.Text.Json.Nodes;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Environment.V1;

/// <summary>Custom device push operations.</summary>
public sealed class CustomDevicesClient
{
    private const string CreationTimestampMarker = "configuration.Creation timestamp is:";
    private const string TooOldMarker = "Data point timestamp is too far in the past";
    private readonly DynatraceTransport _transport;

    internal CustomDevicesClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Creates or updates a custom device and pushes its data points.</summary>
    /// <param name="message">The device and its series.</param>
    /// <param name="onlyValidDataPoints">
    /// When Dynatrace rejects data points as too old, remove them from <paramref name="message"/> (older than the
    /// creation time Dynatrace reports, or than now − 59 minutes), log a warning and push once more.
    /// </param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when Dynatrace has accepted the push.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public async Task PushAsync(CustomDevicePushMessage message, bool onlyValidDataPoints = false, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);
        try
        {
            await _transport.SendAsync(Request(message), cancellationToken).ConfigureAwait(false);
        }
        catch (DynatraceApiException exception) when (onlyValidDataPoints && TryGetCutoff(exception, out var cutoff))
        {
            HttpLog.InvalidDataPointsRemoved(_transport.Logger, cutoff);
            foreach (var series in message.Series)
            {
                var kept = series.DataPoints.Where(point => point.Timestamp >= cutoff).ToList();
                series.DataPoints.Clear();
                foreach (var point in kept)
                {
                    series.DataPoints.Add(point);
                }
            }

            await _transport.SendAsync(Request(message), cancellationToken).ConfigureAwait(false);
        }
    }

    internal static JsonObject Body(CustomDevicePushMessage message)
        => new JsonObject()
            .Set("displayName", message.DisplayName)
            .Set("group", message.Group)
            .Set("ipAddresses", JsonBody.Strings(message.IpAddresses))
            .Set("listenPorts", JsonBody.Array(message.ListenPorts, port => JsonValue.Create(port)))
            .Set("type", message.Technology)
            .Set("favicon", message.Favicon)
            .Set("configUrl", message.ConfigUrl)
            .Set("properties", JsonBody.Map(message.Properties))
            .Set("tags", JsonBody.Strings(message.Tags))
            .Set("series", message.Series.Count == 0 ? null : JsonBody.Array(message.Series, Series))
            .Set("hostNames", JsonBody.Strings(message.HostNames));

    private static JsonObject Series(EntityTimeseriesData series)
        => new JsonObject()
            .Set("timeseriesId", series.TimeseriesId)
            .Set("dimensions", JsonBody.Map(series.Dimensions))
            .Set("dataPoints", JsonBody.Array(
                series.DataPoints,
                point => new JsonArray(JsonValue.Create(JsonBody.Milliseconds(point.Timestamp)), JsonValue.Create(point.Value))));

    private static DynatraceRequest Request(CustomDevicePushMessage message)
        => new(HttpMethod.Post, $"api/v1/entity/infrastructure/custom/{RequestUri.Segment(message.DeviceId, nameof(message))}", "EnvironmentV1.CustomDevices.Push")
        {
            Content = ModelBody.Content(Body(message)),
        };

    /// <summary>The error text names the creation time (ms) or says the points are too old (now − 59 minutes).</summary>
    private bool TryGetCutoff(DynatraceApiException exception, out DateTimeOffset cutoff)
    {
        var text = exception.ResponseBody ?? exception.Message;
        var index = text.IndexOf(CreationTimestampMarker, StringComparison.Ordinal);
        if (index >= 0)
        {
            var rest = text[(index + CreationTimestampMarker.Length)..];
            var quote = rest.IndexOf('"', StringComparison.Ordinal);
            var number = (quote >= 0 ? rest[..quote] : rest).Trim();
            if (long.TryParse(number, NumberStyles.Integer, CultureInfo.InvariantCulture, out var milliseconds))
            {
                cutoff = DateTimeOffset.FromUnixTimeMilliseconds(milliseconds);
                return true;
            }

            cutoff = default;
            return false;
        }

        if (text.Contains(TooOldMarker, StringComparison.Ordinal))
        {
            cutoff = _transport.Time.GetUtcNow() - TimeSpan.FromMinutes(59);
            return true;
        }

        cutoff = default;
        return false;
    }
}
