using System.ComponentModel;

namespace api.Dtos.Recipes;

[Description("An ingredient line, e.g. \"2 dl mælk\". Same shape as IngredientDto in Mors Opskrifter.")]
public class IngredientDto
{
    [Description("The amount exactly as at Mambeno, e.g. \"0.5\" or \"1/2\". When the recipe is scaled, the scaled and rounded amount with a dot as decimal separator, e.g. \"2.5\". Empty if there is no amount.")]
    public string Amount { get; set; } = string.Empty;

    [Description("The amount as a number (scaled and rounded when the recipe is scaled), or null if there is no amount.")]
    public double? Quantity { get; set; }

    [Description("The unit, e.g. \"dl\" or \"stk\". Empty if there is none.")]
    public string Unit { get; set; } = string.Empty;

    [Description("The ingredient's name including Mambeno's note, e.g. \"grillost - også kaldet halloumi\".")]
    public string Name { get; set; } = string.Empty;

    [Description("Extra field: Mambeno's ingredient group, e.g. \"Dressing\" or \"Dej\". Null when the recipe isn't grouped.")]
    public string? Group { get; set; }

    [Description("Extra field: id of another recipe in this API if the ingredient is itself a recipe (e.g. burger buns), otherwise null.")]
    public int? LinkedRecipeId { get; set; }

    [Description("Extra field: the whole line ready to show, in Danish, e.g. \"2½ dl mælk\", \"1,2 kg hakket oksekød\", \"3 dåser hakkede tomater\" or \"salt\". Fractions are written ¼ ½ ¾ and decimals with a comma, 1000 g or more as kg when it's a round number (\"1,2 kg\", but \"1050 g\"), 10 dl or more as l, and units in plural from 2. Follows the scaled amount when the recipe is scaled. Use it to present the ingredient; use amount, quantity and unit to calculate.")]
    public string Text { get; set; } = string.Empty;
}
