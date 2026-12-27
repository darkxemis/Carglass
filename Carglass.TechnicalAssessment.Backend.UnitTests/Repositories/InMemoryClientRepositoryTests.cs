using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.Entities;
using Xunit;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Repositories;

public class InMemoryClientRepositoryTests
{
    [Fact]
    public void GetAll_ReturnsSeedData()
    {
        var repository = new InMemoryClientRepository();

        var client = Assert.Single(repository.GetAll());

        Assert.Equal(1, client.Id);
        Assert.Equal("11223344E", client.DocNum);
    }

    [Fact]
    public void GetById_ReturnsMatchingClient()
    {
        var repository = new InMemoryClientRepository();

        var client = repository.GetById(1);

        Assert.NotNull(client);
        Assert.Equal(1, client!.Id);
    }

    [Fact]
    public void GetById_UnknownId_ReturnsNull()
    {
        var repository = new InMemoryClientRepository();

        Assert.Null(repository.GetById(999));
    }

    [Fact]
    public void Create_AddsClient()
    {
        var repository = new InMemoryClientRepository();
        var client = new Client
        {
            Id = 2,
            DocType = "nif",
            DocNum = "12345678Z",
            Email = "test@sample.com"
        };

        repository.Create(client);

        Assert.Equal(2, repository.GetAll().Count());
        Assert.Same(client, repository.GetById(2));
    }

    [Fact]
    public void Create_DuplicateId_ThrowsArgumentException()
    {
        var repository = new InMemoryClientRepository();

        Assert.Throws<ArgumentException>(() => repository.Create(new Client { Id = 1 }));
    }

    [Fact]
    public void Update_ReplacesExistingClientWithoutDuplicatingId()
    {
        var repository = new InMemoryClientRepository();
        var updated = new Client
        {
            Id = 1,
            DocType = "nif",
            DocNum = "99999999R",
            Email = "updated@sample.com"
        };

        repository.Update(updated);

        var clients = repository.GetAll().ToList();
        var client = Assert.Single(clients);
        Assert.Single(clients, x => x.Id == 1);
        Assert.Same(updated, client);
        Assert.Equal("99999999R", repository.GetById(1)!.DocNum);
    }

    [Fact]
    public void Update_UnknownClient_DoesNothing()
    {
        var repository = new InMemoryClientRepository();

        repository.Update(new Client { Id = 999 });

        Assert.Equal(1, Assert.Single(repository.GetAll()).Id);
    }

    [Fact]
    public void Delete_RemovesClientById()
    {
        var repository = new InMemoryClientRepository();

        repository.Delete(new Client { Id = 1 });

        Assert.Empty(repository.GetAll());
        Assert.Null(repository.GetById(1));
    }

    [Fact]
    public void Delete_UnknownClient_DoesNothing()
    {
        var repository = new InMemoryClientRepository();

        repository.Delete(new Client { Id = 999 });

        Assert.Equal(1, Assert.Single(repository.GetAll()).Id);
    }

    [Fact]
    public void GetAll_ReturnsCopy_SoModifyingResultDoesNotAffectRepository()
    {
        var repository = new InMemoryClientRepository();
        var clients = repository.GetAll().ToList();

        clients.Clear();

        Assert.Single(repository.GetAll());
    }
}
