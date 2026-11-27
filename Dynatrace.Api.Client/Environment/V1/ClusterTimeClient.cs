using System.Globalization;
using Dynatrace.Api.Client.Internal.Http;

namespace Dynatrace.Api.Client.Environment.V1;

/// <summary>Cluster time.</summary>
public sealed class ClusterTimeClient
{
    private const string Operation = "EnvironmentV1.ClusterTime.Get";
    private readonly DynatraceTransport _transport;

    internal ClusterTimeClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Gets the current time of the Dynatrace cluster (<c>GET /api/v1/time</c>, plain-text epoch milliseconds).</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The cluster time in UTC.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    /// <exception cref="DynatraceProtocolException">The body is not a number.</exception>
    public async Task<DateTimeOffset> GetTimeAsync(CancellationToken cancellationToken = default)
    {
        var text = await _transport.SendTextAsync(
                new DynatraceRequest(HttpMethod.Get, "api/v1/time", Operation) { Accept = "*/*" }, cancellationToken)
            .ConfigureAwait(false);
        if (!double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var milliseconds) ||
            !double.IsFinite(milliseconds))
        {
            throw new DynatraceProtocolException(Operation, "the body is not a number of milliseconds.");
        }

        try
        {
            return DateTimeOffset.UnixEpoch.AddMilliseconds(milliseconds);
        }
        catch (ArgumentOutOfRangeException exception)
        {
            throw new DynatraceProtocolException(Operation, "the time is out of range.", exception);
        }
    }
}
