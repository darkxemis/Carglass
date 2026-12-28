using Carglass.TechnicalAssessment.Backend.BL.Enums;
using Carglass.TechnicalAssessment.Backend.BL.Exceptions;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Carglass.TechnicalAssessment.Backend.IntegrationTests.Controllers;

[ApiController]
[Route("__test/exceptions")]
public sealed class TestExceptionsController : ControllerBase
{
    [HttpGet("unhandled")]
    public IActionResult Unhandled()
    {
        throw new InvalidOperationException("detalle interno");
    }

    [HttpGet("not-found")]
    public IActionResult NotFoundError()
    {
        throw new AppException(
            ErrorCategory.NotFound,
            "ERRORS.TEST.NOT_FOUND",
            "No existe ningún cliente con ese Id.");
    }

    [HttpGet("validation")]
    public IActionResult ValidationError()
    {
        var errors = new Dictionary<string, string[]>
        {
            ["docNum"] = new[] { "ERRORS.TEST.DOC_NUM_INVALID_NIF" }
        };

        throw new AppException(
            ErrorCategory.Validation,
            ErrorCodes.ValidationError,
            "El cliente no cumple los requisitos de validación.",
            errors);
    }
}
