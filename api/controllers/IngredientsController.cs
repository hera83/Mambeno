using api.Dtos.Ingredients;
using api.Infrastructure.Authentication;
using api.Managers.Ingredients.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

/// <summary>Ingredienserne på tværs af opskrifterne, og om de er basisvarer. Rettelser kræver master-nøglen, fordi de ændrer svaret for alle klienter.</summary>
[ApiController]
[Route("api/[controller]/[action]")]
public class IngredientsController(IIngredientManager ingredientManager) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List the ingredients used in the recipes, the most used first.")]
    [EndpointDescription("Shows whether each ingredient is a pantry staple (isStaple) and whether that is a manual correction (isManual) or decided by the built-in rules. All filters are optional and combined (AND).")]
    [ProducesResponseType<SearchIngredientsResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<SearchIngredientsResponseDto>> Search(
        [FromQuery] SearchIngredientsRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await ingredientManager.SearchAsync(request.ToSearchIngredientsDto(), cancellationToken);
        return Ok(result.ToSearchIngredientsResponseDto());
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Get a single ingredient with its classification.")]
    [EndpointDescription("The id is Mambeno's ingredient id, the same as ingredientId on the ingredients of a recipe.")]
    [ProducesResponseType<GetByIdIngredientsResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<GetByIdIngredientsResponseDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var ingredient = await ingredientManager.GetByIdAsync(id, cancellationToken);
        return ingredient is null ? NotFound() : Ok(ingredient.ToGetByIdIngredientsResponseDto());
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AuthorizationPolicies.MasterKeyOnly)]
    [EndpointSummary("Correct whether an ingredient is a pantry staple.")]
    [EndpointDescription("isStaple true = pantry staple, false = grocery to buy, null = remove the correction so the built-in rules decide again. Applies immediately to the ingredient in every recipe, in the API and in MCP.")]
    [ProducesResponseType<UpdateIngredientsResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<UpdateIngredientsResponseDto>> Update(
        int id,
        UpdateIngredientsRequestDto request,
        CancellationToken cancellationToken)
    {
        var ingredient = await ingredientManager.UpdateAsync(id, request.IsStaple, cancellationToken);
        return ingredient is null ? NotFound() : Ok(ingredient.ToUpdateIngredientsResponseDto());
    }
}
