using Microsoft.AspNetCore.Http.Extensions;

namespace api.Infrastructure.Images;

/// <summary>
/// Giver den absolutte URL til standardbilledet, som API og MCP sætter i imageUrl, når Mambeno ikke har et billede:
/// Images:DefaultImageUrl, når den er sat (fx bag en reverse proxy med https eller for at bruge et andet billede),
/// ellers requestens scheme, host og path base + <see cref="DefaultImage.Path"/>.
/// </summary>
public class DefaultImageUrlProvider(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
{
    /// <summary>Linket, som imageUrl får, når Mambeno ikke har et billede.</summary>
    public string GetUrl()
    {
        var configured = configuration["Images:DefaultImageUrl"];
        return string.IsNullOrWhiteSpace(configured) ? GetBuiltInUrl() : configured.Trim();
    }

    /// <summary>Den absolutte URL til appens eget standardbillede (ImagesController.GetDefault), uanset Images:DefaultImageUrl.</summary>
    public string GetBuiltInUrl()
    {
        var request = httpContextAccessor.HttpContext?.Request;
        return request is null
            ? DefaultImage.Path
            : UriHelper.BuildAbsolute(request.Scheme, request.Host, request.PathBase, DefaultImage.Path);
    }
}
