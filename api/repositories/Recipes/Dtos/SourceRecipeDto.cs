namespace api.Repositories.Recipes.Dtos;

/// <summary>En opskrift, som den kommer fra Mambeno, i ren tekst.</summary>
public class SourceRecipeDto
{
    public int MambenoId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string SourceUrl { get; set; } = string.Empty;
    public string? Description { get; set; }

    /// <summary>Link til opskriftens billede, eller null, hvis Mambeno ikke har et.</summary>
    public string? ImageUrl { get; set; }
    public int? KitchenTimeMinutes { get; set; }
    public int? WaitingTimeMinutes { get; set; }
    public int? Servings { get; set; }
    public string? ServingsDescription { get; set; }
    public string? Notes { get; set; }
    public DateTime PublishedAt { get; set; }
    public DateTime SourceModifiedAt { get; set; }

    /// <summary>Hvornår detaljerne blev hentet (UTC).</summary>
    public DateTime FetchedAt { get; set; }

    public List<SourceRecipeIngredientDto> Ingredients { get; set; } = [];
    public List<SourceRecipeStepDto> Steps { get; set; } = [];

    /// <summary>Kategoriernes Mambeno-id'er. Ukendte id'er ignoreres.</summary>
    public List<int> CategoryMambenoIds { get; set; } = [];
}
