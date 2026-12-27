using System.Text.Json;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Xunit;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Validators;

public class SoldAtJsonConverterTests
{
    // Mismas opciones que usa ASP.NET Core: camelCase y sin distinguir mayúsculas.
    private static readonly JsonSerializerOptions WebOptions = new(JsonSerializerDefaults.Web);

    [Theory]
    [InlineData("\"2019-01-09 14:26:17\"")]
    [InlineData("\"2019-01-09T14:26:17\"")]
    public void Deserialize_ValidFormats_ReturnsDate(string json)
    {
        var body = "{\"id\":1111111,\"productName\":\"Cristal ventanilla delantera\"," +
                   "\"productType\":25,\"numTerminal\":933933933,\"soldAt\":" + json + "}";

        var product = JsonSerializer.Deserialize<ProductDto>(body, WebOptions);

        Assert.NotNull(product);
        Assert.Equal(new DateTime(2019, 1, 9, 14, 26, 17), product!.SoldAt);
    }

    [Theory]
    [InlineData("\"no-es-una-fecha\"")]
    [InlineData("\"09/01/2019 14:26:17\"")]
    [InlineData("null")]
    public void Deserialize_InvalidFormat_ThrowsJsonException(string json)
    {
        var body = "{\"id\":1111111,\"productName\":\"Cristal ventanilla delantera\",\"soldAt\":" + json + "}";

        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ProductDto>(body, WebOptions));
    }

    [Fact]
    public void Serialize_UsesFormatFromSpecification()
    {
        var product = new ProductDto
        {
            Id = 1111111,
            ProductName = "Cristal ventanilla delantera",
            ProductType = 25,
            NumTerminal = 933933933,
            SoldAt = new DateTime(2019, 1, 9, 14, 26, 17)
        };

        var json = JsonSerializer.Serialize(product, WebOptions);

        Assert.Contains("\"soldAt\":\"2019-01-09 14:26:17\"", json);
    }
}
