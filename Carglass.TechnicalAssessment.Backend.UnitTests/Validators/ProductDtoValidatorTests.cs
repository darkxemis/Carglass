using Carglass.TechnicalAssessment.Backend.Dtos;
using Xunit;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Validators;

public class ProductDtoValidatorTests
{
    private readonly ProductDtoValidator _validator = new();

    [Fact]
    public void Validate_ValidProduct_Passes()
    {
        var result = _validator.Validate(CreateValidDto());

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_DefaultId_FailsWithErrorCode()
    {
        var product = CreateValidDto();
        product.Id = 0;

        var result = _validator.Validate(product);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x =>
            x.PropertyName == "Id" && x.ErrorCode == ErrorCodes.ProductIdRequired);
    }

    [Fact]
    public void Validate_EmptyProductName_FailsWithErrorCode()
    {
        var product = CreateValidDto();
        product.ProductName = string.Empty;

        var result = _validator.Validate(product);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x =>
            x.PropertyName == "ProductName" && x.ErrorCode == ErrorCodes.ProductNameRequired);
    }

    [Fact]
    public void Validate_TooLongProductName_FailsWithErrorCode()
    {
        var product = CreateValidDto();
        product.ProductName = new string('a', 101);

        var result = _validator.Validate(product);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x =>
            x.PropertyName == "ProductName" && x.ErrorCode == ErrorCodes.ProductNameTooLong);
    }

    private static ProductDto CreateValidDto()
    {
        return new ProductDto
        {
            Id = 100,
            ProductName = "Cristal ventanilla delantera",
            ProductType = 25,
            NumTerminal = 933933933,
            SoldAt = new DateTime(2019, 1, 9, 14, 26, 17)
        };
    }
}
