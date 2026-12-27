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
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _clientAppService.GetAllAsync(cancellationToken));
    }

    /// <summary>
    /// Devuelve un cliente por su Id.
    /// </summary>
    /// <param name="id">Id del cliente.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Cliente encontrado.</response>
    /// <response code="404">No existe ningún cliente con ese Id.</response>
    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await _clientAppService.GetByIdAsync(id, cancellationToken));
    }

    /// <summary>
    /// Crea un cliente. El Id y el DocNum no pueden repetirse.
    /// </summary>
    /// <param name="dto">Datos del cliente a crear.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="201">Cliente creado.</response>
    /// <response code="400">Los datos del cliente no son válidos.</response>
    /// <response code="409">Ya existe un cliente con ese Id o ese DocNum.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] ClientDto dto, CancellationToken cancellationToken)
    {
        await _clientAppService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    /// <summary>
    /// Actualiza un cliente.
    /// </summary>
    /// <param name="dto">Datos del cliente a actualizar.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Cliente actualizado.</response>
    /// <response code="400">Los datos del cliente no son válidos.</response>
    /// <response code="404">No existe ningún cliente con ese Id.</response>
    /// <response code="409">El DocNum ya lo usa otro cliente.</response>
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update([FromBody] ClientDto dto, CancellationToken cancellationToken)
    {
        await _clientAppService.UpdateAsync(dto, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// Elimina un cliente.
    /// </summary>
    /// <param name="dto">Cliente a eliminar; solo se usa el Id.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="204">Cliente eliminado.</response>
    /// <response code="404">No existe ningún cliente con ese Id.</response>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromBody] ClientDto dto, CancellationToken cancellationToken)
    {
        await _clientAppService.DeleteAsync(dto, cancellationToken);
        return NoContent();
    }
}
