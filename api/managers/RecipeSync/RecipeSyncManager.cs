using api.Data.Models;
using api.Managers.RecipeSync.Interfaces;
using api.Managers.RecipeSync.Mappers;
using api.Repositories.Categories.Dtos;
using api.Repositories.Categories.Interfaces;
using api.Repositories.Recipes.Dtos;
using api.Repositories.Recipes.Interfaces;
using api.Repositories.RecipeSyncRuns.Dtos;
using api.Repositories.RecipeSyncRuns.Interfaces;
using api.Services.Mambeno;
using api.Services.Mambeno.Interfaces;
using MambenoCategories = api.Services.Mambeno.Dtos.Categories;
using MambenoRecipes = api.Services.Mambeno.Dtos.Recipes;

namespace api.Managers.RecipeSync;

/// <summary>
/// Spejler Mambenos kategorier og opskrifter ind i databasen med så få og så små kald som muligt:
/// <list type="number">
/// <item>Henter alle kategorier (1 kald) og et let indeks over alle opskrifter (id + ændringsdato + kategorier, ~50 kald).</item>
/// <item>Henter kun detaljer for nye, ændrede, dem uden billedlink og en lille rullende genopfrisknings-portion (100 pr. kald).</item>
/// <item>Opdaterer kategori-tilknytninger for resten direkte fra indekset (ingen ekstra kald).</item>
/// <item>Sletter forsvundne opskrifter/kategorier - men kun hvis indekset er komplet, antallet er under
/// sikkerhedsgrænsen, og Mambeno for hver enkelt bekræfter, at den er væk.</item>
/// </list>
/// </summary>
public class RecipeSyncManager(
    ICategoryRepository categoryRepository,
    IRecipeRepository recipeRepository,
    IRecipeSyncRunRepository recipeSyncRunRepository,
    IMambenoService mambenoService,
    IConfiguration configuration,
    ILogger<RecipeSyncManager> logger) : IRecipeSyncManager
{
    // En kørsel lige efter en succesfuld kørsel giver ingen mening; næste planlagte tidspunkt skal ligge mindst så langt efter.
    private static readonly TimeSpan MinimumIntervalBetweenRuns = TimeSpan.FromHours(12);

    // Sikrer at to kørsler aldrig overlapper (fx worker + en senere manuel trigger).
    private static readonly SemaphoreSlim SyncLock = new(1, 1);

    public async Task<RecipeSyncStatus> SyncAsync(CancellationToken cancellationToken = default)
    {
        if (!await SyncLock.WaitAsync(0, cancellationToken))
        {
            throw new InvalidOperationException("En opskrifts-sync kører allerede.");
        }

        try
        {
            return await RunAsync(cancellationToken);
        }
        finally
        {
            SyncLock.Release();
        }
    }

    public async Task<DateTime> GetNextRunUtcAsync(RecipeSyncSettings settings, CancellationToken cancellationToken = default)
    {
        var lastSuccess = await recipeSyncRunRepository.GetLastSuccessfulAsync(cancellationToken);
        var lastAttempt = await recipeSyncRunRepository.GetLatestAsync(cancellationToken);

        // Aldrig kørt: nu. Ellers: første planlagte tidspunkt mindst 12 timer efter sidste succes - ligger
        // det i fortiden (appen var slukket), bliver ventetiden negativ, og der køres med det samme.
        var nextRunUtc = lastSuccess is null
            ? DateTime.UtcNow
            : GetNextScheduledUtc(DateTime.SpecifyKind(lastSuccess.StartedAt, DateTimeKind.Utc) + MinimumIntervalBetweenRuns, settings);

        if (lastAttempt is { Status: RecipeSyncStatus.Failed })
        {
            var retryAtUtc = DateTime.SpecifyKind(lastAttempt.StartedAt, DateTimeKind.Utc) + TimeSpan.FromMinutes(settings.RetryDelayMinutes);
            if (retryAtUtc > nextRunUtc)
            {
                nextRunUtc = retryAtUtc;
            }
        }

        return nextRunUtc;
    }

    private async Task<RecipeSyncStatus> RunAsync(CancellationToken cancellationToken)
    {
        var settings = RecipeSyncSettings.Load(configuration);
        await recipeSyncRunRepository.MarkInterruptedAsync(cancellationToken);
        var run = await recipeSyncRunRepository.StartAsync(cancellationToken);

        var result = new FinishRecipeSyncRunDto();
        var notes = new List<string>();
        logger.LogInformation("Opskrifts-sync fra Mambeno startet (kørsel {RunId})", run.Id);

        try
        {
            // Hent alt fra Mambeno FØR der ændres noget lokalt, så en fejl her aldrig efterlader en halv tilstand.
            var remoteCategories = await mambenoService.GetCategoriesAsync(cancellationToken);
            if (remoteCategories.Count == 0)
            {
                throw new InvalidOperationException("Mambeno returnerede ingen kategorier - kørslen er afbrudt, og intet er ændret.");
            }

            var index = await mambenoService.GetRecipeIndexAsync(cancellationToken);
            if (index.Entries.Count == 0)
            {
                throw new InvalidOperationException("Mambeno returnerede ingen opskrifter - kørslen er afbrudt, og intet er ændret.");
            }

            logger.LogInformation(
                "Mambeno har {CategoryCount} kategorier og {RecipeCount} opskrifter (oplyst: {ReportedTotal})",
                remoteCategories.Count, index.Entries.Count, index.ReportedTotal);

            var categoryResult = await categoryRepository.SyncFromSourceAsync(
                remoteCategories.Select(x => x.ToSourceCategoryDto()).ToList(), cancellationToken);
            result.CategoriesAdded = categoryResult.Added;
            result.CategoriesUpdated = categoryResult.Updated;

            var categories = await categoryRepository.GetSyncStatesAsync(cancellationToken);
            var recipes = await UpsertRecipesAsync(index, categories.Select(x => x.MambenoId).ToHashSet(), settings, result, cancellationToken);
            await DeleteMissingRecipesAsync(index, recipes, settings, result, notes, cancellationToken);
            await DeleteMissingCategoriesAsync(remoteCategories, categories, settings, result, notes, cancellationToken);

            result.Status = RecipeSyncStatus.Succeeded;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            result.Status = RecipeSyncStatus.Failed;
            notes.Add("Afbrudt fordi appen lukkede ned.");
            await FinishAsync(run.Id, result, notes);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Opskrifts-sync fra Mambeno fejlede (kørsel {RunId})", run.Id);
            result.Status = RecipeSyncStatus.Failed;
            notes.Add(ex.Message);
        }

        await FinishAsync(run.Id, result, notes);

        logger.LogInformation(
            "Opskrifts-sync {RunId} afsluttet med status {Status}: kategorier +{CategoriesAdded}/~{CategoriesUpdated}/-{CategoriesDeleted}, " +
            "opskrifter +{RecipesAdded}/~{RecipesUpdated}/-{RecipesDeleted}, genopfrisket {RecipesRefreshed}, kategori-tilknytninger ændret {LinksUpdated}",
            run.Id, result.Status,
            result.CategoriesAdded, result.CategoriesUpdated, result.CategoriesDeleted,
            result.RecipesAdded, result.RecipesUpdated, result.RecipesDeleted,
            result.RecipesRefreshed, result.RecipeCategoryLinksUpdated);

        return result.Status;
    }

    /// <summary>Henter og gemmer nye, ændrede og genopfriskede opskrifter og retter kategorierne på resten. Returnerer de lokale opskrifter fra før kørslen.</summary>
    private async Task<List<RecipeSyncStateDto>> UpsertRecipesAsync(
        MambenoRecipes.RecipeIndexDto index,
        HashSet<int> knownCategoryIds,
        RecipeSyncSettings settings,
        FinishRecipeSyncRunDto result,
        CancellationToken cancellationToken)
    {
        var states = await recipeRepository.GetSyncStatesAsync(cancellationToken);
        var local = states.ToDictionary(x => x.MambenoId);

        var newIds = index.Entries
            .Where(e => !local.ContainsKey(e.Id))
            .Select(e => e.Id)
            .ToList();
        var changedIds = index.Entries
            .Where(e => local.TryGetValue(e.Id, out var r) && r.SourceModifiedAt != RecipeSourceMapper.AsUtc(e.ModifiedGmt))
            .Select(e => e.Id)
            .ToHashSet();

        // Opskrifter uden billedlink hentes igen ved hver kørsel: de eksisterende får deres link ved første kørsel
        // efter opdateringen, og et billede, Mambeno tilføjer senere, kommer med. Bagefter er det kun få opskrifter.
        var indexIds = index.Entries.Select(e => e.Id).ToHashSet();
        var missingImageIds = states
            .Where(r => !r.HasImage && indexIds.Contains(r.MambenoId) && !changedIds.Contains(r.MambenoId))
            .Select(r => r.MambenoId)
            .ToHashSet();

        // Rullende genopfriskning: de længst siden hentede (uændrede) opskrifter hentes igen, så evt.
        // ændringer Mambeno ikke har stemplet med en ny ændringsdato også bliver fanget med tiden.
        var refreshIds = settings.RefreshPerRun <= 0
            ? []
            : states
                .Where(r => indexIds.Contains(r.MambenoId) && !changedIds.Contains(r.MambenoId) && !missingImageIds.Contains(r.MambenoId))
                .OrderBy(r => r.LastFetchedAt)
                .ThenBy(r => r.Id)
                .Take(settings.RefreshPerRun)
                .Select(r => r.MambenoId)
                .ToList();

        var toFetch = newIds.Concat(changedIds).Concat(missingImageIds).Concat(refreshIds).ToList();
        logger.LogInformation(
            "Henter detaljer for {FetchCount} opskrifter: {NewCount} nye, {ChangedCount} ændrede, {MissingImageCount} uden billede, {RefreshCount} til genopfriskning",
            toFetch.Count, newIds.Count, changedIds.Count, missingImageIds.Count, refreshIds.Count);

        var fetchedIds = new HashSet<int>();
        var processed = 0;
        var pageFallbacks = 0;
        var skipped = 0;

        await foreach (var batch in mambenoService.GetRecipeBatchesAsync(toFetch, cancellationToken))
        {
            var fetchedAt = DateTime.UtcNow;
            var sources = new List<SourceRecipeDto>();
            var featuredImageUrls = await GetFeaturedImageUrlsAsync(batch, cancellationToken);

            foreach (var dto in batch)
            {
                var ingredients = dto.Meta.RecipeIngredients;
                var instructions = dto.Meta.RecipeInstructions;

                if (ingredients is null || instructions is null)
                {
                    // WordPress returnerer null hvis bare én værdi ikke passer til feltets skema; de
                    // fulde data ligger så på selve opskriftssiden. Kun disse opskrifter koster et sidekald.
                    pageFallbacks++;
                    try
                    {
                        var page = await mambenoService.GetRecipePageDataAsync(dto.Link, cancellationToken);
                        ingredients ??= page.Ingredients;
                        instructions ??= page.Instructions;
                    }
                    catch (MambenoException ex)
                    {
                        logger.LogWarning(ex, "Kunne ikke hente opskriftssiden for Mambeno-opskrift {MambenoId} ({Url})", dto.Id, dto.Link);
                    }

                    if (ingredients is null || instructions is null)
                    {
                        // Gem hellere intet end en halv opskrift - den bliver forsøgt igen ved næste kørsel.
                        skipped++;
                        logger.LogWarning(
                            "Mambeno-opskrift {MambenoId} ({Url}) mangler {Missing} - springes over og prøves igen ved næste kørsel",
                            dto.Id, dto.Link, ingredients is null ? "ingredienser" : "fremgangsmåde");
                        continue;
                    }
                }

                if (!local.ContainsKey(dto.Id))
                {
                    result.RecipesAdded++;
                }
                else if (changedIds.Contains(dto.Id))
                {
                    result.RecipesUpdated++;
                }
                else
                {
                    // Uændrede opskrifter, der hentes igen for genopfriskningen eller for et manglende billedlink.
                    result.RecipesRefreshed++;
                }

                sources.Add(dto.ToSourceRecipeDto(ingredients, instructions, fetchedAt, featuredImageUrls.GetValueOrDefault(dto.FeaturedMedia)));
                fetchedIds.Add(dto.Id);
            }

            await recipeRepository.SaveFromSourceAsync(sources, cancellationToken);

            processed += batch.Count;
            logger.LogInformation("Opskrifts-sync: {Processed}/{Total} opskrifter behandlet", processed, toFetch.Count);
        }

        if (pageFallbacks > 0 || skipped > 0)
        {
            logger.LogInformation(
                "{PageFallbacks} opskrifter blev læst fra selve opskriftssiden; {Skipped} blev sprunget over",
                pageFallbacks, skipped);
        }

        // De opskrifter vi ikke hentede igen kan stadig have fået nye/fjernede kategorier - det kan ses
        // direkte i indekset, så det kræver ingen ekstra kald.
        var categoryChanges = new Dictionary<int, List<int>>();
        foreach (var entry in index.Entries)
        {
            if (fetchedIds.Contains(entry.Id) || !local.TryGetValue(entry.Id, out var state))
            {
                continue;
            }

            var wanted = entry.Categories.Where(knownCategoryIds.Contains).ToHashSet();
            if (!wanted.SetEquals(state.CategoryMambenoIds))
            {
                categoryChanges[state.Id] = [.. wanted];
            }
        }

        result.RecipeCategoryLinksUpdated = await recipeRepository.SetCategoriesFromSourceAsync(categoryChanges, cancellationToken);
        return states;
    }

    /// <summary>
    /// Fallback for billedlinket: har Yoast ikke lavet billeddata til en opskrift, men har den et udvalgt billede
    /// (featured_media), så hentes linket til billedfilen. Ét kald pr. batch og kun, når det mangler.
    /// </summary>
    private async Task<Dictionary<int, string>> GetFeaturedImageUrlsAsync(
        IReadOnlyList<MambenoRecipes.RecipeDto> batch,
        CancellationToken cancellationToken)
    {
        var mediaIds = batch
            .Where(r => r.FeaturedMedia > 0 && RecipeSourceMapper.ToImageUrl(r.YoastHeadJson) is null)
            .Select(r => r.FeaturedMedia)
            .Distinct()
            .ToList();
        if (mediaIds.Count == 0)
        {
            return [];
        }

        try
        {
            return await mambenoService.GetMediaUrlsAsync(mediaIds, cancellationToken);
        }
        catch (MambenoException ex)
        {
            // Opskrifterne gemmes uden billedlink og hentes igen ved næste kørsel.
            logger.LogWarning(ex, "Kunne ikke hente billedlinks for {Count} opskrifter uden Yoast-billede", mediaIds.Count);
            return [];
        }
    }

    private async Task DeleteMissingRecipesAsync(
        MambenoRecipes.RecipeIndexDto index,
        List<RecipeSyncStateDto> local,
        RecipeSyncSettings settings,
        FinishRecipeSyncRunDto result,
        List<string> notes,
        CancellationToken cancellationToken)
    {
        var remoteIds = index.Entries.Select(e => e.Id).ToHashSet();
        var candidates = local.Where(r => !remoteIds.Contains(r.MambenoId)).ToList();
        if (candidates.Count == 0)
        {
            return;
        }

        // Kontrol 1: indekset skal være komplet, ellers kan "mangler" bare betyde "ikke nået at hente".
        if (!index.IsComplete)
        {
            SkipDeletions(result, notes,
                $"Sletning af {candidates.Count} opskrifter sprunget over: opskriftslisten fra Mambeno var ufuldstændig " +
                $"({index.Entries.Count} af {index.ReportedTotal}). Prøves igen ved næste kørsel.");
            return;
        }

        // Kontrol 2: aldrig masse-sletning - langt flere forsvundne end normalt tyder på en fejl, ikke en ændring.
        var localCount = local.Count + result.RecipesAdded;
        var allowed = settings.GetAllowedDeletions(localCount);
        if (candidates.Count > allowed)
        {
            SkipDeletions(result, notes,
                $"Sletning sprunget over: {candidates.Count} af {localCount} opskrifter mangler hos Mambeno, men højst {allowed} må slettes pr. kørsel. " +
                "Tjek Mambeno manuelt; er sletningen korrekt, så hæv RecipeSync:MaxDeletionPercent midlertidigt.",
                isError: true);
            return;
        }

        // Kontrol 3: Mambeno skal for hver enkelt opskrift entydigt svare "findes ikke".
        foreach (var recipe in candidates)
        {
            if (await mambenoService.RecipeExistsAsync(recipe.MambenoId, cancellationToken))
            {
                logger.LogWarning("Mambeno-opskrift {MambenoId} manglede i listen, men findes stadig - beholdes", recipe.MambenoId);
                continue;
            }

            logger.LogInformation("Sletter opskrift {MambenoId} '{Title}', som ikke længere findes hos Mambeno", recipe.MambenoId, recipe.Title);
            if (await recipeRepository.DeleteAsync(recipe.Id, cancellationToken))
            {
                result.RecipesDeleted++;
            }
        }
    }

    private async Task DeleteMissingCategoriesAsync(
        List<MambenoCategories.CategoryDto> remoteCategories,
        List<CategorySyncStateDto> local,
        RecipeSyncSettings settings,
        FinishRecipeSyncRunDto result,
        List<string> notes,
        CancellationToken cancellationToken)
    {
        var remoteIds = remoteCategories.Select(c => c.Id).ToHashSet();
        var candidates = local.Where(c => !remoteIds.Contains(c.MambenoId)).ToList();
        if (candidates.Count == 0)
        {
            return;
        }

        var allowed = settings.GetAllowedDeletions(local.Count);
        if (candidates.Count > allowed)
        {
            SkipDeletions(result, notes,
                $"Sletning sprunget over: {candidates.Count} af {local.Count} kategorier mangler hos Mambeno, men højst {allowed} må slettes pr. kørsel.",
                isError: true);
            return;
        }

        foreach (var category in candidates)
        {
            if (await mambenoService.CategoryExistsAsync(category.MambenoId, cancellationToken))
            {
                logger.LogWarning("Mambeno-kategori {MambenoId} manglede i listen, men findes stadig - beholdes", category.MambenoId);
                continue;
            }

            logger.LogInformation("Sletter kategori {MambenoId} '{Name}', som ikke længere findes hos Mambeno", category.MambenoId, category.Name);
            if (await categoryRepository.DeleteAsync(category.Id, cancellationToken))
            {
                result.CategoriesDeleted++;
            }
        }
    }

    private void SkipDeletions(FinishRecipeSyncRunDto result, List<string> notes, string message, bool isError = false)
    {
        result.DeletionsSkipped = true;
        notes.Add(message);
        if (isError)
        {
            logger.LogError("{Message}", message);
        }
        else
        {
            logger.LogWarning("{Message}", message);
        }
    }

    private async Task FinishAsync(int runId, FinishRecipeSyncRunDto result, List<string> notes)
    {
        var message = string.Join(Environment.NewLine, notes);
        result.Message = message.Length == 0 ? null : message;

        try
        {
            // CancellationToken.None: status skal gemmes, også når appen er ved at lukke ned.
            await recipeSyncRunRepository.FinishAsync(runId, result, CancellationToken.None);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Kunne ikke gemme status for opskrifts-sync {RunId}", runId);
        }
    }

    private DateTime GetNextScheduledUtc(DateTime afterUtc, RecipeSyncSettings settings)
    {
        var timeZone = ResolveTimeZone(settings.TimeZone);
        var afterLocal = TimeZoneInfo.ConvertTimeFromUtc(afterUtc, timeZone);

        var candidate = afterLocal.Date + settings.DailyRunTime;
        if (candidate <= afterLocal)
        {
            candidate = candidate.AddDays(1);
        }

        if (timeZone.IsInvalidTime(candidate))
        {
            // Tidspunktet findes ikke den dag (sommertidsskift) - tag timen efter.
            candidate = candidate.AddHours(1);
        }

        return TimeZoneInfo.ConvertTimeToUtc(candidate, timeZone);
    }

    private TimeZoneInfo ResolveTimeZone(string timeZoneId)
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }
        catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            logger.LogWarning("Ukendt tidszone '{TimeZone}' i RecipeSync:TimeZone - bruger serverens lokale tidszone", timeZoneId);
            return TimeZoneInfo.Local;
        }
    }
}
