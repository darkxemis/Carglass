using Carglass.TechnicalAssessment.Backend.BL.Enums;

namespace Carglass.TechnicalAssessment.Backend.BL.Exceptions;

public sealed class AppException : Exception
{
    public ErrorCategory Category { get; }

    public string Code { get; }

    public IReadOnlyDictionary<string, string[]>? Errors { get; }

    public AppException(
        ErrorCategory category,
        string code,
        string message,
        IReadOnlyDictionary<string, string[]>? errors = null)
        : base(message)
    {
        Category = category;
        Code = code;
        Errors = errors;
    }
}
