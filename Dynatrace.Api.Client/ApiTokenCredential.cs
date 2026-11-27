namespace Dynatrace.Api.Client;

/// <summary>
/// A Dynatrace access token, sent as <c>Authorization: Api-Token {token}</c>.
/// </summary>
public sealed class ApiTokenCredential
{
    /// <summary>Initializes a credential for an environment access token.</summary>
    /// <param name="token">The access token value.</param>
    /// <exception cref="ArgumentException">
    /// <paramref name="token"/> is empty or contains whitespace or control characters.
    /// </exception>
    public ApiTokenCredential(string token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        if (token.Any(character => char.IsWhiteSpace(character) || char.IsControl(character)))
        {
            throw new ArgumentException("The token cannot contain whitespace or control characters.", nameof(token));
        }

        Token = token;
    }

    internal string Token { get; }

    /// <summary>Returns a description that does not reveal the token.</summary>
    /// <returns>A redacted description.</returns>
    public override string ToString() => "ApiTokenCredential { Token = *** }";
}
