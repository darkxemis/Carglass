using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.Entities;
using Xunit;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Repositories;

public class InMemoryProductRepositoryTests
{
    [Fact]
    public void GetAll_ReturnsSeedData()
    {
        var repository = new InMemoryProductRepository();

        var product = Assert.Single(repository.GetAll());

        Assert.Equal(1111111, product.Id);
        Assert.Equal("Cristal ventanilla delantera", product.ProductName);
        Assert.Equal(new DateTime(2019, 1, 9, 14, 26, 17), product.SoldAt);
    }

    [Fact]
    public void GetById_ReturnsMatchingProduct()
    {
        var repository = new InMemoryProductRepository();

        var product = repository.GetById(1111111);

        Assert.NotNull(product);
        Assert.Equal(1111111, product!.Id);
    }

    [Fact]
    public void GetById_UnknownId_ReturnsNull()
    {
        var repository = new InMemoryProductRepository();

        Assert.Null(repository.GetById(999));
    }

    [Fact]
    public void Create_AddsProduct()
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

        repository.Create(product);

        Assert.Equal(2, repository.GetAll().Count());
        Assert.Same(product, repository.GetById(2));
    }

    [Fact]
    public void Create_DuplicateId_ThrowsArgumentException()
    {
        var repository = new InMemoryProductRepository();

        Assert.Throws<ArgumentException>(() => repository.Create(new Product { Id = 1111111 }));
    }

    [Fact]
    public void Update_ReplacesExistingProductWithoutDuplicatingId()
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

        repository.Update(updated);

        var products = repository.GetAll().ToList();
        var product = Assert.Single(products);
        Assert.Single(products, x => x.Id == 1111111);
        Assert.Same(updated, product);
        Assert.Equal("Luna trasera", repository.GetById(1111111)!.ProductName);
    }

    [Fact]
    public void Update_UnknownProduct_DoesNothing()
    {
        var repository = new InMemoryProductRepository();

        repository.Update(new Product { Id = 999 });

        Assert.Equal(1111111, Assert.Single(repository.GetAll()).Id);
    }

    [Fact]
    public void Delete_RemovesProductById()
    {
        var repository = new InMemoryProductRepository();

        repository.Delete(new Product { Id = 1111111 });

        Assert.Empty(repository.GetAll());
        Assert.Null(repository.GetById(1111111));
    }

    [Fact]
    public void Delete_UnknownProduct_DoesNothing()
    {
        var repository = new InMemoryProductRepository();

        repository.Delete(new Product { Id = 999 });

        Assert.Equal(1111111, Assert.Single(repository.GetAll()).Id);
    }

    [Fact]
    public void GetAll_ReturnsCopy_SoModifyingResultDoesNotAffectRepository()
    {
        var repository = new InMemoryProductRepository();
        var products = repository.GetAll().ToList();

        products.Clear();

        Assert.Single(repository.GetAll());
    }
}
