using System.ComponentModel;
using api.Dtos.Recipes;
using api.Infrastructure.Mcp;
using api.Repositories.Recipes.Interfaces;
using ModelContextProtocol.Server;

namespace api.Mcp.Tools;

[McpServerToolType]
public class RecipesTools(IRecipeRepository recipeRepository)
{
    [McpServerTool(Name = "recipes_search", Title = "Search recipes",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("""
        Searches and filters the recipes from Mambeno and returns one page with the full recipes (ingredients and steps included).
        The recipes are in Danish, so search with Danish words (for example "lasagne", "kylling", "kartofler"). All filters are combined (AND). Get more with page.
        Use categories_get_all to find a categoryId. Invalid page numbers are corrected instead of failing.
        Access: All keys (the master key and issued keys).
        Errors: 400 on invalid input.
        API: GET /api/v1/recipes
        """)]
    public async Task<SearchRecipesResponseDto> Search(
        [Description("Filters, sorting and paging. All fields are optional.")] SearchRecipesRequestDto request,
        CancellationToken cancellationToken)
    {
        McpValidation.Validate(request);
        var result = await recipeRepository.SearchAsync(request.ToSearchRecipesDto(), cancellationToken);
        return result.ToSearchRecipesResponseDto();
    }

    [McpServerTool(Name = "recipes_get_by_id", Title = "Get one recipe",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("""
        Returns one recipe with ingredients, steps, categories and a link to the original recipe on mambeno.dk.
        Find the id with recipes_search, or from linkedRecipeId on an ingredient that is itself a recipe.
        Access: All keys (the master key and issued keys).
        Errors: 404 if the id doesn't exist.
        API: GET /api/v1/recipes/{id}
        """)]
    public async Task<GetByIdRecipesResponseDto> GetById(
        [Description("The recipe's id (integer) from recipes_search.")] int id,
        CancellationToken cancellationToken)
    {
        var recipe = await recipeRepository.GetByIdAsync(id, cancellationToken)
            ?? throw McpErrors.NotFound($"Recipe {id} doesn't exist. Find valid ids with recipes_search.");
        return recipe.ToGetByIdRecipesResponseDto();
    }
}
