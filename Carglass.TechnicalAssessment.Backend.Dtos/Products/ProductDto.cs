using System.Text.Json.Serialization;

namespace Carglass.TechnicalAssessment.Backend.Dtos;

/// <summary>
/// Datos de un producto.
/// </summary>
public sealed class ProductDto
{
    /// <summary>
    /// Identificador del producto. No puede repetirse.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nombre del producto. Es obligatorio.
    /// </summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>
    /// Tipo de producto.
    /// </summary>
    public int ProductType { get; set; }

    /// <summary>
    /// Número de terminal.
    /// </summary>
    public int NumTerminal { get; set; }

    /// <summary>
    /// Fecha de venta. Se acepta el formato "yyyy-MM-dd HH:mm:ss" y también ISO 8601.
    /// </summary>
    [JsonConverter(typeof(SoldAtJsonConverter))]
    public DateTime SoldAt { get; set; }
}
