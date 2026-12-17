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

    /// <summary>
    /// Antal portioner, som ingrediensernes mængder gælder for. Fra repositoriet er det opskriftens eget antal
    /// (samme som <see cref="OriginalServings"/>). RecipeManager sætter det til det ønskede antal, når opskriften regnes om.
    /// </summary>
    public int? Servings { get; set; }

    /// <summary>Opskriftens eget antal portioner hos Mambeno. Ændres aldrig af omregningen.</summary>
    public int? OriginalServings { get; set; }

    /// <summary>Mambenos tekst for opskriftens eget antal portioner, fx "2 voksne og 2 børn".</summary>
    public string? ServingsDescription { get; set; }

    public string? Notes { get; set; }
    public string? Description { get; set; }

    /// <summary>Hvornår opskriften sidst blev ændret hos Mambeno (UTC).</summary>
    public DateTime SourceModifiedAt { get; set; }

    public string SourceUrl { get; set; } = string.Empty;

    /// <summary>Link til opskriftens billede på mambeno.dk, eller null, hvis Mambeno ikke har et.</summary>
    public string? ImageUrl { get; set; }

    public List<RecipeIngredientDto> Ingredients { get; set; } = [];

    /// <summary>Trinene i rækkefølge. En gruppe (fx "Dag 2") står foran det første trin i gruppen.</summary>
    public List<string> Steps { get; set; } = [];

    /// <summary>Alle opskriftens kategorier sorteret efter navn.</summary>
    public List<RecipeCategoryRefDto> Categories { get; set; } = [];
}
