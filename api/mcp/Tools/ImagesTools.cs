using System.ComponentModel;
using api.Infrastructure.Images;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace api.Mcp.Tools;

[McpServerToolType]
public class ImagesTools(DefaultImageUrlProvider defaultImageUrlProvider)
{
    // Filen returneres som resource-blok i stedet for som HTTP-fil (mcp.md regel 1), med URL'en som tekst foran.
    [McpServerTool(Name = "images_get_default", Title = "Get the default image",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("""
        Returns the default image: the picture imageUrl points to when Mambeno has no picture of a recipe or a category.
        A PNG (1200×800) with the Danish text "Billede ikke fundet" (picture not found). The first block is the URL imageUrl has when there is no picture, the second the PNG itself.
        You rarely need it: imageUrl on recipes and categories already points to it. Use it to recognise the default image (imageUrl equals this URL), so you don't show it as a picture of the dish.
        Access: All keys (the master key and issued keys).
        Errors: none expected.
        API: GET /api/Images/GetDefault
        """)]
    public CallToolResult GetDefault() => new()
    {
        Content =
        [
            // Linket i imageUrl (Images:DefaultImageUrl, hvis den er sat) og appens eget billede med sin egen adresse.
            new TextContentBlock { Text = defaultImageUrlProvider.GetUrl() },
            new EmbeddedResourceBlock
            {
                Resource = BlobResourceContents.FromBytes(DefaultImage.Content, defaultImageUrlProvider.GetBuiltInUrl(), DefaultImage.ContentType)
            }
        ]
    };
}
