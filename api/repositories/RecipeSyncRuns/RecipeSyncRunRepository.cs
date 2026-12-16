using api.Data;
using api.Data.Models;
using api.Repositories.RecipeSyncRuns.Dtos;
using api.Repositories.RecipeSyncRuns.Interfaces;
using api.Repositories.RecipeSyncRuns.Mappers;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories.RecipeSyncRuns;

public class RecipeSyncRunRepository(ApiDbContext dbContext) : IRecipeSyncRunRepository
{
    private const int MaxMessageLength = 4000;

    public Task<int> MarkInterruptedAsync(CancellationToken cancellationToken = default) =>
        dbContext.RecipeSyncRuns
            .Where(x => x.Status == RecipeSyncStatus.Running)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Status, RecipeSyncStatus.Failed)
                .SetProperty(x => x.FinishedAt, DateTime.UtcNow)
                .SetProperty(x => x.Message, "Afbrudt - appen blev stoppet under kørslen."), cancellationToken);

    public async Task<RecipeSyncRunDto> StartAsync(CancellationToken cancellationToken = default)
    {
        var entity = new RecipeSyncRun { StartedAt = DateTime.UtcNow, Status = RecipeSyncStatus.Running };
        dbContext.RecipeSyncRuns.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        dbContext.Entry(entity).State = EntityState.Detached;
        return entity.ToDto();
    }

    // ExecuteUpdate i stedet for SaveChanges: halvfærdige ændringer fra en fejlet batch i samme DbContext gemmes aldrig.
    public async Task<bool> FinishAsync(int id, FinishRecipeSyncRunDto dto, CancellationToken cancellationToken = default)
    {
        var message = string.IsNullOrEmpty(dto.Message) ? null : dto.Message[..Math.Min(dto.Message.Length, MaxMessageLength)];
        return await dbContext.RecipeSyncRuns
            .Where(x => x.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.FinishedAt, DateTime.UtcNow)
                .SetProperty(x => x.Status, dto.Status)
                .SetProperty(x => x.CategoriesAdded, dto.CategoriesAdded)
                .SetProperty(x => x.CategoriesUpdated, dto.CategoriesUpdated)
                .SetProperty(x => x.CategoriesDeleted, dto.CategoriesDeleted)
                .SetProperty(x => x.RecipesAdded, dto.RecipesAdded)
                .SetProperty(x => x.RecipesUpdated, dto.RecipesUpdated)
                .SetProperty(x => x.RecipesDeleted, dto.RecipesDeleted)
                .SetProperty(x => x.RecipesRefreshed, dto.RecipesRefreshed)
                .SetProperty(x => x.RecipeCategoryLinksUpdated, dto.RecipeCategoryLinksUpdated)
                .SetProperty(x => x.DeletionsSkipped, dto.DeletionsSkipped)
                .SetProperty(x => x.Message, message), cancellationToken) > 0;
    }

    public Task<RecipeSyncRunDto?> GetLatestAsync(CancellationToken cancellationToken = default) =>
        dbContext.RecipeSyncRuns.AsNoTracking()
            .OrderByDescending(x => x.StartedAt)
            .Select(RecipeSyncRunMapper.ToDtoExpression)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<RecipeSyncRunDto?> GetLastSuccessfulAsync(CancellationToken cancellationToken = default) =>
        dbContext.RecipeSyncRuns.AsNoTracking()
            .Where(x => x.Status == RecipeSyncStatus.Succeeded)
            .OrderByDescending(x => x.StartedAt)
            .Select(RecipeSyncRunMapper.ToDtoExpression)
            .FirstOrDefaultAsync(cancellationToken);
}
