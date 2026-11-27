using System.Net;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Core;

/// <summary>
/// Cancellation reaches every wait the client performs, and disposing the client cancels in-flight calls
/// (<see cref="OperationCanceledException"/>) and rejects new ones (<see cref="ObjectDisposedException"/>).
/// </summary>
public sealed class CancellationTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task AlreadyCanceledTokenSendsNothing()
    {
        using var handler = new RecordingHandler();
        using var client = ClientFactory.Environment(handler);
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.Transport.GetJsonAsync(cancellation.Token));

        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task CancelingDuringTheRequestCancelsTheHandler()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var handlerCanceled = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var handler = new RecordingHandler().Enqueue(async (_, cancellationToken) =>
        {
            using var registration = cancellationToken.Register(() => handlerCanceled.TrySetResult());
            started.SetResult();
            await Task.Delay(Timeout.Infinite, cancellationToken);
            return Fixture.Json("{}");
        });
        using var client = ClientFactory.Environment(handler);
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(Ct);

        var call = client.Transport.GetJsonAsync(cancellation.Token);
        await started.Task.WaitAsync(Ct);
        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => call);
        await handlerCanceled.Task.WaitAsync(Ct);
    }

    [Fact]
    public async Task CancelingDuringTheRetryDelayStopsRetrying()
    {
        var time = new ManualTimeProvider();
        using var handler = new RecordingHandler().Enqueue(() => Fixture.Status(HttpStatusCode.ServiceUnavailable));
        using var client = ClientFactory.Environment(handler, RetryOptions(time));
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(Ct);

        var call = client.Transport.GetJsonAsync(cancellation.Token);
        await WaitForTimerAsync(time);
        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => call);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task CancelingDuringTheTooManyRequestsWaitStopsWaiting()
    {
        var time = new ManualTimeProvider();
        using var handler = new RecordingHandler()
            .Enqueue(() => new HttpResponseMessage(HttpStatusCode.TooManyRequests) { Headers = { { "Retry-After", "60" } } });
        using var client = ClientFactory.Environment(handler, ClientFactory.Options(timeProvider: time, tooManyRequests: TooManyRequestsStrategy.Wait));
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(Ct);

        var call = client.Transport.GetJsonAsync(cancellation.Token);
        await WaitForTimerAsync(time);
        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => call);
        Assert.Equal([TimeSpan.FromSeconds(60)], time.ScheduledDelays);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task CancelingBetweenPagesStopsEnumeration()
    {
        using var handler = new RecordingHandler()
            .Enqueue(() => Fixture.Json("""{"entities": [{"entityId": "HOST-1", "displayName": "h"}], "nextPageKey": "k2"}"""));
        using var client = ClientFactory.Environment(handler);
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(Ct);
        var seen = new List<string?>();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
        {
            await foreach (var entity in client.EnvironmentV2.Entities.ListAsync("type(HOST)", cancellationToken: cancellation.Token))
            {
                seen.Add(entity.EntityId);
                await cancellation.CancelAsync();
            }
        });

        Assert.Equal(["HOST-1"], seen);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task CancelingTheTokenPassedToTheEnumeratorStopsEnumeration()
    {
        using var handler = new RecordingHandler()
            .Enqueue(() => Fixture.Json("""{"entities": [{"entityId": "HOST-1", "displayName": "h"}], "nextPageKey": "k2"}"""));
        using var client = ClientFactory.Environment(handler);
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(Ct);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
        {
            await foreach (var _ in client.EnvironmentV2.Entities.ListAsync("type(HOST)", cancellationToken: TestContext.Current.CancellationToken).WithCancellation(cancellation.Token))
            {
                await cancellation.CancelAsync();
            }
        });

        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task DisposingDuringTheRequestCancelsItAndRejectsNewCalls()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var handler = new RecordingHandler().Enqueue(async (_, cancellationToken) =>
        {
            started.SetResult();
            await Task.Delay(Timeout.Infinite, cancellationToken);
            return Fixture.Json("{}");
        });
        var client = ClientFactory.Environment(handler);

        var call = client.EnvironmentV2.TenantTokens.StartRotationAsync(Ct);
        await started.Task.WaitAsync(Ct);
        client.Dispose();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => call);
        await Assert.ThrowsAsync<ObjectDisposedException>(() => client.Transport.GetJsonAsync(Ct));
        Assert.Throws<ObjectDisposedException>(() => client.EnvironmentV2);
    }

    [Fact]
    public async Task DisposingDuringTheRetryDelayCancelsWithoutRetrying()
    {
        var time = new ManualTimeProvider();
        using var handler = new RecordingHandler().Enqueue(() => Fixture.Status(HttpStatusCode.ServiceUnavailable));
        var client = ClientFactory.Environment(handler, RetryOptions(time));

        var call = client.Transport.GetJsonAsync(Ct);
        await WaitForTimerAsync(time);
        client.Dispose();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => call);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task DisposingDuringTheTokenRequestCancelsTheCall()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var sso = new RecordingHandler().Enqueue(async (_, cancellationToken) =>
        {
            started.SetResult();
            await Task.Delay(Timeout.Infinite, cancellationToken);
            return ClientFactory.OAuthToken("never");
        });
        using var api = new RecordingHandler();
        var client = ClientFactory.OAuthEnvironment(api, sso);

        var call = client.Transport.GetJsonAsync(Ct);
        await started.Task.WaitAsync(Ct);
        client.Dispose();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => call);
        Assert.Empty(api.Requests);
    }

    private static DynatraceClientOptions RetryOptions(ManualTimeProvider time)
        => ClientFactory.Options(
            timeProvider: time,
            retry: new DynatraceRetryOptions { MaxRetries = 3, RetryDelay = TimeSpan.FromSeconds(10) });

    /// <summary>Waits until the client has started a delay on <paramref name="time"/>.</summary>
    private static async Task WaitForTimerAsync(ManualTimeProvider time)
    {
        while (time.ScheduledDelays.Count == 0)
        {
            Ct.ThrowIfCancellationRequested();
            await Task.Delay(1, Ct);
        }
    }
}
