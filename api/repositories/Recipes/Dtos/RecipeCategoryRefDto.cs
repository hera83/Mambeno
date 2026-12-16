namespace api.Repositories.Recipes.Dtos;

/// <summary>En af de kategorier, en opskrift ligger i.</summary>
public class RecipeCategoryRefDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>Ikon-navn, eller null, hvis der ikke er sat et.</summary>
    public string? Icon { get; set; }
}
