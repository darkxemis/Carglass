using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.Entities;
using Xunit;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Repositories;

public class InMemoryClientRepositoryTests
{
    [Fact]
    public async Task GetAll_ReturnsSeedData()
    {
        var repository = new InMemoryClientRepository();

        var client = Assert.Single(await repository.GetAllAsync());

        Assert.Equal(1, client.Id);
        Assert.Equal("11223344E", client.DocNum);
    }

    [Fact]
    public async Task GetById_ReturnsMatchingClient()
    {
        var repository = new InMemoryClientRepository();

        var client = await repository.GetByIdAsync(1);

        Assert.NotNull(client);
        Assert.Equal(1, client!.Id);
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNull()
    {
        var repository = new InMemoryClientRepository();

        Assert.Null(await repository.GetByIdAsync(999));
    }

    [Fact]
    public async Task Create_AddsClient()
    {
        var repository = new InMemoryClientRepository();
        var client = new Client
        {
            Id = 2,
            DocType = "nif",
            DocNum = "12345678Z",
            Email = "test@sample.com"
        };

        await repository.CreateAsync(client);

        Assert.Equal(2, (await repository.GetAllAsync()).Count());
        Assert.Same(client, await repository.GetByIdAsync(2));
    }

    [Fact]
    public async Task Create_DuplicateId_ThrowsArgumentException()
    {
        var repository = new InMemoryClientRepository();

        await Assert.ThrowsAsync<ArgumentException>(() => repository.CreateAsync(new Client { Id = 1 }));
    }

    [Fact]
    public async Task Update_ReplacesExistingClientWithoutDuplicatingId()
    {
        var repository = new InMemoryClientRepository();
        var updated = new Client
        {
            Id = 1,
            DocType = "nif",
            DocNum = "99999999R",
            Email = "updated@sample.com"
        };

        await repository.UpdateAsync(updated);

        var clients = (await repository.GetAllAsync()).ToList();
        var client = Assert.Single(clients);
        Assert.Single(clients, x => x.Id == 1);
        Assert.Same(updated, client);
        Assert.Equal("99999999R", (await repository.GetByIdAsync(1))!.DocNum);
    }

    [Fact]
    public async Task Update_UnknownClient_DoesNothing()
    {
        var repository = new InMemoryClientRepository();

        await repository.UpdateAsync(new Client { Id = 999 });

        Assert.Equal(1, Assert.Single(await repository.GetAllAsync()).Id);
    }

    [Fact]
    public async Task Delete_RemovesClientById()
    {
        var repository = new InMemoryClientRepository();

        await repository.DeleteAsync(new Client { Id = 1 });

        Assert.Empty(await repository.GetAllAsync());
        Assert.Null(await repository.GetByIdAsync(1));
    }

    [Fact]
    public async Task Delete_UnknownClient_DoesNothing()
    {
        var repository = new InMemoryClientRepository();

        await repository.DeleteAsync(new Client { Id = 999 });

        Assert.Equal(1, Assert.Single(await repository.GetAllAsync()).Id);
    }

    [Fact]
    public async Task GetAll_ReturnsCopy_SoModifyingResultDoesNotAffectRepository()
    {
        var repository = new InMemoryClientRepository();
        var clients = (await repository.GetAllAsync()).ToList();

        clients.Clear();

        Assert.Single(await repository.GetAllAsync());
    }
}
