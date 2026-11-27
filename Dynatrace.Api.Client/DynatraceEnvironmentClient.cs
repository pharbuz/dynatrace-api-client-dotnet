using Dynatrace.Api.Client.Configuration.V1;
using Dynatrace.Api.Client.Environment.V1;
using Dynatrace.Api.Client.Environment.V2;
using Dynatrace.Api.Client.Internal.Authentication;
using Dynatrace.Api.Client.Internal.Http;

namespace Dynatrace.Api.Client;

/// <summary>
/// A client for the APIs of one Dynatrace monitoring environment. With an <see cref="ApiTokenCredential"/> it gives
/// access to Environment API v1, Configuration API v1 and Environment API v2; with
/// <see cref="OAuthClientCredentials"/> only to Environment API v2.
/// </summary>
/// <remarks>Create one instance per environment and reuse it; it is safe for concurrent use.</remarks>
public sealed class DynatraceEnvironmentClient : IDisposable
{
    private readonly ClientLifetime _lifetime = new(nameof(DynatraceEnvironmentClient));
    private readonly bool _usesOAuth;
    private readonly ConfigurationV1Client _configurationV1;
    private readonly EnvironmentV1Client _environmentV1;
    private readonly EnvironmentV2Client _environmentV2;

    /// <summary>Initializes a client that uses an access token and borrows <paramref name="httpClient"/>.</summary>
    /// <param name="httpClient">The HTTP client to send requests with; the caller keeps ownership.</param>
    /// <param name="options">The client settings; <see cref="DynatraceClientOptions.Endpoint"/> is required.</param>
    /// <param name="credential">The access token.</param>
    /// <exception cref="ArgumentException">The options are invalid or have no environment endpoint.</exception>
    public DynatraceEnvironmentClient(HttpClient httpClient, DynatraceClientOptions options, ApiTokenCredential credential)
        : this(httpClient, options, credential ?? throw new ArgumentNullException(nameof(credential)), null, null)
    {
    }

    /// <summary>
    /// Initializes a client that uses OAuth and borrows <paramref name="httpClient"/> for API calls and
    /// <paramref name="ssoHttpClient"/> for token requests. Only Environment API v2 is available.
    /// </summary>
    /// <param name="httpClient">The HTTP client for API requests; the caller keeps ownership.</param>
    /// <param name="ssoHttpClient">The HTTP client for Dynatrace SSO; the caller keeps ownership. It may be <paramref name="httpClient"/>.</param>
    /// <param name="options">The client settings; <see cref="DynatraceClientOptions.Endpoint"/> is required.</param>
    /// <param name="credentials">The OAuth client credentials.</param>
    /// <exception cref="ArgumentException">The options are invalid or have no environment endpoint.</exception>
    public DynatraceEnvironmentClient(
        HttpClient httpClient, HttpClient ssoHttpClient, DynatraceClientOptions options, OAuthClientCredentials credentials)
        : this(
            httpClient,
            options,
            null,
            ssoHttpClient ?? throw new ArgumentNullException(nameof(ssoHttpClient)),
            credentials ?? throw new ArgumentNullException(nameof(credentials)))
    {
    }

    private DynatraceEnvironmentClient(
        HttpClient httpClient,
        DynatraceClientOptions options,
        ApiTokenCredential? apiToken,
        HttpClient? ssoHttpClient,
        OAuthClientCredentials? oauth)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        Endpoint = ClientCore.ResolveEndpoint(options, defaultEndpoint: null, rejectAccountManagementHost: true);
        var logger = ClientCore.CreateLogger(options);
        _usesOAuth = oauth is not null;
        IRequestAuthenticator authenticator = oauth is not null
            ? ClientCore.CreateOAuth(ssoHttpClient!, oauth, options, logger, _lifetime)
            : new ApiTokenAuthenticator(apiToken!);
        Transport = new DynatraceTransport(httpClient, Endpoint, options, authenticator, logger, _lifetime);
        _configurationV1 = new ConfigurationV1Client(Transport);
        _environmentV1 = new EnvironmentV1Client(Transport);
        _environmentV2 = new EnvironmentV2Client(Transport);
    }

    /// <summary>Gets the environment base address requests are sent to.</summary>
    public Uri Endpoint { get; }

    /// <summary>Gets Environment API v2 (<c>/api/v2</c>); available with an access token or OAuth credentials.</summary>
    /// <exception cref="ObjectDisposedException">The client has been disposed.</exception>
    public EnvironmentV2Client EnvironmentV2
    {
        get
        {
            _lifetime.ThrowIfDisposed();
            return _environmentV2;
        }
    }

    /// <summary>Gets Environment API v1 (<c>/api/v1</c>).</summary>
    /// <exception cref="InvalidOperationException">The client uses OAuth credentials, which Environment API v1 does not accept.</exception>
    /// <exception cref="ObjectDisposedException">The client has been disposed.</exception>
    public EnvironmentV1Client EnvironmentV1
    {
        get
        {
            EnsureAvailableWithCredentials(nameof(EnvironmentV1));
            return _environmentV1;
        }
    }

    /// <summary>Gets Configuration API v1 (<c>/api/config/v1</c>).</summary>
    /// <exception cref="InvalidOperationException">The client uses OAuth credentials, which Configuration API v1 does not accept.</exception>
    /// <exception cref="ObjectDisposedException">The client has been disposed.</exception>
    public ConfigurationV1Client ConfigurationV1
    {
        get
        {
            EnsureAvailableWithCredentials(nameof(ConfigurationV1));
            return _configurationV1;
        }
    }

    internal DynatraceTransport Transport { get; }

    /// <summary>Creates a client that uses an access token and owns a suitably configured <see cref="HttpClient"/>.</summary>
    /// <param name="options">The client settings; <see cref="DynatraceClientOptions.Endpoint"/> is required.</param>
    /// <param name="credential">The access token.</param>
    /// <returns>The client. Dispose it when the application no longer needs it.</returns>
    /// <exception cref="ArgumentException">The options are invalid or have no environment endpoint.</exception>
    public static DynatraceEnvironmentClient Create(DynatraceClientOptions options, ApiTokenCredential credential)
        => ClientCore.CreateOwning(options, 1, clients =>
        {
            var client = new DynatraceEnvironmentClient(clients[0], options, credential);
            client._lifetime.Own(clients[0]);
            return client;
        });

    /// <summary>Creates a client that uses OAuth and owns its HTTP clients. Only Environment API v2 is available.</summary>
    /// <param name="options">The client settings; <see cref="DynatraceClientOptions.Endpoint"/> is required.</param>
    /// <param name="credentials">The OAuth client credentials.</param>
    /// <returns>The client. Dispose it when the application no longer needs it.</returns>
    /// <exception cref="ArgumentException">The options are invalid or have no environment endpoint.</exception>
    public static DynatraceEnvironmentClient Create(DynatraceClientOptions options, OAuthClientCredentials credentials)
        => ClientCore.CreateOwning(options, 2, clients =>
        {
            var client = new DynatraceEnvironmentClient(clients[0], clients[1], options, credentials);
            client._lifetime.Own(clients[0]);
            client._lifetime.Own(clients[1]);
            return client;
        });

    /// <summary>Cancels operations in progress and disposes the HTTP clients this instance created.</summary>
    public void Dispose() => _lifetime.Dispose();

    /// <summary>
    /// Throws when an API family that requires an access token is used with OAuth credentials
    ///.
    /// </summary>
    internal void EnsureAvailableWithCredentials(string familyName)
    {
        _lifetime.ThrowIfDisposed();
        if (_usesOAuth)
        {
            throw new InvalidOperationException(
                $"'{familyName}' is not available with OAuth credentials. Use {nameof(ApiTokenCredential)} instead.");
        }
    }
}
