using api.Data;
using api.Data.Models;
using api.Repositories.IngredientClassifications.Dtos;
using api.Repositories.IngredientClassifications.Interfaces;
using api.Repositories.IngredientClassifications.Mappers;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories.IngredientClassifications;

public class IngredientClassificationRepository(ApiDbContext dbContext) : IIngredientClassificationRepository
{
    public async Task<List<IngredientClassificationDto>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        return await dbContext.IngredientClassifications.AsNoTracking()
            .Where(x => ids.Contains(x.Id))
            .Select(IngredientClassificationMapper.ToDtoExpression)
            .ToListAsync(cancellationToken);
    }

    public Task<List<IngredientClassificationDto>> GetAllAsync(CancellationToken cancellationToken = default) =>
        dbContext.IngredientClassifications.AsNoTracking()
            .OrderBy(x => x.Id)
            .Select(IngredientClassificationMapper.ToDtoExpression)
            .ToListAsync(cancellationToken);

    public async Task<IngredientClassificationDto> SetAsync(int id, bool isStaple, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var entity = await dbContext.IngredientClassifications.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
        {
            entity = new IngredientClassification { Id = id, CreatedAt = now };
            dbContext.IngredientClassifications.Add(entity);
        }

        entity.IsStaple = isStaple;
        entity.UpdatedAt = now;
        await dbContext.SaveChangesAsync(cancellationToken);
        return entity.ToDto();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        await dbContext.IngredientClassifications.Where(x => x.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
}
