using api.Dtos.Recipes;
using api.Infrastructure.Images;
using api.Managers.Recipes.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

/// <summary>Opskrifterne spejlet fra Mambeno. Stier, filtre og svar har samme form som Mors Opskrifter-API'et, plus omregning til et antal portioner.</summary>
[ApiController]
[Route("api/v1/recipes")]
[Tags("Recipes")]
public class RecipesController(IRecipeManager recipeManager, DefaultImageUrlProvider defaultImageUrlProvider) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Search and filter recipes.")]
    [EndpointDescription("All filters are combined (AND). Text search is case-insensitive for a-z. Use servings to scale the ingredient amounts of the recipes on the page.")]
    [ProducesResponseType<SearchRecipesResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<SearchRecipesResponseDto>> Search(
        [FromQuery] SearchRecipesRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await recipeManager.SearchAsync(request.ToSearchRecipesDto(), request.Servings, cancellationToken);
        return Ok(result.ToSearchRecipesResponseDto(defaultImageUrlProvider.GetUrl()));
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Get a single recipe.")]
    [EndpointDescription("Use servings to scale the ingredient amounts to another number of servings (people), e.g. ?servings=5. Without it, the recipe is returned as at Mambeno (usually 4 servings = 2 adults and 2 children).")]
    [ProducesResponseType<GetByIdRecipesResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<GetByIdRecipesResponseDto>> GetById(
        int id,
        [FromQuery] GetByIdRecipesRequestDto request,
        CancellationToken cancellationToken)
    {
        var recipe = await recipeManager.GetByIdAsync(id, request.Servings, cancellationToken);
        return recipe is null ? NotFound() : Ok(recipe.ToGetByIdRecipesResponseDto(defaultImageUrlProvider.GetUrl()));
    }
}
