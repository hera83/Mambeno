# Recipes (manager)

**Formål:** Læser opskrifter og regner ingrediensmængderne om til et ønsket antal portioner, så API'et og MCP-delen regner ens. Laver også den læsevenlige ingredienslinje (`IngredientText`), som `RecipesMapper` lægger i feltet `text`, og afgør, om hver ingrediens er en basisvare (`StapleClassifier`, feltet `isStaple`).
**Brug det når:** en controller eller et MCP-tool skal hente eller søge opskrifter, med eller uden omregning til et antal portioner.
**Brug det ikke til:** opskrifts-sync'en (det er `IRecipeSyncManager`) eller til at skrive opskrifter (det er repositoriet `Recipes`).
**Bruger:** `IRecipeRepository` og `IConfiguration` (`Recipes:DefaultServings`).

## Metoder
| Metode | Beskrivelse |
|---|---|
| `GetByIdAsync(int id, int? servings)` | Én opskrift, eller `null`. Hver ingrediens har `IsStaple` fra `StapleClassifier`. Mængderne er regnet om til `servings`, eller til `Recipes:DefaultServings`, når `servings` er `null`, og standarden er sat. |
| `SearchAsync(SearchRecipesDto search, int? servings)` | Søger som repositoriet. Hver opskrift på siden har `IsStaple` og er regnet om på samme måde som i `GetByIdAsync`. |

`Recipes:DefaultServings` læses ved hvert kald. 0, tom eller en værdi uden for 1-100 betyder opskriftens eget antal (standard).

## Hjælpeklasser
- `RecipeScaler` (ren, statisk): `ScaleTo(RecipeDto recipe, int servings)` regner en opskrift om, `RoundScaled(double quantity, string unit, string name)` afrunder en omregnet mængde af en ingrediens, `IsWholeItem(string unit, string name)` fortæller, om ingrediensen kun findes i hele stk, `RoundForKitchen(double quantity, string unit)` afrunder en mængde efter enheden, og `FormatAmount(double quantity)` skriver mængden som tekst ("2.5"). `MinServings` og `MaxServings` (1-100) er grænserne, som RequestDto'erne validerer.
- `IngredientText` (ren, statisk): `Format(RecipeIngredientDto ingredient)` laver hele linjen til visning ("2½ dl mælk", "1,2 kg hakket oksekød", "3 dåser hakkede tomater", "salt"). `FormatNumber(double value)` skriver et tal med ¼ ½ ¾ eller decimalkomma, `TryParseRange(string amount, …)` læser et interval som "1-2", og `NormalizeUnit(string unit)` giver enhedens korte form (gram → g, Stk → stk).

- `StapleClassifier` (ren, statisk): `IsStaple(string? name)` afgør ud fra navnet uden Mambenos note (`IngredientName`), om ingrediensen er en basisvare. Se reglerne nedenfor.

## Regler for basisvarer (`isStaple`)
- En basisvare findes normalt allerede i et køkken og købes ikke til den enkelte opskrift. Alt andet er en indkøbsvare.
- Navnet læses som en dansk navneforbindelse: alt fra det første forholdsord (`i`, `til`, `med`, `m.`, `på`, `uden`, `fra`, `af`, `efter`, `som`) tæller ikke ("tun i olie" = tun, "olie til friture" = olie). "X eller Y" (også "el.", "ell." og komma) er alternativer, og én basisvare er nok. Det sidste ord i et alternativ er hovedordet.
- Hovedordet er en basisvare, når det står i `StapleWords` (salt, peber, krydderier, hvidløg, smør, olie, bagning, saucer på flaske, vand, køkkenartikler …), ender på en endelse i `StapleSuffixes` (olie, eddike, mel, sukker, salt, bouillon, fond, sennep, honning, vand, krydderi), eller er en krydderurt i `Herbs` med "tørret"/"tørrede"/"stødt"/"stødte" foran. `StaplePhrases` har basisvarer i flere ord ("garam masala").
- Altid en indkøbsvare: "frisk", "friske", "fersk", "ferske", "syltet" eller "syltede" foran hovedordet, en skåret form ("i tern", "i skiver", "i strimler", "i stykker", "i både", fx "paprika i strimler"), og ordene i `NotStapleWords` (karamel, krymmel, kokosmel, mandelmel, danskvand …).
- Flaget sættes før omregningen, og `RecipeScaler` bevarer det sammen med `IngredientId` og `IngredientName`.

## Regler for omregningen
- Faktoren er ønsket antal / opskriftens `Servings`. `Servings` sættes til det ønskede antal, og `OriginalServings` og `ServingsDescription` er uændrede.
- Kun ingredienser med en mængde (`Quantity` > 0) regnes om. `Amount` bliver den afrundede mængde som tekst, og `Unit` er uændret. Den læsevenlige form står i `text` ("2½ dåser").
- Et interval som "1-2" (`Quantity` er den ene ende) regnes om i begge ender ("1.5-3"). Bliver enderne ens, står der ét tal.
- Ting, der kun findes i hele stk, rundes til nærmeste hele med halve opad og mindst 1: alt i `fed` og `skive`/`skiver`, og med enheden `stk`, ingen eller `æg` navne med æg, æggeblommer, æggehvider, boller, pitabrød, naanbrød, pølsebrød, tortillas, tarteletter, pølser, frikadeller og miniflutes. Æg skal stå som eget ord, så "æggesalat", "pålæg" og "påskeæg" ikke rammes.
- En opskrift uden antal portioner, eller hvor antallet allerede er det ønskede, returneres uændret (samme objekt).
- Afrunding med midtpunkter opad (`MidpointRounding.AwayFromZero`) og aldrig ned til 0:
  - `gram`, `g`, `ml`: under 10 til hele, under 100 til nærmeste 5, ellers til nærmeste 10.
  - `kg`, `kilo`, `l`, `liter`: under 1 til nærmeste 0,05, ellers til nærmeste 0,1.
  - Alle andre enheder: under 1 til nærmeste ¼, under 10 til nærmeste ½, ellers til hele.

## Regler for den læsevenlige linje (`text`)
- Mængde, enhed og navn med mellemrum imellem. Uden mængde, eller med mængden 0 ("efter smag"), er linjen kun navnet.
- Tal med ¼, ½ og ¾ og ellers decimalkomma med højst to decimaler.
- 1000 g eller mere som kg, når det er hele 100 eller 250 g (1200 g → "1,2 kg", 1250 g → "1¼ kg", men "1050 g"). Det samme for ml → l. 10 dl eller mere som l, under 1 l som dl og under 1 kg som g.
- Enheden i kort form (gram → g, kilo → kg, liter → l, Stk/stykker → stk) og bøjet efter antallet fra 2 (dåse/dåser, skive/skiver, terning/terninger, helt/hele …). En enhed, der er det samme som navnet, udelades ("5 æg").
- Navnet bøjes ikke, så "stk" står med ("2 stk agurk").

## Faldgruber
- Mambenos 4 portioner er oftest "2 voksne og 2 børn" (`ServingsDescription`). Én portion svarer til én person, men voksne spiser mere end børn.
- Bagværk har ofte 4 portioner, selv om `ServingsDescription` siger fx "12 stk.". Omregningen er stadig forholdsmæssigt rigtig (5 portioner giver 1,25 gange så meget).
- Mængder som "1-2" har kun ét tal i `Quantity`. Omregningen læser derfor intervallet fra `Amount`.
- `StapleClassifier` er en vurdering ud fra navnet og kan tage fejl i grænsetilfælde (fx hvidløg og smør er basisvarer, løg, gær, ris og pasta indkøbsvarer). Ret listerne i klassen og testene i `.tests/api.tests/StapleClassifierTests.cs` sammen.
- `text` laves i `RecipesMapper` ud fra den (evt. omregnede) ingrediens. Den findes ikke i repositoriets eller managerens Dtos.
- Tider, trin og tip regnes ikke om, heller ikke mængder, der står i trinenes tekst.
