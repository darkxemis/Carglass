using System.ComponentModel.DataAnnotations;

namespace Carglass.TechnicalAssessment.Backend.Dtos;

/// <summary>
/// Datos de un cliente.
/// </summary>
public sealed class ClientDto
{
    /// <summary>
    /// Identificador del cliente. No puede repetirse.
    /// </summary>
    [Required]
    public int Id { get; set; }

    /// <summary>
    /// Tipo de documento: nif, nie o cif.
    /// </summary>
    [Required]
    public DocType DocType { get; set; }

    /// <summary>
    /// Número de documento. Si el tipo es nif debe tener 8 dígitos y 1 letra. No puede repetirse.
    /// </summary>
    public string DocNum { get; set; } = string.Empty;

    /// <summary>
    /// Email del cliente.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Nombre del cliente.
    /// </summary>
    public string GivenName { get; set; } = string.Empty;

    /// <summary>
    /// Primer apellido del cliente.
    /// </summary>
    public string FamilyName1 { get; set; } = string.Empty;

    /// <summary>
    /// Teléfono del cliente.
    /// </summary>
    public string Phone { get; set; } = string.Empty;
}
