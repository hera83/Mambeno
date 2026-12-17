using api.Infrastructure.Images;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

/// <summary>
/// Standardbilledet, som imageUrl peger på, når Mambeno ikke har et billede. Anonymt, fordi et billedtag
/// (&lt;img src&gt;) ikke kan sende x-api-key, og billedet ikke indeholder data.
/// </summary>
[ApiController]
[Route("api/[controller]/[action]")]
[Tags("Images")]
[AllowAnonymous]
public class ImagesController : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get the default image.")]
    [EndpointDescription("The picture imageUrl points to when Mambeno has no picture of a recipe or a category. A PNG (1200×800) with the Danish text \"Billede ikke fundet\" (picture not found). No key needed, so it can be used directly in an <img> tag. Cached for a day.")]
    [ResponseCache(Duration = 86400, Location = ResponseCacheLocation.Any)]
    // Stream giver skemaet string/binary i OpenAPI. FileContentResult ville blive beskrevet som et JSON-objekt.
    [ProducesResponseType<Stream>(StatusCodes.Status200OK, DefaultImage.ContentType)]
    public IActionResult GetDefault() => File(DefaultImage.Content, DefaultImage.ContentType);
}
