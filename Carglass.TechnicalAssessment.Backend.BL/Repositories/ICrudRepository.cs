namespace Carglass.TechnicalAssessment.Backend.BL.Repositories;

// La interfaz vive en BL porque es el contrato que necesita el AppService;
// DL la implementa, así BL no depende de la implementación del repositorio.
// Las operaciones son asíncronas para no bloquear hilos si el repositorio pasa
// a ser una base de datos o una llamada HTTP.
public interface ICrudRepository<TEntity>
{
    Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task CreateAsync(TEntity item, CancellationToken cancellationToken = default);
    Task UpdateAsync(TEntity item, CancellationToken cancellationToken = default);
    Task DeleteAsync(TEntity item, CancellationToken cancellationToken = default);
}
