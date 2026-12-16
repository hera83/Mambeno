using api.Dtos.Categories;
using api.Repositories.Recipes.Dtos;
using RepositoryRecipeDto = api.Repositories.Recipes.Dtos.RecipeDto;

namespace api.Dtos.Recipes;

public static class RecipesMapper
{
    /// <summary>Mambeno har ingen forfatter pr. opskrift.</summary>
    public const string Author = "Mambeno";

    public static SearchRecipesDto ToSearchRecipesDto(this RecipeSearchRequestDto request) => new()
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

    public static RecipeSearchResponseDto ToRecipeSearchResponseDto(this RecipeSearchResultDto result) => new()
    {
        Items = result.Items.Select(x => x.ToRecipeDto()).ToList(),
        TotalCount = result.TotalCount,
        Page = result.Page,
        PageSize = result.PageSize,
        TotalPages = (int)Math.Ceiling(result.TotalCount / (double)result.PageSize)
    };

    // Felterne følger Mors Opskrifter: tider og portioner er 0 og tekster tomme, når Mambeno ikke har angivet dem.
    public static RecipeDto ToRecipeDto(this RepositoryRecipeDto recipe)
    {
        var prep = recipe.KitchenTimeMinutes ?? 0;
        var cook = recipe.WaitingTimeMinutes ?? 0;

        return new RecipeDto
        {
            Id = recipe.Id,
            Title = recipe.Title,
            CategoryId = recipe.PrimaryCategory?.Id,
            Category = recipe.PrimaryCategory?.Name ?? string.Empty,
            CategoryIcon = recipe.PrimaryCategory?.Icon ?? CategoriesMapper.DefaultIcon,
            PrepTimeMinutes = prep,
            CookTimeMinutes = cook,
            TotalTimeMinutes = prep + cook,
            Servings = recipe.Servings ?? 0,
            Difficulty = null,
            Author = Author,
            Notes = recipe.Notes ?? string.Empty,
            LastModified = recipe.SourceModifiedAt,
            ImageUrl = null,
            Ingredients = recipe.Ingredients.Select(ToIngredientDto).ToList(),
            Steps = recipe.Steps,
            Description = recipe.Description ?? string.Empty,
            Categories = recipe.Categories.Select(ToRecipeCategoryDto).ToList(),
            SourceUrl = recipe.SourceUrl
        };
    }

    private static IngredientDto ToIngredientDto(RecipeIngredientDto ingredient) => new()
    {
        Amount = ingredient.Amount,
        Quantity = ingredient.Quantity,
        Unit = ingredient.Unit,
        Name = ingredient.Name,
        Group = ingredient.GroupName,
        LinkedRecipeId = ingredient.LinkedRecipeId
    };

    private static RecipeCategoryDto ToRecipeCategoryDto(RecipeCategoryRefDto category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Icon = category.Icon ?? CategoriesMapper.DefaultIcon
    };
}
