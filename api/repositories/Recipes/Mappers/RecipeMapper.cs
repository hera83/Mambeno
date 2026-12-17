using System.Linq.Expressions;
using System.Text.RegularExpressions;
using api.Data.Models;
using api.Repositories.Recipes.Dtos;

namespace api.Repositories.Recipes.Mappers;

public static partial class RecipeMapper
{
    public static readonly Expression<Func<Recipe, RecipeSyncStateDto>> ToSyncStateExpression = x => new RecipeSyncStateDto
    {
        Id = x.Id,
        MambenoId = x.MambenoId,
        Title = x.Title,
        SourceModifiedAt = x.SourceModifiedAt,
        LastFetchedAt = x.LastFetchedAt,
        HasImage = x.ImageUrl != null,
        CategoryMambenoIds = x.Categories.Select(c => c.MambenoId).ToList()
    };

    /// <summary>
    /// Bygger opskriften ud fra en indlæst entity (Ingredients og Steps sorteret, Categories indlæst).
    /// <paramref name="categoryRecipeCounts"/> (antal opskrifter pr. kategori-id) vælger den primære kategori, og
    /// <paramref name="localIdsByMambenoId"/> oversætter henvisninger til andre opskrifter til lokale id'er.
    /// </summary>
    public static RecipeDto ToDto(
        this Recipe entity,
        IReadOnlyDictionary<int, int> categoryRecipeCounts,
        IReadOnlyDictionary<int, int> localIdsByMambenoId)
    {
        // Den mest specifikke kategori (færrest opskrifter) er den primære.
        var primaryCategory = entity.Categories
            .OrderBy(c => categoryRecipeCounts.GetValueOrDefault(c.Id, int.MaxValue))
            .ThenBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault();

        return new RecipeDto
        {
            Id = entity.Id,
            Title = entity.Title,
            PrimaryCategory = primaryCategory?.ToCategoryRefDto(),
            KitchenTimeMinutes = entity.KitchenTimeMinutes,
            WaitingTimeMinutes = entity.WaitingTimeMinutes,
            Servings = entity.Servings,
            OriginalServings = entity.Servings,
            ServingsDescription = entity.ServingsDescription,
            Notes = entity.Notes,
            Description = entity.Description,
            SourceModifiedAt = DateTime.SpecifyKind(entity.SourceModifiedAt, DateTimeKind.Utc),
            SourceUrl = entity.SourceUrl,
            ImageUrl = entity.ImageUrl,
            Ingredients = entity.Ingredients.Select(i => i.ToDto(localIdsByMambenoId)).ToList(),
            Steps = ToSteps(entity.Steps),
            Categories = entity.Categories
                .OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
                .Select(c => c.ToCategoryRefDto())
                .ToList()
        };
    }

    public static Recipe ToEntity(this SourceRecipeDto dto)
    {
        var entity = new Recipe { MambenoId = dto.MambenoId, CreatedAt = dto.FetchedAt };
        dto.ApplyTo(entity);
        return entity;
    }

    /// <summary>Overskriver felterne og erstatter ingredienser og trin. Kategorierne sætter repositoriet.</summary>
    public static void ApplyTo(this SourceRecipeDto dto, Recipe entity)
    {
        entity.Title = dto.Title;
        entity.Slug = dto.Slug;
        entity.SourceUrl = dto.SourceUrl;
        entity.Description = dto.Description;
        entity.ImageUrl = dto.ImageUrl;
        entity.KitchenTimeMinutes = dto.KitchenTimeMinutes;
        entity.WaitingTimeMinutes = dto.WaitingTimeMinutes;
        entity.Servings = dto.Servings;
        entity.ServingsDescription = dto.ServingsDescription;
        entity.Notes = dto.Notes;
        entity.PublishedAt = dto.PublishedAt;
        entity.SourceModifiedAt = dto.SourceModifiedAt;
        entity.LastFetchedAt = dto.FetchedAt;

        entity.Ingredients.Clear();
        foreach (var ingredient in dto.Ingredients)
        {
            entity.Ingredients.Add(new RecipeIngredient
            {
                SortOrder = entity.Ingredients.Count,
                GroupName = ingredient.GroupName,
                Amount = ingredient.Amount,
                Quantity = ingredient.Quantity,
                Unit = ingredient.Unit,
                Name = ingredient.Name,
                Notes = ingredient.Notes,
                MambenoIngredientId = ingredient.MambenoIngredientId
            });
        }

        entity.Steps.Clear();
        foreach (var step in dto.Steps)
        {
            entity.Steps.Add(new RecipeStep
            {
                SortOrder = entity.Steps.Count,
                GroupName = step.GroupName,
                Text = step.Text
            });
        }
    }

    /// <summary>Mambeno-id'et i en henvisning til en anden opskrift ([mambeno-recipe-link id="89"]) i en ingrediens-note, eller null.</summary>
    public static int? ParseLinkedRecipeId(string? notes)
    {
        if (string.IsNullOrEmpty(notes))
        {
            return null;
        }

        var match = RecipeLinkRegex().Match(notes);
        return match.Success && int.TryParse(match.Groups[1].Value, out var id) ? id : null;
    }

    private static RecipeCategoryRefDto ToCategoryRefDto(this Category category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Icon = category.Icon
    };

    private static RecipeIngredientDto ToDto(this RecipeIngredient ingredient, IReadOnlyDictionary<int, int> localIdsByMambenoId)
    {
        // Noten er enten en henvisning til en anden opskrift eller en tekst som "- også kaldet halloumi",
        // der vises efter navnet ligesom på mambeno.dk.
        var linkedMambenoId = ParseLinkedRecipeId(ingredient.Notes);
        var note = RecipeLinkRegex().Replace(ingredient.Notes ?? string.Empty, string.Empty).Trim();

        var name = ingredient.Name;
        if (note.Length > 0)
        {
            name = note.StartsWith('-') || note.StartsWith('(') ? $"{name} {note}" : $"{name}, {note}";
        }

        return new RecipeIngredientDto
        {
            Amount = ingredient.Amount,
            Quantity = ingredient.Quantity,
            Unit = ingredient.Unit,
            Name = name,
            GroupName = ingredient.GroupName,
            LinkedRecipeId = linkedMambenoId is { } mambenoId && localIdsByMambenoId.TryGetValue(mambenoId, out var localId)
                ? localId
                : null,
            IngredientId = ingredient.MambenoIngredientId,
            IngredientName = ingredient.Name
        };
    }

    /// <summary>Trin er ren tekst. En gruppe (fx "Dag 2") skrives foran det første trin i gruppen.</summary>
    private static List<string> ToSteps(IEnumerable<RecipeStep> steps)
    {
        var result = new List<string>();
        string? currentGroup = null;
        foreach (var step in steps)
        {
            result.Add(step.GroupName is not null && step.GroupName != currentGroup ? $"{step.GroupName}: {step.Text}" : step.Text);
            currentGroup = step.GroupName;
        }

        return result;
    }

    // Mambenos shortcode findes i flere skæve varianter: [mambeno-recipe-link id="89"], id=“89”], id="89”] osv.
    [GeneratedRegex(@"\[?\s*mambeno-recipe-link\s+id\s*=\s*[""“”']?(\d+)[""“”']?\s*\]?", RegexOptions.IgnoreCase)]
    private static partial Regex RecipeLinkRegex();
}
