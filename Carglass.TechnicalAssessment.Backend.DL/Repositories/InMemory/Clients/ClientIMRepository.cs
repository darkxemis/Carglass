using Carglass.TechnicalAssessment.Backend.Entities;

namespace Carglass.TechnicalAssessment.Backend.DL.Repositories;

public sealed class ClientIMRepository : ICrudRepository<Client>
{
    // Usamos Dictionary por Id en vez de HashSet porque Client no implementa
    // Equals ni GetHashCode: al hacer Update con HashSet no encontraba el cliente
    // existente y podía acabar dejando duplicados con el mismo Id.
    private readonly Dictionary<int, Client> _clients;
    // Como el repositorio es Singleton, varias peticiones comparten esta instancia,
    // el lock evita condiciones de carrera al leer o modificar el diccionario.
    private readonly object _lock = new();

    public ClientIMRepository()
    {
        _clients = CreateSeedData();
    }

    public IEnumerable<Client> GetAll()
    {
        lock (_lock)
        {
            // Devolvemos una copia para no exponer el diccionario mientras se modifica.
            return _clients.Values.ToList();
        }
    }

    public Client? GetById(params object[] keyValues)
    {
        lock (_lock)
        {
            if (keyValues.Length == 0 || keyValues[0] is not int id)
            {
                return null;
            }

            return _clients.TryGetValue(id, out var client) ? client : null;
        }
    }

    public void Create(Client item)
    {
        lock (_lock)
        {
            _clients.Add(item.Id, item);
        }
    }

    public void Update(Client item)
    {
        lock (_lock)
        {
            if (_clients.ContainsKey(item.Id))
            {
                _clients[item.Id] = item;
            }
        }
    }

    public void Delete(Client item)
    {
        lock (_lock)
        {
            _clients.Remove(item.Id);
        }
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
