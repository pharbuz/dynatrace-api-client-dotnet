using System.Collections.Concurrent;
using System.Net;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Core;

public sealed class LoggingTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    [Trait("Matrix", "T-INF-20")]
    [Trait("Difference", "I-11")]
    public async Task LogsDescribeRequestsWithoutSecrets()
    {
        using var loggerFactory = new CapturingLoggerFactory();
        using var handler = new RecordingHandler()
            .Enqueue(() => Fixture.Status(HttpStatusCode.TooManyRequests))
            .Enqueue(() => Fixture.Json("""{"secretValue":"from-body"}"""));
        var options = ClientFactory.Options(
            timeProvider: new ManualTimeProvider { AutoAdvance = true },
            tooManyRequests: TooManyRequestsStrategy.Wait,
            session: new ManagedClusterSession("cookie-js", "cookie-b9", "cookie-csrf"),
            loggerFactory: loggerFactory);
        using var client = ClientFactory.Environment(handler, options);
        var request = new DynatraceRequest(HttpMethod.Post, "api/v2/test", "Create")
        {
            Query = new QueryBuilder().Add("entitySelector", "secret-selector"),
            Content = Contents.Text("secret-body"),
        };

        await client.Transport.SendAsync(request, Ct);

        var messages = loggerFactory.Messages;
        Assert.Contains(messages, message => message.Level == LogLevel.Debug && message.Text.Contains("Sending POST /api/v2/test", StringComparison.Ordinal));
        Assert.Contains(messages, message => message.Level == LogLevel.Warning && message.Text.Contains("HTTP 429", StringComparison.Ordinal));
        foreach (var secret in new[] { ClientFactory.ApiToken, "cookie-js", "secret-selector", "secret-body", "from-body" })
        {
            Assert.DoesNotContain(messages, message => message.Text.Contains(secret, StringComparison.Ordinal));
        }
    }

    private sealed record LogEntry(LogLevel Level, string Category, string Text);

    private sealed class CapturingLoggerFactory : ILoggerFactory
    {
        private readonly ConcurrentQueue<LogEntry> _messages = new();

        public IReadOnlyList<LogEntry> Messages => [.. _messages];

        public void AddProvider(ILoggerProvider provider)
        {
        }

        public ILogger CreateLogger(string categoryName) => new CapturingLogger(categoryName, _messages);

        public void Dispose()
        {
        }
    }

    private sealed class CapturingLogger(string category, ConcurrentQueue<LogEntry> messages) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull
            => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            => messages.Enqueue(new LogEntry(logLevel, category, formatter(state, exception)));
    }
}
