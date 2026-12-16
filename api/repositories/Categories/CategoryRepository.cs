using api.Data;
using api.Repositories.Categories.Dtos;
using api.Repositories.Categories.Interfaces;
using api.Repositories.Categories.Mappers;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories.Categories;

public class CategoryRepository(ApiDbContext dbContext) : ICategoryRepository
{
    public Task<List<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default) =>
        dbContext.Categories.AsNoTracking()
            .OrderBy(x => EF.Functions.Collate(x.Name, "NOCASE"))
            .Select(CategoryMapper.ToDtoExpression)
            .ToListAsync(cancellationToken);

    public Task<CategoryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Categories.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(CategoryMapper.ToDtoExpression)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<List<CategorySyncStateDto>> GetSyncStatesAsync(CancellationToken cancellationToken = default) =>
        dbContext.Categories.AsNoTracking()
            .Select(CategoryMapper.ToSyncStateExpression)
            .ToListAsync(cancellationToken);

    public async Task<CategorySyncResultDto> SyncFromSourceAsync(IReadOnlyList<SourceCategoryDto> categories, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var local = await dbContext.Categories.ToDictionaryAsync(x => x.MambenoId, cancellationToken);
        var added = new HashSet<int>();
        var updated = new HashSet<int>();

        foreach (var source in categories)
        {
            if (!local.TryGetValue(source.MambenoId, out var category))
            {
                category = source.ToEntity(now);
                dbContext.Categories.Add(category);
                local[source.MambenoId] = category;
                added.Add(source.MambenoId);
            }
            else if (source.ApplyTo(category, now))
            {
                updated.Add(source.MambenoId);
            }
        }

        // Gem først, så nye kategorier har et id, før forældrene sættes.
        await dbContext.SaveChangesAsync(cancellationToken);

        foreach (var source in categories)
        {
            var category = local[source.MambenoId];
            var parent = source.ParentMambenoId is { } parentId && local.TryGetValue(parentId, out var found) ? found : null;
            if (category.ParentId != parent?.Id)
            {
                category.Parent = parent;
                category.ParentId = parent?.Id;
                category.UpdatedAt = now;
                if (!added.Contains(source.MambenoId))
                {
                    updated.Add(source.MambenoId);
                }
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        dbContext.ChangeTracker.Clear();

        return new CategorySyncResultDto { Added = added.Count, Updated = updated.Count };
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        // Underkategorier bliver topkategorier. Tilknytningerne til opskrifter slettes af databasen (cascade).
        await dbContext.Categories.Where(x => x.ParentId == id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.ParentId, (int?)null), cancellationToken);
        return await dbContext.Categories.Where(x => x.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
    }
}
