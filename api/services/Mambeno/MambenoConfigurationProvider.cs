using api.Services.Mambeno.Interfaces;

namespace api.Services.Mambeno;

public class MambenoConfigurationProvider(IConfiguration configuration) : IMambenoConfigurationProvider
{
    public Task<MambenoSettings> GetActiveConfigurationAsync(CancellationToken cancellationToken = default)
    {
        var defaults = new MambenoSettings();
        var settings = new MambenoSettings
        {
            BaseUrl = NonEmpty(configuration["Mambeno:BaseUrl"]) ?? defaults.BaseUrl,
            UserAgent = NonEmpty(configuration["Mambeno:UserAgent"]) ?? defaults.UserAgent,
            RequestTimeoutSeconds = PositiveInt("Mambeno:RequestTimeoutSeconds") ?? defaults.RequestTimeoutSeconds,
            DelayBetweenRequestsMilliseconds = PositiveInt("Mambeno:DelayBetweenRequestsMilliseconds") ?? defaults.DelayBetweenRequestsMilliseconds,
            PageSize = Math.Min(PositiveInt("Mambeno:PageSize") ?? defaults.PageSize, 100),
            MaxRetries = int.TryParse(configuration["Mambeno:MaxRetries"], out var retries) && retries >= 0 ? retries : defaults.MaxRetries,
            RetryBaseDelaySeconds = PositiveInt("Mambeno:RetryBaseDelaySeconds") ?? defaults.RetryBaseDelaySeconds,
        };

        return Task.FromResult(settings);
    }

    private int? PositiveInt(string key)
        => int.TryParse(configuration[key], out var value) && value > 0 ? value : null;

    private static string? NonEmpty(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value;
}
