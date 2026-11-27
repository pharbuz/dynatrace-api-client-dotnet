using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Core;

public sealed class OptionsTests
{
    [Fact]
    [Trait("Matrix", "T-INF-08")]
    public void DefaultsAreTheDocumentedValues()
    {
        var options = new DynatraceClientOptions();

        Assert.Null(options.Endpoint);
        Assert.Null(options.Timeout);
        Assert.Equal(TimeSpan.FromSeconds(30), options.TokenTimeout);
        Assert.Equal(0, options.Retry.MaxRetries);
        Assert.Equal(TimeSpan.Zero, options.Retry.RetryDelay);
        Assert.Equal([400, 401, 403, 404, 413, 429, 500, 502, 503, 504], options.Retry.RetryStatusCodes.Order());
        Assert.Equal(TooManyRequestsStrategy.Fail, options.TooManyRequests);
        Assert.True(options.FollowRedirects);
        Assert.Null(options.DefaultHeaders);
        Assert.Null(options.ManagedClusterSession);
        Assert.Null(options.Proxy);
        Assert.Null(options.LoggerFactory);
    }

    public static TheoryData<DynatraceClientOptions> InvalidOptions => new()
    {
        new DynatraceClientOptions { Endpoint = ClientFactory.EnvironmentEndpoint, Timeout = TimeSpan.Zero },
        new DynatraceClientOptions { Endpoint = ClientFactory.EnvironmentEndpoint, TokenTimeout = TimeSpan.FromSeconds(-1) },
        new DynatraceClientOptions { Endpoint = ClientFactory.EnvironmentEndpoint, Retry = new DynatraceRetryOptions { MaxRetries = -1 } },
        new DynatraceClientOptions { Endpoint = ClientFactory.EnvironmentEndpoint, Retry = new DynatraceRetryOptions { RetryDelay = TimeSpan.FromSeconds(-1) } },
        new DynatraceClientOptions { Endpoint = ClientFactory.EnvironmentEndpoint, TooManyRequests = (TooManyRequestsStrategy)7 },
        new DynatraceClientOptions { Endpoint = ClientFactory.EnvironmentEndpoint, DefaultHeaders = new Dictionary<string, string> { ["Authorization"] = "x" } },
        new DynatraceClientOptions { Endpoint = ClientFactory.EnvironmentEndpoint, DefaultHeaders = new Dictionary<string, string> { ["Content-Type"] = "text/plain" } },
        new DynatraceClientOptions { Endpoint = ClientFactory.EnvironmentEndpoint, DefaultHeaders = new Dictionary<string, string> { ["X-Bad Name"] = "x" } },
        new DynatraceClientOptions { Endpoint = ClientFactory.EnvironmentEndpoint, DefaultHeaders = new Dictionary<string, string> { ["X-Injected"] = "a\r\nb" } },
    };

    [Theory]
    [MemberData(nameof(InvalidOptions))]
    public void InvalidOptionsAreRejectedAtConstruction(DynatraceClientOptions options)
    {
        using var handler = new RecordingHandler();

        Assert.ThrowsAny<ArgumentException>(() => ClientFactory.Environment(handler, options));
    }

    [Fact]
    public void ManagedClusterSessionFormatsTheCookieHeader()
    {
        var session = new ManagedClusterSession("JS1", "B92", "CSRF");

        Assert.Equal("JSESSIONID=JS1; ssoCSRFCookie=CSRF; b925d32c=B92", session.CookieHeader);
        Assert.DoesNotContain("JS1", session.ToString(), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("", "b", "c")]
    [InlineData("a;b", "b", "c")]
    [InlineData("a", "b c", "c")]
    public void ManagedClusterSessionRejectsUnsafeValues(string jSessionId, string b925d32c, string csrf)
        => Assert.ThrowsAny<ArgumentException>(() => new ManagedClusterSession(jSessionId, b925d32c, csrf));
}
