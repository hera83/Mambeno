using System.Globalization;
using api.Managers.Recipes.Interfaces;
using api.Repositories.Recipes.Dtos;
using api.Repositories.Recipes.Interfaces;

namespace api.Managers.Recipes;

/// <summary>
/// Læser opskrifter og regner dem om til et ønsket antal portioner. Bruges af både RecipesController og RecipesTools.
/// Uden et ønsket antal bruges <c>Recipes:DefaultServings</c>, hvis den er sat (1-100), og ellers opskriftens eget antal.
/// Hver ingrediens får IsStaple fra StapleClassifier, så API og MCP viser de samme basisvarer.
/// </summary>
public class RecipeManager(IRecipeRepository recipeRepository, IConfiguration configuration) : IRecipeManager
{
    /// <summary>Konfigurationsnøglen for standardantallet af portioner. 0 eller tom betyder opskriftens eget antal.</summary>
    public const string DefaultServingsKey = "Recipes:DefaultServings";

    public async Task<RecipeDto?> GetByIdAsync(int id, int? servings, CancellationToken cancellationToken = default)
    {
        var recipe = await recipeRepository.GetByIdAsync(id, cancellationToken);
        if (recipe is null)
        {
            return null;
        }

        MarkStaples(recipe);
        var target = servings ?? GetDefaultServings();
        return target is null ? recipe : RecipeScaler.ScaleTo(recipe, target.Value);
    }

    public async Task<RecipeSearchResultDto> SearchAsync(SearchRecipesDto search, int? servings, CancellationToken cancellationToken = default)
    {
        var result = await recipeRepository.SearchAsync(search, cancellationToken);
        foreach (var recipe in result.Items)
        {
            MarkStaples(recipe);
        }

        var target = servings ?? GetDefaultServings();
        if (target is not null)
        {
            result.Items = result.Items.Select(x => RecipeScaler.ScaleTo(x, target.Value)).ToList();
        }

        return result;
    }

    // Basisvarer (StapleClassifier) afgøres ud fra navnet uden note, før omregningen, som bevarer flaget.
    private static void MarkStaples(RecipeDto recipe)
    {
        foreach (var ingredient in recipe.Ingredients)
        {
            ingredient.IsStaple = StapleClassifier.IsStaple(ingredient.IngredientName);
        }
    }

    // Læses ved hvert kald, så en ændret værdi slår igennem uden genstart. Værdier uden for 1-100 ignoreres.
    private int? GetDefaultServings() =>
        int.TryParse(configuration[DefaultServingsKey], NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) &&
        value is >= RecipeScaler.MinServings and <= RecipeScaler.MaxServings
            ? value
            : null;
}
