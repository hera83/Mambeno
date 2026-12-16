namespace api.Repositories.Recipes.Dtos;

/// <summary>En opskrift med ingredienser, trin og kategorier, klar til visning.</summary>
public class RecipeDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;

    /// <summary>Den mest specifikke af opskriftens kategorier (den med færrest opskrifter), eller null.</summary>
    public RecipeCategoryRefDto? PrimaryCategory { get; set; }

    /// <summary>Mambenos "Køkkentid" i minutter.</summary>
    public int? KitchenTimeMinutes { get; set; }

    /// <summary>Mambenos "Ventetid" i minutter.</summary>
    public int? WaitingTimeMinutes { get; set; }

    public int? Servings { get; set; }
    public string? Notes { get; set; }
    public string? Description { get; set; }

    /// <summary>Hvornår opskriften sidst blev ændret hos Mambeno (UTC).</summary>
    public DateTime SourceModifiedAt { get; set; }

    public string SourceUrl { get; set; } = string.Empty;
    public List<RecipeIngredientDto> Ingredients { get; set; } = [];

    /// <summary>Trinene i rækkefølge. En gruppe (fx "Dag 2") står foran det første trin i gruppen.</summary>
    public List<string> Steps { get; set; } = [];

    /// <summary>Alle opskriftens kategorier sorteret efter navn.</summary>
    public List<RecipeCategoryRefDto> Categories { get; set; } = [];
}
