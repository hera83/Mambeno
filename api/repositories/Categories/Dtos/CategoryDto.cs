namespace api.Repositories.Categories.Dtos;

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>Ikon-navn, eller null, hvis der ikke er sat et.</summary>
    public string? Icon { get; set; }

    public int RecipeCount { get; set; }
    public int? ParentId { get; set; }
}
