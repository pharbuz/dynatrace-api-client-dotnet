using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Platform.AppEngine;
using Dynatrace.Api.Client.Platform.Davis;
using Dynatrace.Api.Client.Platform.DavisCopilot;
using Dynatrace.Api.Client.Platform.Grail;

namespace Dynatrace.Api.Client;

/// <summary>
/// A client for the Dynatrace Platform APIs of one environment (the <c>…apps.dynatrace.com</c> address), authenticated
/// with OAuth client credentials.
/// </summary>
/// <remarks>Create one instance per environment and reuse it; it is safe for concurrent use.</remarks>
public sealed class DynatracePlatformClient : IDisposable
{
    private readonly ClientLifetime _lifetime = new(nameof(DynatracePlatformClient));

    /// <summary>
    /// Initializes a client that borrows <paramref name="httpClient"/> for API calls and
    /// <paramref name="ssoHttpClient"/> for token requests.
    /// </summary>
    /// <param name="httpClient">The HTTP client for API requests; the caller keeps ownership.</param>
    /// <param name="ssoHttpClient">The HTTP client for Dynatrace SSO; the caller keeps ownership. It may be <paramref name="httpClient"/>.</param>
    /// <param name="options">The client settings; <see cref="DynatraceClientOptions.Endpoint"/> (the environment apps URL) is required.</param>
    /// <param name="credentials">The OAuth client credentials.</param>
    /// <exception cref="ArgumentException">The options are invalid or have no endpoint.</exception>
    public DynatracePlatformClient(HttpClient httpClient, HttpClient ssoHttpClient, DynatraceClientOptions options, OAuthClientCredentials credentials)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(ssoHttpClient);
        ArgumentNullException.ThrowIfNull(credentials);
        Endpoint = ClientCore.ResolveEndpoint(options, defaultEndpoint: null, rejectAccountManagementHost: true);
        var logger = ClientCore.CreateLogger(options);
        var authenticator = ClientCore.CreateOAuth(ssoHttpClient, credentials, options, logger, _lifetime);
        Transport = new DynatraceTransport(httpClient, Endpoint, options, authenticator, logger, _lifetime);
        AppEngineRegistry = new AppEngineRegistryClient(Transport);
        DavisAnalyzers = new DavisAnalyzersClient(Transport);
        DavisCopilot = new DavisCopilotClient(Transport);
        GrailQueryAssistance = new GrailQueryAssistanceClient(Transport);
        GrailQueryExecution = new GrailQueryExecutionClient(Transport);
    }

    /// <summary>Gets the Platform base address requests are sent to.</summary>
    public Uri Endpoint { get; }

    /// <summary>Gets AppEngine registry operations.</summary>
    public AppEngineRegistryClient AppEngineRegistry { get; }

    /// <summary>Gets Davis analyzer operations.</summary>
    public DavisAnalyzersClient DavisAnalyzers { get; }

    /// <summary>Gets Davis CoPilot operations.</summary>
    public DavisCopilotClient DavisCopilot { get; }

    /// <summary>Gets DQL query assistance operations.</summary>
    public GrailQueryAssistanceClient GrailQueryAssistance { get; }

    /// <summary>Gets DQL query execution operations.</summary>
    public GrailQueryExecutionClient GrailQueryExecution { get; }

    internal DynatraceTransport Transport { get; }

    /// <summary>Creates a client that owns suitably configured HTTP clients.</summary>
    /// <param name="options">The client settings; <see cref="DynatraceClientOptions.Endpoint"/> is required.</param>
    /// <param name="credentials">The OAuth client credentials.</param>
    /// <returns>The client. Dispose it when the application no longer needs it.</returns>
    /// <exception cref="ArgumentException">The options are invalid or have no endpoint.</exception>
    public static DynatracePlatformClient Create(DynatraceClientOptions options, OAuthClientCredentials credentials)
        => ClientCore.CreateOwning(options, 2, clients =>
        {
            var client = new DynatracePlatformClient(clients[0], clients[1], options, credentials);
            client._lifetime.Own(clients[0]);
            client._lifetime.Own(clients[1]);
            return client;
        });

    /// <summary>Cancels operations in progress and disposes the HTTP clients this instance created.</summary>
    public void Dispose() => _lifetime.Dispose();
}
