namespace api.Services.Mambeno;

public class MambenoHttpClientFactory(IHttpClientFactory httpClientFactory)
{
    public HttpClient Create(string baseUrl, string userAgent, int requestTimeoutSeconds)
    {
        var client = httpClientFactory.CreateClient("Mambeno");
        client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/", UriKind.Absolute);
        client.Timeout = TimeSpan.FromSeconds(requestTimeoutSeconds > 0 ? requestTimeoutSeconds : 60);

        client.DefaultRequestHeaders.UserAgent.Clear();
        client.DefaultRequestHeaders.UserAgent.ParseAdd(userAgent);

        return client;
    }
}
