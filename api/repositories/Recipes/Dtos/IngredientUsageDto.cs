namespace api.Repositories.Recipes.Dtos;

/// <summary>En ingrediens på tværs af opskrifterne: Mambenos ingrediens-id, navnet og hvor mange opskrifter den er i.</summary>
public class IngredientUsageDto
{
    /// <summary>Mambenos ingrediens-id (RecipeIngredient.MambenoIngredientId).</summary>
    public int Id { get; set; }

    /// <summary>Navnet uden note. Har ingrediensen flere stavemåder, er det den, flest opskrifter bruger.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Antal opskrifter med ingrediensen (en opskrift tæller én gang, også når ingrediensen står i flere grupper).</summary>
    public int RecipeCount { get; set; }
}
