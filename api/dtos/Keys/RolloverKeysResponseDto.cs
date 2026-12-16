using System.ComponentModel;

namespace api.Dtos.Keys;

[Description("The API key with its new raw value, which is shown only this once. The old value no longer works.")]
public class RolloverKeysResponseDto
{
    [Description("The raw API key. It is shown only in this response: store it now and give it to the client, who sends it in the x-api-key header.")]
    public string Key { get; set; } = string.Empty;

    [Description("The key's id (GUID). Use it with GetById, Update, Delete and Rollover.")]
    public Guid Id { get; set; }

    [Description("Name that identifies the key, e.g. the client that uses it.")]
    public string Name { get; set; } = string.Empty;

    [Description("The first 12 characters of the key followed by '…'. The full key is never shown again.")]
    public string KeyPreview { get; set; } = string.Empty;

    [Description("False when the key is disabled. A disabled key is rejected with 401.")]
    public bool IsActive { get; set; }

    [Description("Optional contact person for the key.")]
    public string? ContactName { get; set; }

    [Description("Optional note, e.g. what the key is used for.")]
    public string? ContactNote { get; set; }

    [Description("Optional expiry time (UTC). After it, the key is rejected. Null means it never expires.")]
    public DateTime? ExpiresAt { get; set; }

    [Description("When the key last got a new value via Rollover (UTC), or null.")]
    public DateTime? RolledOverAt { get; set; }

    [Description("When the key was created (UTC).")]
    public DateTime CreatedAt { get; set; }

    [Description("When the key was last changed (UTC).")]
    public DateTime UpdatedAt { get; set; }
}
