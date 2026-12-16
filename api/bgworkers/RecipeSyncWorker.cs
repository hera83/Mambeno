using api.Managers.RecipeSync;
using api.Managers.RecipeSync.Interfaces;

namespace api.BgWorkers;

/// <summary>
/// Kører opskrifts-sync'en (<see cref="IRecipeSyncManager"/>) én gang i døgnet på <see cref="RecipeSyncSettings.DailyRunTime"/>.
/// Har databasen aldrig været synkroniseret (eller er et tidspunkt blevet sprunget over, fx fordi appen
/// var slukket), kører den med det samme. Fejler en kørsel, prøves igen efter <see cref="RecipeSyncSettings.RetryDelayMinutes"/>.
/// Tidsplanen udledes af RecipeSyncRuns-tabellen, så den overlever genstarter.
/// </summary>
public class RecipeSyncWorker(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<RecipeSyncWorker> logger) : BackgroundService
{
    private static readonly TimeSpan StartupDelay = TimeSpan.FromSeconds(30);

    // Vågn mindst så ofte op og regn tidsplanen igen (robust over for sommertid, dvale og ændret konfiguration).
    private static readonly TimeSpan MaxSleep = TimeSpan.FromHours(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(StartupDelay, stoppingToken);

            DateTime? announcedRunUtc = null;
            while (!stoppingToken.IsCancellationRequested)
            {
                var settings = RecipeSyncSettings.Load(configuration);
                if (!settings.Enabled)
                {
                    logger.LogInformation("Opskrifts-sync er slået fra (RecipeSync:Enabled = false); workeren stopper");
                    return;
                }

                TimeSpan wait;
                try
                {
                    // Ét scope pr. gennemløb. Det lukkes, før workeren venter.
                    await using var scope = scopeFactory.CreateAsyncScope();
                    var recipeSyncManager = scope.ServiceProvider.GetRequiredService<IRecipeSyncManager>();

                    var nextRunUtc = await recipeSyncManager.GetNextRunUtcAsync(settings, stoppingToken);
                    wait = nextRunUtc - DateTime.UtcNow;
                    if (wait <= TimeSpan.Zero)
                    {
                        // Fejl i selve kørslen gemmes på kørslen og kastes ikke.
                        await recipeSyncManager.SyncAsync(stoppingToken);
                        continue;
                    }

                    if (announcedRunUtc != nextRunUtc)
                    {
                        logger.LogInformation("Næste opskrifts-sync fra Mambeno: {NextRunUtc:u}", nextRunUtc);
                        announcedRunUtc = nextRunUtc;
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    // Fanger kun fejl uden for selve kørslen (fx databasen kunne ikke læses).
                    logger.LogError(ex, "Opskrifts-sync kunne ikke startes; prøver igen om {RetryDelayMinutes} min.", settings.RetryDelayMinutes);
                    wait = TimeSpan.FromMinutes(settings.RetryDelayMinutes);
                }

                await Task.Delay(wait < MaxSleep ? wait : MaxSleep, stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Forventet når appen lukker ned.
        }
    }
}
