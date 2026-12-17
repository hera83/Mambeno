# Recipes (manager)

**Formål:** Læser opskrifter og regner ingrediensmængderne om til et ønsket antal portioner, så API'et og MCP-delen regner ens.
**Brug det når:** en controller eller et MCP-tool skal hente eller søge opskrifter, med eller uden omregning til et antal portioner.
**Brug det ikke til:** opskrifts-sync'en (det er `IRecipeSyncManager`) eller til at skrive opskrifter (det er repositoriet `Recipes`).
**Bruger:** `IRecipeRepository`.

## Metoder
| Metode | Beskrivelse |
|---|---|
| `GetByIdAsync(int id, int? servings)` | Én opskrift, eller `null`. Er `servings` sat, er mængderne regnet om til det antal portioner. |
| `SearchAsync(SearchRecipesDto search, int? servings)` | Søger som repositoriet. Er `servings` sat, er hver opskrift på siden regnet om. |

## Hjælpeklasser
- `RecipeScaler` (ren, statisk): `ScaleTo(RecipeDto recipe, int servings)` regner en opskrift om, `RoundForKitchen(double quantity, string unit)` afrunder en mængde efter enheden, og `FormatAmount(double quantity)` skriver mængden som tekst ("2.5"). `MinServings` og `MaxServings` (1-100) er grænserne, som RequestDto'erne validerer.

## Regler for omregningen
- Faktoren er ønsket antal / opskriftens `Servings`. `Servings` sættes til det ønskede antal, og `OriginalServings` og `ServingsDescription` er uændrede.
- Kun ingredienser med en mængde (`Quantity` > 0) regnes om. `Amount` bliver den afrundede mængde som tekst, og `Unit` bøjes ikke ("2.5 dåse").
- En opskrift uden antal portioner, eller hvor antallet allerede er det ønskede, returneres uændret (samme objekt).
- Afrunding med midtpunkter opad (`MidpointRounding.AwayFromZero`) og aldrig ned til 0:
  - `gram`, `g`, `ml`: under 10 til hele, under 100 til nærmeste 5, ellers til nærmeste 10.
  - `kg`, `kilo`, `l`, `liter`: under 1 til nærmeste 0,05, ellers til nærmeste 0,1.
  - Alle andre enheder: under 1 til nærmeste ¼, under 10 til nærmeste ½, ellers til hele.

## Faldgruber
- Mambenos 4 portioner er oftest "2 voksne og 2 børn" (`ServingsDescription`). Én portion svarer til én person, men voksne spiser mere end børn.
- Bagværk har ofte 4 portioner, selv om `ServingsDescription` siger fx "12 stk.". Omregningen er stadig forholdsmæssigt rigtig (5 portioner giver 1,25 gange så meget).
- Mængder som "1-2" har kun ét tal i `Quantity`, så en omregnet linje mister intervallet.
- Tider, trin og tip regnes ikke om, heller ikke mængder, der står i trinenes tekst.
