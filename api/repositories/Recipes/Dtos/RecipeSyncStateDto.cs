namespace api.Repositories.Recipes.Dtos;

/// <summary>Det, sync'en skal vide om en gemt opskrift for at finde nye, ændrede og forsvundne opskrifter.</summary>
public class RecipeSyncStateDto
{
    public int Id { get; set; }
    public int MambenoId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime SourceModifiedAt { get; set; }
    public DateTime LastFetchedAt { get; set; }
    public List<int> CategoryMambenoIds { get; set; } = [];
}
