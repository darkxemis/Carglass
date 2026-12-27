using Carglass.TechnicalAssessment.Backend.Api.Extensions;
using Carglass.TechnicalAssessment.Backend.BL.Enums;
using Carglass.TechnicalAssessment.Backend.BL.Exceptions;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Carglass.TechnicalAssessment.Backend.Api.Errors;

public static class ExceptionProblemDetails
{
    private static readonly IReadOnlyDictionary<ErrorCategory, (int StatusCode, string Title)> ErrorMetadataByCategory =
        new Dictionary<ErrorCategory, (int StatusCode, string Title)>
        {
            [ErrorCategory.Validation] = (StatusCodes.Status400BadRequest, "Error de validación"),
            [ErrorCategory.NotFound] = (StatusCodes.Status404NotFound, "Recurso no encontrado"),
            [ErrorCategory.Conflict] = (StatusCodes.Status409Conflict, "Conflicto")
        };

    public static async Task WriteAsync(HttpContext context, IHostEnvironment environment)
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        if (exception is null)
        {
            return;
        }

        var problemDetails = CreateProblemDetails(context, exception, environment);
        var statusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json; charset=utf-8";

        var payload = JsonSerializer.Serialize(problemDetails);
        await context.Response.WriteAsync(payload, context.RequestAborted);
    }

    public static ProblemDetails CreateProblemDetails(
        HttpContext context,
        Exception exception,
        IHostEnvironment environment)
    {
        var traceId = context.GetTraceId();

        if (exception is AppException appException
            && ErrorMetadataByCategory.TryGetValue(appException.Category, out var metadata))
        {
            var problemDetails = Create(metadata.StatusCode, metadata.Title, appException.Message, appException.Code, traceId);

            if (appException.Errors is not null)
            {
                problemDetails.Extensions["errors"] = appException.Errors;
            }

            return problemDetails;
        }

        var internalError = Create(
            StatusCodes.Status500InternalServerError,
            "Error interno del servidor",
            "Ha ocurrido un error inesperado.",
            ErrorCodes.InternalError,
            traceId);

        if (environment.IsDevelopment())
        {
            internalError.Extensions["exception"] = exception.ToString();
        }

        return internalError;
    }

    private static ProblemDetails Create(int statusCode, string title, string detail, string code, string traceId)
    {
        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Type = $"https://httpstatuses.io/{statusCode}"
        };

        // El frontend traduce los errores usando esta clave: title y detail son solo texto de apoyo.
        problemDetails.Extensions["code"] = code;
        problemDetails.Extensions["traceId"] = traceId;

        return problemDetails;
    }
}
