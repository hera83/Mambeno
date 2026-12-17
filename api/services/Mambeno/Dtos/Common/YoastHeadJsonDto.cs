using System.Text.Json.Serialization;

namespace api.Services.Mambeno.Dtos.Common;

/// <summary>
/// Yoast SEO's data om en side (feltet yoast_head_json) på både opskrifter og kategorier. Kun og_image bruges:
/// linket til det billede, Mambeno selv viser, når siden deles. Selve billedet hentes aldrig.
/// </summary>
public sealed class YoastHeadJsonDto
{
    [JsonConverter(typeof(LenientListJsonConverter<OgImageDto>))]
    public List<OgImageDto>? OgImage { get; set; }
}
