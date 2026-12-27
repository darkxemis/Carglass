namespace Carglass.TechnicalAssessment.Backend.Dtos;

public sealed class ClientDto
{
    public int Id { get; set; }
    public string DocType { get; set; } = string.Empty;
    public string DocNum { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string GivenName { get; set; } = string.Empty;
    public string FamilyName1 { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}
