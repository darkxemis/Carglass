using System.Diagnostics;

namespace Carglass.TechnicalAssessment.Backend.Api.Extensions;

public static class HttpContextExtensions
{
    /// <summary>
    /// Identificador de correlación de la petición.
    /// Se usa en todos los sitios que exponen o registran el traceId para que coincidan.
    /// </summary>
    public static string GetTraceId(this HttpContext context) =>
        Activity.Current?.Id ?? context.TraceIdentifier;
}
