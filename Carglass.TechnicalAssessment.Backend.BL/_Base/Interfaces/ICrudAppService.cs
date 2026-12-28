namespace Carglass.TechnicalAssessment.Backend.BL;

public interface ICrudAppService<TDto>
{
    Task<IEnumerable<TDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task CreateAsync(TDto item, CancellationToken cancellationToken = default);
    Task UpdateAsync(TDto item, CancellationToken cancellationToken = default);
    Task DeleteAsync(TDto item, CancellationToken cancellationToken = default);
}
