using System.ComponentModel;

namespace api.Dtos.Health;

[Description("The API status and how fresh the recipe data is.")]
public class GetHealthResponseDto
{
    [Description("\"Healthy\", or \"Unhealthy\" if the recipe data has never been synced or is older than RecipeSync:MaxDataAgeDays.")]
    public string Status { get; set; } = string.Empty;

    [Description("The server's current time (UTC).")]
    public DateTime TimestampUtc { get; set; }

    [Description("When the recipe data was last successfully synced from Mambeno (UTC), or null if it never has been.")]
    public DateTime? DataLastUpdatedUtc { get; set; }

    [Description("Why the status is \"Unhealthy\"; null when healthy.")]
    public string? Message { get; set; }
}
