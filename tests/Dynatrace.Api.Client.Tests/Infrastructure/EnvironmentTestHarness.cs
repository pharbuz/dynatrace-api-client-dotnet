using System.Net;
using System.Text.Json;
using Dynatrace.Api.Client.Configuration.V1;
using Dynatrace.Api.Client.Environment.V1;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Infrastructure;

/// <summary>An API-token environment client over a recording handler, for Configuration v1 and Environment v1 tests.</summary>
public sealed class EnvironmentTestHarness : IDisposable
{
    public EnvironmentTestHarness() => Client = ClientFactory.Environment(Api);

    public static CancellationToken Ct => TestContext.Current.CancellationToken;

    public RecordingHandler Api { get; } = new();

    public DynatraceEnvironmentClient Client { get; }

    public ConfigurationV1Client Config => Client.ConfigurationV1;

    public EnvironmentV1Client V1 => Client.EnvironmentV1;

    public Dynatrace.Api.Client.Environment.V2.EnvironmentV2Client V2 => Client.EnvironmentV2;

    public CapturedRequest Request => Api.SingleRequest;

    /// <summary>Answers every <paramref name="method"/> request to <paramref name="path"/> with a recorded response file.</summary>
    public EnvironmentTestHarness Route(HttpMethod method, string path, string fixture)
    {
        Api.Route(method, path, () => Fixture.Load(fixture));
        return this;
    }

    /// <summary>Answers the next request with a recorded response file.</summary>
    public EnvironmentTestHarness RespondFixture(string fixture)
    {
        Api.Enqueue(() => Fixture.Load(fixture));
        return this;
    }

    public EnvironmentTestHarness Respond(string json, HttpStatusCode status = HttpStatusCode.OK)
    {
        Api.Enqueue(() => Fixture.Json(json, status));
        return this;
    }

    public EnvironmentTestHarness Respond(HttpStatusCode status)
    {
        Api.Enqueue(() => Fixture.Status(status));
        return this;
    }

    public static T Parse<T>(string json)
        where T : class
        => (T)JsonSerializer.Deserialize(json, typeof(T), Dynatrace.Api.Client.Internal.Serialization.ConfigurationV1JsonContext.Default)!;

    public static T ParseV2<T>(string json)
        where T : class
        => (T)JsonSerializer.Deserialize(json, typeof(T), Dynatrace.Api.Client.Internal.Serialization.EnvironmentV2JsonContext.Default)!;

    public static T ParseV1<T>(string json)
        where T : class
        => (T)JsonSerializer.Deserialize(json, typeof(T), Dynatrace.Api.Client.Internal.Serialization.EnvironmentV1JsonContext.Default)!;

    public void Dispose()
    {
        Client.Dispose();
        Api.Dispose();
    }
}
