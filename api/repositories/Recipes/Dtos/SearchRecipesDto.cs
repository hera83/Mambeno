namespace api.Repositories.Recipes.Dtos;

public class SearchRecipesDto
{
    public string? Search { get; set; }
    public string? Category { get; set; }
    public int? CategoryId { get; set; }

    /// <summary>Mambeno angiver ikke sværhedsgrad, så et filter på sværhedsgrad giver ingen resultater.</summary>
    public string? Difficulty { get; set; }

    public int? MaxTotalMinutes { get; set; }

    /// <summary>Opskriften skal have en ingrediens, hvis navn indeholder hver af teksterne.</summary>
    public List<string> Ingredients { get; set; } = [];

    public DateTime? ModifiedSince { get; set; }
    public SearchRecipesSort Sort { get; set; } = SearchRecipesSort.Title;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}
