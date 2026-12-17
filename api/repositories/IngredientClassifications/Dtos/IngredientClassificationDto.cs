namespace api.Repositories.IngredientClassifications.Dtos;

/// <summary>En manuel rettelse af, om en ingrediens er en basisvare.</summary>
public class IngredientClassificationDto
{
    /// <summary>Mambenos ingrediens-id.</summary>
    public int Id { get; set; }

    public bool IsStaple { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
