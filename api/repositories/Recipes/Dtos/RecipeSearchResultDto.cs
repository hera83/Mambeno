namespace api.Repositories.Recipes.Dtos;

public class RecipeSearchResultDto
{
    public List<RecipeDto> Items { get; set; } = [];
    public int TotalCount { get; set; }

    /// <summary>Siden efter rettelse (mindst 1).</summary>
    public int Page { get; set; }

    /// <summary>Sidestørrelsen efter rettelse (1-200).</summary>
    public int PageSize { get; set; }
}
