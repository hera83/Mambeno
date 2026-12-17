namespace api.Managers.Ingredients.Dtos;

/// <summary>En ingrediens med dens klassificering som basisvare eller indkøbsvare.</summary>
public class ClassifiedIngredientDto
{
    /// <summary>Mambenos ingrediens-id, det samme som IngredientId på ingredienserne i en opskrift.</summary>
    public int Id { get; set; }

    /// <summary>Navnet uden note (den mest brugte stavemåde).</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Basisvare (true) eller indkøbsvare (false), efter den manuelle rettelse, hvis der er en, ellers efter reglerne.</summary>
    public bool IsStaple { get; set; }

    /// <summary>True, hvis IsStaple kommer fra en manuel rettelse. False, hvis det er reglerne i StapleClassifier.</summary>
    public bool IsManual { get; set; }

    /// <summary>Antal opskrifter med ingrediensen.</summary>
    public int RecipeCount { get; set; }
}
