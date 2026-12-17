using System.ComponentModel;

namespace api.Dtos.Ingredients;

[Description("One page of ingredients, the most used first.")]
public class SearchIngredientsResponseDto
{
    [Description("The ingredients on this page, sorted by the number of recipes (most first), then by name.")]
    public List<IngredientItemDto> Items { get; set; } = [];

    [Description("Number of ingredients that match the filters.")]
    public int TotalCount { get; set; }

    [Description("The page number.")]
    public int Page { get; set; }

    [Description("Ingredients per page.")]
    public int PageSize { get; set; }
}
