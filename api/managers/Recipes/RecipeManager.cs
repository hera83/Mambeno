using System.Globalization;
using api.Managers.Ingredients;
using api.Managers.Recipes.Interfaces;
using api.Repositories.IngredientClassifications.Interfaces;
using api.Repositories.Recipes.Dtos;
using api.Repositories.Recipes.Interfaces;

namespace api.Managers.Recipes;

/// <summary>
/// Læser opskrifter og regner dem om til et ønsket antal portioner. Bruges af både RecipesController og RecipesTools.
/// Uden et ønsket antal bruges <c>Recipes:DefaultServings</c>, hvis den er sat (1-100), og ellers opskriftens eget antal.
/// Hver ingrediens får IsStaple fra en manuel rettelse (IIngredientClassificationRepository), hvis den har en, og ellers
/// fra reglerne i StapleClassifier, så API og MCP viser de samme basisvarer.
/// </summary>
public class RecipeManager(
    IRecipeRepository recipeRepository,
    IIngredientClassificationRepository classificationRepository,
    IConfiguration configuration) : IRecipeManager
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

        await MarkStaplesAsync([recipe], cancellationToken);
        var target = servings ?? GetDefaultServings();
        return target is null ? recipe : RecipeScaler.ScaleTo(recipe, target.Value);
    }

    public async Task<RecipeSearchResultDto> SearchAsync(SearchRecipesDto search, int? servings, CancellationToken cancellationToken = default)
    {
        var result = await recipeRepository.SearchAsync(search, cancellationToken);
        await MarkStaplesAsync(result.Items, cancellationToken);

        var target = servings ?? GetDefaultServings();
        if (target is not null)
        {
            result.Items = result.Items.Select(x => RecipeScaler.ScaleTo(x, target.Value)).ToList();
        }

        return result;
    }

    // Basisvarer afgøres før omregningen, som bevarer flaget. Rettelserne for alle ingredienser på siden hentes i én
    // forespørgsel og vinder over reglerne, som ser på navnet uden note.
    private async Task MarkStaplesAsync(IReadOnlyCollection<RecipeDto> recipes, CancellationToken cancellationToken)
    {
        var ingredientIds = recipes
            .SelectMany(x => x.Ingredients)
            .Select(x => x.IngredientId)
            .OfType<int>()
            .Distinct()
            .ToList();
        var corrections = (await classificationRepository.GetByIdsAsync(ingredientIds, cancellationToken))
            .ToDictionary(x => x.Id, x => x.IsStaple);

        foreach (var ingredient in recipes.SelectMany(x => x.Ingredients))
        {
            ingredient.IsStaple = StapleClassifier.IsStaple(ingredient.IngredientId, ingredient.IngredientName, corrections);
        }
    }

    // Læses ved hvert kald, så en ændret værdi slår igennem uden genstart. Værdier uden for 1-100 ignoreres.
    private int? GetDefaultServings() =>
        int.TryParse(configuration[DefaultServingsKey], NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) &&
        value is >= RecipeScaler.MinServings and <= RecipeScaler.MaxServings
            ? value
            : null;
}
