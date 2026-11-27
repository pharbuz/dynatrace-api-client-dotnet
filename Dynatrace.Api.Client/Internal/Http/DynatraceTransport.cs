using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Dynatrace.Api.Client.Internal.Authentication;
using Dynatrace.Api.Client.Internal.Paging;
using Microsoft.Extensions.Logging;

namespace Dynatrace.Api.Client.Internal.Http;

/// <summary>
/// Sends Dynatrace operations: retries, the
/// optional HTTP 429 wait loop, one replay after 401 for refreshable credentials, and an error for status ≥ 400.
/// </summary>
internal sealed class DynatraceTransport
{
    private readonly HttpClient _client;
    private readonly DynatraceClientOptions _options;
    private readonly IRequestAuthenticator _authenticator;
    private readonly ILogger _logger;
    private readonly ClientLifetime _lifetime;
    private readonly TimeProvider _time;

    internal DynatraceTransport(
        HttpClient client,
        Uri endpoint,
        DynatraceClientOptions options,
        IRequestAuthenticator authenticator,
        ILogger logger,
        ClientLifetime lifetime)
    {
        _client = client;
        Endpoint = endpoint;
        _options = options;
        _authenticator = authenticator;
        _logger = logger;
        _lifetime = lifetime;
        _time = options.TimeProvider;
    }

    internal Uri Endpoint { get; }

    internal ILogger Logger => _logger;

    internal TimeProvider Time => _time;

    /// <summary>Sends the request and deserializes a required JSON body.</summary>
    internal Task<T> SendJsonAsync<T>(DynatraceRequest request, JsonTypeInfo<T> typeInfo, CancellationToken cancellationToken)
        => ExecuteAsync(request, (response, token) => ReadJsonAsync(response, typeInfo, request.Operation, token), cancellationToken);

    /// <summary>Sends the request; an empty body yields <see langword="null"/>.</summary>
    internal Task<T?> SendOptionalJsonAsync<T>(DynatraceRequest request, JsonTypeInfo<T> typeInfo, CancellationToken cancellationToken)
        where T : class
        => ExecuteAsync(request, async (response, token) =>
        {
            var bytes = await response.Content.ReadAsByteArrayAsync(token).ConfigureAwait(false);
            return bytes.Length == 0
                ? null
                : JsonSerializer.Deserialize(bytes, typeInfo)
                    ?? throw new DynatraceProtocolException(request.Operation, "the body was JSON null.");
        }, cancellationToken);

    /// <summary>Sends the request and discards the response body.</summary>
    internal Task SendAsync(DynatraceRequest request, CancellationToken cancellationToken)
        => ExecuteAsync(request, static (_, _) => Task.FromResult(true), cancellationToken);

    /// <summary>Sends the request and returns the <c>Location</c> response header, if any.</summary>
    internal Task<string?> SendForLocationAsync(DynatraceRequest request, CancellationToken cancellationToken)
        => ExecuteAsync(
            request,
            static (response, _) => Task.FromResult(
                response.Headers.Location?.OriginalString
                ?? (response.Headers.TryGetValues("location", out var values) ? values.FirstOrDefault() : null)),
            cancellationToken);

    internal Task<string> SendTextAsync(DynatraceRequest request, CancellationToken cancellationToken)
        => ExecuteAsync(request, static (response, token) => response.Content.ReadAsStringAsync(token), cancellationToken);

    internal Task<byte[]> SendBytesAsync(DynatraceRequest request, CancellationToken cancellationToken)
        => ExecuteAsync(request, static (response, token) => response.Content.ReadAsByteArrayAsync(token), cancellationToken);

    /// <summary>Returns the streamed response; the caller owns and must dispose the result.</summary>
    internal Task<DynatraceBinaryResponse> SendBinaryAsync(DynatraceRequest request, CancellationToken cancellationToken)
        => ExecuteAsync(request, DynatraceBinaryResponse.CreateAsync, cancellationToken, transferResponse: true);

    /// <summary>Reads a JSON array body plus the <c>next-page-key</c> and <c>total-count</c> headers.</summary>
    internal Task<HeaderPage<T>> SendHeaderPageAsync<T>(
        DynatraceRequest request, JsonTypeInfo<IReadOnlyList<T>> typeInfo, CancellationToken cancellationToken)
        => ExecuteAsync(request, async (response, token) =>
        {
            var items = await ReadJsonAsync(response, typeInfo, request.Operation, token).ConfigureAwait(false);
            var nextPageKey = response.Headers.TryGetValues("next-page-key", out var keys) ? keys.FirstOrDefault() : null;
            long? totalCount = response.Headers.TryGetValues("total-count", out var totals) &&
                long.TryParse(totals.FirstOrDefault(), System.Globalization.CultureInfo.InvariantCulture, out var total)
                    ? total
                    : null;
            return new HeaderPage<T>(items, nextPageKey, totalCount);
        }, cancellationToken);

    private async Task<T> ExecuteAsync<T>(
        DynatraceRequest request,
        Func<HttpResponseMessage, CancellationToken, Task<T>> read,
        CancellationToken cancellationToken,
        bool transferResponse = false)
    {
        _lifetime.ThrowIfDisposed();
        var uri = RequestUri.Build(Endpoint, request.Path, request.Query);
        var method = request.Method.Method;
        var path = uri.AbsolutePath;
        using var activity = Telemetry.ActivitySource.StartActivity(request.Operation, ActivityKind.Client);
        activity?.SetTag("http.request.method", method);
        activity?.SetTag("url.path", path);
        using var deadline = _options.Timeout is { } timeout ? new CancellationTokenSource(timeout, _time) : null;
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken, _lifetime.Token, deadline?.Token ?? CancellationToken.None);
        var token = linked.Token;
        var started = _time.GetTimestamp();
        HttpResponseMessage? response = null;
        try
        {
            response = await SendWithTooManyRequestsWaitAsync(request, uri, token).ConfigureAwait(false);
            var status = (int)response.StatusCode;
            activity?.SetTag("http.response.status_code", status);
            if (_logger.IsEnabled(LogLevel.Debug))
            {
                var elapsedMilliseconds = (long)_time.GetElapsedTime(started).TotalMilliseconds;
                HttpLog.Received(_logger, method, path, status, elapsedMilliseconds);
            }

            if (!response.IsSuccessStatusCode && !(request.AllowNotModified && response.StatusCode == HttpStatusCode.NotModified))
            {
                throw await CreateApiExceptionAsync(request, path, response, token).ConfigureAwait(false);
            }

            var result = await read(response, token).ConfigureAwait(false);
            if (transferResponse)
            {
                response = null;
            }

            return result;
        }
        catch (OperationCanceledException exception) when (
            deadline?.IsCancellationRequested == true && !cancellationToken.IsCancellationRequested && !_lifetime.IsDisposed)
        {
            throw new TimeoutException($"Dynatrace operation '{request.Operation}' exceeded its time budget of {_options.Timeout}.", exception);
        }
        catch (JsonException exception)
        {
            throw new DynatraceProtocolException(request.Operation, "the JSON body could not be read.", exception);
        }
        catch (HttpRequestException exception) when (exception is not DynatraceApiException)
        {
            throw new HttpRequestException(
                exception.HttpRequestError, $"The Dynatrace request {method} {path} failed.", exception, exception.StatusCode);
        }
        catch (IOException exception)
        {
            throw new HttpRequestException(
                HttpRequestError.ResponseEnded, $"The response to {method} {path} could not be read.", exception);
        }
        finally
        {
            response?.Dispose();
        }
    }

    /// <summary>After retries, wait and repeat while 429 and the strategy is Wait.</summary>
    private async Task<HttpResponseMessage> SendWithTooManyRequestsWaitAsync(DynatraceRequest request, Uri uri, CancellationToken token)
    {
        var response = await SendWithRetriesAsync(request, uri, token).ConfigureAwait(false);
        while (response.StatusCode == HttpStatusCode.TooManyRequests && _options.TooManyRequests == TooManyRequestsStrategy.Wait)
        {
            var delay = RetryAfter.Parse(response, _time) ?? RetryAfter.DefaultTooManyRequestsDelay;
            response.Dispose();
            HttpLog.RateLimited(_logger, delay.TotalSeconds, request.Method.Method, uri.AbsolutePath);
            Telemetry.Retries.Add(1, new KeyValuePair<string, object?>("operation", request.Operation));
            await Task.Delay(delay, _time, token).ConfigureAwait(false);
            response = await SendWithRetriesAsync(request, uri, token).ConfigureAwait(false);
        }

        return response;
    }

    /// <summary>Any method, fixed delay, status set or transport failure.</summary>
    private async Task<HttpResponseMessage> SendWithRetriesAsync(DynatraceRequest request, Uri uri, CancellationToken token)
    {
        var retry = _options.Retry;
        for (var attempt = 0; ; attempt++)
        {
            var canRetry = attempt < retry.MaxRetries;
            HttpResponseMessage response;
            try
            {
                response = await SendAuthenticatedAsync(request, uri, token).ConfigureAwait(false);
            }
            catch (HttpRequestException exception) when (canRetry)
            {
                await DelayRetryAsync(request, uri, exception.HttpRequestError.ToString(), attempt + 1, token).ConfigureAwait(false);
                continue;
            }

            if (canRetry && retry.RetryStatusCodes.Contains((int)response.StatusCode))
            {
                var status = $"HTTP {(int)response.StatusCode}";
                response.Dispose();
                await DelayRetryAsync(request, uri, status, attempt + 1, token).ConfigureAwait(false);
                continue;
            }

            return response;
        }
    }

    private async Task DelayRetryAsync(DynatraceRequest request, Uri uri, string reason, int retryNumber, CancellationToken token)
    {
        HttpLog.Retrying(_logger, request.Method.Method, uri.AbsolutePath, reason, retryNumber);
        Telemetry.Retries.Add(1, new KeyValuePair<string, object?>("operation", request.Operation));
        if (_options.Retry.RetryDelay > TimeSpan.Zero)
        {
            await Task.Delay(_options.Retry.RetryDelay, _time, token).ConfigureAwait(false);
        }
    }

    /// <summary>One replay with a fresh token after 401.</summary>
    private async Task<HttpResponseMessage> SendAuthenticatedAsync(DynatraceRequest request, Uri uri, CancellationToken token)
    {
        var authorization = await _authenticator.GetAuthorizationAsync(token).ConfigureAwait(false);
        var response = await SendOnceAsync(request, uri, authorization, token).ConfigureAwait(false);
        if (response.StatusCode == HttpStatusCode.Unauthorized && _authenticator.CanRefresh)
        {
            response.Dispose();
            _authenticator.Invalidate(authorization);
            HttpLog.ReplayingUnauthorized(_logger, request.Method.Method, uri.AbsolutePath);
            authorization = await _authenticator.GetAuthorizationAsync(token).ConfigureAwait(false);
            response = await SendOnceAsync(request, uri, authorization, token).ConfigureAwait(false);
        }

        return response;
    }

    private async Task<HttpResponseMessage> SendOnceAsync(
        DynatraceRequest request, Uri uri, System.Net.Http.Headers.AuthenticationHeaderValue authorization, CancellationToken token)
    {
        using var message = new HttpRequestMessage(request.Method, uri);
        SetHeader(message, "Accept", request.Accept);
        foreach (var (name, value) in _options.DefaultHeaders ?? new Dictionary<string, string>())
        {
            SetHeader(message, name, value);
        }

        foreach (var (name, value) in request.Headers)
        {
            SetHeader(message, name, value);
        }

        message.Headers.Authorization = authorization;
        if (_options.ManagedClusterSession is { } session)
        {
            SetHeader(message, "Cookie", session.CookieHeader);
        }

        message.Content = request.Content?.Invoke();
        HttpLog.Sending(_logger, request.Method.Method, uri.AbsolutePath, request.Operation);
        return await _client.SendAsync(message, HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(false);
    }

    private static void SetHeader(HttpRequestMessage message, string name, string value)
    {
        message.Headers.Remove(name);
        if (!message.Headers.TryAddWithoutValidation(name, value))
        {
            throw new InvalidOperationException($"The '{name}' header cannot be set on a request.");
        }
    }

    private async Task<DynatraceApiException> CreateApiExceptionAsync(
        DynatraceRequest request, string path, HttpResponseMessage response, CancellationToken token)
    {
        var body = await ResponseText.ReadTruncatedAsync(response, token).ConfigureAwait(false);
        return new DynatraceApiException(
            response.StatusCode,
            request.Operation,
            request.Method.Method,
            path,
            RetryAfter.Parse(response, _time),
            body,
            response.Content.Headers.ContentType?.MediaType);
    }

    private static async Task<T> ReadJsonAsync<T>(
        HttpResponseMessage response, JsonTypeInfo<T> typeInfo, string operation, CancellationToken token)
        => await response.Content.ReadFromJsonAsync(typeInfo, token).ConfigureAwait(false)
            ?? throw new DynatraceProtocolException(operation, "the body was empty or JSON null.");
}
