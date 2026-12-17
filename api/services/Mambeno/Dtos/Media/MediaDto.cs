using System.Text.Json.Serialization;

namespace api.Services.Mambeno.Dtos.Media;

/// <summary>Ét billede fra /wp-json/wp/v2/media (kun id og linket til billedfilen).</summary>
public sealed class MediaDto
{
    public int Id { get; set; }

    [JsonConverter(typeof(FlexibleStringJsonConverter))]
    public string SourceUrl { get; set; } = string.Empty;
}
