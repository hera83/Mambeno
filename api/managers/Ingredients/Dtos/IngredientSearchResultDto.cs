namespace api.Managers.Ingredients.Dtos;

/// <summary>Én side af ingredienserne, de mest brugte først.</summary>
public class IngredientSearchResultDto
{
    public List<ClassifiedIngredientDto> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
