using System.ComponentModel;
using api.Dtos.Recipes;
using api.Infrastructure.Images;
using api.Infrastructure.Mcp;
using api.Managers.Recipes.Interfaces;
using ModelContextProtocol.Server;

namespace api.Mcp.Tools;

[McpServerToolType]
public class RecipesTools(IRecipeManager recipeManager, DefaultImageUrlProvider defaultImageUrlProvider)
{
    [McpServerTool(Name = "recipes_search", Title = "Search recipes",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("""
        Searches and filters the recipes from Mambeno and returns one page with the full recipes (ingredients and steps included).
        The recipes are in Danish, so search with Danish words (for example "lasagne", "kylling", "kartofler"). All filters are combined (AND). Get more with page.
        Use categories_get_all to find a categoryId. Invalid page numbers are corrected instead of failing. Set servings to get every recipe on the page scaled to that number of people.
        Access: All keys (the master key and issued keys).
        Errors: 400 on invalid input.
        API: GET /api/v1/recipes
        """)]
    public async Task<SearchRecipesResponseDto> Search(
        [Description("Filters, sorting, paging and servings. All fields are optional.")] SearchRecipesRequestDto request,
        CancellationToken cancellationToken)
    {
        McpValidation.Validate(request);
        var result = await recipeManager.SearchAsync(request.ToSearchRecipesDto(), request.Servings, cancellationToken);
        return result.ToSearchRecipesResponseDto(defaultImageUrlProvider.GetUrl());
    }

    [McpServerTool(Name = "recipes_get_by_id", Title = "Get one recipe",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("""
        Returns one recipe with ingredients, steps, categories and a link to the original recipe on mambeno.dk.
        Find the id with recipes_search, or from linkedRecipeId on an ingredient that is itself a recipe.
        Each ingredient has text, the whole line ready to show in Danish (e.g. "2½ dl mælk"); present the ingredients with it, under their group. isStaple tells whether it's a pantry staple normally already in a kitchen (salt, spices, oil, flour …) or a grocery to buy.
        To get the recipe for another number of people, pass request with servings, e.g. { "id": 28, "request": { "servings": 5 } }. The server scales and rounds the ingredient amounts (eggs, buns, garlic cloves and slices to whole pieces); servings in the answer is the number they are for, and originalServings is the recipe's own.
        Access: All keys (the master key and issued keys).
        Errors: 400 if servings is outside 1-100. 404 if the id doesn't exist.
        API: GET /api/v1/recipes/{id}
        """)]
    public async Task<GetByIdRecipesResponseDto> GetById(
        [Description("The recipe's id (integer) from recipes_search.")] int id,
        [Description("Optional. Scale the recipe with servings (1-100), e.g. { \"servings\": 5 }. Leave out to get the server's default (usually the recipe's own servings).")] GetByIdRecipesRequestDto? request = null,
        CancellationToken cancellationToken = default)
    {
        if (request is not null)
        {
            McpValidation.Validate(request);
        }

        var recipe = await recipeManager.GetByIdAsync(id, request?.Servings, cancellationToken)
            ?? throw McpErrors.NotFound($"Recipe {id} doesn't exist. Find valid ids with recipes_search.");
        return recipe.ToGetByIdRecipesResponseDto(defaultImageUrlProvider.GetUrl());
    }
}
