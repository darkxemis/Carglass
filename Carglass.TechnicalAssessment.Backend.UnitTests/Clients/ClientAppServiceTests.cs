using AutoMapper;
using Autofac;
using Carglass.TechnicalAssessment.Backend.BL;
using Carglass.TechnicalAssessment.Backend.BL.Clients.Profiles;
using Carglass.TechnicalAssessment.Backend.BL.Enums;
using Carglass.TechnicalAssessment.Backend.BL.Exceptions;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Xunit;
using BlModule = Carglass.TechnicalAssessment.Backend.BL.Module;
using DlModule = Carglass.TechnicalAssessment.Backend.DL.Module;
using DtosModule = Carglass.TechnicalAssessment.Backend.Dtos.Module;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Clients;

public class ClientAppServiceTests
{
    [Fact]
    public void GetAll_ReturnsSeedClient()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();

        var client = Assert.Single(service.GetAll());

        Assert.Equal(1, client.Id);
        Assert.Equal("11223344E", client.DocNum);
    }

    [Fact]
    public void GetById_ReturnsClient()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();

        var client = service.GetById(1);

        Assert.Equal(1, client.Id);
        Assert.Equal("eromani@sample.com", client.Email);
    }

    [Fact]
    public void GetById_UnknownId_ThrowsNotFound()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();

        var exception = Assert.Throws<AppException>(() => service.GetById(999));

        Assert.Equal(ErrorCategory.NotFound, exception.Category);
        Assert.Equal(ErrorCodes.ClientNotFound, exception.Code);
    }

    [Fact]
    public void Create_ValidClient_AddsClient()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();
        var client = CreateValidDto(2);

        service.Create(client);

        var created = service.GetById(2);
        Assert.Equal("cliente2@sample.com", created.Email);
        Assert.Equal(2, service.GetAll().Count());
    }

    [Fact]
    public void Create_DuplicateId_ThrowsConflict()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();
        var client = CreateValidDto(1);

        var exception = Assert.Throws<AppException>(() => service.Create(client));

        Assert.Equal(ErrorCategory.Conflict, exception.Category);
        Assert.Equal(ErrorCodes.ClientAlreadyExists, exception.Code);
    }

    [Theory]
    [InlineData("11223344E")]
    [InlineData("11223344e")]
    public void Create_DuplicateDocNum_ThrowsConflict(string docNum)
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();
        var client = CreateValidDto(2);
        client.DocNum = docNum;

        var exception = Assert.Throws<AppException>(() => service.Create(client));

        Assert.Equal(ErrorCategory.Conflict, exception.Category);
        Assert.Equal(ErrorCodes.ClientDocNumAlreadyExists, exception.Code);
    }

    [Fact]
    public void Create_InvalidClient_ThrowsValidationWithFieldErrors()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();
        var client = CreateValidDto(2);
        client.DocType = default;
        client.Email = "no-es-un-email";

        var exception = Assert.Throws<AppException>(() => service.Create(client));

        Assert.Equal(ErrorCategory.Validation, exception.Category);
        Assert.Equal(ErrorCodes.ValidationError, exception.Code);
        Assert.NotNull(exception.Errors);
        Assert.Equal(ErrorCodes.ClientDocTypeInvalid, Assert.Single(exception.Errors!["docType"]));
        Assert.Equal(ErrorCodes.ClientEmailInvalid, Assert.Single(exception.Errors!["email"]));
    }

    [Fact]
    public void Update_ValidClient_UpdatesClient()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();
        var client = CreateValidDto(1);
        client.Email = "actualizado@sample.com";
        client.GivenName = "Actualizado";

        service.Update(client);

        var updated = service.GetById(1);
        Assert.Equal("actualizado@sample.com", updated.Email);
        Assert.Equal("Actualizado", updated.GivenName);
    }

    [Fact]
    public void Update_DocNumUsedByAnotherClient_ThrowsConflict()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();
        var client = CreateValidDto(2);
        client.DocNum = "98765432M";
        service.Create(client);

        client = CreateValidDto(2);
        client.DocNum = "11223344E";

        var exception = Assert.Throws<AppException>(() => service.Update(client));

        Assert.Equal(ErrorCategory.Conflict, exception.Category);
        Assert.Equal(ErrorCodes.ClientDocNumAlreadyExists, exception.Code);
    }

    [Fact]
    public void Update_KeepingOwnDocNum_Succeeds()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();
        var client = CreateValidDto(1);
        client.DocNum = "11223344E";
        client.Email = "actualizado@sample.com";

        service.Update(client);

        Assert.Equal("actualizado@sample.com", service.GetById(1).Email);
    }

    [Fact]
    public void Update_UnknownId_ThrowsNotFound()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();
        var client = CreateValidDto(999);

        var exception = Assert.Throws<AppException>(() => service.Update(client));

        Assert.Equal(ErrorCategory.NotFound, exception.Category);
        Assert.Equal(ErrorCodes.ClientNotFound, exception.Code);
    }

    [Fact]
    public void Update_InvalidClient_ThrowsValidation()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();
        var client = CreateValidDto(1);
        client.Email = "no-es-un-email";

        var exception = Assert.Throws<AppException>(() => service.Update(client));

        Assert.Equal(ErrorCategory.Validation, exception.Category);
        Assert.Equal(ErrorCodes.ValidationError, exception.Code);
        Assert.NotNull(exception.Errors);
        Assert.True(exception.Errors!.ContainsKey("email"));
    }

    [Fact]
    public void Delete_ExistingClient_RemovesClient()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();

        service.Delete(new ClientDto { Id = 1 });

        Assert.Empty(service.GetAll());
        var exception = Assert.Throws<AppException>(() => service.GetById(1));
        Assert.Equal(ErrorCodes.ClientNotFound, exception.Code);
    }

    [Fact]
    public void Delete_UnknownId_ThrowsNotFound()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();

        var exception = Assert.Throws<AppException>(() => service.Delete(new ClientDto { Id = 999 }));

        Assert.Equal(ErrorCategory.NotFound, exception.Category);
        Assert.Equal(ErrorCodes.ClientNotFound, exception.Code);
    }

    private static IContainer CreateContainer()
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<ClientProfile>()).CreateMapper();
        var builder = new ContainerBuilder();
        builder.RegisterInstance(mapper).As<IMapper>();
        builder.RegisterModule<BlModule>();
        builder.RegisterModule<DtosModule>();
        builder.RegisterModule<DlModule>();
        return builder.Build();
    }

    private static ClientDto CreateValidDto(int id)
    {
        return new ClientDto
        {
            Id = id,
            DocType = DocType.nif,
            DocNum = "12345678Z",
            Email = "cliente2@sample.com",
            GivenName = "Cliente",
            FamilyName1 = "Prueba",
            Phone = "600000000"
        };
    }
}
