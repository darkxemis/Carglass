namespace Carglass.TechnicalAssessment.Backend.Entities;

public class Product
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int ProductType { get; set; }
    public int NumTerminal { get; set; }
    public DateTime SoldAt { get; set; }
}
