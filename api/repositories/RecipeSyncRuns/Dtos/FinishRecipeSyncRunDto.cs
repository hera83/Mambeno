using api.Data.Models;

namespace api.Repositories.RecipeSyncRuns.Dtos;

/// <summary>Resultatet af en kørsel. Manageren tæller op undervejs og gemmer det til sidst.</summary>
public class FinishRecipeSyncRunDto
{
    public RecipeSyncStatus Status { get; set; } = RecipeSyncStatus.Failed;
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
