namespace api.Repositories.Recipes.Dtos;

public class SourceRecipeIngredientDto
{
    public string? GroupName { get; set; }
    public string Amount { get; set; } = string.Empty;
    public double? Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public int? MambenoIngredientId { get; set; }
}
