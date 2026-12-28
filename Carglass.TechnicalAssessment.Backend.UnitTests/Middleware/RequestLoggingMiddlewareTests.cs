using Carglass.TechnicalAssessment.Backend.Api.Extensions;
using Carglass.TechnicalAssessment.Backend.Api.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Middleware;

public class RequestLoggingMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_LogsRequestDataWithFinalStatus()
    {
        var logger = new CapturingLogger<RequestLoggingMiddleware>();
        var context = new DefaultHttpContext();
        context.Request.Method = "GET";
        context.Request.Path = "/clients";
        context.TraceIdentifier = "trace-log";

        var middleware = new RequestLoggingMiddleware(
            next =>
            {
                next.Response.StatusCode = StatusCodes.Status204NoContent;
                return Task.CompletedTask;
            },
            logger);

        await middleware.InvokeAsync(context);

        var entry = Assert.Single(logger.Entries);
        Assert.Equal(LogLevel.Information, entry.Level);
        Assert.Equal("GET", entry.State["HttpMethod"]);
        Assert.Equal("/clients", entry.State["RequestPath"]?.ToString());
        Assert.Equal(StatusCodes.Status204NoContent, entry.State["StatusCode"]);
        Assert.True(Convert.ToInt64(entry.State["ElapsedMilliseconds"]) >= 0);
        Assert.Equal(context.GetTraceId(), entry.State["TraceId"]);
    }

    [Fact]
    public async Task InvokeAsync_WhenNextThrows_LogsAndRethrows()
    {
        var logger = new CapturingLogger<RequestLoggingMiddleware>();
        var context = new DefaultHttpContext();
        context.Request.Method = "POST";
        context.Request.Path = "/clients";
        context.TraceIdentifier = "trace-error";
        var expected = new InvalidOperationException("boom");

        var middleware = new RequestLoggingMiddleware(
            _ => throw expected,
            logger);

        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(() => middleware.InvokeAsync(context));

        Assert.Same(expected, thrown);
        var entry = Assert.Single(logger.Entries);
        Assert.Equal(LogLevel.Information, entry.Level);
        Assert.Equal("POST", entry.State["HttpMethod"]);
        Assert.Equal("/clients", entry.State["RequestPath"]?.ToString());
        Assert.Equal(context.GetTraceId(), entry.State["TraceId"]);
    }

    private sealed class CapturingLogger<T> : ILogger<T>
    {
        public List<CapturedLog> Entries { get; } = new();

        public IDisposable BeginScope<TState>(TState state) => NullDisposable.Instance;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            var values = state is IEnumerable<KeyValuePair<string, object?>> pairs
                ? pairs.ToDictionary(pair => pair.Key, pair => pair.Value)
                : new Dictionary<string, object?>();

            Entries.Add(new CapturedLog(logLevel, formatter(state, exception), values));
        }

        private sealed class NullDisposable : IDisposable
        {
            public static readonly NullDisposable Instance = new();

            public void Dispose()
            {
            }
        }
    }

    private sealed record CapturedLog(
        LogLevel Level,
        string Message,
        IReadOnlyDictionary<string, object?> State);
}
