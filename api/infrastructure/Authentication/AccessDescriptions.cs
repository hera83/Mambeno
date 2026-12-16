namespace api.Infrastructure.Authentication;

/// <summary>Teksten i linjen "Access: …" i Swagger UI. Én tekst pr. sæt af policies. Projektets UI-sprog er engelsk.</summary>
public static class AccessDescriptions
{
    /// <summary>Endpoints med [AllowAnonymous].</summary>
    public const string Anonymous = "Anyone, also without a key.";

    // Nøglen er policy-navnene sorteret ordinalt og adskilt af ", ". "" er endpoints uden policy.
    private static readonly Dictionary<string, string> Texts = new()
    {
        [""] = "All keys (the master key and issued keys).",
        [AuthorizationPolicies.MasterKeyOnly] = "Master key only."
    };

    /// <summary>Teksten for de policies, der skal være opfyldt, eller null, hvis der ikke er nogen tekst.</summary>
    public static string? For(IEnumerable<string> policies) =>
        Texts.GetValueOrDefault(string.Join(", ", policies.Distinct().Order(StringComparer.Ordinal)));
}
