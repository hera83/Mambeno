# RecipeSync (manager)

**Formål:** Spejler Mambenos kategorier og opskrifter ind i appens egen database og holder styr på tidsplanen for kørslerne.
**Brug det når:** opgaven skal køre opskrifts-sync'en eller vide, hvornår den næste kørsel er.
**Brug det ikke til:** at læse opskrifter eller kategorier (det er repositoriet `Recipes` eller `Categories`) eller til enkeltkald mod Mambeno (det er servicen `Mambeno`).
**Bruger:** `ICategoryRepository`, `IRecipeRepository`, `IRecipeSyncRunRepository`, `IMambenoService` og sektionen `RecipeSync` i konfigurationen (`RecipeSyncSettings`).

## Metoder
| Metode | Beskrivelse |
|---|---|
| `SyncAsync()` | Én kørsel: kategorier og opskriftsindeks hentes først, derefter oprettes/opdateres kategorier, nye/ændrede/genopfriskede opskrifter hentes og gemmes batch for batch, kategori-tilknytninger rettes fra indekset, og forsvundne opskrifter og kategorier slettes bag tre kontroller (komplet indeks, sikkerhedsgrænse og bekræftelse pr. række). Returnerer kørslens status. Fejl gemmes på kørslen i `RecipeSyncRuns`, og kun annullering kastes videre. To kørsler kan aldrig overlappe. |
| `GetNextRunUtcAsync(RecipeSyncSettings settings)` | Hvornår næste kørsel skal starte (UTC): nu, hvis der aldrig er kørt, ellers første `DailyRunTime` (i `TimeZone`) mindst 12 timer efter sidste succes, og efter en fejl tidligst `RetryDelayMinutes` efter forsøget. |

## Hjælpeklasser
- `RecipeSyncSettings`: sektionen `RecipeSync` (`Enabled`, `DailyRunTime`, `TimeZone`, `RetryDelayMinutes`, `MaxDeletionPercent`, `MaxDeletionsAlwaysAllowed`, `RefreshPerRun`, `MaxDataAgeDays`) og sikkerhedsgrænsen for sletninger.
- `HtmlText`: gør Mambenos HTML-felter til ren tekst med linjeskift.
- `Mappers/RecipeSourceMapper`: Mambenos WordPress-format → repositoriernes `SourceCategoryDto` og `SourceRecipeDto`.

## Faldgruber
- Workeren kalder `SyncAsync` én gang i døgnet. Sæt `RecipeSync:Enabled=false` under lokal test, ellers starter en kørsel mod mambeno.dk 30 sekunder efter opstart.
- En opskrift, hvor Mambeno hverken leverer ingredienser eller fremgangsmåde (heller ikke fra opskriftssiden), springes over og prøves igen ved næste kørsel.
- Ikoner på kategorier sættes aldrig af sync'en.
