namespace Dynatrace.Api.Client;

/// <summary>
/// Credentials for the Dynatrace SSO OAuth 2.0 client credentials grant.
/// </summary>
public sealed class OAuthClientCredentials
{
    /// <summary>The scope requested when none is supplied.</summary>
    public const string DefaultScope = "account-uac-read";

    private static readonly Uri DefaultSsoBaseUrl = new("https://sso.dynatrace.com/");

    private readonly Uri _ssoBaseUrl = DefaultSsoBaseUrl;

    /// <summary>Initializes credentials with scopes given one per element.</summary>
    /// <param name="clientId">The OAuth client identifier.</param>
    /// <param name="clientSecret">The OAuth client secret.</param>
    /// <param name="accountId">The Dynatrace account UUID; the token resource is <c>urn:dtaccount:{accountId}</c>.</param>
    /// <param name="scopes">
    /// The scopes to request. When <see langword="null"/> or empty, <see cref="DefaultScope"/> is requested.
    /// </param>
    /// <exception cref="ArgumentException">An argument is empty, or a scope contains whitespace.</exception>
    public OAuthClientCredentials(string clientId, string clientSecret, Guid accountId, IEnumerable<string>? scopes = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(clientId);
        ArgumentException.ThrowIfNullOrWhiteSpace(clientSecret);
        if (accountId == Guid.Empty)
        {
            throw new ArgumentException("The account identifier cannot be empty.", nameof(accountId));
        }

        var values = scopes?.ToArray() ?? [];
        if (values.Any(scope => string.IsNullOrWhiteSpace(scope) || scope.Any(char.IsWhiteSpace)))
        {
            throw new ArgumentException("Pass each scope as a separate, non-empty value without whitespace.", nameof(scopes));
        }

        ClientId = clientId;
        ClientSecret = clientSecret;
        AccountId = accountId;
        Scopes = Array.AsReadOnly(values.Length == 0 ? [DefaultScope] : values);
    }

    /// <summary>Initializes credentials with a space-separated scope string.</summary>
    /// <param name="clientId">The OAuth client identifier.</param>
    /// <param name="clientSecret">The OAuth client secret.</param>
    /// <param name="accountId">The Dynatrace account UUID.</param>
    /// <param name="scope">Space-separated scopes. When empty, <see cref="DefaultScope"/> is requested.</param>
    /// <exception cref="ArgumentException">An argument is empty.</exception>
    public OAuthClientCredentials(string clientId, string clientSecret, Guid accountId, string scope)
        : this(clientId, clientSecret, accountId, (scope ?? throw new ArgumentNullException(nameof(scope)))
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
    {
    }

    /// <summary>Gets the OAuth client identifier.</summary>
    public string ClientId { get; }

    /// <summary>Gets the Dynatrace account UUID.</summary>
    public Guid AccountId { get; }

    /// <summary>Gets the scopes requested from Dynatrace SSO.</summary>
    public IReadOnlyList<string> Scopes { get; }

    /// <summary>
    /// Gets the Dynatrace SSO base address. The token is requested from <c>{SsoBaseUrl}/sso/oauth2/token</c>.
    /// Defaults to <c>https://sso.dynatrace.com/</c>.
    /// </summary>
    /// <exception cref="ArgumentException">The value is not an absolute HTTPS address without query or fragment.</exception>
    public Uri SsoBaseUrl
    {
        get => _ssoBaseUrl;
        init => _ssoBaseUrl = Internal.Http.RequestUri.ValidateEndpoint(value, nameof(SsoBaseUrl));
    }

    internal string ClientSecret { get; }

    internal string Scope => string.Join(' ', Scopes);

    internal string Resource => $"urn:dtaccount:{AccountId:D}";

    internal Uri TokenEndpoint => new($"{SsoBaseUrl.AbsoluteUri.TrimEnd('/')}/sso/oauth2/token");

    /// <summary>Returns a description that does not reveal the client secret.</summary>
    /// <returns>A redacted description.</returns>
    public override string ToString()
        => $"OAuthClientCredentials {{ ClientId = {ClientId}, AccountId = {AccountId:D}, ClientSecret = *** }}";
}
