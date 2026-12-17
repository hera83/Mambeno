# RecipeSync (manager)

**Formål:** Spejler Mambenos kategorier og opskrifter ind i appens egen database og holder styr på tidsplanen for kørslerne.
**Brug det når:** opgaven skal køre opskrifts-sync'en eller vide, hvornår den næste kørsel er.
**Brug det ikke til:** at læse opskrifter eller kategorier (det er repositoriet `Recipes` eller `Categories`) eller til enkeltkald mod Mambeno (det er servicen `Mambeno`).
**Bruger:** `ICategoryRepository`, `IRecipeRepository`, `IRecipeSyncRunRepository`, `IMambenoService` og sektionen `RecipeSync` i konfigurationen (`RecipeSyncSettings`).

## Metoder
| Metode | Beskrivelse |
|---|---|
| `SyncAsync()` | Én kørsel: kategorier og opskriftsindeks hentes først, derefter oprettes/opdateres kategorier (inkl. billedlink), nye/ændrede/genopfriskede opskrifter og opskrifter uden billedlink hentes og gemmes batch for batch, kategori-tilknytninger rettes fra indekset, og forsvundne opskrifter og kategorier slettes bag tre kontroller (komplet indeks, sikkerhedsgrænse og bekræftelse pr. række). Returnerer kørslens status. Fejl gemmes på kørslen i `RecipeSyncRuns`, og kun annullering kastes videre. To kørsler kan aldrig overlappe. |
| `GetNextRunUtcAsync(RecipeSyncSettings settings)` | Hvornår næste kørsel skal starte (UTC): nu, hvis der aldrig er kørt, ellers første `DailyRunTime` (i `TimeZone`) mindst 12 timer efter sidste succes, og efter en fejl tidligst `RetryDelayMinutes` efter forsøget. |

## Hjælpeklasser
- `RecipeSyncSettings`: sektionen `RecipeSync` (`Enabled`, `DailyRunTime`, `TimeZone`, `RetryDelayMinutes`, `MaxDeletionPercent`, `MaxDeletionsAlwaysAllowed`, `RefreshPerRun`, `MaxDataAgeDays`) og sikkerhedsgrænsen for sletninger.
- `HtmlText`: gør Mambenos HTML-felter til ren tekst med linjeskift.
- `Mappers/RecipeSourceMapper`: Mambenos WordPress-format → repositoriernes `SourceCategoryDto` og `SourceRecipeDto`. `ToImageUrl` tager billedlinket fra Yoasts `og_image` og ellers fra opskriftens udvalgte billede (`featured_media`, hentet med `IMambenoService.GetMediaUrlsAsync`), men kun et absolut http(s)-link på højst 1000 tegn.

## Faldgruber
- Workeren kalder `SyncAsync` én gang i døgnet. Sæt `RecipeSync:Enabled=false` under lokal test, ellers starter en kørsel mod mambeno.dk 30 sekunder efter opstart.
- En opskrift, hvor Mambeno hverken leverer ingredienser eller fremgangsmåde (heller ikke fra opskriftssiden), springes over og prøves igen ved næste kørsel.
- Ikoner på kategorier sættes aldrig af sync'en.
- **Billeder:** kun linket gemmes, aldrig selve billedet. Opskrifter uden billedlink hentes igen ved hver kørsel (de tæller som genopfrisket). Første kørsel efter opdateringen til billedlinks (step 11) henter derfor alle opskrifter én gang, og derefter kun de få uden billede. Kategorierne hentes alle ved hver kørsel og får linket med det samme. Har Yoast ikke lavet billeddata til en opskrift (`yoast_head_json: []`), men har den et udvalgt billede, så hentes linket til billedfilen i ét ekstra kald pr. batch, og kun for de opskrifter, der mangler det. Fejler det kald, gemmes opskrifterne uden link og prøves igen ved næste kørsel.
