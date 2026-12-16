using System.ComponentModel;
using System.Text.Json.Serialization;

namespace api.Dtos.Recipes;

/// <summary>Sortering af opskriftslisten.</summary>
[Description("Sort order: Title (alphabetical), LastModified (most recently modified first) or TotalTime (shortest total time first, recipes without a time last).")]
[JsonConverter(typeof(JsonStringEnumConverter<RecipeSort>))]
public enum RecipeSort
{
    /// <summary>Alfabetisk efter titel.</summary>
    Title,

    /// <summary>Senest ændret først.</summary>
    LastModified,

    /// <summary>Kortest samlet tid først.</summary>
    TotalTime
}
