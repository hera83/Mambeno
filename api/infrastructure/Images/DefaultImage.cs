namespace api.Infrastructure.Images;

/// <summary>
/// Standardbilledet ("Billede ikke fundet"), som imageUrl peger på, når Mambeno ikke har et billede af en opskrift
/// eller kategori. PNG'en (1200×800) ligger i assembly'en, så den også følger med i publish og Docker.
/// </summary>
public static class DefaultImage
{
    /// <summary>Stien til ImagesController.GetDefault.</summary>
    public const string Path = "/api/Images/GetDefault";

    public const string ContentType = "image/png";

    private const string ResourceName = "DefaultImage.png";

    public static byte[] Content { get; } = Load();

    private static byte[] Load()
    {
        using var stream = typeof(DefaultImage).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Standardbilledet {ResourceName} mangler i assembly'en (EmbeddedResource i api.csproj).");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }
}
