namespace Carglass.TechnicalAssessment.Backend.Dtos;

// Tags de error que devuelve la API en el campo "code". Son únicos para cada
// error controlado (incluidos los no controlados y las validaciones) y usan
// formato de clave de ngx-translate. Así, si la aplicación es multilenguaje,
// el frontend puede traducirlos con sus ficheros de idioma y la API no traduce nada.
public static class ErrorCodes
{
    public const string ValidationError = "ERRORS.VALIDATION_ERROR";
    public const string InternalError = "ERRORS.INTERNAL_ERROR";

    // Clientes
    public const string ClientNotFound = "ERRORS.CLIENT.NOT_FOUND";
    public const string ClientAlreadyExists = "ERRORS.CLIENT.ALREADY_EXISTS";
}
