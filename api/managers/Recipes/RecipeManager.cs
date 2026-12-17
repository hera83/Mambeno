using api.Managers.Recipes.Interfaces;
using api.Repositories.Recipes.Dtos;
using api.Repositories.Recipes.Interfaces;

namespace api.Managers.Recipes;

/// <summary>Læser opskrifter og regner dem om til et ønsket antal portioner. Bruges af både RecipesController og RecipesTools.</summary>
public class RecipeManager(IRecipeRepository recipeRepository) : IRecipeManager
{
    public async Task<RecipeDto?> GetByIdAsync(int id, int? servings, CancellationToken cancellationToken = default)
    {
        var recipe = await recipeRepository.GetByIdAsync(id, cancellationToken);
        return recipe is null || servings is null ? recipe : RecipeScaler.ScaleTo(recipe, servings.Value);
    }

    public async Task<RecipeSearchResultDto> SearchAsync(SearchRecipesDto search, int? servings, CancellationToken cancellationToken = default)
    {
        var result = await recipeRepository.SearchAsync(search, cancellationToken);
        if (servings is not null)
        {
            result.Items = result.Items.Select(x => RecipeScaler.ScaleTo(x, servings.Value)).ToList();
        }

        return result;
    }
}
