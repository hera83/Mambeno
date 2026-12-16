using api.Repositories.RecipeSyncRuns.Dtos;

namespace api.Repositories.RecipeSyncRuns.Interfaces;

public interface IRecipeSyncRunRepository
{
    Task<int> MarkInterruptedAsync(CancellationToken cancellationToken = default);
    Task<RecipeSyncRunDto> StartAsync(CancellationToken cancellationToken = default);
    Task<bool> FinishAsync(int id, FinishRecipeSyncRunDto dto, CancellationToken cancellationToken = default);
    Task<RecipeSyncRunDto?> GetLatestAsync(CancellationToken cancellationToken = default);
    Task<RecipeSyncRunDto?> GetLastSuccessfulAsync(CancellationToken cancellationToken = default);
}
