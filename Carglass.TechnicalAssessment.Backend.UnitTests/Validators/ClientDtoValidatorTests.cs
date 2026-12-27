using Carglass.TechnicalAssessment.Backend.Dtos;
using Xunit;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Validators;

public class ClientDtoValidatorTests
{
    private readonly ClientDtoValidator _validator = new();

    [Fact]
    public void Validate_ValidClient_Passes()
    {
        var result = _validator.Validate(CreateValidDto());

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(0, "nif", "11223344E", "cliente@sample.com", "Id")]
    [InlineData(1, "", "11223344E", "cliente@sample.com", "DocType")]
    [InlineData(1, "nif", "", "cliente@sample.com", "DocNum")]
    [InlineData(1, "nif", "11223344E", "", "Email")]
    [InlineData(1, "nif", "11223344E", "no-es-un-email", "Email")]
    public void Validate_InvalidField_Fails(
        int id,
        string docType,
        string docNum,
        string email,
        string expectedProperty)
    {
        var client = CreateValidDto();
        client.Id = id;
        client.DocType = docType;
        client.DocNum = docNum;
        client.Email = email;

        var result = _validator.Validate(client);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.PropertyName == expectedProperty);
    }

    [Fact]
    public void Validate_TooLongDocTypeAndDocNum_Fail()
    {
        var client = CreateValidDto();
        client.DocType = new string('a', 26);
        client.DocNum = new string('1', 13);

        var result = _validator.Validate(client);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.PropertyName == "DocType");
        Assert.Contains(result.Errors, x => x.PropertyName == "DocNum");
    }

    private static ClientDto CreateValidDto()
    {
        return new ClientDto
        {
            Id = 100,
            DocType = "nif",
            DocNum = "11223344E",
            Email = "valido@sample.com",
            GivenName = "Valido",
            FamilyName1 = "Prueba",
            Phone = "600000000"
        };
    }
}
