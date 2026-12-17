using api.Dtos.Categories;
using api.Managers.Recipes;
using api.Repositories.Recipes.Dtos;

namespace api.Dtos.Recipes;

public static class RecipesMapper
{
    /// <summary>Mambeno har ingen forfatter pr. opskrift.</summary>
    public const string Author = "Mambeno";

    public static SearchRecipesDto ToSearchRecipesDto(this SearchRecipesRequestDto request) => new()
    {
        Search = request.Search,
        Category = request.Category,
        CategoryId = request.CategoryId,
        Difficulty = request.Difficulty?.ToString(),
        MaxTotalMinutes = request.MaxTotalMinutes,
        Ingredients = request.Ingredient,
        ModifiedSince = request.ModifiedSince,
        Sort = request.Sort switch
        {
            RecipeSort.LastModified => SearchRecipesSort.LastModified,
            RecipeSort.TotalTime => SearchRecipesSort.TotalTime,
            _ => SearchRecipesSort.Title
        },
        Page = request.Page,
        PageSize = request.PageSize
    };

    public static SearchRecipesResponseDto ToSearchRecipesResponseDto(this RecipeSearchResultDto result, string defaultImageUrl) => new()
    {
        Items = result.Items.Select(x => Fill(new RecipeItemDto(), x, defaultImageUrl)).ToList(),
        TotalCount = result.TotalCount,
        Page = result.Page,
        PageSize = result.PageSize,
        TotalPages = (int)Math.Ceiling(result.TotalCount / (double)result.PageSize)
    };

    public static GetByIdRecipesResponseDto ToGetByIdRecipesResponseDto(this RecipeDto recipe, string defaultImageUrl) =>
        Fill(new GetByIdRecipesResponseDto(), recipe, defaultImageUrl);

    // Felterne følger Mors Opskrifter: tider og portioner er 0 og tekster tomme, når Mambeno ikke har angivet dem.
    // imageUrl er aldrig null: uden et billede hos Mambeno er det linket til standardbilledet (defaultImageUrl).
    private static T Fill<T>(T target, RecipeDto recipe, string defaultImageUrl) where T : RecipeItemDto
    {
        var prep = recipe.KitchenTimeMinutes ?? 0;
        var cook = recipe.WaitingTimeMinutes ?? 0;

        target.Id = recipe.Id;
        target.Title = recipe.Title;
        target.CategoryId = recipe.PrimaryCategory?.Id;
        target.Category = recipe.PrimaryCategory?.Name ?? string.Empty;
        target.CategoryIcon = recipe.PrimaryCategory?.Icon ?? CategoriesMapper.DefaultIcon;
        target.PrepTimeMinutes = prep;
        target.CookTimeMinutes = cook;
        target.TotalTimeMinutes = prep + cook;
        target.Servings = recipe.Servings ?? 0;
        target.Difficulty = null;
        target.Author = Author;
        target.Notes = recipe.Notes ?? string.Empty;
        target.LastModified = recipe.SourceModifiedAt;
        target.ImageUrl = recipe.ImageUrl ?? defaultImageUrl;
        target.Ingredients = recipe.Ingredients.Select(ToIngredientDto).ToList();
        target.Steps = recipe.Steps;
        target.Description = recipe.Description ?? string.Empty;
        target.Categories = recipe.Categories.Select(ToRecipeCategoryDto).ToList();
        target.SourceUrl = recipe.SourceUrl;
        target.OriginalServings = recipe.OriginalServings ?? 0;
        target.ServingsDescription = recipe.ServingsDescription ?? string.Empty;
        return target;
    }

    private static IngredientDto ToIngredientDto(RecipeIngredientDto ingredient) => new()
    {
        Amount = ingredient.Amount,
        Quantity = ingredient.Quantity,
        Unit = ingredient.Unit,
        Name = ingredient.Name,
        Group = ingredient.GroupName,
        LinkedRecipeId = ingredient.LinkedRecipeId,
        Text = IngredientText.Format(ingredient),
        IngredientId = ingredient.IngredientId,
        IsStaple = ingredient.IsStaple
    };

    private static RecipeCategoryDto ToRecipeCategoryDto(RecipeCategoryRefDto category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Icon = category.Icon ?? CategoriesMapper.DefaultIcon
    };
}
