using System.ComponentModel;

namespace api.Dtos.Ingredients;

[Description("An ingredient used in the recipes, with its classification as a pantry staple or a grocery to buy.")]
public class IngredientItemDto
{
    [Description("Mambeno's ingredient id. The same as ingredientId on the ingredients of a recipe.")]
    public int Id { get; set; }

    [Description("The ingredient's name in Danish, without notes. If it is spelled in more than one way, the most used spelling.")]
    public string Name { get; set; } = string.Empty;

    [Description("true for a pantry staple normally already in a kitchen (salt, spices, oil, flour …), false for a grocery to buy. The same value as isStaple on the ingredient in every recipe.")]
    public bool IsStaple { get; set; }

    [Description("true if isStaple is a manual correction, false if it is decided by the built-in rules from the name. Reset a correction with isStaple: null in the update.")]
    public bool IsManual { get; set; }

    [Description("Number of recipes that use the ingredient.")]
    public int RecipeCount { get; set; }
}
