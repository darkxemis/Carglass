namespace Carglass.TechnicalAssessment.Backend.BL.Repositories;

// La interfaz vive en BL porque es el contrato que necesita el AppService;
// DL la implementa, así BL no depende de la implementación del repositorio.
public interface ICrudRepository<TEntity>
{
    IEnumerable<TEntity> GetAll();
    TEntity? GetById(int id);

    void Create(TEntity item);
    void Update(TEntity item);
    void Delete(TEntity item);
}
