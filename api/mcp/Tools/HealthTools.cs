using System.ComponentModel;
using api.Dtos.Health;
using api.Managers.RecipeSync;
using api.Repositories.RecipeSyncRuns.Interfaces;
using ModelContextProtocol.Server;

namespace api.Mcp.Tools;

[McpServerToolType]
public class HealthTools(IRecipeSyncRunRepository recipeSyncRunRepository, IConfiguration configuration)
{
    // Ingen [AllowAnonymous]: /mcp kræver altid en nøgle (mcp.md regel 25).
    // API'et svarer 503 ved "Unhealthy". Her er status data i svaret, for en tool-fejl ville skjule det.
    [McpServerTool(Name = "health_get", Title = "Check the server status",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("""
        Returns the server status, the server's current time (UTC) and when the recipe data was last synced from Mambeno.
        Use it to check that the server responds, or whether the recipe data is up to date. status is "Unhealthy" (with a message) if the data has never been synced or is too old.
        Access: All keys (the master key and issued keys).
        Errors: none expected. An "Unhealthy" status is returned as data, not as an error (the API answers 503 in that case).
        API: GET /api/Health/Get
        """)]
    public async Task<GetHealthResponseDto> Get(CancellationToken cancellationToken)
    {
        var lastSuccessfulRun = await recipeSyncRunRepository.GetLastSuccessfulAsync(cancellationToken);
        return HealthMapper.ToGetHealthResponseDto(
            lastSuccessfulRun, DateTime.UtcNow, RecipeSyncSettings.Load(configuration).MaxDataAgeDays);
    }
}
