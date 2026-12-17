namespace api.Repositories.Categories.Dtos;

/// <summary>En kategori, som den kommer fra Mambeno, i ren tekst.</summary>
public class SourceCategoryDto
{
    public int MambenoId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;

    /// <summary>Link til kategoriens billede, eller null, hvis Mambeno ikke har et.</summary>
    public string? ImageUrl { get; set; }

    /// <summary>Forældrekategoriens Mambeno-id, eller null for en topkategori.</summary>
    public int? ParentMambenoId { get; set; }
}
