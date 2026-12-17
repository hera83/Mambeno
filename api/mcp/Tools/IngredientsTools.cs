using System.ComponentModel;
using api.Dtos.Ingredients;
using api.Infrastructure.Authentication;
using api.Infrastructure.Mcp;
using api.Managers.Ingredients.Interfaces;
using Microsoft.AspNetCore.Authorization;
using ModelContextProtocol.Server;

namespace api.Mcp.Tools;

[McpServerToolType]
public class IngredientsTools(IIngredientManager ingredientManager)
{
    [McpServerTool(Name = "ingredients_search", Title = "List ingredients",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("""
        Lists the ingredients used in the recipes, the most used first, with whether each is a pantry staple (isStaple) and whether that is a manual correction (isManual) or decided by the built-in rules.
        The names are in Danish, so search with Danish words (e.g. "smør", "mel"). Filter with isStaple and isManual. Get more with page.
        Use it to find an ingredient's id before ingredients_get_by_id or ingredients_update, or to review the classification.
        Access: All keys (the master key and issued keys).
        Errors: 400 on invalid input (page below 1 or pageSize outside 1-500).
        API: GET /api/Ingredients/Search
        """)]
    public async Task<SearchIngredientsResponseDto> Search(
        [Description("Filters and paging. All fields are optional.")] SearchIngredientsRequestDto request,
        CancellationToken cancellationToken)
    {
        McpValidation.Validate(request);
        var result = await ingredientManager.SearchAsync(request.ToSearchIngredientsDto(), cancellationToken);
        return result.ToSearchIngredientsResponseDto();
    }

    [McpServerTool(Name = "ingredients_get_by_id", Title = "Get one ingredient",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("""
        Returns one ingredient with its classification as a pantry staple or a grocery to buy, and the number of recipes that use it.
        The id is the ingredientId on a recipe's ingredient, or the id from ingredients_search.
        Access: All keys (the master key and issued keys).
        Errors: 404 if no recipe uses the ingredient.
        API: GET /api/Ingredients/GetById/{id}
        """)]
    public async Task<GetByIdIngredientsResponseDto> GetById(
        [Description("Mambeno's ingredient id (integer): ingredientId on a recipe's ingredient, or id from ingredients_search.")] int id,
        CancellationToken cancellationToken)
    {
        var ingredient = await ingredientManager.GetByIdAsync(id, cancellationToken)
            ?? throw McpErrors.NotFound($"Ingredient {id} isn't used in any recipe. Find valid ids with ingredients_search.");
        return ingredient.ToGetByIdIngredientsResponseDto();
    }

    [Authorize(Policy = AuthorizationPolicies.MasterKeyOnly)]
    [McpServerTool(Name = "ingredients_update", Title = "Correct an ingredient's classification",
        ReadOnly = false, Destructive = true, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("""
        Corrects whether an ingredient is a pantry staple and returns the ingredient. isStaple true = pantry staple, false = grocery to buy, null = remove the correction so the built-in rules decide again.
        Applies immediately to the ingredient in every recipe, for all clients of the API and MCP. Confirm with the user before the call.
        Find the id with ingredients_search, or use ingredientId from a recipe.
        Access: Master key only.
        Errors: 404 if no recipe uses the ingredient.
        API: PUT /api/Ingredients/Update/{id}
        """)]
    public async Task<UpdateIngredientsResponseDto> Update(
        [Description("Mambeno's ingredient id (integer) from ingredients_search or ingredientId on a recipe's ingredient.")] int id,
        [Description("The classification, e.g. { \"isStaple\": true }. { \"isStaple\": null } goes back to the rules.")] UpdateIngredientsRequestDto request,
        CancellationToken cancellationToken)
    {
        McpValidation.Validate(request);
        var ingredient = await ingredientManager.UpdateAsync(id, request.IsStaple, cancellationToken)
            ?? throw McpErrors.NotFound($"Ingredient {id} isn't used in any recipe. Find valid ids with ingredients_search.");
        return ingredient.ToUpdateIngredientsResponseDto();
    }
}
