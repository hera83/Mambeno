using api.Dtos.Health;
using api.Managers.RecipeSync;
using api.Repositories.RecipeSyncRuns.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
[AllowAnonymous]
public class HealthController(IRecipeSyncRunRepository recipeSyncRunRepository, IConfiguration configuration) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get the API status, including when the recipe data was last synced from Mambeno.")]
    [EndpointDescription("Returns 503 with status \"Unhealthy\" if the recipe data has never been synced or the last successful sync is older than RecipeSync:MaxDataAgeDays (default 7 days).")]
    [ProducesResponseType<GetHealthResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<GetHealthResponseDto>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<GetHealthResponseDto>> Get(CancellationToken cancellationToken)
    {
        var lastSuccessfulRun = await recipeSyncRunRepository.GetLastSuccessfulAsync(cancellationToken);
        var response = HealthMapper.ToGetHealthResponseDto(
            lastSuccessfulRun, DateTime.UtcNow, RecipeSyncSettings.Load(configuration).MaxDataAgeDays);

        return response.Status == HealthMapper.Healthy
            ? Ok(response)
            : StatusCode(StatusCodes.Status503ServiceUnavailable, response);
    }
}
