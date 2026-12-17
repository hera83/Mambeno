# Categories (repository)

**Formål:** Opskriftskategorierne, spejlet fra Mambeno (WordPress-kategorier som "Aftensmad" og "Gæstemad").
**Brug det når:** opgaven skal læse kategorier eller synkronisere dem fra Mambeno.
**Brug det ikke til:** at hente kategorier fra Mambeno (det er `IMambenoService`) eller opskrifternes kategori-tilknytninger (det er `IRecipeRepository`).
**Tabeller/filer:** `Categories` (+ join-tabellen `RecipeCategories`, som slettes med kategorien)

## Metoder
| Metode | Beskrivelse |
|---|---|
| `GetAllAsync()` | Alle kategorier sorteret efter navn (uden forskel på store og små bogstaver) med antal opskrifter og billedlink. |
| `GetByIdAsync(int id)` | Én kategori, eller `null`. |
| `GetSyncStatesAsync()` | Id, Mambeno-id og navn for alle kategorier. Bruges af opskrifts-sync'en. |
| `SyncFromSourceAsync(IReadOnlyList<SourceCategoryDto> categories)` | Opretter nye og opdaterer navn, slug, billedlink og forælder ud fra Mambeno. Sletter ikke. Returnerer antal oprettede og ændrede. |
| `DeleteAsync(int id)` | Sletter kategorien. Underkategorier bliver topkategorier, og opskrifternes tilknytninger slettes. `true`, hvis rækken fandtes. |

## Faldgruber
- `Icon` sættes aldrig af sync'en, så det kan vedligeholdes manuelt. API'et viser `cookie`, når det er tomt.
- `ImageUrl` er kun et link til billedet på mambeno.dk (selve billedet kopieres aldrig) og er `null`, når Mambeno ikke har et billede. API'et viser så linket til standardbilledet.
- Id'erne er heltal og en del af API'et (som i Mors Opskrifter). `MambenoId` er Mambenos id og bruges kun til at matche ved sync.
