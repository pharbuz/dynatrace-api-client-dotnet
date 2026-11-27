using System.Net;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Account;

/// <summary>An account client over a recording API handler, with SSO always issuing a token.</summary>
public sealed class AccountTestHarness : IDisposable
{
    public AccountTestHarness()
    {
        Sso.Route(HttpMethod.Post, ClientFactory.TokenEndpoint.AbsolutePath, () => ClientFactory.OAuthToken("account-token"));
        Client = ClientFactory.Account(Api, Sso);
    }

    public static string AccountId => ClientFactory.AccountId.ToString("D");

    public static CancellationToken Ct => TestContext.Current.CancellationToken;

    public RecordingHandler Api { get; } = new();

    public RecordingHandler Sso { get; } = new();

    public DynatraceAccountClient Client { get; }

    public CapturedRequest Request => Api.SingleRequest;

    public AccountTestHarness Respond(string json, HttpStatusCode status = HttpStatusCode.OK)
    {
        Api.Enqueue(() => Fixture.Json(json, status));
        return this;
    }

    public AccountTestHarness Respond(HttpStatusCode status)
    {
        Api.Enqueue(() => Fixture.Status(status));
        return this;
    }

    public void Dispose()
    {
        Client.Dispose();
        Api.Dispose();
        Sso.Dispose();
    }
}
