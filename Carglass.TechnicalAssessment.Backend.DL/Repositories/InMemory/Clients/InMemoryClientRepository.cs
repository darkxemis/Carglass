using Carglass.TechnicalAssessment.Backend.BL.Repositories;
using Carglass.TechnicalAssessment.Backend.Entities;

namespace Carglass.TechnicalAssessment.Backend.DL.Repositories;

public sealed class InMemoryClientRepository : ICrudRepository<Client>
{
    // Usamos Dictionary por Id en vez de HashSet porque Client no implementa
    // Equals ni GetHashCode: al hacer Update con HashSet no encontraba el cliente
    // existente y podía acabar dejando duplicados con el mismo Id.
    private readonly Dictionary<int, Client> _clients;
    // Como el repositorio es Singleton, varias peticiones comparten esta instancia,
    // el lock evita condiciones de carrera al leer o modificar el diccionario.
    private readonly object _lock = new();

    public InMemoryClientRepository()
    {
        _clients = CreateSeedData();
    }

    public Task<IEnumerable<Client>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_lock)
        {
            // Devolvemos una copia para no exponer el diccionario mientras se modifica.
            return Task.FromResult<IEnumerable<Client>>(_clients.Values.ToList());
        }
    }

    public Task<Client?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_lock)
        {
            var client = _clients.TryGetValue(id, out var found) ? found : null;
            return Task.FromResult(client);
        }
    }

    public Task CreateAsync(Client item, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_lock)
        {
            _clients.Add(item.Id, item);
        }

        return Task.CompletedTask;
    }

    public Task UpdateAsync(Client item, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_lock)
        {
            if (_clients.ContainsKey(item.Id))
            {
                _clients[item.Id] = item;
            }
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(Client item, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_lock)
        {
            _clients.Remove(item.Id);
        }

        return Task.CompletedTask;
    }

    private static Dictionary<int, Client> CreateSeedData()
    {
        return new Dictionary<int, Client>
        {
            [1] = new Client
            {
                Id = 1,
                DocType = "nif",
                DocNum = "11223344E",
                Email = "eromani@sample.com",
                GivenName = "Enriqueta",
                FamilyName1 = "Romani",
                Phone = "668668668"
            }
        };
    }
}
