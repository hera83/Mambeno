namespace api.Dtos.Health;

public static class HealthMapper
{
    public static HealthResponseDto ToHealthResponseDto(DateTime timestampUtc, DateTime? dataLastUpdatedUtc, string? message) => new()
    {
        Status = message is null ? "Healthy" : "Unhealthy",
        TimestampUtc = timestampUtc,
        DataLastUpdatedUtc = dataLastUpdatedUtc,
        Message = message
    };
}
