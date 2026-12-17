# IngredientClassifications (repository)

**Formål:** De manuelle rettelser af, om en ingrediens er en basisvare. Uden en rettelse afgør reglerne i `StapleClassifier` det (`managers/Ingredients/`).
**Brug det når:** opgaven skal læse, gemme eller fjerne en manuel rettelse.
**Brug det ikke til:** listen over ingredienser og hvor mange opskrifter de er i (det er `IRecipeRepository.GetIngredientsAsync`), eller til at afgøre, om en ingrediens er en basisvare (det gør `IIngredientManager` og `IRecipeManager`, som kombinerer rettelserne med reglerne).
**Tabeller/filer:** `IngredientClassifications`

## Metoder
| Metode | Beskrivelse |
|---|---|
| `GetByIdsAsync(IReadOnlyCollection<int> ids)` | Rettelserne for de givne ingrediens-id'er (én forespørgsel). Id'er uden rettelse er ikke med. Bruges af `RecipeManager` til ingredienserne i de opskrifter, den returnerer. |
| `GetAllAsync()` | Alle rettelser sorteret efter id. |
| `SetAsync(int id, bool isStaple)` | Opretter eller retter rettelsen og returnerer den. Sætter `UpdatedAt` (og `CreatedAt` ved oprettelse). |
| `DeleteAsync(int id)` | Sletter rettelsen, så reglerne gælder igen. `true`, hvis der var en. |

## Faldgruber
- Id'et er Mambenos ingrediens-id (`RecipeIngredients.MambenoIngredientId`), ikke en autonummerering. Der er ingen fremmednøgle, for ingredienserne er ikke en tabel for sig. Kalderen tjekker, at ingrediensen findes i en opskrift, før den gemmer.
- En rettelse bliver liggende, hvis ingrediensen forsvinder fra alle opskrifter ved en sync, og gælder igen, hvis den kommer tilbage.
- Tabellen arver ikke `EntityBase` (heltals-id fra Mambeno), så repositoriet sætter selv `CreatedAt` og `UpdatedAt`.
