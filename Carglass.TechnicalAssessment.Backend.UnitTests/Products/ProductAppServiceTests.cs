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
    public void GetAll_ReturnsSeedProduct()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();

        var product = Assert.Single(service.GetAll());

        Assert.Equal(1111111, product.Id);
        Assert.Equal("Cristal ventanilla delantera", product.ProductName);
    }

    [Fact]
    public void GetById_ReturnsProduct()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();

        var product = service.GetById(1111111);

        Assert.Equal(1111111, product.Id);
        Assert.Equal(25, product.ProductType);
        Assert.Equal(new DateTime(2019, 1, 9, 14, 26, 17), product.SoldAt);
    }

    [Fact]
    public void GetById_UnknownId_ThrowsNotFound()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();

        var exception = Assert.Throws<AppException>(() => service.GetById(999));

        Assert.Equal(ErrorCategory.NotFound, exception.Category);
        Assert.Equal(ErrorCodes.ProductNotFound, exception.Code);
    }

    [Fact]
    public void Create_ValidProduct_AddsProduct()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();
        var product = CreateValidDto(2);

        service.Create(product);

        var created = service.GetById(2);
        Assert.Equal("Parabrisas", created.ProductName);
        Assert.Equal(2, service.GetAll().Count());
    }

    [Fact]
    public void Create_DuplicateId_ThrowsConflict()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();
        var product = CreateValidDto(1111111);

        var exception = Assert.Throws<AppException>(() => service.Create(product));

        Assert.Equal(ErrorCategory.Conflict, exception.Category);
        Assert.Equal(ErrorCodes.ProductAlreadyExists, exception.Code);
    }

    [Fact]
    public void Create_InvalidProduct_ThrowsValidationWithFieldErrors()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();
        var product = CreateValidDto(2);
        product.ProductName = string.Empty;

        var exception = Assert.Throws<AppException>(() => service.Create(product));

        Assert.Equal(ErrorCategory.Validation, exception.Category);
        Assert.Equal(ErrorCodes.ValidationError, exception.Code);
        Assert.NotNull(exception.Errors);
        Assert.Equal(ErrorCodes.ProductNameRequired, Assert.Single(exception.Errors!["productName"]));
    }

    [Fact]
    public void Update_ValidProduct_UpdatesProduct()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();
        var product = CreateValidDto(1111111);
        product.ProductName = "Luna trasera";
        product.ProductType = 30;

        service.Update(product);

        var updated = service.GetById(1111111);
        Assert.Equal("Luna trasera", updated.ProductName);
        Assert.Equal(30, updated.ProductType);
    }

    [Fact]
    public void Update_UnknownId_ThrowsNotFound()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();
        var product = CreateValidDto(999);

        var exception = Assert.Throws<AppException>(() => service.Update(product));

        Assert.Equal(ErrorCategory.NotFound, exception.Category);
        Assert.Equal(ErrorCodes.ProductNotFound, exception.Code);
    }

    [Fact]
    public void Update_InvalidProduct_ThrowsValidation()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();
        var product = CreateValidDto(1111111);
        product.ProductName = string.Empty;

        var exception = Assert.Throws<AppException>(() => service.Update(product));

        Assert.Equal(ErrorCategory.Validation, exception.Category);
        Assert.Equal(ErrorCodes.ValidationError, exception.Code);
        Assert.NotNull(exception.Errors);
        Assert.True(exception.Errors!.ContainsKey("productName"));
    }

    [Fact]
    public void Delete_ExistingProduct_RemovesProduct()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();

        service.Delete(new ProductDto { Id = 1111111 });

        Assert.Empty(service.GetAll());
        var exception = Assert.Throws<AppException>(() => service.GetById(1111111));
        Assert.Equal(ErrorCodes.ProductNotFound, exception.Code);
    }

    [Fact]
    public void Delete_UnknownId_ThrowsNotFound()
    {
        using var container = CreateContainer();
        var service = container.Resolve<IProductAppService>();

        var exception = Assert.Throws<AppException>(() => service.Delete(new ProductDto { Id = 999 }));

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
