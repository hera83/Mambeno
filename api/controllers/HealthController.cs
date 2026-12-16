using api.Dtos.Health;
using api.Managers.RecipeSync;
using api.Repositories.RecipeSyncRuns.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("[controller]")]
[AllowAnonymous]
public class HealthController(IRecipeSyncRunRepository recipeSyncRunRepository, IConfiguration configuration) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get the API status, including when the recipe data was last synced from Mambeno.")]
    [EndpointDescription("Returns 503 with status \"Unhealthy\" if the recipe data has never been synced or the last successful sync is older than RecipeSync:MaxDataAgeDays (default 7 days).")]
    [ProducesResponseType<HealthResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<HealthResponseDto>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<HealthResponseDto>> Get(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var maxDataAgeDays = RecipeSyncSettings.Load(configuration).MaxDataAgeDays;

        var lastSuccessfulSync = await recipeSyncRunRepository.GetLastSuccessfulAsync(cancellationToken);
        DateTime? dataLastUpdatedUtc = lastSuccessfulSync is null
            ? null
            : DateTime.SpecifyKind(lastSuccessfulSync.FinishedAt ?? lastSuccessfulSync.StartedAt, DateTimeKind.Utc);

        var message = dataLastUpdatedUtc switch
        {
            null => "The recipe data has never been synced from Mambeno.",
            { } updated when now - updated > TimeSpan.FromDays(maxDataAgeDays) =>
                $"The recipe data is older than {maxDataAgeDays} days (last synced {updated:u}).",
            _ => null
        };

        var response = HealthMapper.ToHealthResponseDto(now, dataLastUpdatedUtc, message);

        return message is null ? Ok(response) : StatusCode(StatusCodes.Status503ServiceUnavailable, response);
    }
}
