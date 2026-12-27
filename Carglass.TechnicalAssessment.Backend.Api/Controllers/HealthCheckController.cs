using Microsoft.AspNetCore.Mvc;

namespace Carglass.TechnicalAssessment.Backend.Api.Controllers;

/// <summary>
/// Endpoint de comprobación de que la API está levantada.
/// </summary>
[ApiController]
[Route("healthcheck")]
public sealed class HealthCheckController : ControllerBase
{
    /// <summary>
    /// Devuelve 200 OK para que el servicio de monitorización compruebe que la API está viva.
    /// Se exponen las dos rutas para que funcione tanto GET /healthcheck como
    /// GET /healthcheck/keepalive.
    /// </summary>
    /// <response code="200">La API está levantada.</response>
    [HttpGet]
    [HttpGet("keepalive")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult KeepAlive()
    {
        return Ok();
    }
}
