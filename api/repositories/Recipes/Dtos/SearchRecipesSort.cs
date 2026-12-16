namespace api.Repositories.Recipes.Dtos;

public enum SearchRecipesSort
{
    /// <summary>Alfabetisk efter titel.</summary>
    Title,

    /// <summary>Senest ændret hos Mambeno først.</summary>
    LastModified,

    /// <summary>Kortest samlet tid først. Opskrifter uden tid sidst.</summary>
    TotalTime
}
