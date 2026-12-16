using System.ComponentModel;

namespace api.Dtos.Recipes;

[Description("One page of the recipe list. Same shape as in Mors Opskrifter.")]
public class SearchRecipesResponseDto
{
    [Description("The recipes on this page.")]
    public List<RecipeItemDto> Items { get; set; } = [];

    [Description("Number of recipes that match the filters.")]
    public int TotalCount { get; set; }

    [Description("The page number (corrected to at least 1).")]
    public int Page { get; set; }

    [Description("Recipes per page (corrected to 1–200).")]
    public int PageSize { get; set; }

    [Description("Number of pages.")]
    public int TotalPages { get; set; }
}
