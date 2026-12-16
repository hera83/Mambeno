using api.Data.Models;

namespace api.Managers.RecipeSync.Interfaces;

public interface IRecipeSyncManager
{
    /// <summary>
    /// Synkroniserer kategorier og opskrifter fra Mambeno til databasen: tilføjer nye, opdaterer ændrede og
    /// sletter forsvundne (bag flere sikkerhedskontroller). Fejl kastes ikke, men gemmes på kørslen i
    /// RecipeSyncRuns, og status returneres. Kun annullering kastes videre.
    /// </summary>
    Task<RecipeSyncStatus> SyncAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Hvornår næste kørsel skal starte (UTC), udledt af RecipeSyncRuns, så tidsplanen overlever genstarter:
    /// nu, hvis der aldrig er kørt. Ellers det første planlagte tidspunkt mindst 12 timer efter sidste succes,
    /// og efter en fejl tidligst <see cref="RecipeSyncSettings.RetryDelayMinutes"/> efter forsøget.
    /// </summary>
    Task<DateTime> GetNextRunUtcAsync(RecipeSyncSettings settings, CancellationToken cancellationToken = default);
}
