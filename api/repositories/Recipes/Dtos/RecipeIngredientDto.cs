namespace api.Repositories.Recipes.Dtos;

public class RecipeIngredientDto
{
    public string Amount { get; set; } = string.Empty;
    public double? Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;

    /// <summary>Navnet med Mambenos note, fx "grillost - også kaldet halloumi".</summary>
    public string Name { get; set; } = string.Empty;

    public string? GroupName { get; set; }

    /// <summary>Id på en anden opskrift, hvis ingrediensen selv er en opskrift, ellers null.</summary>
    public int? LinkedRecipeId { get; set; }
}
