namespace api.Repositories.Categories.Dtos;

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>Ikon-navn, eller null, hvis der ikke er sat et.</summary>
    public string? Icon { get; set; }

    /// <summary>Link til kategoriens billede på mambeno.dk, eller null, hvis Mambeno ikke har et.</summary>
    public string? ImageUrl { get; set; }

    public int RecipeCount { get; set; }
    public int? ParentId { get; set; }
}
