using System.ComponentModel;

namespace api.Dtos.Categories;

[Description("A category and how many recipes it has. Same shape as CategoryDto in Mors Opskrifter.")]
public class GetByIdCategoriesResponseDto
{
    [Description("The category's id. Use it as categoryId when searching recipes.")]
    public int Id { get; set; }

    [Description("The category's name.")]
    public string Name { get; set; } = string.Empty;

    [Description("Icon name (Material Symbols). \"cookie\" if none is set.")]
    public string Icon { get; set; } = string.Empty;

    [Description("Number of recipes in the category.")]
    public int RecipeCount { get; set; }

    [Description("Extra field: id of the parent category (e.g. \"Aftensmad\" for \"Gæstemad\"), null for a top-level category.")]
    public int? ParentId { get; set; }

    [Description("Extra field: absolute URL of the category's picture on mambeno.dk (no API key needed). When Mambeno has no picture of the category, the URL of the default image (\"Billede ikke fundet\", GET /api/Images/GetDefault). Never null.")]
    public string ImageUrl { get; set; } = string.Empty;
}
