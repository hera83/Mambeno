using api.Repositories.Recipes.Dtos;

namespace api.Managers.Recipes.Interfaces;

public interface IRecipeManager
{
    /// <summary>
    /// Én opskrift, eller null. Er <paramref name="servings"/> sat, er ingrediensmængderne regnet om til det antal
    /// portioner (se RecipeScaler). En opskrift uden antal portioner returneres uændret.
    /// </summary>
    Task<RecipeDto?> GetByIdAsync(int id, int? servings, CancellationToken cancellationToken = default);

    /// <summary>
    /// Søger som IRecipeRepository.SearchAsync. Er <paramref name="servings"/> sat, er hver opskrift på siden regnet om
    /// til det antal portioner. Opskrifter uden antal portioner returneres uændrede.
    /// </summary>
    Task<RecipeSearchResultDto> SearchAsync(SearchRecipesDto search, int? servings, CancellationToken cancellationToken = default);
}
