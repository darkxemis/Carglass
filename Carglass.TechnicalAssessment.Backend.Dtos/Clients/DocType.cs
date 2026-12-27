using System.Text.Json.Serialization;

namespace Carglass.TechnicalAssessment.Backend.Dtos;

// Valores en minúsculas para que en JSON y Swagger coincidan con el contrato ("nif", "nie", "cif").
// El 0 se deja fuera para que un DocType sin informar sea inválido.

/// <summary>
/// Tipo de documento del cliente.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DocType
{
    /// <summary>
    /// NIF: 8 dígitos y 1 letra.
    /// </summary>
    nif = 1,

    /// <summary>
    /// NIE.
    /// </summary>
    nie = 2,

    /// <summary>
    /// CIF.
    /// </summary>
    cif = 3
}
