using System.ComponentModel;

namespace api.Dtos.Recipes;

[Description("A recipe with ingredients and method. The fields up to and including steps have the same name, type and order as RecipeDto in Mors Opskrifter; the fields after them are extra Mambeno data.")]
public class RecipeItemDto
{
    [Description("The recipe's id in this API.")]
    public int Id { get; set; }

    [Description("The recipe's title.")]
    public string Title { get; set; } = string.Empty;

    [Description("The most specific of the recipe's categories (the one with the fewest recipes). See categories for all of them. Null if the recipe has no category.")]
    public int? CategoryId { get; set; }

    [Description("Name of the category in categoryId (empty if the recipe has no category).")]
    public string Category { get; set; } = string.Empty;

    [Description("Icon name (Material Symbols) of the category in categoryId. \"cookie\" if none is set.")]
    public string CategoryIcon { get; set; } = string.Empty;

    [Description("Mambeno's \"Køkkentid\" (hands-on time) in minutes. 0 if not specified.")]
    public int PrepTimeMinutes { get; set; }

    [Description("Mambeno's \"Ventetid\" (waiting time) in minutes. 0 if not specified.")]
    public int CookTimeMinutes { get; set; }

    [Description("Hands-on time + waiting time in minutes. 0 if not specified.")]
    public int TotalTimeMinutes { get; set; }

    [Description("Number of servings the ingredient amounts are for: the requested servings if the recipe was scaled, otherwise the recipe's own (see originalServings). 0 if not specified.")]
    public int Servings { get; set; }

    [Description("Always null. Mambeno doesn't specify a difficulty.")]
    public Difficulty? Difficulty { get; set; }

    [Description("Always \"Mambeno\".")]
    public string Author { get; set; } = string.Empty;

    [Description("Mambeno's \"Tip\" for the recipe (empty if none).")]
    public string Notes { get; set; } = string.Empty;

    [Description("When the recipe was last modified at Mambeno (UTC).")]
    public DateTime LastModified { get; set; }

    [Description("Absolute URL of the recipe's picture on mambeno.dk (no API key needed; the picture itself isn't copied). When Mambeno has no picture of the recipe, the URL of the default image (\"Billede ikke fundet\", GET /api/Images/GetDefault). Never null here; nullable only to match Mors Opskrifter.")]
    public string? ImageUrl { get; set; }

    [Description("The ingredients in order.")]
    public List<IngredientDto> Ingredients { get; set; } = [];

    [Description("The method's steps in order. If the steps are grouped (e.g. \"Dag 1\"/\"Dag 2\"), the group is written in front of the first step in the group.")]
    public List<string> Steps { get; set; } = [];

    [Description("Extra field: Mambeno's description of the dish (empty if none).")]
    public string Description { get; set; } = string.Empty;

    [Description("Extra field: all the categories the recipe is in, sorted by name.")]
    public List<RecipeCategoryDto> Categories { get; set; } = [];

    [Description("Extra field: link to the recipe on mambeno.dk.")]
    public string SourceUrl { get; set; } = string.Empty;

    [Description("Extra field: the recipe's own number of servings at Mambeno, before any scaling. 0 if not specified.")]
    public int OriginalServings { get; set; }

    [Description("Extra field: Mambeno's text for the recipe's own servings, e.g. \"2 voksne og 2 børn\" or \"12 stk.\" (empty if none). Describes originalServings, also when the recipe is scaled.")]
    public string ServingsDescription { get; set; } = string.Empty;
}
