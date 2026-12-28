using Carglass.TechnicalAssessment.Backend.Api.Extensions;
using System.Diagnostics;

namespace Carglass.TechnicalAssessment.Backend.Api.Middleware;

/// <summary>
/// Middleware que registra cada petición HTTP con metodo, ruta,
/// status final y tiempo de respuesta. Se coloca antes del middleware de
/// excepciones para que también registre el status (400/404/409/500)
/// cuando la petición falla.
/// </summary>
public sealed class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            _logger.LogInformation(
                "HTTP {HttpMethod} {RequestPath} respondió {StatusCode} en {ElapsedMilliseconds} ms. TraceId: {TraceId}",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds,
                context.GetTraceId());
        }
    }
}
