using api.Repositories.ApiKeys.Dtos;

namespace api.Dtos.Keys;

public static class KeysMapper
{
    public static ApiKeyResponseDto ToApiKeyResponseDto(this ApiKeyDto key) => new()
    {
        Id = key.Id,
        Name = key.Name,
        KeyPreview = key.KeyPreview,
        IsActive = key.IsActive,
        ContactName = key.ContactName,
        ContactNote = key.ContactNote,
        ExpiresAt = key.ExpiresAt,
        CreatedAt = key.CreatedAt,
        RolledOverAt = key.RolledOverAt
    };

    public static ApiKeyCreatedResponseDto ToApiKeyCreatedResponseDto(this IssuedApiKeyDto issued) => new()
    {
        Id = issued.ApiKey.Id,
        Name = issued.ApiKey.Name,
        KeyPreview = issued.ApiKey.KeyPreview,
        IsActive = issued.ApiKey.IsActive,
        ContactName = issued.ApiKey.ContactName,
        ContactNote = issued.ApiKey.ContactNote,
        ExpiresAt = issued.ApiKey.ExpiresAt,
        CreatedAt = issued.ApiKey.CreatedAt,
        RolledOverAt = issued.ApiKey.RolledOverAt,
        Key = issued.RawKey
    };

    public static CreateApiKeyDto ToCreateApiKeyDto(this CreateApiKeyRequestDto request) => new()
    {
        Name = request.Name,
        ContactName = request.ContactName,
        ContactNote = request.ContactNote,
        ExpiresAt = request.ExpiresAt
    };

    public static UpdateApiKeyDto ToUpdateApiKeyDto(this UpdateApiKeyRequestDto request) => new()
    {
        Name = request.Name,
        IsActive = request.IsActive,
        ContactName = request.ContactName,
        ContactNote = request.ContactNote,
        ExpiresAt = request.ExpiresAt
    };
}
