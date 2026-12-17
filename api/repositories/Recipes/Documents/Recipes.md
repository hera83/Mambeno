# Recipes (repository)

**Formål:** Opskrifterne spejlet fra Mambeno med ingredienser, trin og kategori-tilknytninger. Læsningen bygger opskriften i den form, API'et viser den.
**Brug det når:** opgaven skal søge i, hente eller synkronisere opskrifter i appens egen database.
**Brug det ikke til:** at hente opskrifter fra Mambeno (det er `IMambenoService`) eller selve sync-algoritmen (det er `IRecipeSyncManager`).
**Tabeller/filer:** `Recipes`, `RecipeIngredients`, `RecipeSteps`, `RecipeCategories` (join til `Categories`)

## Metoder
| Metode | Beskrivelse |
|---|---|
| `SearchAsync(SearchRecipesDto search)` | Søger med alle filtre kombineret (AND): fritekst (titel, beskrivelse, tip, kategori, ingrediens), kategorinavn, kategori-id, sværhedsgrad (giver altid ingen resultater), samlet tid (opskrifter uden tid udelades), ingredienser (alle skal matche) og ændret siden. Sorterer efter titel, ændringsdato eller samlet tid. Siden rettes til mindst 1 og sidestørrelsen til 1-200. |
| `GetByIdAsync(int id)` | Én opskrift, eller `null`. |
| `GetIngredientsAsync()` | Alle ingredienser på tværs af opskrifterne (`IngredientUsageDto`): Mambenos ingrediens-id, navnet (den stavemåde, flest linjer bruger) og antal opskrifter (en opskrift tæller én gang). Linjer uden ingrediens-id er ikke med. Sorteret efter id. Bruges af `IIngredientManager`. |
| `GetIngredientAsync(int ingredientId)` | Én ingrediens som i `GetIngredientsAsync`, eller `null`, hvis ingen opskrift har den. |
| `GetSyncStatesAsync()` | Id, Mambeno-id, titel, ændringsdato, hentetidspunkt, om der er et billedlink, og kategoriernes Mambeno-id'er for alle opskrifter. Bruges af opskrifts-sync'en. |
| `SaveFromSourceAsync(IReadOnlyList<SourceRecipeDto> recipes)` | Opretter eller overskriver opskrifterne (matchet på Mambeno-id) inkl. billedlink, ingredienser, trin og kategorier. Returnerer antal oprettede. Én batch = én `SaveChanges`, og change trackeren ryddes bagefter. |
| `SetCategoriesFromSourceAsync(IReadOnlyDictionary<int, List<int>> categoryMambenoIdsByRecipeId)` | Sætter kategorierne (Mambeno-id'er) for de givne opskrifter (lokale id'er). Returnerer antal ændrede. |
| `DeleteAsync(int id)` | Sletter opskriften med ingredienser, trin og tilknytninger. `true`, hvis rækken fandtes. |

## Faldgruber
- Den primære kategori er den med færrest opskrifter (den mest specifikke), og derefter efter navn.
- Ingrediensnoter med `[mambeno-recipe-link id="…"]` bliver til `LinkedRecipeId` (lokalt id), og resten af noten sættes efter navnet. `IngredientName` er navnet uden noten, og `IngredientId` er Mambenos ingrediens-id (kolonnen `MambenoIngredientId`), som er det samme i alle opskrifter.
- `RecipeIngredientDto.IsStaple` sættes ikke af repositoriet (altid `false` herfra). `IRecipeManager` sætter det ud fra de manuelle rettelser (`IIngredientClassificationRepository`) og ellers `StapleClassifier`.
- Ingredienserne er ikke en tabel for sig. `GetIngredientsAsync` grupperer `RecipeIngredients` efter `MambenoIngredientId` med to forespørgsler (antal opskrifter pr. id og antal linjer pr. stavemåde).
- Id'erne er heltal og en del af API'et (som i Mors Opskrifter). `MambenoId` bruges kun til sync.
- `ImageUrl` er kun et link til billedet på mambeno.dk (selve billedet kopieres aldrig) og er `null`, når Mambeno ikke har et billede. API'et viser så linket til standardbilledet.
- `RecipeDto.Servings` og `OriginalServings` er ens, når opskriften kommer fra repositoriet. Omregning til et andet antal portioner sker i `IRecipeManager` (`managers/Recipes/`), som controllere og MCP-tools bruger i stedet for repositoriet.
