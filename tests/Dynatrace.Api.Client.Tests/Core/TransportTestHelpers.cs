using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Tests.Core;

internal static class TransportTestHelpers
{
    internal static DynatraceRequest Get(string path = "api/v2/test") => new(HttpMethod.Get, path, "TestOperation");

    internal static Task<System.Text.Json.JsonElement> GetJsonAsync(
        this DynatraceTransport transport, CancellationToken cancellationToken, string path = "api/v2/test")
        => transport.SendJsonAsync(Get(path), CoreJsonContext.Default.JsonElement, cancellationToken);

    /// <summary>Decodes an <c>application/x-www-form-urlencoded</c> body, where <c>+</c> means space.</summary>
    internal static Dictionary<string, string> ParseForm(string? body)
        => Infrastructure.QueryString.Parse((body ?? string.Empty).Replace('+', ' '))
            .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
}
