namespace Dynatrace.Api.Client;

/// <summary>
/// Dynatrace Managed cluster session cookies, sent with every request as
/// <c>Cookie: JSESSIONID=…; ssoCSRFCookie=…; b925d32c=…</c>.
/// </summary>
public sealed class ManagedClusterSession
{
    /// <summary>Initializes the session cookies. All three values are required.</summary>
    /// <param name="jSessionId">The <c>JSESSIONID</c> cookie value.</param>
    /// <param name="b925d32c">The <c>b925d32c</c> cookie value.</param>
    /// <param name="ssoCsrfCookie">The <c>ssoCSRFCookie</c> cookie value.</param>
    /// <exception cref="ArgumentException">A value is empty or contains characters not allowed in a cookie.</exception>
    public ManagedClusterSession(string jSessionId, string b925d32c, string ssoCsrfCookie)
    {
        JSessionId = Validate(jSessionId, nameof(jSessionId));
        B925d32c = Validate(b925d32c, nameof(b925d32c));
        SsoCsrfCookie = Validate(ssoCsrfCookie, nameof(ssoCsrfCookie));
    }

    internal string JSessionId { get; }

    internal string B925d32c { get; }

    internal string SsoCsrfCookie { get; }

    internal string CookieHeader => $"JSESSIONID={JSessionId}; ssoCSRFCookie={SsoCsrfCookie}; b925d32c={B925d32c}";

    /// <summary>Returns a description that does not reveal the cookie values.</summary>
    /// <returns>A redacted description.</returns>
    public override string ToString() => "ManagedClusterSession { *** }";

    private static string Validate(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        if (value.Any(character => char.IsWhiteSpace(character) || char.IsControl(character) || character is ';' or ','))
        {
            throw new ArgumentException("The cookie value contains characters that are not allowed.", parameterName);
        }

        return value;
    }
}
