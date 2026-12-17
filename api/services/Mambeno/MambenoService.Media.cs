using api.Services.Mambeno.Dtos.Media;

namespace api.Services.Mambeno;

public partial class MambenoService
{
    public async Task<Dictionary<int, string>> GetMediaUrlsAsync(IReadOnlyCollection<int> mediaIds, CancellationToken cancellationToken = default)
    {
        var (client, settings) = await CreateClientAsync(cancellationToken);
        using var _ = client;

        var urls = new Dictionary<int, string>();
        foreach (var chunk in mediaIds.Where(x => x > 0).Distinct().Chunk(settings.PageSize))
        {
            var endpoint = $"wp-json/wp/v2/media?include={string.Join(',', chunk)}&per_page={chunk.Length}&_fields=id,source_url";
            foreach (var media in await GetJsonAsync<List<MediaDto>>(client, settings, endpoint, cancellationToken))
            {
                if (!string.IsNullOrWhiteSpace(media.SourceUrl))
                {
                    urls[media.Id] = media.SourceUrl.Trim();
                }
            }
        }

        return urls;
    }
}
