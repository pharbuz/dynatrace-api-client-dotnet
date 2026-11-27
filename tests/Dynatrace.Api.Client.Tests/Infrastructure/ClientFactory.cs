using System.Globalization;
using Microsoft.Extensions.Logging;

namespace Dynatrace.Api.Client.Tests.Infrastructure;

/// <summary>Fixed endpoints, options and client builders for tests. Platform builders are added by PLT-01.</summary>
public static class ClientFactory
{
    public const string ApiToken = "dt0c01.TEST.SECRET";

    public static Uri EnvironmentEndpoint { get; } = new("https://abc12345.live.dynatrace.test/");

    public static Uri PlatformEndpoint { get; } = new("https://abc12345.apps.dynatrace.test/");

    public static Uri AccountEndpoint { get; } = new("https://api.dynatrace.com/");

    public static Uri SsoBaseUrl { get; } = new("https://sso.dynatrace.test/");

    public static Uri TokenEndpoint { get; } = new("https://sso.dynatrace.test/sso/oauth2/token");

    public static Guid AccountId { get; } = Guid.Parse("8f3a1c2e-5d4b-4a6f-9e7d-1c2b3a4d5e6f");

    /// <summary>Creates an <see cref="HttpClient"/> over <paramref name="handler"/> that does not dispose it.</summary>
    public static HttpClient CreateHttpClient(RecordingHandler handler)
        => new(handler, disposeHandler: false) { Timeout = Timeout.InfiniteTimeSpan };

    public static OAuthClientCredentials OAuthCredentials(string scope = "account-uac-read")
        => new("client-id", "client-secret", AccountId, scope) { SsoBaseUrl = SsoBaseUrl };

    public static DynatraceClientOptions Options(
        Uri? endpoint = null,
        TimeProvider? timeProvider = null,
        DynatraceRetryOptions? retry = null,
        TooManyRequestsStrategy tooManyRequests = TooManyRequestsStrategy.Fail,
        TimeSpan? timeout = null,
        IReadOnlyDictionary<string, string>? defaultHeaders = null,
        ManagedClusterSession? session = null,
        ILoggerFactory? loggerFactory = null)
        => new()
        {
            Endpoint = endpoint ?? EnvironmentEndpoint,
            TimeProvider = timeProvider ?? new ManualTimeProvider(),
            Retry = retry ?? new DynatraceRetryOptions(),
            TooManyRequests = tooManyRequests,
            Timeout = timeout,
            DefaultHeaders = defaultHeaders,
            ManagedClusterSession = session,
            LoggerFactory = loggerFactory,
        };

    /// <summary>An API-token environment client; dispose it, the handler stays usable.</summary>
    public static DynatraceEnvironmentClient Environment(RecordingHandler handler, DynatraceClientOptions? options = null)
        => new(CreateHttpClient(handler), options ?? Options(), new ApiTokenCredential(ApiToken));

    /// <summary>An OAuth environment client whose SSO requests go to <paramref name="sso"/>.</summary>
    public static DynatraceEnvironmentClient OAuthEnvironment(
        RecordingHandler api, RecordingHandler sso, DynatraceClientOptions? options = null, OAuthClientCredentials? credentials = null)
        => new(CreateHttpClient(api), CreateHttpClient(sso), options ?? Options(), credentials ?? OAuthCredentials());

    /// <summary>A Platform client whose SSO requests go to <paramref name="sso"/>.</summary>
    public static DynatracePlatformClient Platform(RecordingHandler api, RecordingHandler sso, DynatraceClientOptions? options = null)
        => new(CreateHttpClient(api), CreateHttpClient(sso), options ?? Options(PlatformEndpoint), OAuthCredentials("storage:logs:read"));

    public static DynatraceAccountClient Account(RecordingHandler api, RecordingHandler sso, DynatraceClientOptions? options = null)
        => new(CreateHttpClient(api), CreateHttpClient(sso), OAuthCredentials(), options ?? Options(AccountEndpoint));

    /// <summary>Creates a Dynatrace SSO token response; optional fields are omitted when null.</summary>
    public static HttpResponseMessage OAuthToken(
        string accessToken, int? expiresIn = 300, string? tokenType = "Bearer", double? expiresAt = null)
    {
        var properties = new List<string> { $"\"access_token\":\"{accessToken}\"" };
        if (tokenType is not null)
        {
            properties.Add($"\"token_type\":\"{tokenType}\"");
        }

        if (expiresIn is { } seconds)
        {
            properties.Add($"\"expires_in\":{seconds.ToString(CultureInfo.InvariantCulture)}");
        }

        if (expiresAt is { } at)
        {
            properties.Add($"\"expires_at\":{at.ToString(CultureInfo.InvariantCulture)}");
        }

        return Fixture.Json($"{{{string.Join(',', properties)}}}");
    }
}
