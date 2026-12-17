using api.Data;
using api.Data.Models;
using api.Repositories.Recipes.Dtos;
using api.Repositories.Recipes.Interfaces;
using api.Repositories.Recipes.Mappers;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories.Recipes;

public class RecipeRepository(ApiDbContext dbContext) : IRecipeRepository
{
    public const int MaxPageSize = 200;
    private const string LikeEscape = "\\";

    public async Task<RecipeSearchResultDto> SearchAsync(SearchRecipesDto search, CancellationToken cancellationToken = default)
    {
        // Som i Mors Opskrifter: ugyldige sidetal rettes i stedet for at give fejl.
        var page = Math.Max(1, search.Page);
        var pageSize = Math.Clamp(search.PageSize, 1, MaxPageSize);

        var query = ApplyFilters(dbContext.Recipes.AsNoTracking(), search);
        var totalCount = await query.CountAsync(cancellationToken);

        var pageIds = await ApplySort(query, search.Sort)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        return new RecipeSearchResultDto
        {
            Items = await LoadAsync(pageIds, cancellationToken),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<RecipeDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        (await LoadAsync([id], cancellationToken)).FirstOrDefault();

    public Task<List<IngredientUsageDto>> GetIngredientsAsync(CancellationToken cancellationToken = default) =>
        LoadIngredientsAsync(null, cancellationToken);

    public async Task<IngredientUsageDto?> GetIngredientAsync(int ingredientId, CancellationToken cancellationToken = default) =>
        (await LoadIngredientsAsync(ingredientId, cancellationToken)).FirstOrDefault();

    public Task<List<RecipeSyncStateDto>> GetSyncStatesAsync(CancellationToken cancellationToken = default) =>
        dbContext.Recipes.AsNoTracking()
            .Select(RecipeMapper.ToSyncStateExpression)
            .ToListAsync(cancellationToken);

    public async Task<int> SaveFromSourceAsync(IReadOnlyList<SourceRecipeDto> recipes, CancellationToken cancellationToken = default)
    {
        if (recipes.Count == 0)
        {
            return 0;
        }

        // Eksisterende ingredienser og trin indlæses, så de kan erstattes (EF sletter de gamle som orphans).
        var mambenoIds = recipes.Select(x => x.MambenoId).ToList();
        var existing = await dbContext.Recipes
            .Where(x => mambenoIds.Contains(x.MambenoId))
            .Include(x => x.Ingredients)
            .Include(x => x.Steps)
            .Include(x => x.Categories)
            .AsSplitQuery()
            .ToDictionaryAsync(x => x.MambenoId, cancellationToken);
        var categories = await LoadCategoriesAsync(recipes.SelectMany(x => x.CategoryMambenoIds), cancellationToken);

        var added = 0;
        foreach (var source in recipes)
        {
            if (!existing.TryGetValue(source.MambenoId, out var recipe))
            {
                recipe = source.ToEntity();
                dbContext.Recipes.Add(recipe);
                existing[source.MambenoId] = recipe;
                added++;
            }
            else
            {
                source.ApplyTo(recipe);
            }

            SetCategories(recipe, source.CategoryMambenoIds, categories);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        dbContext.ChangeTracker.Clear();
        return added;
    }

    public async Task<int> SetCategoriesFromSourceAsync(
        IReadOnlyDictionary<int, List<int>> categoryMambenoIdsByRecipeId,
        CancellationToken cancellationToken = default)
    {
        if (categoryMambenoIdsByRecipeId.Count == 0)
        {
            return 0;
        }

        var categories = await LoadCategoriesAsync(categoryMambenoIdsByRecipeId.Values.SelectMany(x => x), cancellationToken);
        var recipeIds = categoryMambenoIdsByRecipeId.Keys.ToList();
        var recipes = await dbContext.Recipes
            .Where(x => recipeIds.Contains(x.Id))
            .Include(x => x.Categories)
            .ToListAsync(cancellationToken);

        var updated = recipes.Count(recipe => SetCategories(recipe, categoryMambenoIdsByRecipeId[recipe.Id], categories));

        await dbContext.SaveChangesAsync(cancellationToken);
        dbContext.ChangeTracker.Clear();
        return updated;
    }

    // Ingredienser, trin og kategori-tilknytninger slettes af databasen (cascade).
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        await dbContext.Recipes.Where(x => x.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;

    private static IQueryable<Recipe> ApplyFilters(IQueryable<Recipe> query, SearchRecipesDto search)
    {
        if (!string.IsNullOrWhiteSpace(search.Search))
        {
            // SQLite's LIKE er uden forskel på store og små bogstaver for a-z, præcis som i Mors Opskrifter.
            var pattern = ToLikePattern(search.Search);
            query = query.Where(r =>
                EF.Functions.Like(r.Title, pattern, LikeEscape)
                || EF.Functions.Like(r.Description, pattern, LikeEscape)
                || EF.Functions.Like(r.Notes, pattern, LikeEscape)
                || r.Categories.Any(c => EF.Functions.Like(c.Name, pattern, LikeEscape))
                || r.Ingredients.Any(i => EF.Functions.Like(i.Name, pattern, LikeEscape)));
        }

        if (!string.IsNullOrWhiteSpace(search.Category))
        {
            var category = search.Category.Trim();
            query = query.Where(r => r.Categories.Any(c => EF.Functions.Collate(c.Name, "NOCASE") == category));
        }

        if (search.CategoryId is { } categoryId)
        {
            // Matcher alle opskriftens kategorier, ikke kun den primære, så recipeCount og filteret altid stemmer.
            query = query.Where(r => r.Categories.Any(c => c.Id == categoryId));
        }

        if (!string.IsNullOrWhiteSpace(search.Difficulty))
        {
            // Mambeno har ingen sværhedsgrader, så ingen opskrift kan matche.
            query = query.Where(_ => false);
        }

        if (search.MaxTotalMinutes is { } maxTotalMinutes)
        {
            // 0 minutter betyder, at Mambeno ikke har angivet en tid. De skal ikke ligne lynhurtige retter.
            query = query.Where(r =>
                (r.KitchenTimeMinutes ?? 0) + (r.WaitingTimeMinutes ?? 0) > 0
                && (r.KitchenTimeMinutes ?? 0) + (r.WaitingTimeMinutes ?? 0) <= maxTotalMinutes);
        }

        foreach (var ingredient in search.Ingredients.Where(i => !string.IsNullOrWhiteSpace(i)))
        {
            var pattern = ToLikePattern(ingredient);
            query = query.Where(r => r.Ingredients.Any(i => EF.Functions.Like(i.Name, pattern, LikeEscape)));
        }

        if (search.ModifiedSince is { } modifiedSince)
        {
            var modifiedSinceUtc = modifiedSince.Kind == DateTimeKind.Local
                ? modifiedSince.ToUniversalTime()
                : DateTime.SpecifyKind(modifiedSince, DateTimeKind.Utc);
            query = query.Where(r => r.SourceModifiedAt >= modifiedSinceUtc);
        }

        return query;
    }

    private static IQueryable<Recipe> ApplySort(IQueryable<Recipe> query, SearchRecipesSort sort) => sort switch
    {
        SearchRecipesSort.LastModified => query
            .OrderByDescending(r => r.SourceModifiedAt)
            .ThenBy(r => r.Id),
        SearchRecipesSort.TotalTime => query
            .OrderBy(r => (r.KitchenTimeMinutes ?? 0) + (r.WaitingTimeMinutes ?? 0) == 0) // ukendt tid sidst
            .ThenBy(r => (r.KitchenTimeMinutes ?? 0) + (r.WaitingTimeMinutes ?? 0))
            .ThenBy(r => EF.Functions.Collate(r.Title, "NOCASE"))
            .ThenBy(r => r.Id),
        _ => query
            .OrderBy(r => EF.Functions.Collate(r.Title, "NOCASE"))
            .ThenBy(r => r.Id)
    };

    private async Task<List<RecipeDto>> LoadAsync(List<int> ids, CancellationToken cancellationToken)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        var recipes = await dbContext.Recipes
            .AsNoTracking()
            .Where(r => ids.Contains(r.Id))
            .Include(r => r.Ingredients.OrderBy(i => i.SortOrder))
            .Include(r => r.Steps.OrderBy(s => s.SortOrder))
            .Include(r => r.Categories)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
        if (recipes.Count == 0)
        {
            return [];
        }

        // Antal opskrifter pr. kategori vælger den mest specifikke kategori som den primære.
        var categoryRecipeCounts = await dbContext.Categories
            .AsNoTracking()
            .Select(c => new { c.Id, Count = c.Recipes.Count })
            .ToDictionaryAsync(c => c.Id, c => c.Count, cancellationToken);

        // Ingredienser, der selv er Mambeno-opskrifter, oversat fra Mambeno-id til lokalt id.
        var linkedMambenoIds = recipes
            .SelectMany(r => r.Ingredients)
            .Select(i => RecipeMapper.ParseLinkedRecipeId(i.Notes))
            .OfType<int>()
            .Distinct()
            .ToList();
        var localIdsByMambenoId = linkedMambenoIds.Count == 0
            ? []
            : await dbContext.Recipes
                .AsNoTracking()
                .Where(r => linkedMambenoIds.Contains(r.MambenoId))
                .ToDictionaryAsync(r => r.MambenoId, r => r.Id, cancellationToken);

        // Bevar rækkefølgen fra sorteringen.
        var position = ids.Select((id, index) => (id, index)).ToDictionary(x => x.id, x => x.index);
        return recipes
            .OrderBy(r => position[r.Id])
            .Select(r => r.ToDto(categoryRecipeCounts, localIdsByMambenoId))
            .ToList();
    }

    // Ingredienserne er ikke en tabel for sig, men linjer i RecipeIngredients med Mambenos ingrediens-id.
    // To forespørgsler: antal opskrifter pr. id og antal linjer pr. stavemåde, så navnet er det mest brugte.
    private async Task<List<IngredientUsageDto>> LoadIngredientsAsync(int? ingredientId, CancellationToken cancellationToken)
    {
        var lines = dbContext.RecipeIngredients.AsNoTracking()
            .Where(x => x.MambenoIngredientId != null && (ingredientId == null || x.MambenoIngredientId == ingredientId));

        var recipeCounts = await lines
            .GroupBy(x => x.MambenoIngredientId!.Value)
            .Select(g => new { Id = g.Key, Count = g.Select(x => x.RecipeId).Distinct().Count() })
            .ToDictionaryAsync(x => x.Id, x => x.Count, cancellationToken);

        var names = await lines
            .GroupBy(x => new { Id = x.MambenoIngredientId!.Value, x.Name })
            .Select(g => new { g.Key.Id, g.Key.Name, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return names
            .GroupBy(x => x.Id)
            .Select(g => new IngredientUsageDto
            {
                Id = g.Key,
                Name = g.OrderByDescending(x => x.Count).ThenBy(x => x.Name, StringComparer.Ordinal).First().Name,
                RecipeCount = recipeCounts.GetValueOrDefault(g.Key)
            })
            .OrderBy(x => x.Id)
            .ToList();
    }

    private async Task<Dictionary<int, Category>> LoadCategoriesAsync(IEnumerable<int> mambenoIds, CancellationToken cancellationToken)
    {
        var ids = mambenoIds.Distinct().ToList();
        return await dbContext.Categories
            .Where(x => ids.Contains(x.MambenoId))
            .ToDictionaryAsync(x => x.MambenoId, cancellationToken);
    }

    /// <summary>Sætter opskriftens kategorier til præcis de givne (ukendte id'er ignoreres). True, hvis noget blev ændret.</summary>
    private static bool SetCategories(Recipe recipe, IEnumerable<int> mambenoCategoryIds, IReadOnlyDictionary<int, Category> categories)
    {
        var wanted = mambenoCategoryIds.Where(categories.ContainsKey).ToHashSet();

        var toRemove = recipe.Categories.Where(c => !wanted.Contains(c.MambenoId)).ToList();
        foreach (var category in toRemove)
        {
            recipe.Categories.Remove(category);
        }

        var current = recipe.Categories.Select(c => c.MambenoId).ToHashSet();
        var toAdd = wanted.Where(id => !current.Contains(id)).ToList();
        foreach (var id in toAdd)
        {
            recipe.Categories.Add(categories[id]);
        }

        return toRemove.Count > 0 || toAdd.Count > 0;
    }

    private static string ToLikePattern(string text)
    {
        var escaped = text.Trim()
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
        return $"%{escaped}%";
    }
}
