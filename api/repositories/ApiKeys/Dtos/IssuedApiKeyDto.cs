namespace api.Repositories.ApiKeys.Dtos;

/// <summary>En nøgle med sin rå værdi. Returneres kun af CreateAsync og RolloverAsync, for den rå værdi gemmes aldrig.</summary>
public class IssuedApiKeyDto
{
    public ApiKeyDto ApiKey { get; set; } = new();
    public string RawKey { get; set; } = string.Empty;
}
