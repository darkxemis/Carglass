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
    [InlineData(0, DocType.nif, "11223344E", "cliente@sample.com", "Id", ErrorCodes.ClientIdRequired)]
    [InlineData(1, DocType.nif, "", "cliente@sample.com", "DocNum", ErrorCodes.ClientDocNumRequired)]
    [InlineData(1, DocType.nif, "11223344E", "", "Email", ErrorCodes.ClientEmailRequired)]
    [InlineData(1, DocType.nif, "11223344E", "no-es-un-email", "Email", ErrorCodes.ClientEmailInvalid)]
    public void Validate_InvalidField_FailsWithErrorCode(
        int id,
        DocType docType,
        string docNum,
        string email,
        string expectedProperty,
        string expectedErrorCode)
    {
        var client = CreateValidDto();
        client.Id = id;
        client.DocType = docType;
        client.DocNum = docNum;
        client.Email = email;

        var result = _validator.Validate(client);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x =>
            x.PropertyName == expectedProperty && x.ErrorCode == expectedErrorCode);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(99)]
    public void Validate_InvalidDocType_FailsWithErrorCode(int docType)
    {
        var client = CreateValidDto();
        client.DocType = (DocType)docType;

        var result = _validator.Validate(client);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x =>
            x.PropertyName == "DocType" && x.ErrorCode == ErrorCodes.ClientDocTypeInvalid);
    }

    [Fact]
    public void Validate_TooLongDocNum_FailsWithErrorCode()
    {
        var client = CreateValidDto();
        client.DocNum = new string('1', 13);

        var result = _validator.Validate(client);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x =>
            x.PropertyName == "DocNum" && x.ErrorCode == ErrorCodes.ClientDocNumTooLong);
    }

    [Theory]
    [InlineData("1234")]
    [InlineData("1234567A")]
    [InlineData("123456789A")]
    [InlineData("12345678")]
    [InlineData("12345678A1")]
    public void Validate_InvalidNif_FailsWithNifErrorCode(string docNum)
    {
        var client = CreateValidDto();
        client.DocNum = docNum;

        var result = _validator.Validate(client);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.ErrorCode == ErrorCodes.ClientDocNumInvalidNif);
    }

    [Theory]
    [InlineData(DocType.nie)]
    [InlineData(DocType.cif)]
    public void Validate_NonNifDocType_DoesNotApplyNifFormat(DocType docType)
    {
        var client = CreateValidDto();
        client.DocType = docType;
        client.DocNum = "X1234";

        var result = _validator.Validate(client);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_NifWithEmptyDocNum_ReturnsRequiredError()
    {
        var client = CreateValidDto();
        client.DocNum = string.Empty;

        var result = _validator.Validate(client);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.ErrorCode == ErrorCodes.ClientDocNumRequired);
        Assert.DoesNotContain(result.Errors, x => x.ErrorCode == ErrorCodes.ClientDocNumInvalidNif);
    }

    private static ClientDto CreateValidDto()
    {
        return new ClientDto
        {
            Id = 100,
            DocType = DocType.nif,
            DocNum = "11223344E",
            Email = "valido@sample.com",
            GivenName = "Valido",
            FamilyName1 = "Prueba",
            Phone = "600000000"
        };
    }
}
