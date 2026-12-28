namespace Carglass.TechnicalAssessment.Backend.Dtos;

/// <summary>
/// Tags de error que devuelve la API en el campo "code". Son únicos para cada
/// error controlado (incluidos los no controlados y las validaciones) y usan
/// formato de clave de ngx-translate. Así, si la aplicación es multilenguaje,
/// el frontend puede traducirlos con sus ficheros de idioma y la API no traduce nada.
/// </summary>
public static class ErrorCodes
{
    public const string ValidationError = "ERRORS.VALIDATION_ERROR";
    public const string InternalError = "ERRORS.INTERNAL_ERROR";

    // Clientes
    public const string ClientIdRequired = "ERRORS.CLIENT.ID_REQUIRED";
    public const string ClientNotFound = "ERRORS.CLIENT.NOT_FOUND";
    public const string ClientAlreadyExists = "ERRORS.CLIENT.ALREADY_EXISTS";
    public const string ClientDocTypeRequired = "ERRORS.CLIENT.DOC_TYPE_REQUIRED";
    public const string ClientDocTypeInvalid = "ERRORS.CLIENT.DOC_TYPE_INVALID";
    public const string ClientDocNumRequired = "ERRORS.CLIENT.DOC_NUM_REQUIRED";
    public const string ClientDocNumTooLong = "ERRORS.CLIENT.DOC_NUM_TOO_LONG";
    public const string ClientDocNumInvalidNif = "ERRORS.CLIENT.DOC_NUM_INVALID_NIF";
    public const string ClientDocNumAlreadyExists = "ERRORS.CLIENT.DOC_NUM_ALREADY_EXISTS";
    public const string ClientEmailRequired = "ERRORS.CLIENT.EMAIL_REQUIRED";
    public const string ClientEmailInvalid = "ERRORS.CLIENT.EMAIL_INVALID";

    // Productos
    public const string ProductIdRequired = "ERRORS.PRODUCT.ID_REQUIRED";
    public const string ProductNotFound = "ERRORS.PRODUCT.NOT_FOUND";
    public const string ProductAlreadyExists = "ERRORS.PRODUCT.ALREADY_EXISTS";
    public const string ProductNameRequired = "ERRORS.PRODUCT.NAME_REQUIRED";
    public const string ProductNameTooLong = "ERRORS.PRODUCT.NAME_TOO_LONG";
}
