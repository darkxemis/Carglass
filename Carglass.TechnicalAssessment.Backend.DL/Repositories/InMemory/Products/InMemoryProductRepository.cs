using Carglass.TechnicalAssessment.Backend.BL.Repositories;
using Carglass.TechnicalAssessment.Backend.Entities;

namespace Carglass.TechnicalAssessment.Backend.DL.Repositories;

public sealed class InMemoryProductRepository : ICrudRepository<Product>
{
    // Mismo esquema que el repositorio de clientes: Dictionary por Id para no
    // depender de Equals/GetHashCode y lock porque el registro es Singleton.
    private readonly Dictionary<int, Product> _products;
    private readonly object _lock = new();

    public InMemoryProductRepository()
    {
        _products = CreateSeedData();
    }

    public Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_lock)
        {
            return Task.FromResult<IEnumerable<Product>>(_products.Values.ToList());
        }
    }

    public Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_lock)
        {
            var product = _products.TryGetValue(id, out var found) ? found : null;
            return Task.FromResult(product);
        }
    }

    public Task CreateAsync(Product item, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_lock)
        {
            _products.Add(item.Id, item);
        }

        return Task.CompletedTask;
    }

    public Task UpdateAsync(Product item, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_lock)
        {
            if (_products.ContainsKey(item.Id))
            {
                _products[item.Id] = item;
            }
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(Product item, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_lock)
        {
            _products.Remove(item.Id);
        }

        return Task.CompletedTask;
    }

    private static Dictionary<int, Product> CreateSeedData()
    {
        return new Dictionary<int, Product>
        {
            [1111111] = new Product
            {
                Id = 1111111,
                ProductName = "Cristal ventanilla delantera",
                ProductType = 25,
                NumTerminal = 933933933,
                SoldAt = new DateTime(2019, 1, 9, 14, 26, 17)
            }
        };
    }
}
