using api.Managers.Ingredients.Dtos;
using api.Managers.Ingredients.Interfaces;
using api.Repositories.IngredientClassifications.Interfaces;
using api.Repositories.Recipes.Dtos;
using api.Repositories.Recipes.Interfaces;

namespace api.Managers.Ingredients;

/// <summary>
/// Oversigten over ingredienserne og de manuelle rettelser af, om de er basisvarer. Bruges af både IngredientsController
/// og IngredientsTools. Ingredienserne kommer fra opskrifterne (IRecipeRepository), rettelserne fra
/// IIngredientClassificationRepository, og reglerne fra StapleClassifier. En rettelse vinder over reglerne.
/// </summary>
public class IngredientManager(
    IRecipeRepository recipeRepository,
    IIngredientClassificationRepository classificationRepository) : IIngredientManager
{
    public const int MaxPageSize = 500;

    // Godt 1.700 ingredienser, så filtrering, sortering og sider sker i hukommelsen efter to forespørgsler.
    public async Task<IngredientSearchResultDto> SearchAsync(SearchIngredientsDto search, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, search.Page);
        var pageSize = Math.Clamp(search.PageSize, 1, MaxPageSize);

        var ingredients = await recipeRepository.GetIngredientsAsync(cancellationToken);
        var corrections = (await classificationRepository.GetAllAsync(cancellationToken)).ToDictionary(x => x.Id, x => x.IsStaple);
        var text = search.Search?.Trim();

        var matches = ingredients
            .Select(x => Classify(x, corrections))
            .Where(x => string.IsNullOrEmpty(text) || x.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
            .Where(x => search.IsStaple is null || x.IsStaple == search.IsStaple)
            .Where(x => search.IsManual is null || x.IsManual == search.IsManual)
            .OrderByDescending(x => x.RecipeCount)
            .ThenBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.Id)
            .ToList();

        return new IngredientSearchResultDto
        {
            Items = matches.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
            TotalCount = matches.Count,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ClassifiedIngredientDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var ingredient = await recipeRepository.GetIngredientAsync(id, cancellationToken);
        if (ingredient is null)
        {
            return null;
        }

        var corrections = (await classificationRepository.GetByIdsAsync([id], cancellationToken)).ToDictionary(x => x.Id, x => x.IsStaple);
        return Classify(ingredient, corrections);
    }

    public async Task<ClassifiedIngredientDto?> UpdateAsync(int id, bool? isStaple, CancellationToken cancellationToken = default)
    {
        // Kun ingredienser, der findes i en opskrift, kan rettes. Ellers ville et forkert id give en rettelse uden ingrediens.
        var ingredient = await recipeRepository.GetIngredientAsync(id, cancellationToken);
        if (ingredient is null)
        {
            return null;
        }

        if (isStaple is { } value)
        {
            await classificationRepository.SetAsync(id, value, cancellationToken);
            return Classify(ingredient, new Dictionary<int, bool> { [id] = value });
        }

        await classificationRepository.DeleteAsync(id, cancellationToken);
        return Classify(ingredient, new Dictionary<int, bool>());
    }

    private static ClassifiedIngredientDto Classify(IngredientUsageDto ingredient, IReadOnlyDictionary<int, bool> corrections) => new()
    {
        Id = ingredient.Id,
        Name = ingredient.Name,
        IsStaple = StapleClassifier.IsStaple(ingredient.Id, ingredient.Name, corrections),
        IsManual = corrections.ContainsKey(ingredient.Id),
        RecipeCount = ingredient.RecipeCount
    };
}
