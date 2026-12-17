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

    /// <summary>Mambenos id for ingrediensen. Det er det samme på tværs af opskrifter (fx er salt altid det samme id).</summary>
    public int? IngredientId { get; set; }

    /// <summary>Navnet uden Mambenos note, fx "grillost". Bruges til at afgøre, om ingrediensen er en basisvare.</summary>
    public string IngredientName { get; set; } = string.Empty;

    /// <summary>True, hvis ingrediensen er en basisvare. Sættes af RecipeManager (manuel rettelse eller StapleClassifier), ikke af repositoriet.</summary>
    public bool IsStaple { get; set; }
}
