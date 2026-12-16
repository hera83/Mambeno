using api.Repositories.Categories.Dtos;

namespace api.Repositories.Categories.Interfaces;

public interface ICategoryRepository
{
    Task<List<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CategoryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<CategorySyncStateDto>> GetSyncStatesAsync(CancellationToken cancellationToken = default);
    Task<CategorySyncResultDto> SyncFromSourceAsync(IReadOnlyList<SourceCategoryDto> categories, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
