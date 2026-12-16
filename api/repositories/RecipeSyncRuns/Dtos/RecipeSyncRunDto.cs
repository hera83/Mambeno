using api.Data.Models;

namespace api.Repositories.RecipeSyncRuns.Dtos;

public class RecipeSyncRunDto
{
    public int Id { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public RecipeSyncStatus Status { get; set; }
    public int CategoriesAdded { get; set; }
    public int CategoriesUpdated { get; set; }
    public int CategoriesDeleted { get; set; }
    public int RecipesAdded { get; set; }
    public int RecipesUpdated { get; set; }
    public int RecipesDeleted { get; set; }
    public int RecipesRefreshed { get; set; }
    public int RecipeCategoryLinksUpdated { get; set; }
    public bool DeletionsSkipped { get; set; }
    public string? Message { get; set; }
}
