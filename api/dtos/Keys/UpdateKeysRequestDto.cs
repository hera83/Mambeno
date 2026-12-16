using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace api.Dtos.Keys;

[Description("All fields of the API key. Fields left out are cleared, so send the current values for the fields you don't change.")]
public class UpdateKeysRequestDto
{
    [Description("Name that identifies the key, e.g. the client that uses it. Required, at most 200 characters.")]
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Description("Optional contact person for the key. At most 200 characters.")]
    [StringLength(200)]
    public string? ContactName { get; set; }

    [Description("Optional note, e.g. what the key is used for. At most 1000 characters.")]
    [StringLength(1000)]
    public string? ContactNote { get; set; }

    [Description("Optional expiry time (UTC). After it, the key is rejected. Null means it never expires.")]
    public DateTime? ExpiresAt { get; set; }

    [Description("False disables the key immediately. Default true.")]
    public bool IsActive { get; set; } = true;
}
