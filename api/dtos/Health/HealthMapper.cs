using api.Repositories.RecipeSyncRuns.Dtos;

namespace api.Dtos.Health;

public static class HealthMapper
{
    public const string Healthy = "Healthy";
    public const string Unhealthy = "Unhealthy";

    /// <summary>
    /// Status ud fra seneste vellykkede opskrifts-sync: "Unhealthy" med en forklaring, hvis data aldrig er
    /// synkroniseret eller er ældre end <paramref name="maxDataAgeDays"/> dage.
    /// </summary>
    public static GetHealthResponseDto ToGetHealthResponseDto(RecipeSyncRunDto? lastSuccessfulRun, DateTime nowUtc, int maxDataAgeDays)
    {
        DateTime? dataLastUpdatedUtc = lastSuccessfulRun is null
            ? null
            : DateTime.SpecifyKind(lastSuccessfulRun.FinishedAt ?? lastSuccessfulRun.StartedAt, DateTimeKind.Utc);

        var message = dataLastUpdatedUtc switch
        {
            null => "The recipe data has never been synced from Mambeno.",
            { } updated when nowUtc - updated > TimeSpan.FromDays(maxDataAgeDays) =>
                $"The recipe data is older than {maxDataAgeDays} days (last synced {updated:u}).",
            _ => null
        };

        return new GetHealthResponseDto
        {
            Status = message is null ? Healthy : Unhealthy,
            TimestampUtc = nowUtc,
            DataLastUpdatedUtc = dataLastUpdatedUtc,
            Message = message
        };
    }
}
