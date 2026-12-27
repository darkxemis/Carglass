using Carglass.TechnicalAssessment.Backend.BL.Enums;
using Carglass.TechnicalAssessment.Backend.BL.Exceptions;
using Carglass.TechnicalAssessment.Backend.Dtos;
using FluentValidation.Results;
using System.Text.Json;

namespace Carglass.TechnicalAssessment.Backend.BL;

internal static class ValidationResultExtensions
{
    // Convierte los errores de FluentValidation en una AppException de validación:
    // clave = campo en camelCase (como en el JSON) y valor = códigos de error
    // traducibles por el frontend.
    public static AppException ToAppException(this ValidationResult result, string messagePrefix)
    {
        var errors = result.Errors
            .GroupBy(x => JsonNamingPolicy.CamelCase.ConvertName(x.PropertyName))
            .ToDictionary(
                group => group.Key,
                group => group
                    .Select(ToErrorCode)
                    .Distinct()
                    .ToArray());

        var detail = string.Join("; ", result.Errors.Select(x => x.ErrorMessage).Distinct());

        return new AppException(
            ErrorCategory.Validation,
            ErrorCodes.ValidationError,
            $"{messagePrefix} Errores: {detail}",
            errors);
    }

    // Los validadores que aún no tienen código propio devuelven el código interno de
    // FluentValidation (NotEmptyValidator, EmailValidator...), que no sirve como clave
    // de traducción; en ese caso usamos el código genérico de validación.
    private static string ToErrorCode(ValidationFailure failure) =>
        failure.ErrorCode != null && failure.ErrorCode.StartsWith("ERRORS.", StringComparison.Ordinal)
            ? failure.ErrorCode
            : ErrorCodes.ValidationError;
}
