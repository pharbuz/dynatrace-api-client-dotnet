using Xunit;

namespace Dynatrace.Api.Client.Tests.Core;

public sealed class CredentialTests
{
    private static readonly Guid Account = Guid.Parse("11111111-2222-3333-4444-555555555555");

    [Fact]
    [Trait("Matrix", "T-INF-01")]
    public void ApiTokenIsKeptAndRedacted()
    {
        var credential = new ApiTokenCredential("dt0c01.ABC.DEF");

        Assert.Equal("dt0c01.ABC.DEF", credential.Token);
        Assert.DoesNotContain("dt0c01", credential.ToString(), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("with space")]
    [InlineData("line\nbreak")]
    public void ApiTokenRejectsEmptyOrUnsafeValues(string token)
        => Assert.ThrowsAny<ArgumentException>(() => new ApiTokenCredential(token));

    [Fact]
    [Trait("Matrix", "T-INF-02")]
    public void OAuthDefaultsAreTheDocumentedValues()
    {
        var credentials = new OAuthClientCredentials("client", "secret", Account);

        Assert.Equal(["account-uac-read"], credentials.Scopes);
        Assert.Equal("account-uac-read", credentials.Scope);
        Assert.Equal(new Uri("https://sso.dynatrace.com/"), credentials.SsoBaseUrl);
        Assert.Equal(new Uri("https://sso.dynatrace.com/sso/oauth2/token"), credentials.TokenEndpoint);
        Assert.Equal("urn:dtaccount:11111111-2222-3333-4444-555555555555", credentials.Resource);
    }

    [Fact]
    public void OAuthScopeStringIsSplitAndJoinedWithSpaces()
    {
        var credentials = new OAuthClientCredentials("client", "secret", Account, "account-uac-read  account-env-read");

        Assert.Equal(["account-uac-read", "account-env-read"], credentials.Scopes);
        Assert.Equal("account-uac-read account-env-read", credentials.Scope);
    }

    [Fact]
    public void OAuthEmptyScopeFallsBackToDefault()
    {
        Assert.Equal(["account-uac-read"], new OAuthClientCredentials("c", "s", Account, " ").Scopes);
        Assert.Equal(["account-uac-read"], new OAuthClientCredentials("c", "s", Account, Array.Empty<string>()).Scopes);
    }

    [Theory]
    [InlineData("https://sso.example.com")]
    [InlineData("https://sso.example.com/")]
    public void OAuthTokenEndpointStripsTrailingSlashes(string ssoBaseUrl)
    {
        var credentials = new OAuthClientCredentials("c", "s", Account) { SsoBaseUrl = new Uri(ssoBaseUrl) };

        Assert.Equal(new Uri("https://sso.example.com/sso/oauth2/token"), credentials.TokenEndpoint);
    }

    [Fact]
    public void OAuthIsRedacted()
    {
        var text = new OAuthClientCredentials("client", "top-secret", Account).ToString();

        Assert.Contains("client", text, StringComparison.Ordinal);
        Assert.DoesNotContain("top-secret", text, StringComparison.Ordinal);
    }

    [Fact]
    public void OAuthRejectsInvalidArguments()
    {
        Assert.ThrowsAny<ArgumentException>(() => new OAuthClientCredentials("", "s", Account));
        Assert.ThrowsAny<ArgumentException>(() => new OAuthClientCredentials("c", " ", Account));
        Assert.ThrowsAny<ArgumentException>(() => new OAuthClientCredentials("c", "s", Guid.Empty));
        Assert.ThrowsAny<ArgumentException>(() => new OAuthClientCredentials("c", "s", Account, ["a b"]));
        Assert.ThrowsAny<ArgumentException>(() => new OAuthClientCredentials("c", "s", Account) { SsoBaseUrl = new Uri("http://sso.example.com") });
    }
}
