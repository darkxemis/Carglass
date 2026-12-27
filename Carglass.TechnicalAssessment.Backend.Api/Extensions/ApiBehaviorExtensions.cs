using Carglass.TechnicalAssessment.Backend.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.Json;

namespace Carglass.TechnicalAssessment.Backend.Api.Extensions;

public static class ApiBehaviorExtensions
{
    // Mismo formato (ProblemDetails + code) también en los 400 que genera ASP.NET Core
    // antes de entrar al controller, como un JSON mal formado o un enum inválido.
    public static IServiceCollection ConfigureApiBehavior(this IServiceCollection services)
    {
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var modelErrors = GetModelErrors(context.ModelState);
                var errors = modelErrors
                    .GroupBy(x => x.Key)
                    .ToDictionary(
                        group => group.Key,
                        group => group.Select(x => x.Code).Distinct().ToArray());

                var detail = string.Join("; ", modelErrors
                    .Select(x => x.Message)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct());

                var problemDetails = new ValidationProblemDetails(errors)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Solicitud inválida",
                    Detail = string.IsNullOrWhiteSpace(detail) ? "La solicitud no es válida." : detail,
                    Type = "https://httpstatuses.io/400"
                };

                problemDetails.Extensions["code"] = ErrorCodes.ValidationError;
                problemDetails.Extensions["traceId"] = context.HttpContext.GetTraceId();

                return new BadRequestObjectResult(problemDetails)
                {
                    ContentTypes = { "application/problem+json" }
                };
            };
        });

        return services;
    }

    private static List<(string Key, string Code, string Message)> GetModelErrors(ModelStateDictionary modelState)
    {
        var rawErrors = modelState
            .Where(x => x.Value is not null && x.Value.Errors.Count > 0)
            .SelectMany(x => x.Value!.Errors.Select(error => (
                Key: x.Key,
                Message: string.IsNullOrWhiteSpace(error.ErrorMessage)
                    ? error.Exception?.Message ?? string.Empty
                    : error.ErrorMessage)))
            .ToList();

        // Si falla el JSON, ApiController añade además un error genérico para el
        // parámetro "dto"; si hay errores con ruta "$.campo" nos quedamos solo con esos.
        if (rawErrors.Any(x => x.Key.StartsWith("$", StringComparison.Ordinal)))
        {
            rawErrors = rawErrors.Where(x => x.Key.StartsWith("$", StringComparison.Ordinal)).ToList();
        }

        var docTypeKey = JsonNamingPolicy.CamelCase.ConvertName(nameof(ClientDto.DocType));
        var allowedDocTypes = string.Join(", ", Enum.GetNames<DocType>());

        return rawErrors.Select(error =>
        {
            var key = NormalizeKey(error.Key);

            if (key == docTypeKey)
            {
                return (key, ErrorCodes.ClientDocTypeInvalid,
                    $"El tipo de documento no es válido. Valores permitidos: {allowedDocTypes}.");
            }

            var message = string.IsNullOrWhiteSpace(error.Message)
                ? "La solicitud no es válida."
                : error.Message;

            return (key, ErrorCodes.ValidationError, message);
        }).ToList();
    }

    private static string NormalizeKey(string key)
    {
        if (key.StartsWith("$.", StringComparison.Ordinal))
        {
            return key["$.".Length..];
        }

        if (string.IsNullOrWhiteSpace(key) || key == "$")
        {
            return "body";
        }

        return JsonNamingPolicy.CamelCase.ConvertName(key);
    }
}
