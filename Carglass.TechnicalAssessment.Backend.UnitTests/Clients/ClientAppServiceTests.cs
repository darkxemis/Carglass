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
    public async Task GetAll_ReturnsSeedClient()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();

        var client = Assert.Single(await service.GetAllAsync());

        Assert.Equal(1, client.Id);
        Assert.Equal("11223344E", client.DocNum);
    }

    [Fact]
    public async Task GetById_ReturnsClient()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();

        var client = await service.GetByIdAsync(1);

        Assert.Equal(1, client.Id);
        Assert.Equal("eromani@sample.com", client.Email);
    }

    [Fact]
    public async Task GetById_UnknownId_ThrowsNotFound()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();

        var exception = await Assert.ThrowsAsync<AppException>(() => service.GetByIdAsync(999));

        Assert.Equal(ErrorCategory.NotFound, exception.Category);
        Assert.Equal(ErrorCodes.ClientNotFound, exception.Code);
    }

    [Fact]
    public async Task Create_ValidClient_AddsClient()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();
        var client = CreateValidDto(2);

        await service.CreateAsync(client);

        var created = await service.GetByIdAsync(2);
        Assert.Equal("cliente2@sample.com", created.Email);
        Assert.Equal(2, (await service.GetAllAsync()).Count());
    }

    [Fact]
    public async Task Create_DuplicateId_ThrowsConflict()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();
        var client = CreateValidDto(1);

        var exception = await Assert.ThrowsAsync<AppException>(() => service.CreateAsync(client));

        Assert.Equal(ErrorCategory.Conflict, exception.Category);
        Assert.Equal(ErrorCodes.ClientAlreadyExists, exception.Code);
    }

    [Theory]
    [InlineData("11223344E")]
    [InlineData("11223344e")]
    public async Task Create_DuplicateDocNum_ThrowsConflict(string docNum)
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();
        var client = CreateValidDto(2);
        client.DocNum = docNum;

        var exception = await Assert.ThrowsAsync<AppException>(() => service.CreateAsync(client));

        Assert.Equal(ErrorCategory.Conflict, exception.Category);
        Assert.Equal(ErrorCodes.ClientDocNumAlreadyExists, exception.Code);
    }

    [Fact]
    public async Task Create_InvalidClient_ThrowsValidationWithFieldErrors()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();
        var client = CreateValidDto(2);
        client.DocType = default;
        client.Email = "no-es-un-email";

        var exception = await Assert.ThrowsAsync<AppException>(() => service.CreateAsync(client));

        Assert.Equal(ErrorCategory.Validation, exception.Category);
        Assert.Equal(ErrorCodes.ValidationError, exception.Code);
        Assert.NotNull(exception.Errors);
        Assert.Equal(ErrorCodes.ClientDocTypeInvalid, Assert.Single(exception.Errors!["docType"]));
        Assert.Equal(ErrorCodes.ClientEmailInvalid, Assert.Single(exception.Errors!["email"]));
    }

    [Fact]
    public async Task Update_ValidClient_UpdatesClient()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();
        var client = CreateValidDto(1);
        client.Email = "actualizado@sample.com";
        client.GivenName = "Actualizado";

        await service.UpdateAsync(client);

        var updated = await service.GetByIdAsync(1);
        Assert.Equal("actualizado@sample.com", updated.Email);
        Assert.Equal("Actualizado", updated.GivenName);
    }

    [Fact]
    public async Task Update_DocNumUsedByAnotherClient_ThrowsConflict()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();
        var client = CreateValidDto(2);
        client.DocNum = "98765432M";
        await service.CreateAsync(client);

        client = CreateValidDto(2);
        client.DocNum = "11223344E";

        var exception = await Assert.ThrowsAsync<AppException>(() => service.UpdateAsync(client));

        Assert.Equal(ErrorCategory.Conflict, exception.Category);
        Assert.Equal(ErrorCodes.ClientDocNumAlreadyExists, exception.Code);
    }

    [Fact]
    public async Task Update_KeepingOwnDocNum_Succeeds()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();
        var client = CreateValidDto(1);
        client.DocNum = "11223344E";
        client.Email = "actualizado@sample.com";

        await service.UpdateAsync(client);

        Assert.Equal("actualizado@sample.com", (await service.GetByIdAsync(1)).Email);
    }

    [Fact]
    public async Task Update_UnknownId_ThrowsNotFound()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();
        var client = CreateValidDto(999);

        var exception = await Assert.ThrowsAsync<AppException>(() => service.UpdateAsync(client));

        Assert.Equal(ErrorCategory.NotFound, exception.Category);
        Assert.Equal(ErrorCodes.ClientNotFound, exception.Code);
    }

    [Fact]
    public async Task Update_InvalidClient_ThrowsValidation()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();
        var client = CreateValidDto(1);
        client.Email = "no-es-un-email";

        var exception = await Assert.ThrowsAsync<AppException>(() => service.UpdateAsync(client));

        Assert.Equal(ErrorCategory.Validation, exception.Category);
        Assert.Equal(ErrorCodes.ValidationError, exception.Code);
        Assert.NotNull(exception.Errors);
        Assert.True(exception.Errors!.ContainsKey("email"));
    }

    [Fact]
    public async Task Delete_ExistingClient_RemovesClient()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();

        await service.DeleteAsync(new ClientDto { Id = 1 });

        Assert.Empty(await service.GetAllAsync());
        var exception = await Assert.ThrowsAsync<AppException>(() => service.GetByIdAsync(1));
        Assert.Equal(ErrorCodes.ClientNotFound, exception.Code);
    }

    [Fact]
    public async Task Delete_UnknownId_ThrowsNotFound()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IClientAppService>();

        var exception = await Assert.ThrowsAsync<AppException>(() => service.DeleteAsync(new ClientDto { Id = 999 }));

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
