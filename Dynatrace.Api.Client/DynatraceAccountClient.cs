using Dynatrace.Api.Client.Account.Audits;
using Dynatrace.Api.Client.Account.Environments;
using Dynatrace.Api.Client.Account.Iam;
using Dynatrace.Api.Client.Account.Notifications;
using Dynatrace.Api.Client.Account.ReferenceData;
using Dynatrace.Api.Client.Account.Settings;
using Dynatrace.Api.Client.Account.Subscriptions;
using Dynatrace.Api.Client.Internal.Http;

namespace Dynatrace.Api.Client;

/// <summary>
/// A client for the Dynatrace Account Management API, authenticated with OAuth client credentials.
/// Requests go to <c>https://api.dynatrace.com/</c> unless <see cref="DynatraceClientOptions.Endpoint"/> says otherwise.
/// </summary>
/// <remarks>Create one instance per account and reuse it; it is safe for concurrent use.</remarks>
public sealed class DynatraceAccountClient : IDisposable
{
    private static readonly Uri DefaultEndpoint = new($"https://{ClientCore.AccountManagementHost}/");

    private readonly ClientLifetime _lifetime = new(nameof(DynatraceAccountClient));

    /// <summary>
    /// Initializes a client that borrows <paramref name="httpClient"/> for API calls and
    /// <paramref name="ssoHttpClient"/> for token requests.
    /// </summary>
    /// <param name="httpClient">The HTTP client for API requests; the caller keeps ownership.</param>
    /// <param name="ssoHttpClient">The HTTP client for Dynatrace SSO; the caller keeps ownership. It may be <paramref name="httpClient"/>.</param>
    /// <param name="credentials">The OAuth client credentials; they also determine <see cref="AccountId"/>.</param>
    /// <param name="options">The client settings, or <see langword="null"/> for the defaults.</param>
    /// <exception cref="ArgumentException">The options are invalid.</exception>
    public DynatraceAccountClient(
        HttpClient httpClient, HttpClient ssoHttpClient, OAuthClientCredentials credentials, DynatraceClientOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(ssoHttpClient);
        ArgumentNullException.ThrowIfNull(credentials);
        options ??= new DynatraceClientOptions();
        Endpoint = ClientCore.ResolveEndpoint(options, DefaultEndpoint, rejectAccountManagementHost: false);
        AccountId = credentials.AccountId;
        var logger = ClientCore.CreateLogger(options);
        var authenticator = ClientCore.CreateOAuth(ssoHttpClient, credentials, options, logger, _lifetime);
        Transport = new DynatraceTransport(httpClient, Endpoint, options, authenticator, logger, _lifetime);
        var accountId = AccountId.ToString("D");
        Audits = new AccountAuditsClient(Transport, accountId);
        Notifications = new AccountNotificationsClient(Transport, accountId);
        ReferenceData = new ReferenceDataClient(Transport);
        Environments = new AccountEnvironmentsClient(Transport, accountId);
        Settings = new AccountSettingsClient(Transport, accountId);
        Iam = new IamClient(Transport, accountId);
        Subscriptions = new AccountSubscriptionsClient(Transport, accountId);
    }

    /// <summary>Gets the account the credentials belong to; account-scoped operations use it.</summary>
    public Guid AccountId { get; }

    /// <summary>Gets the Account Management base address requests are sent to.</summary>
    public Uri Endpoint { get; }

    internal DynatraceTransport Transport { get; }

    /// <summary>Gets account audit log operations.</summary>
    public AccountAuditsClient Audits { get; }

    /// <summary>Gets account notification operations.</summary>
    public AccountNotificationsClient Notifications { get; }

    /// <summary>Gets reference data operations.</summary>
    public ReferenceDataClient ReferenceData { get; }

    /// <summary>Gets environment operations.</summary>
    public AccountEnvironmentsClient Environments { get; }

    /// <summary>Gets cost center and product settings.</summary>
    public AccountSettingsClient Settings { get; }

    /// <summary>Gets identity and access management operations.</summary>
    public IamClient Iam { get; }

    /// <summary>Gets subscription, usage, cost and pricing operations.</summary>
    public AccountSubscriptionsClient Subscriptions { get; }

    /// <summary>Creates a client that owns suitably configured HTTP clients.</summary>
    /// <param name="credentials">The OAuth client credentials.</param>
    /// <param name="options">The client settings, or <see langword="null"/> for the defaults.</param>
    /// <returns>The client. Dispose it when the application no longer needs it.</returns>
    /// <exception cref="ArgumentException">The options are invalid.</exception>
    public static DynatraceAccountClient Create(OAuthClientCredentials credentials, DynatraceClientOptions? options = null)
    {
        options ??= new DynatraceClientOptions();
        return ClientCore.CreateOwning(options, 2, clients =>
        {
            var client = new DynatraceAccountClient(clients[0], clients[1], credentials, options);
            client._lifetime.Own(clients[0]);
            client._lifetime.Own(clients[1]);
            return client;
        });
    }

    /// <summary>Cancels operations in progress and disposes the HTTP clients this instance created.</summary>
    public void Dispose() => _lifetime.Dispose();
}
