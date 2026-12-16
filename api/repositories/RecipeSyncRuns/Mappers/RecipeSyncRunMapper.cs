using System.Linq.Expressions;
using api.Data.Models;
using api.Repositories.RecipeSyncRuns.Dtos;

namespace api.Repositories.RecipeSyncRuns.Mappers;

public static class RecipeSyncRunMapper
{
    public static readonly Expression<Func<RecipeSyncRun, RecipeSyncRunDto>> ToDtoExpression = x => new RecipeSyncRunDto
    {
        Id = x.Id,
        StartedAt = x.StartedAt,
        FinishedAt = x.FinishedAt,
        Status = x.Status,
        CategoriesAdded = x.CategoriesAdded,
        CategoriesUpdated = x.CategoriesUpdated,
        CategoriesDeleted = x.CategoriesDeleted,
        RecipesAdded = x.RecipesAdded,
        RecipesUpdated = x.RecipesUpdated,
        RecipesDeleted = x.RecipesDeleted,
        RecipesRefreshed = x.RecipesRefreshed,
        RecipeCategoryLinksUpdated = x.RecipeCategoryLinksUpdated,
        DeletionsSkipped = x.DeletionsSkipped,
        Message = x.Message
    };

    private static readonly Func<RecipeSyncRun, RecipeSyncRunDto> CompiledToDto = ToDtoExpression.Compile();

    public static RecipeSyncRunDto ToDto(this RecipeSyncRun entity) => CompiledToDto(entity);
}
