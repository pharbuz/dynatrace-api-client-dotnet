using System.Net;
using System.Net.Http.Headers;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Core;

public sealed class RetryPolicyTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static DynatraceClientOptions Options(
        ManualTimeProvider time,
        int maxRetries = 0,
        TimeSpan? delay = null,
        IReadOnlySet<int>? statuses = null,
        TooManyRequestsStrategy strategy = TooManyRequestsStrategy.Fail)
        => ClientFactory.Options(
            timeProvider: time,
            retry: new DynatraceRetryOptions
            {
                MaxRetries = maxRetries,
                RetryDelay = delay ?? TimeSpan.Zero,
                RetryStatusCodes = statuses ?? DynatraceRetryOptions.DefaultRetryStatusCodes,
            },
            tooManyRequests: strategy);

    [Fact]
    public async Task NoRetriesByDefault()
    {
        using var handler = new RecordingHandler().Enqueue(() => Fixture.Status(HttpStatusCode.ServiceUnavailable));
        using var client = ClientFactory.Environment(handler, Options(new ManualTimeProvider()));

        await Assert.ThrowsAsync<DynatraceApiException>(() => client.Transport.GetJsonAsync(Ct));

        Assert.Single(handler.Requests);
    }

    [Fact]
    [Trait("Matrix", "T-INF-11")]
    public async Task RetriesWithFixedDelayUntilSuccess()
    {
        var time = new ManualTimeProvider { AutoAdvance = true };
        using var handler = new RecordingHandler()
            .Enqueue(() => Fixture.Status(HttpStatusCode.ServiceUnavailable))
            .Enqueue(() => Fixture.Status(HttpStatusCode.ServiceUnavailable))
            .Enqueue(() => Fixture.Json("{}"));
        using var client = ClientFactory.Environment(handler, Options(time, maxRetries: 2, delay: TimeSpan.FromMilliseconds(250)));

        await client.Transport.GetJsonAsync(Ct);

        Assert.Equal(3, handler.Requests.Count);
        Assert.Equal([TimeSpan.FromMilliseconds(250), TimeSpan.FromMilliseconds(250)], time.ScheduledDelays);
    }

    [Fact]
    public async Task ClientErrorsInTheDefaultStatusSetAreRetried()
    {
        using var handler = new RecordingHandler()
            .Enqueue(() => Fixture.Status(HttpStatusCode.BadRequest))
            .Enqueue(() => Fixture.Json("{}"));
        using var client = ClientFactory.Environment(handler, Options(new ManualTimeProvider(), maxRetries: 1));

        await client.Transport.GetJsonAsync(Ct);

        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task StatusesOutsideTheConfiguredSetAreNotRetried()
    {
        using var handler = new RecordingHandler().Enqueue(() => Fixture.Status(HttpStatusCode.BadRequest));
        using var client = ClientFactory.Environment(
            handler, Options(new ManualTimeProvider(), maxRetries: 3, statuses: new HashSet<int> { 503 }));

        var exception = await Assert.ThrowsAsync<DynatraceApiException>(() => client.Transport.GetJsonAsync(Ct));

        Assert.Equal(HttpStatusCode.BadRequest, exception.StatusCode);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task RetriesAreExhaustedThenTheLastStatusIsReported()
    {
        using var handler = new RecordingHandler()
            .Enqueue(() => Fixture.Status(HttpStatusCode.BadGateway))
            .Enqueue(() => Fixture.Status(HttpStatusCode.GatewayTimeout));
        using var client = ClientFactory.Environment(handler, Options(new ManualTimeProvider(), maxRetries: 1));

        var exception = await Assert.ThrowsAsync<DynatraceApiException>(() => client.Transport.GetJsonAsync(Ct));

        Assert.Equal(HttpStatusCode.GatewayTimeout, exception.StatusCode);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    [Trait("Matrix", "T-INF-11")]
    public async Task TransportFailuresAreRetriedForAnyMethodWithTheSameBody()
    {
        using var handler = new RecordingHandler()
            .Enqueue(_ => Task.FromException<HttpResponseMessage>(new HttpRequestException(HttpRequestError.ConnectionError, "down")))
            .Enqueue(() => Fixture.Status(HttpStatusCode.NoContent));
        using var client = ClientFactory.Environment(handler, Options(new ManualTimeProvider(), maxRetries: 1));
        var request = new DynatraceRequest(HttpMethod.Post, "api/v2/test", "Post")
        {
            Content = Contents.Multipart([MultipartPart.File("file", "a.zip", new byte[] { 1, 2, 3 }, Contents.Zip)]),
        };

        await client.Transport.SendAsync(request, Ct);

        Assert.Equal(2, handler.Requests.Count);
        Assert.Equal(handler.Requests[0].Body, handler.Requests[1].Body);
    }

    [Fact]
    [Trait("Matrix", "T-INF-12")]
    public async Task TooManyRequestsFailsByDefaultAndExposesRetryAfter()
    {
        using var handler = new RecordingHandler().Enqueue(() =>
        {
            var response = Fixture.Status(HttpStatusCode.TooManyRequests);
            response.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(7));
            return response;
        });
        using var client = ClientFactory.Environment(handler, Options(new ManualTimeProvider()));

        var exception = await Assert.ThrowsAsync<DynatraceApiException>(() => client.Transport.GetJsonAsync(Ct));

        Assert.Equal(TimeSpan.FromSeconds(7), exception.RetryAfter);
        Assert.Single(handler.Requests);
    }

    [Fact]
    [Trait("Matrix", "T-INF-12")]
    public async Task WaitStrategySleepsForRetryAfterAndRepeats()
    {
        var time = new ManualTimeProvider { AutoAdvance = true };
        using var handler = new RecordingHandler()
            .Enqueue(() =>
            {
                var response = Fixture.Status(HttpStatusCode.TooManyRequests);
                response.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(7));
                return response;
            })
            .Enqueue(() => Fixture.Status(HttpStatusCode.TooManyRequests))
            .Enqueue(() => Fixture.Json("{}"));
        using var client = ClientFactory.Environment(handler, Options(time, strategy: TooManyRequestsStrategy.Wait));

        await client.Transport.GetJsonAsync(Ct);

        Assert.Equal(3, handler.Requests.Count);
        Assert.Equal([TimeSpan.FromSeconds(7), TimeSpan.FromSeconds(5)], time.ScheduledDelays);
    }

    [Fact]
    [Trait("Difference", "I-10")]
    public async Task WaitStrategyHonorsHttpDateRetryAfterAndResendsTheBody()
    {
        var time = new ManualTimeProvider { AutoAdvance = true };
        var retryAt = time.GetUtcNow().AddSeconds(30);
        using var handler = new RecordingHandler()
            .Enqueue(() =>
            {
                var response = Fixture.Status(HttpStatusCode.TooManyRequests);
                response.Headers.RetryAfter = new RetryConditionHeaderValue(retryAt);
                return response;
            })
            .Enqueue(() => Fixture.Status(HttpStatusCode.NoContent));
        using var client = ClientFactory.Environment(handler, Options(time, strategy: TooManyRequestsStrategy.Wait));
        var request = new DynatraceRequest(HttpMethod.Post, "api/v2/metrics/ingest", "Ingest")
        {
            Content = Contents.Text("cpu 1"),
        };

        await client.Transport.SendAsync(request, Ct);

        Assert.Equal([TimeSpan.FromSeconds(30)], time.ScheduledDelays);
        Assert.Equal("cpu 1", handler.Requests[1].BodyText);
    }

    [Fact]
    public async Task WaitIsCanceledByTheCaller()
    {
        var time = new ManualTimeProvider();
        using var handler = new RecordingHandler().Enqueue(() => Fixture.Status(HttpStatusCode.TooManyRequests));
        using var client = ClientFactory.Environment(handler, Options(time, strategy: TooManyRequestsStrategy.Wait));
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(Ct);

        var call = client.Transport.GetJsonAsync(cancellation.Token);
        while (time.ScheduledDelays.Count == 0)
        {
            await Task.Yield();
        }

        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => call);
    }

    [Fact]
    [Trait("Difference", "I-14")]
    public async Task TimeoutCoversTheWholeOperation()
    {
        var time = new ManualTimeProvider();
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var handler = new RecordingHandler().Enqueue(async (_, cancellationToken) =>
        {
            started.SetResult();
            await Task.Delay(Timeout.Infinite, cancellationToken);
            return Fixture.Json("{}");
        });
        using var client = ClientFactory.Environment(
            handler, ClientFactory.Options(timeProvider: time, timeout: TimeSpan.FromSeconds(10)));

        var call = client.Transport.GetJsonAsync(Ct);
        await started.Task.WaitAsync(Ct);
        time.Advance(TimeSpan.FromSeconds(10));

        await Assert.ThrowsAsync<TimeoutException>(() => call);
    }
}
