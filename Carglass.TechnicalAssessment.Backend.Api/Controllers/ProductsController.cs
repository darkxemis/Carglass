using Carglass.TechnicalAssessment.Backend.BL;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Carglass.TechnicalAssessment.Backend.Api.Controllers;

/// <summary>
/// Gestión de productos.
/// </summary>
[ApiController]
[Route("products")]
public sealed class ProductsController : ControllerBase
{
    private readonly IProductAppService _productAppService;

    public ProductsController(IProductAppService productAppService)
    {
        _productAppService = productAppService;
    }

    /// <summary>
    /// Devuelve todos los productos.
    /// </summary>
    /// <response code="200">Listado de productos.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductDto>), StatusCodes.Status200OK)]
    public IActionResult GetAll()
    {
        return Ok(_productAppService.GetAll());
    }

    /// <summary>
    /// Devuelve un producto por su Id.
    /// </summary>
    /// <param name="id">Id del producto.</param>
    /// <response code="200">Producto encontrado.</response>
    /// <response code="404">No existe ningún producto con ese Id.</response>
    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        return Ok(_productAppService.GetById(id));
    }

    /// <summary>
    /// Crea un producto. El Id no puede repetirse.
    /// </summary>
    /// <param name="dto">Datos del producto a crear.</param>
    /// <response code="201">Producto creado.</response>
    /// <response code="400">Los datos del producto no son válidos.</response>
    /// <response code="409">Ya existe un producto con ese Id.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public IActionResult Create([FromBody] ProductDto dto)
    {
        _productAppService.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    /// <summary>
    /// Actualiza un producto.
    /// </summary>
    /// <param name="dto">Datos del producto a actualizar.</param>
    /// <response code="200">Producto actualizado.</response>
    /// <response code="400">Los datos del producto no son válidos.</response>
    /// <response code="404">No existe ningún producto con ese Id.</response>
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult Update([FromBody] ProductDto dto)
    {
        _productAppService.Update(dto);
        return Ok();
    }

    /// <summary>
    /// Elimina un producto.
    /// </summary>
    /// <param name="dto">Producto a eliminar; solo se usa el Id.</param>
    /// <response code="204">Producto eliminado.</response>
    /// <response code="404">No existe ningún producto con ese Id.</response>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult Delete([FromBody] ProductDto dto)
    {
        _productAppService.Delete(dto);
        return NoContent();
    }
}
