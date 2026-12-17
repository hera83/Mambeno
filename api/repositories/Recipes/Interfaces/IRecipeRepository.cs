using api.Repositories.Recipes.Dtos;

namespace api.Repositories.Recipes.Interfaces;

public interface IRecipeRepository
{
    Task<RecipeSearchResultDto> SearchAsync(SearchRecipesDto search, CancellationToken cancellationToken = default);
    Task<RecipeDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<IngredientUsageDto>> GetIngredientsAsync(CancellationToken cancellationToken = default);
    Task<IngredientUsageDto?> GetIngredientAsync(int ingredientId, CancellationToken cancellationToken = default);
    Task<List<RecipeSyncStateDto>> GetSyncStatesAsync(CancellationToken cancellationToken = default);
    Task<int> SaveFromSourceAsync(IReadOnlyList<SourceRecipeDto> recipes, CancellationToken cancellationToken = default);
    Task<int> SetCategoriesFromSourceAsync(IReadOnlyDictionary<int, List<int>> categoryMambenoIdsByRecipeId, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
