# Ingredients (manager)

**Formål:** Oversigten over ingredienserne i opskrifterne, og om hver er en basisvare (feltet `isStaple`), og de manuelle rettelser af det. Reglerne ligger i `StapleClassifier`, og en rettelse vinder over dem i alle opskrifter, både i API'et og i MCP-delen.
**Brug det når:** en controller eller et MCP-tool skal vise ingredienserne med deres klassificering eller rette en ingrediens til basisvare eller indkøbsvare.
**Brug det ikke til:** opskrifterne selv (det er `IRecipeManager`, som også sætter `isStaple` på opskrifternes ingredienser).
**Bruger:** `IRecipeRepository` (`GetIngredientsAsync`, `GetIngredientAsync`) og `IIngredientClassificationRepository` (rettelserne).

## Metoder
| Metode | Beskrivelse |
|---|---|
| `SearchAsync(SearchIngredientsDto search)` | Alle ingredienser, der findes i mindst én opskrift, med `IsStaple`, `IsManual` og `RecipeCount`. Filtre (AND): tekst i navnet (uden forskel på store og små bogstaver), `IsStaple` og `IsManual`. Sorteret efter antal opskrifter (flest først), navn og id. Siden rettes til mindst 1 og sidestørrelsen til 1-500 (`MaxPageSize`). |
| `GetByIdAsync(int id)` | Én ingrediens med klassificeringen, eller `null`, hvis ingen opskrift har den. |
| `UpdateAsync(int id, bool? isStaple)` | `true`/`false` gemmer en rettelse (også når den er den samme som reglerne), `null` sletter rettelsen, så reglerne gælder igen. Returnerer ingrediensen, som den er nu, eller `null`, hvis ingen opskrift har den. Så gemmes intet. |

`ClassifiedIngredientDto` har `Id` (Mambenos ingrediens-id), `Name`, `IsStaple`, `IsManual` og `RecipeCount`.

## Hjælpeklasser
- `StapleClassifier` (ren, statisk): `IsStaple(string? name)` afgør efter reglerne nedenfor ud fra navnet uden Mambenos note, om ingrediensen er en basisvare. `IsStaple(int? ingredientId, string? name, IReadOnlyDictionary<int, bool> corrections)` bruger rettelsen for id'et, hvis der er en, og ellers reglerne. Bruges af både `IngredientManager` og `RecipeManager`, så oversigten og opskrifterne altid viser det samme.

## Regler for basisvarer (`StapleClassifier`)
- En basisvare findes normalt allerede i et køkken og købes ikke til den enkelte opskrift. Alt andet er en indkøbsvare.
- Navnet læses som en dansk navneforbindelse: alt fra det første forholdsord (`i`, `til`, `med`, `m.`, `på`, `uden`, `fra`, `af`, `efter`, `som`) tæller ikke ("tun i olie" = tun, "olie til friture" = olie). "X eller Y" (også "el.", "ell." og komma) er alternativer, og én basisvare er nok. Det sidste ord i et alternativ er hovedordet.
- Hovedordet er en basisvare, når det står i `StapleWords` (salt, peber, krydderier, hvidløg, smør, olie, bagning, saucer på flaske, vand, køkkenartikler …), ender på en endelse i `StapleSuffixes` (olie, eddike, mel, sukker, salt, bouillon, fond, sennep, honning, vand, krydderi), eller er en krydderurt i `Herbs` med "tørret"/"tørrede"/"stødt"/"stødte" foran. `StaplePhrases` har basisvarer i flere ord ("garam masala").
- Altid en indkøbsvare: "frisk", "friske", "fersk", "ferske", "syltet" eller "syltede" foran hovedordet, en skåret form ("i tern", "i skiver", "i strimler", "i stykker", "i både", fx "paprika i strimler"), og ordene i `NotStapleWords` (karamel, krymmel, kokosmel, mandelmel, danskvand …).

## Faldgruber
- Ingredienserne er ikke en tabel. De er linjerne i `RecipeIngredients` grupperet efter Mambenos ingrediens-id, så listen følger sync'en. Godt 1.700 ingredienser, så filtrering, sortering og sider sker i hukommelsen.
- En rettelse gælder ingrediens-id'et, ikke navnet. Har ingrediensen flere stavemåder, gælder den dem alle.
- Reglerne kan tage fejl i grænsetilfælde (fx er hvidløg og smør basisvarer, løg, gær, ris og pasta indkøbsvarer). Ret én ingrediens med `UpdateAsync`, og ret selve reglerne i `StapleClassifier` sammen med `.tests/api.tests/StapleClassifierTests.cs`.
- En gemt rettelse beskytter ingrediensen mod senere ændringer i reglerne. `UpdateAsync` med `null` giver reglerne kontrollen tilbage.
