using System.Net;
using System.Text;
using Dynatrace.Api.Client;
using Dynatrace.Api.Client.Platform.Grail;

// Native AOT smoke test: every JSON context and a binary download run through the published executable.
// Exit code 0 means every check passed.
var endpoint = new Uri("https://abc12345.live.dynatrace.test/");
var credentials = new OAuthClientCredentials("client-id", "client-secret", Guid.Parse("8f3a1c2e-5d4b-4a6f-9e7d-1c2b3a4d5e6f"))
{
    SsoBaseUrl = new Uri("https://sso.dynatrace.test/"),
};
var failures = new List<string>();

using var handler = new StubHandler();
using var http = new HttpClient(handler, disposeHandler: false);
using var environment = new DynatraceEnvironmentClient(http, new DynatraceClientOptions { Endpoint = endpoint }, new ApiTokenCredential("dt0c01.SMOKE.SECRET"));
using var account = new DynatraceAccountClient(http, http, credentials);
using var platform = new DynatracePlatformClient(http, http, new DynatraceClientOptions { Endpoint = new Uri("https://abc12345.apps.dynatrace.test/") }, credentials);

await Check("Configuration API v1", async () =>
{
    var notification = await environment.ConfigurationV1.Notifications.GetAsync("0d06c889-4cea-4b45-aefa-a277790e784d");
    return notification.Name is not null;
});

await Check("Environment API v1", async () =>
{
    var layers = await environment.EnvironmentV1.Deployment.GetLambdaAgentVersionsAsync();
    return layers.Java is not null;
});

await Check("Environment API v2", async () =>
{
    var problem = await environment.EnvironmentV2.Problems.GetAsync("-1719139739592062093_1623004451641V2");
    return problem.Title is not null && problem.EvidenceDetails?.Details.Count > 0;
});

await Check("Account Management", async () =>
{
    var zones = await account.ReferenceData.ListTimeZonesAsync();
    return zones.Count == 1;
});

await Check("Platform", async () =>
{
    var node = await platform.GrailQueryAssistance.ParseAsync("fetch logs");
    var skills = await platform.DavisCopilot.ListSkillsAsync();
    return node is DQLContainerNode { Children.Count: 2 } && skills.Skills?.Count == 1;
});

await Check("Binary download", async () =>
{
    using var installer = await environment.EnvironmentV1.Deployment.GetAgentInstallerAsync("unix", "default");
    using var copy = new MemoryStream();
    await installer.Content.CopyToAsync(copy);
    return copy.ToArray().SequenceEqual(StubHandler.Installer);
});

await Check("API error", async () =>
{
    try
    {
        await environment.EnvironmentV2.Problems.GetAsync("missing");
        return false;
    }
    catch (DynatraceApiException exception)
    {
        return exception.StatusCode == HttpStatusCode.NotFound;
    }
});

foreach (var failure in failures)
{
    Console.Error.WriteLine($"FAILED: {failure}");
}

Console.WriteLine(failures.Count == 0 ? "All AOT smoke checks passed." : $"{failures.Count} AOT smoke check(s) failed.");
return failures.Count == 0 ? 0 : 1;

async Task Check(string name, Func<Task<bool>> check)
{
    try
    {
        if (!await check())
        {
            failures.Add($"{name}: unexpected result");
        }
    }
    catch (Exception exception) when (exception is not OutOfMemoryException)
    {
        failures.Add($"{name}: {exception.GetType().Name}: {exception.Message}");
    }
}

/// <summary>Answers every request in process: recorded fixtures, inline JSON, a token endpoint and a binary body.</summary>
internal sealed class StubHandler : HttpMessageHandler
{
    internal static readonly byte[] Installer = [0x23, 0x21, 0x2F, 0x62, 0x69, 0x6E, 0x2F, 0x73, 0x68, 0x0A, 0x00, 0xFF];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var path = request.RequestUri!.AbsolutePath;
        return path switch
        {
            "/sso/oauth2/token" => Json("""{"access_token": "smoke", "token_type": "Bearer", "expires_in": 300}"""),
            "/api/config/v1/notifications/0d06c889-4cea-4b45-aefa-a277790e784d"
                => await FixtureAsync("GET_api_config_v1_notifications_0d06c889-4cea-4b45-aefa-a277790e784d.json", cancellationToken),
            "/api/v1/deployment/lambda/agent/latest" => await FixtureAsync("GET_api_v1_deployment_lambda_agent_latest.json", cancellationToken),
            "/api/v2/problems/-1719139739592062093_1623004451641V2"
                => await FixtureAsync("GET_api_v2_problems_-1719139739592062093_1623004451641V2_8913ec9c57d7960.json", cancellationToken),
            "/api/v1/deployment/installer/agent/unix/default/latest" => Binary(),
            "/platform/storage/query/v1/query:parse" => Json("""
                {"nodeType": "CONTAINER", "type": "QUERY", "children": [
                  {"nodeType": "TERMINAL", "canonicalString": "fetch logs", "type": "QUERY"},
                  {"nodeType": "SOMETHING_NEW"}
                ]}
                """),
            "/platform/davis/copilot/v1/skills" => Json("""{"skills": ["nl2dql"]}"""),
            _ when path.StartsWith("/iam/v1/", StringComparison.Ordinal) || path.StartsWith("/ref/v1/", StringComparison.Ordinal)
                => Json("""[{"timezone": "UTC", "name": "UTC"}]"""),
            _ => new HttpResponseMessage(HttpStatusCode.NotFound) { Content = new StringContent("""{"error": {"code": 404}}""", Encoding.UTF8, "application/json") },
        };
    }

    private static HttpResponseMessage Json(string json)
        => new(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    private static async Task<HttpResponseMessage> FixtureAsync(string name, CancellationToken cancellationToken)
        => Json(await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Fixtures", name), cancellationToken));

    private static HttpResponseMessage Binary()
    {
        var content = new ByteArrayContent(Installer);
        content.Headers.ContentType = new("application/octet-stream");
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = content };
    }
}
