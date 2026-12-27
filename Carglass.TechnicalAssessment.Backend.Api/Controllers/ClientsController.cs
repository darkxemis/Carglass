using Carglass.TechnicalAssessment.Backend.BL;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Carglass.TechnicalAssessment.Backend.Api.Controllers;

/// <summary>
/// Gestión de clientes.
/// </summary>
[ApiController]
[Route("clients")]
public sealed class ClientsController : ControllerBase
{
    private readonly IClientAppService _clientAppService;

    public ClientsController(IClientAppService clientAppService)
    {
        this._clientAppService = clientAppService;
    }

    /// <summary>
    /// Devuelve todos los clientes.
    /// </summary>
    /// <response code="200">Listado de clientes.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ClientDto>), StatusCodes.Status200OK)]
    public IActionResult GetAll()
    {
        return Ok(_clientAppService.GetAll());
    }

    /// <summary>
    /// Devuelve un cliente por su Id.
    /// </summary>
    /// <param name="id">Id del cliente.</param>
    /// <response code="200">Cliente encontrado.</response>
    /// <response code="404">No existe ningún cliente con ese Id.</response>
    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        return Ok(_clientAppService.GetById(id));
    }

    /// <summary>
    /// Crea un cliente. El Id y el DocNum no pueden repetirse.
    /// </summary>
    /// <param name="dto">Datos del cliente a crear.</param>
    /// <response code="201">Cliente creado.</response>
    /// <response code="400">Los datos del cliente no son válidos.</response>
    /// <response code="409">Ya existe un cliente con ese Id o ese DocNum.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public IActionResult Create([FromBody] ClientDto dto)
    {
        _clientAppService.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    /// <summary>
    /// Actualiza un cliente.
    /// </summary>
    /// <param name="dto">Datos del cliente a actualizar.</param>
    /// <response code="200">Cliente actualizado.</response>
    /// <response code="400">Los datos del cliente no son válidos.</response>
    /// <response code="404">No existe ningún cliente con ese Id.</response>
    /// <response code="409">El DocNum ya lo usa otro cliente.</response>
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public IActionResult Update([FromBody] ClientDto dto)
    {
        _clientAppService.Update(dto);
        return Ok();
    }

    /// <summary>
    /// Elimina un cliente.
    /// </summary>
    /// <param name="dto">Cliente a eliminar; solo se usa el Id.</param>
    /// <response code="204">Cliente eliminado.</response>
    /// <response code="404">No existe ningún cliente con ese Id.</response>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult Delete([FromBody] ClientDto dto)
    {
        _clientAppService.Delete(dto);
        return NoContent();
    }
}
