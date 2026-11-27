using System.Text.Json;
using System.Text.Json.Nodes;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.ConfigurationV1JsonContext;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Geographic region IP address mapping operations.</summary>
public sealed class GeographicRegionsClient
{
    private const string Path = "api/config/v1/geographicRegions/ipAddressMappings";
    private readonly DynatraceTransport _transport;

    internal GeographicRegionsClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Gets the IP address mapping rules of the environment.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The mapping rules.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<IPAddressMapping> GetIpAddressMappingsAsync(CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(Path, "ConfigurationV1.GeographicRegions.GetIpAddressMappings"), Ctx.Default.IPAddressMapping, cancellationToken);

    /// <summary>Replaces the IP address mapping rules of the environment (body <c>{"ipAddressMappingRules": [...]}</c>).</summary>
    /// <param name="rules">The mapping rules; each is sent with the keys it is read with (<c>location</c>, <c>ipRange</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the rules have been replaced.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateIpAddressMappingsAsync(IEnumerable<IPAddressMappingRule> rules, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(rules);
        var array = new JsonArray();
        foreach (var rule in rules)
        {
            array.Add(JsonSerializer.SerializeToNode(rule ?? throw new ArgumentException("A rule is null.", nameof(rules)), Ctx.Default.IPAddressMappingRule));
        }

        return _transport.SendAsync(
            new DynatraceRequest(HttpMethod.Put, Path, "ConfigurationV1.GeographicRegions.UpdateIpAddressMappings")
            {
                Content = ModelBody.Content(new JsonObject { ["ipAddressMappingRules"] = array }),
            },
            cancellationToken);
    }
}
