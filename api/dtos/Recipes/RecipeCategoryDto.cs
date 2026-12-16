using System.ComponentModel;

namespace api.Dtos.Recipes;

[Description("One of the categories a recipe is in.")]
public class RecipeCategoryDto
{
    [Description("The category's id (see GET /api/v1/categories).")]
    public int Id { get; set; }

    [Description("The category's name.")]
    public string Name { get; set; } = string.Empty;

    [Description("Icon name (Material Symbols). \"cookie\" if none is set.")]
    public string Icon { get; set; } = string.Empty;
}
