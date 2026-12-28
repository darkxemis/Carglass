using AutoMapper;
using Autofac;
using Carglass.TechnicalAssessment.Backend.BL;
using Carglass.TechnicalAssessment.Backend.BL.Enums;
using Carglass.TechnicalAssessment.Backend.BL.Exceptions;
using Carglass.TechnicalAssessment.Backend.BL.Products.Profiles;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Xunit;
using BlModule = Carglass.TechnicalAssessment.Backend.BL.Module;
using DlModule = Carglass.TechnicalAssessment.Backend.DL.Module;
using DtosModule = Carglass.TechnicalAssessment.Backend.Dtos.Module;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Products;

public class ProductAppServiceTests
{
    [Fact]
    public async Task GetAll_ReturnsSeedProduct()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();

        var product = Assert.Single(await service.GetAllAsync());

        Assert.Equal(1111111, product.Id);
        Assert.Equal("Cristal ventanilla delantera", product.ProductName);
    }

    [Fact]
    public async Task GetById_ReturnsProduct()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();

        var product = await service.GetByIdAsync(1111111);

        Assert.Equal(1111111, product.Id);
        Assert.Equal(25, product.ProductType);
        Assert.Equal(new DateTime(2019, 1, 9, 14, 26, 17), product.SoldAt);
    }

    [Fact]
    public async Task GetById_UnknownId_ThrowsNotFound()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();

        var exception = await Assert.ThrowsAsync<AppException>(() => service.GetByIdAsync(999));

        Assert.Equal(ErrorCategory.NotFound, exception.Category);
        Assert.Equal(ErrorCodes.ProductNotFound, exception.Code);
    }

    [Fact]
    public async Task Create_ValidProduct_AddsProduct()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();
        var product = CreateValidDto(2);

        await service.CreateAsync(product);

        var created = await service.GetByIdAsync(2);
        Assert.Equal("Parabrisas", created.ProductName);
        Assert.Equal(2, (await service.GetAllAsync()).Count());
    }

    [Fact]
    public async Task Create_DuplicateId_ThrowsConflict()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();
        var product = CreateValidDto(1111111);

        var exception = await Assert.ThrowsAsync<AppException>(() => service.CreateAsync(product));

        Assert.Equal(ErrorCategory.Conflict, exception.Category);
        Assert.Equal(ErrorCodes.ProductAlreadyExists, exception.Code);
    }

    [Fact]
    public async Task Create_InvalidProduct_ThrowsValidationWithFieldErrors()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();
        var product = CreateValidDto(2);
        product.ProductName = string.Empty;

        var exception = await Assert.ThrowsAsync<AppException>(() => service.CreateAsync(product));

        Assert.Equal(ErrorCategory.Validation, exception.Category);
        Assert.Equal(ErrorCodes.ValidationError, exception.Code);
        Assert.NotNull(exception.Errors);
        Assert.Equal(ErrorCodes.ProductNameRequired, Assert.Single(exception.Errors!["productName"]));
    }

    [Fact]
    public async Task Update_ValidProduct_UpdatesProduct()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();
        var product = CreateValidDto(1111111);
        product.ProductName = "Luna trasera";
        product.ProductType = 30;

        await service.UpdateAsync(product);

        var updated = await service.GetByIdAsync(1111111);
        Assert.Equal("Luna trasera", updated.ProductName);
        Assert.Equal(30, updated.ProductType);
    }

    [Fact]
    public async Task Update_UnknownId_ThrowsNotFound()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();
        var product = CreateValidDto(999);

        var exception = await Assert.ThrowsAsync<AppException>(() => service.UpdateAsync(product));

        Assert.Equal(ErrorCategory.NotFound, exception.Category);
        Assert.Equal(ErrorCodes.ProductNotFound, exception.Code);
    }

    [Fact]
    public async Task Update_InvalidProduct_ThrowsValidation()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();
        var product = CreateValidDto(1111111);
        product.ProductName = string.Empty;

        var exception = await Assert.ThrowsAsync<AppException>(() => service.UpdateAsync(product));

        Assert.Equal(ErrorCategory.Validation, exception.Category);
        Assert.Equal(ErrorCodes.ValidationError, exception.Code);
        Assert.NotNull(exception.Errors);
        Assert.True(exception.Errors!.ContainsKey("productName"));
    }

    [Fact]
    public async Task Delete_ExistingProduct_RemovesProduct()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();

        await service.DeleteAsync(new ProductDto { Id = 1111111 });

        Assert.Empty(await service.GetAllAsync());
        var exception = await Assert.ThrowsAsync<AppException>(() => service.GetByIdAsync(1111111));
        Assert.Equal(ErrorCodes.ProductNotFound, exception.Code);
    }

    [Fact]
    public async Task Delete_UnknownId_ThrowsNotFound()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();

        var exception = await Assert.ThrowsAsync<AppException>(() => service.DeleteAsync(new ProductDto { Id = 999 }));

        Assert.Equal(ErrorCategory.NotFound, exception.Category);
        Assert.Equal(ErrorCodes.ProductNotFound, exception.Code);
    }

    private static IContainer CreateContainer()
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<ProductProfile>()).CreateMapper();
        var builder = new ContainerBuilder();
        builder.RegisterInstance(mapper).As<IMapper>();
        builder.RegisterModule<BlModule>();
        builder.RegisterModule<DtosModule>();
        builder.RegisterModule<DlModule>();
        return builder.Build();
    }

    private static ProductDto CreateValidDto(int id)
    {
        return new ProductDto
        {
            Id = id,
            ProductName = "Parabrisas",
            ProductType = 10,
            NumTerminal = 123456789,
            SoldAt = new DateTime(2020, 5, 1, 10, 0, 0)
        };
    }
}
