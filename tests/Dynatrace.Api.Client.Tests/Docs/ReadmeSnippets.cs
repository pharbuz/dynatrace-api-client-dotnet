using System.Net;
using Dynatrace.Api.Client.DependencyInjection;
using Dynatrace.Api.Client.Environment.V2;
using Dynatrace.Api.Client.Platform.Grail;
using Microsoft.Extensions.DependencyInjection;

namespace Dynatrace.Api.Client.Tests.Docs;

/// <summary>
/// The C# code blocks of <c>README.md</c>, one method per block, so a README change that no longer compiles fails the
/// build. Keep both in sync.
/// </summary>
internal static class ReadmeSnippets
{
    public static async Task EnvironmentWithApiTokenAsync(string token, CancellationToken ct)
    {
        using var client = DynatraceEnvironmentClient.Create(
            new DynatraceClientOptions { Endpoint = new Uri("https://abc12345.live.dynatrace.com/") },
            new ApiTokenCredential(token));

        await foreach (var problem in client.EnvironmentV2.Problems.ListAsync(cancellationToken: ct))
        {
            Console.WriteLine($"{problem.DisplayId}: {problem.Title}");
        }
    }

    public static async Task EnvironmentWithOAuthAsync(string clientId, string clientSecret, Guid accountId, CancellationToken ct)
    {
        using var client = DynatraceEnvironmentClient.Create(
            new DynatraceClientOptions { Endpoint = new Uri("https://abc12345.live.dynatrace.com/") },
            new OAuthClientCredentials(clientId, clientSecret, accountId, "storage:metrics:read"));

        var metric = await client.EnvironmentV2.Metrics.GetAsync("builtin:host.cpu.usage", ct);
        Console.WriteLine(metric.DisplayName);
    }

    public static async Task AccountAsync(string clientId, string clientSecret, Guid accountId, CancellationToken ct)
    {
        using var account = DynatraceAccountClient.Create(new OAuthClientCredentials(clientId, clientSecret, accountId));

        foreach (var zone in await account.ReferenceData.ListTimeZonesAsync(ct))
        {
            Console.WriteLine(zone.Name);
        }
    }

    public static async Task PlatformAsync(string clientId, string clientSecret, Guid accountId, CancellationToken ct)
    {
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
    }

    public static async Task PagingAsync(DynatraceEnvironmentClient client, CancellationToken ct)
    {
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
    }

    public static async Task ErrorsAsync(DynatraceEnvironmentClient client, CancellationToken ct)
    {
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
    }

    public static DynatraceClientOptions RetryOptions()
    {
        var options = new DynatraceClientOptions
        {
            Endpoint = new Uri("https://abc12345.live.dynatrace.com/"),
            Timeout = TimeSpan.FromMinutes(2),
            Retry = new DynatraceRetryOptions { MaxRetries = 3, RetryDelay = TimeSpan.FromSeconds(1) },
            TooManyRequests = TooManyRequestsStrategy.Wait,
        };
        return options;
    }

    public static void DependencyInjection(IServiceCollection services, string token, OAuthClientCredentials credentials)
    {
        services.AddDynatraceEnvironmentClient(
            _ => new DynatraceClientOptions { Endpoint = new Uri("https://abc12345.live.dynatrace.com/") },
            _ => new ApiTokenCredential(token));

        services.AddDynatraceAccountClient(_ => credentials);

        services.AddDynatracePlatformClient(
            _ => new DynatraceClientOptions { Endpoint = new Uri("https://abc12345.apps.dynatrace.com/") },
            _ => credentials);
    }

    public static void KeyedTenants(IServiceCollection services, DynatraceClientOptions prodOptions, DynatraceClientOptions testOptions, string prodToken, string testToken)
    {
        services.AddDynatraceEnvironmentClient("prod", _ => prodOptions, _ => new ApiTokenCredential(prodToken));
        services.AddDynatraceEnvironmentClient("test", _ => testOptions, _ => new ApiTokenCredential(testToken));
    }

    public static void HttpClientNames(IServiceCollection services, OAuthClientCredentials credentials)
    {
        services.AddDynatraceAccountClient(_ => credentials)
            .AddHttpMessageHandler(() => new AuditHandler());

        services.AddHttpClient(DynatraceHttpClientNames.Sso(DynatraceHttpClientNames.Account))
            .AddHttpMessageHandler(() => new AuditHandler());
    }

    public static IHttpClientBuilder Resilience(IServiceCollection services, string token)
        => services.AddDynatraceEnvironmentClient(
            _ => new DynatraceClientOptions
            {
                Endpoint = new Uri("https://abc12345.live.dynatrace.com/"),
                Retry = new DynatraceRetryOptions { MaxRetries = 0 },
            },
            _ => new ApiTokenCredential(token));

    /// <summary>Stands in for a user handler in the snippets.</summary>
    private sealed class AuditHandler : DelegatingHandler;
}
