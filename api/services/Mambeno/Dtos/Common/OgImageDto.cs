using System.Text.Json.Serialization;

namespace api.Services.Mambeno.Dtos.Common;

/// <summary>Ét billede i Yoasts og_image. Bredde og højde ignoreres (på kategorier er de tomme tekster).</summary>
public sealed class OgImageDto
{
    [JsonConverter(typeof(FlexibleStringJsonConverter))]
    public string Url { get; set; } = string.Empty;
}
