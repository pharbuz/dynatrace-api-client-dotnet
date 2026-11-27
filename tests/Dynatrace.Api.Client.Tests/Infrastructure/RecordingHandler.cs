using System.Collections.Concurrent;

namespace Dynatrace.Api.Client.Tests.Infrastructure;

/// <summary>
/// An <see cref="HttpMessageHandler"/> that records every request and answers from scripted responses.
/// Responses registered for a method and path win over the queue; the queue is consumed in order.
/// </summary>
public sealed class RecordingHandler : HttpMessageHandler
{
    private readonly ConcurrentQueue<Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>>> _queue = new();
    private readonly ConcurrentDictionary<(string Method, string Path), Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>>> _routes = new();
    private readonly ConcurrentQueue<CapturedRequest> _requests = new();

    /// <summary>Gets the recorded requests in the order they were sent.</summary>
    public IReadOnlyList<CapturedRequest> Requests => [.. _requests];

    /// <summary>Gets the only recorded request; fails when there is not exactly one.</summary>
    public CapturedRequest SingleRequest => Requests.Count == 1
        ? Requests[0]
        : throw new InvalidOperationException($"Expected one request but {Requests.Count} were sent.");

    public RecordingHandler Enqueue(Func<HttpResponseMessage> response)
    {
        ArgumentNullException.ThrowIfNull(response);
        _queue.Enqueue((_, _) => Task.FromResult(response()));
        return this;
    }

    public RecordingHandler Enqueue(Func<HttpRequestMessage, Task<HttpResponseMessage>> responder)
    {
        ArgumentNullException.ThrowIfNull(responder);
        _queue.Enqueue((request, _) => responder(request));
        return this;
    }

    /// <summary>Enqueues a responder that can observe the request's cancellation token.</summary>
    public RecordingHandler Enqueue(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder)
    {
        ArgumentNullException.ThrowIfNull(responder);
        _queue.Enqueue(responder);
        return this;
    }

    /// <summary>Answers every request with the given method and escaped absolute path.</summary>
    public RecordingHandler Route(HttpMethod method, string path, Func<HttpResponseMessage> response)
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(response);
        _routes[(method.Method, path)] = (_, _) => Task.FromResult(response());
        return this;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _requests.Enqueue(await CapturedRequest.CaptureAsync(request, cancellationToken));

        var key = (request.Method.Method, request.RequestUri?.AbsolutePath ?? string.Empty);
        if (_routes.TryGetValue(key, out var route))
        {
            return await Respond(route, request, cancellationToken);
        }

        if (_queue.TryDequeue(out var next))
        {
            return await Respond(next, request, cancellationToken);
        }

        throw new InvalidOperationException($"No scripted response for {request.Method} {request.RequestUri}.");
    }

    private static async Task<HttpResponseMessage> Respond(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder,
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var response = await responder(request, cancellationToken);
        response.RequestMessage ??= request;
        return response;
    }
}
