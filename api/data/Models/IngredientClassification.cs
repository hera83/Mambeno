namespace api.Data.Models;

/// <summary>
/// En manuel rettelse af, om en ingrediens er en basisvare. Uden en række her afgør reglerne i StapleClassifier det.
/// Id'et er Mambenos ingrediens-id (RecipeIngredient.MambenoIngredientId), så rettelsen gælder i alle opskrifter.
/// </summary>
public class IngredientClassification
{
    /// <summary>Mambenos ingrediens-id. Sættes af appen, ikke af databasen.</summary>
    public int Id { get; set; }

    public bool IsStaple { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
