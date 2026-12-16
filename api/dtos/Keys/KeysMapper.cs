using api.Repositories.ApiKeys.Dtos;

namespace api.Dtos.Keys;

public static class KeysMapper
{
    public static GetAllKeysResponseDto ToGetAllKeysResponseDto(this ApiKeyDto key) => new()
    {
        Id = key.Id,
        Name = key.Name,
        KeyPreview = key.KeyPreview,
        IsActive = key.IsActive,
        ContactName = key.ContactName,
        ContactNote = key.ContactNote,
        ExpiresAt = key.ExpiresAt,
        RolledOverAt = key.RolledOverAt,
        CreatedAt = key.CreatedAt,
        UpdatedAt = key.UpdatedAt
    };

    public static GetByIdKeysResponseDto ToGetByIdKeysResponseDto(this ApiKeyDto key) => new()
    {
        Id = key.Id,
        Name = key.Name,
        KeyPreview = key.KeyPreview,
        IsActive = key.IsActive,
        ContactName = key.ContactName,
        ContactNote = key.ContactNote,
        ExpiresAt = key.ExpiresAt,
        RolledOverAt = key.RolledOverAt,
        CreatedAt = key.CreatedAt,
        UpdatedAt = key.UpdatedAt
    };

    public static UpdateKeysResponseDto ToUpdateKeysResponseDto(this ApiKeyDto key) => new()
    {
        Id = key.Id,
        Name = key.Name,
        KeyPreview = key.KeyPreview,
        IsActive = key.IsActive,
        ContactName = key.ContactName,
        ContactNote = key.ContactNote,
        ExpiresAt = key.ExpiresAt,
        RolledOverAt = key.RolledOverAt,
        CreatedAt = key.CreatedAt,
        UpdatedAt = key.UpdatedAt
    };

    public static CreateKeysResponseDto ToCreateKeysResponseDto(this IssuedApiKeyDto issued) => new()
    {
        Key = issued.RawKey,
        Id = issued.ApiKey.Id,
        Name = issued.ApiKey.Name,
        KeyPreview = issued.ApiKey.KeyPreview,
        IsActive = issued.ApiKey.IsActive,
        ContactName = issued.ApiKey.ContactName,
        ContactNote = issued.ApiKey.ContactNote,
        ExpiresAt = issued.ApiKey.ExpiresAt,
        RolledOverAt = issued.ApiKey.RolledOverAt,
        CreatedAt = issued.ApiKey.CreatedAt,
        UpdatedAt = issued.ApiKey.UpdatedAt
    };

    public static RolloverKeysResponseDto ToRolloverKeysResponseDto(this IssuedApiKeyDto issued) => new()
    {
        Key = issued.RawKey,
        Id = issued.ApiKey.Id,
        Name = issued.ApiKey.Name,
        KeyPreview = issued.ApiKey.KeyPreview,
        IsActive = issued.ApiKey.IsActive,
        ContactName = issued.ApiKey.ContactName,
        ContactNote = issued.ApiKey.ContactNote,
        ExpiresAt = issued.ApiKey.ExpiresAt,
        RolledOverAt = issued.ApiKey.RolledOverAt,
        CreatedAt = issued.ApiKey.CreatedAt,
        UpdatedAt = issued.ApiKey.UpdatedAt
    };

    public static CreateApiKeyDto ToCreateApiKeyDto(this CreateKeysRequestDto request) => new()
    {
        Name = request.Name,
        ContactName = request.ContactName,
        ContactNote = request.ContactNote,
        ExpiresAt = request.ExpiresAt
    };

    public static UpdateApiKeyDto ToUpdateApiKeyDto(this UpdateKeysRequestDto request) => new()
    {
        Name = request.Name,
        IsActive = request.IsActive,
        ContactName = request.ContactName,
        ContactNote = request.ContactNote,
        ExpiresAt = request.ExpiresAt
    };
}
