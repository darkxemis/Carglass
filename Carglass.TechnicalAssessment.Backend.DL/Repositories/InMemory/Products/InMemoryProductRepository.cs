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

    public IEnumerable<Product> GetAll()
    {
        lock (_lock)
        {
            return _products.Values.ToList();
        }
    }

    public Product? GetById(int id)
    {
        lock (_lock)
        {
            return _products.TryGetValue(id, out var product) ? product : null;
        }
    }

    public void Create(Product item)
    {
        lock (_lock)
        {
            _products.Add(item.Id, item);
        }
    }

    public void Update(Product item)
    {
        lock (_lock)
        {
            if (_products.ContainsKey(item.Id))
            {
                _products[item.Id] = item;
            }
        }
    }

    public void Delete(Product item)
    {
        lock (_lock)
        {
            _products.Remove(item.Id);
        }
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
