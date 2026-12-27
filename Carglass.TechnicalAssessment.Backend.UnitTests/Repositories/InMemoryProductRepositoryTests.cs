using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.Entities;
using Xunit;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Repositories;

public class InMemoryProductRepositoryTests
{
    [Fact]
    public async Task GetAll_ReturnsSeedData()
    {
        var repository = new InMemoryProductRepository();

        var product = Assert.Single(await repository.GetAllAsync());

        Assert.Equal(1111111, product.Id);
        Assert.Equal("Cristal ventanilla delantera", product.ProductName);
        Assert.Equal(new DateTime(2019, 1, 9, 14, 26, 17), product.SoldAt);
    }

    [Fact]
    public async Task GetById_ReturnsMatchingProduct()
    {
        var repository = new InMemoryProductRepository();

        var product = await repository.GetByIdAsync(1111111);

        Assert.NotNull(product);
        Assert.Equal(1111111, product!.Id);
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNull()
    {
        var repository = new InMemoryProductRepository();

        Assert.Null(await repository.GetByIdAsync(999));
    }

    [Fact]
    public async Task Create_AddsProduct()
    {
        var repository = new InMemoryProductRepository();
        var product = new Product
        {
            Id = 2,
            ProductName = "Parabrisas",
            ProductType = 10,
            NumTerminal = 933933933,
            SoldAt = new DateTime(2020, 5, 1, 10, 0, 0)
        };

        await repository.CreateAsync(product);

        Assert.Equal(2, (await repository.GetAllAsync()).Count());
        Assert.Same(product, await repository.GetByIdAsync(2));
    }

    [Fact]
    public async Task Create_DuplicateId_ThrowsArgumentException()
    {
        var repository = new InMemoryProductRepository();

        await Assert.ThrowsAsync<ArgumentException>(() => repository.CreateAsync(new Product { Id = 1111111 }));
    }

    [Fact]
    public async Task Update_ReplacesExistingProductWithoutDuplicatingId()
    {
        var repository = new InMemoryProductRepository();
        var updated = new Product
        {
            Id = 1111111,
            ProductName = "Luna trasera",
            ProductType = 30,
            NumTerminal = 933933933,
            SoldAt = new DateTime(2021, 3, 15, 9, 30, 0)
        };

        await repository.UpdateAsync(updated);

        var products = (await repository.GetAllAsync()).ToList();
        var product = Assert.Single(products);
        Assert.Single(products, x => x.Id == 1111111);
        Assert.Same(updated, product);
        Assert.Equal("Luna trasera", (await repository.GetByIdAsync(1111111))!.ProductName);
    }

    [Fact]
    public async Task Update_UnknownProduct_DoesNothing()
    {
        var repository = new InMemoryProductRepository();

        await repository.UpdateAsync(new Product { Id = 999 });

        Assert.Equal(1111111, Assert.Single(await repository.GetAllAsync()).Id);
    }

    [Fact]
    public async Task Delete_RemovesProductById()
    {
        var repository = new InMemoryProductRepository();

        await repository.DeleteAsync(new Product { Id = 1111111 });

        Assert.Empty(await repository.GetAllAsync());
        Assert.Null(await repository.GetByIdAsync(1111111));
    }

    [Fact]
    public async Task Delete_UnknownProduct_DoesNothing()
    {
        var repository = new InMemoryProductRepository();

        await repository.DeleteAsync(new Product { Id = 999 });

        Assert.Equal(1111111, Assert.Single(await repository.GetAllAsync()).Id);
    }

    [Fact]
    public async Task GetAll_ReturnsCopy_SoModifyingResultDoesNotAffectRepository()
    {
        var repository = new InMemoryProductRepository();
        var products = (await repository.GetAllAsync()).ToList();

        products.Clear();

        Assert.Single(await repository.GetAllAsync());
    }
}
