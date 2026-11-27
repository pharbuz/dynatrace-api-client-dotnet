# Dynatrace.Api.Client

[![CI](https://github.com/pharbuz/dynatrace-api-client-dotnet/actions/workflows/ci.yml/badge.svg)](https://github.com/pharbuz/dynatrace-api-client-dotnet/actions/workflows/ci.yml)

> This is an unofficial client. It is not affiliated with, endorsed by or supported by Dynatrace LLC. "Dynatrace" is a
> trademark of Dynatrace LLC.

An asynchronous .NET 10 client for the Dynatrace REST APIs. It is trimming- and Native-AOT-compatible (System.Text.Json
source generation, no reflection).

| Client | APIs | Credentials |
|---|---|---|
| `DynatraceEnvironmentClient` | Configuration API v1, Environment API v1 and v2 (`*.live.dynatrace.com`) | `ApiTokenCredential`, or `OAuthClientCredentials` (Environment API v2 only) |
| `DynatraceAccountClient` | Account Management (`api.dynatrace.com`) | `OAuthClientCredentials` |
| `DynatracePlatformClient` | Platform APIs: App Engine, Davis, Davis CoPilot, Grail (`*.apps.dynatrace.com`) | `OAuthClientCredentials` |

## Installation

```bash
dotnet add package HRBN.Dynatrace.Api.Client
dotnet add package HRBN.Dynatrace.Api.Client.DependencyInjection
```

The second package is only needed for `IServiceCollection` registration. The namespaces are `Dynatrace.Api.Client` and
`Microsoft.Extensions.DependencyInjection`.

## Quick start

### Environment APIs with an access token

```csharp
using var client = DynatraceEnvironmentClient.Create(
    new DynatraceClientOptions { Endpoint = new Uri("https://abc12345.live.dynatrace.com/") },
    new ApiTokenCredential(token));

await foreach (var problem in client.EnvironmentV2.Problems.ListAsync(cancellationToken: ct))
{
    Console.WriteLine($"{problem.DisplayId}: {problem.Title}");
}
```

### Environment API v2 with OAuth

Only Environment API v2 accepts OAuth tokens; using `EnvironmentV1` or `ConfigurationV1` on an OAuth client throws
`InvalidOperationException`.

```csharp
using var client = DynatraceEnvironmentClient.Create(
    new DynatraceClientOptions { Endpoint = new Uri("https://abc12345.live.dynatrace.com/") },
    new OAuthClientCredentials(clientId, clientSecret, accountId, "storage:metrics:read"));

var metric = await client.EnvironmentV2.Metrics.GetAsync("builtin:host.cpu.usage", ct);
Console.WriteLine(metric.DisplayName);
```

### Account Management

The account ID comes from the credentials, so account operations do not take it as an argument.

```csharp
using var account = DynatraceAccountClient.Create(new OAuthClientCredentials(clientId, clientSecret, accountId));

foreach (var zone in await account.ReferenceData.ListTimeZonesAsync(ct))
{
    Console.WriteLine(zone.Name);
}
```

### Platform: a Grail query

```csharp
using var platform = DynatracePlatformClient.Create(
    new DynatraceClientOptions { Endpoint = new Uri("https://abc12345.apps.dynatrace.com/") },
    new OAuthClientCredentials(clientId, clientSecret, accountId, "storage:logs:read storage:buckets:read"));

var started = await platform.GrailQueryExecution.ExecuteAsync(new QueryExecuteRequest("fetch logs | limit 10"), ct);
var records = started.Result?.Records;
while (records is null && started.RequestToken is { } requestToken)
{
    var polled = await platform.GrailQueryExecution.PollAsync(requestToken, requestTimeoutMilliseconds: 2000, cancellationToken: ct);
    records = polled.State == "SUCCEEDED" ? polled.Result?.Records ?? [] : null;
}

Console.WriteLine($"{records?.Count ?? 0} records");
```

### Client lifetime

`Create` builds a client that owns its `HttpClient`; dispose the client when done. To reuse your own `HttpClient`
(for example one from `IHttpClientFactory`), pass it to the constructor instead; the client then leaves it open.
Clients are thread-safe: create one per tenant and share it. OAuth tokens are fetched once and refreshed shortly before
they expire.

## Client reference

| Client property | Sub-clients |
|---|---|
| `DynatraceEnvironmentClient.EnvironmentV2` | `ActiveGates`, `ActiveGateAutoUpdateConfiguration`, `ActiveGateAutoUpdateJobs`, `ActiveGatesRemoteConfiguration`, `OneAgentsRemoteConfiguration`, `ApiTokens`, `AuditLogs`, `CredentialVault`, `CustomTags`, `Entities`, `Events`, `Extensions`, `Hub`, `Logs`, `ManagementZones`, `Metrics`, `MonitoringState`, `NetworkZones`, `Problems`, `SecurityProblems`, `Settings`, `Slos`, `SyntheticMonitors`, `TenantTokens` |
| `DynatraceEnvironmentClient.EnvironmentV1` | `ClusterTime`, `CustomDevices`, `Deployment`, `Events`, `OneAgents`, `SmartscapeHosts`, `SyntheticMonitors`, `ThirdPartySynthetic`, `Timeseries` |
| `DynatraceEnvironmentClient.ConfigurationV1` | `AlertingProfiles`, `AutoTags`, `Dashboards`, `Extensions`, `GeographicRegions`, `MaintenanceWindows`, `ManagementZones`, `MetricEvents`, `Notifications`, `OneAgent`, `Plugins`, `ProcessGroupAnomalyDetection` |
| `DynatraceAccountClient` | `Audits`, `Environments`, `Iam`, `Notifications`, `ReferenceData`, `Settings`, `Subscriptions` |
| `DynatracePlatformClient` | `AppEngineRegistry`, `DavisAnalyzers`, `DavisCopilot`, `GrailQueryAssistance`, `GrailQueryExecution` |

## Paging

List operations return `IAsyncEnumerable<T>` that fetches pages lazily. The first request carries the filters; later
requests carry only `nextPageKey`. To work page by page, or to read `TotalCount`, use the matching `Get…PageAsync`:

```csharp
var query = new ProblemsQuery { ProblemSelector = "status(\"open\")", From = "now-2h" };

await foreach (var problem in client.EnvironmentV2.Problems.ListAsync(query, ct))
{
    Console.WriteLine(problem.Title);
}

var page = await client.EnvironmentV2.Problems.GetPageAsync(query, cancellationToken: ct);
Console.WriteLine($"{page.Items.Count} of {page.TotalCount}");
if (page.NextPageKey is { } next)
{
    page = await client.EnvironmentV2.Problems.GetPageAsync(nextPageKey: next, cancellationToken: ct);
}
```

Times are `DynatraceTime` values: pass a `DateTimeOffset` or a string the API understands, such as `"now-2h"`.

## Errors

| Exception | When |
|---|---|
| `DynatraceApiException` (an `HttpRequestException`) | Dynatrace answered with a status of 400 or higher. `StatusCode`, `Operation`, `Method`, `RequestPath`, `ResponseBody` and, for 429, `RetryAfter` describe the failure; the response body is not part of `Message`. |
| `DynatraceAuthenticationException` | The SSO token request failed or returned an unusable token. |
| `DynatraceProtocolException` | A successful response could not be read (unexpected JSON). |
| `HttpRequestException` | A transport failure (DNS, connection, TLS). |
| `OperationCanceledException` | The caller's token was canceled, `DynatraceClientOptions.Timeout` elapsed, or the client was disposed during the call. |

```csharp
try
{
    await client.EnvironmentV2.Problems.GetAsync("P-123", cancellationToken: ct);
}
catch (DynatraceApiException exception) when (exception.StatusCode == HttpStatusCode.NotFound)
{
    Console.WriteLine($"{exception.Operation} {exception.RequestPath}: {exception.ResponseBody}");
}
catch (DynatraceAuthenticationException exception)
{
    Console.WriteLine($"Sign-in failed ({exception.StatusCode}): {exception.Message}");
}
catch (DynatraceProtocolException exception)
{
    Console.WriteLine($"Unexpected response to {exception.Operation}: {exception.Message}");
}
```

## Retries, rate limits and timeouts

Retries are off by default. When enabled, a request is retried after a fixed delay on a status in
`DynatraceRetryOptions.RetryStatusCodes` or a transport failure; this includes non-idempotent requests. With
`TooManyRequestsStrategy.Wait`, a 429 response is retried after its `Retry-After` delay (5 seconds when absent) for as
long as the server answers 429. `Timeout` bounds the whole call, retries and waits included.

```csharp
var options = new DynatraceClientOptions
{
    Endpoint = new Uri("https://abc12345.live.dynatrace.com/"),
    Timeout = TimeSpan.FromMinutes(2),
    Retry = new DynatraceRetryOptions { MaxRetries = 3, RetryDelay = TimeSpan.FromSeconds(1) },
    TooManyRequests = TooManyRequestsStrategy.Wait,
};
```

Other options: `DefaultHeaders`, `ManagedClusterSession` (Dynatrace Managed cluster cookies), `Proxy`,
`FollowRedirects`, `TokenTimeout`, `LoggerFactory` (requests are logged without secrets) and `TimeProvider`.

## Dependency injection

The `HRBN.Dynatrace.Api.Client.DependencyInjection` package registers each client as a singleton that borrows a named
`HttpClient` from `IHttpClientFactory`. The primary handler is a `SocketsHttpHandler` with a two-minute pooled
connection lifetime, so DNS changes are picked up even though the handler lives as long as the client. When the
options do not set a `LoggerFactory`, the container's `ILoggerFactory` is used.

```csharp
services.AddDynatraceEnvironmentClient(
    _ => new DynatraceClientOptions { Endpoint = new Uri("https://abc12345.live.dynatrace.com/") },
    _ => new ApiTokenCredential(token));

services.AddDynatraceAccountClient(_ => credentials);

services.AddDynatracePlatformClient(
    _ => new DynatraceClientOptions { Endpoint = new Uri("https://abc12345.apps.dynatrace.com/") },
    _ => credentials);
```

Options are created by a `Func<IServiceProvider, DynatraceClientOptions>` (the options type is immutable) and are
evaluated once per service provider. Registrations use `TryAdd` semantics: the first registration of a client wins.

### Several tenants

Keyed overloads register one client per tenant, each with its own named `HttpClient`; resolve them with
`[FromKeyedServices("prod")]` or `GetRequiredKeyedService<DynatraceEnvironmentClient>("prod")`:

```csharp
services.AddDynatraceEnvironmentClient("prod", _ => prodOptions, _ => new ApiTokenCredential(prodToken));
services.AddDynatraceEnvironmentClient("test", _ => testOptions, _ => new ApiTokenCredential(testToken));
```

### Configuring the HTTP clients

Every `Add…Client` method returns the `IHttpClientBuilder` of the client's API `HttpClient`, so handlers can be added
directly. OAuth registrations also use a separate SSO (token) `HttpClient`; `DynatraceHttpClientNames` gives the names:

```csharp
services.AddDynatraceAccountClient(_ => credentials)
    .AddHttpMessageHandler(() => new AuditHandler());

services.AddHttpClient(DynatraceHttpClientNames.Sso(DynatraceHttpClientNames.Account))
    .AddHttpMessageHandler(() => new AuditHandler());
```

| Registration | API client name | SSO client name |
|---|---|---|
| Environment | `DynatraceHttpClientNames.Environment` | `Sso(Environment)` |
| Environment, keyed | `ForKey(Environment, key)` | `Sso(ForKey(Environment, key))` |
| Account | `DynatraceHttpClientNames.Account` | `Sso(Account)` |
| Platform | `DynatraceHttpClientNames.Platform` | `Sso(Platform)` |

### Resilience

To use `Microsoft.Extensions.Http.Resilience` instead of the built-in retries, add its handler to the returned builder:

```csharp
services.AddDynatraceEnvironmentClient(
        _ => new DynatraceClientOptions
        {
            Endpoint = new Uri("https://abc12345.live.dynatrace.com/"),
            Retry = new DynatraceRetryOptions { MaxRetries = 0 },
        },
        _ => new ApiTokenCredential(token))
    .AddStandardResilienceHandler();
```

> **Warning:** keep the library's own `MaxRetries` at `0` when a resilience handler retries, or every failed request is
> retried by both layers. The `HttpClient` timeout is infinite; `DynatraceClientOptions.Timeout` and the resilience
> handler's timeouts apply.

## Native AOT and trimming

Both packages are marked `IsAotCompatible` and use System.Text.Json source generation only. Publishing an app with
`PublishAot=true` produces no trim or AOT warnings from this library; `tests/Dynatrace.Api.Client.AotSmoke` verifies
that on every CI run. Response models keep properties they do not declare in `AdditionalProperties`, so no part of a
response is lost.

## Versioning

Versions follow SemVer. The current version is `0.1.0`; while the major version is 0, a minor release may still change
the public API. The public surface is tracked in `PublicAPI.Shipped.txt`/`PublicAPI.Unshipped.txt` next to each project: a new
or changed public member fails the build until the matching line is added to `PublicAPI.Unshipped.txt`. On a release,
move the unshipped lines to `PublicAPI.Shipped.txt`. Package validation runs on `dotnet pack`; once `0.1.0` is
published, `PackageValidationBaselineVersion` is set to it so breaking changes are reported against that version.

## Building

```bash
dotnet format --verify-no-changes
dotnet build --no-incremental
dotnet test
dotnet pack -c Release -o artifacts
```

## Releasing

Set `<Version>` in `Directory.Build.props`, move the `PublicAPI.Unshipped.txt` lines to `PublicAPI.Shipped.txt`, commit,
then push a matching tag (`v0.1.0`). The `Publish` workflow checks that the tag matches the version, builds, tests and
packs, pushes the packages to nuget.org with trusted publishing (OIDC, no API key) from the `release` environment, and
creates a GitHub release with the packages attached. Tags with a pre-release suffix (`v0.2.0-preview.1`) create a
pre-release.

## License

Apache License 2.0; see [LICENSE](https://github.com/pharbuz/dynatrace-api-client-dotnet/blob/main/LICENSE) and
[NOTICE](https://github.com/pharbuz/dynatrace-api-client-dotnet/blob/main/NOTICE).
