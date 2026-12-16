using api.Dtos.Categories;
using api.Repositories.Categories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

/// <summary>Kategorierne spejlet fra Mambeno. Stier og svar har samme form som Mors Opskrifter-API'et.</summary>
[ApiController]
[Route("api/v1/categories")]
[Tags("Categories")]
public class CategoriesController(ICategoryRepository categoryRepository) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get all categories with their recipe count.")]
    public async Task<ActionResult<List<GetAllCategoriesResponseDto>>> GetAll(CancellationToken cancellationToken)
    {
        var categories = await categoryRepository.GetAllAsync(cancellationToken);
        return Ok(categories.Select(x => x.ToGetAllCategoriesResponseDto()).ToList());
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Get a single category.")]
    [ProducesResponseType<GetByIdCategoriesResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<GetByIdCategoriesResponseDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var category = await categoryRepository.GetByIdAsync(id, cancellationToken);
        return category is null ? NotFound() : Ok(category.ToGetByIdCategoriesResponseDto());
    }
}
