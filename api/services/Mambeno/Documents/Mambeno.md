# Mambeno (service)

**Formål:** Læser kategorier og opskrifter fra mambeno.dk, så opskrifts-sync'en kan spejle dem i appens egen database.
**Brug det når:** opgaven skal hente fra Mambeno.
**Brug det ikke til:** at læse opskrifter i appens egen database (det er repositoriet `Recipes`) eller selve sync-algoritmen (det er manageren `RecipeSync`).
**Eksternt system og konfiguration:** Mambenos offentlige WordPress REST API (`/wp-json/wp/v2`, ingen login) og som fallback selve opskriftssiden (JSON-LD). Sektion `Mambeno` (`BaseUrl`, `UserAgent`, `RequestTimeoutSeconds`, `DelayBetweenRequestsMilliseconds`, `PageSize`, `MaxRetries`, `RetryBaseDelaySeconds`). Ingen secrets. Mønster: full.

## Metoder
| Metode | Endpoint | Beskrivelse |
|---|---|---|
| `GetCategoriesAsync()` | `GET wp-json/wp/v2/categories?per_page=…&page=…&_fields=id,name,slug,parent,count,yoast_head_json.og_image` | Alle kategorier, side for side, med linket til kategoriens billede. |
| `CategoryExistsAsync(int mambenoId)` | `GET wp-json/wp/v2/categories/{id}?_fields=id` | `true`, hvis kategorien stadig findes. `false` ved 404/401/403. |
| `GetRecipeIndexAsync()` | `GET wp-json/wp/v2/recipe?per_page=…&page=…&_fields=id,modified_gmt,categories` | Et let indeks over alle opskrifter med oplyst total, så kalderen kan se, om det er komplet. |
| `GetRecipeBatchesAsync(IReadOnlyCollection<int> mambenoIds)` | `GET wp-json/wp/v2/recipe?include=…&per_page=…` | Fulde opskrifter med linket til billedet, én batch pr. `PageSize` id'er, afleveret løbende (`IAsyncEnumerable`). Opskrifter, der ikke kan læses, udelades. |
| `RecipeExistsAsync(int mambenoId)` | `GET wp-json/wp/v2/recipe/{id}?_fields=id` | `true`, hvis opskriften stadig er offentlig. `false` ved 404/401/403. |
| `GetRecipePageDataAsync(string recipeUrl)` | `GET <opskriftens URL>` | Fallback: ingredienser og fremgangsmåde fra sidens JSON-LD, når WordPress returnerer `null` for dem. |
| `GetMediaUrlsAsync(IReadOnlyCollection<int> mediaIds)` | `GET wp-json/wp/v2/media?include=…&per_page=…&_fields=id,source_url` | Fallback for billedlinks: linket til billedfilen for opskrifternes `featured_media`, når Yoast ikke har et. Medier, der ikke findes, udelades. |

## Faldgruber
- Alle kald går gennem én statisk kø med `DelayBetweenRequestsMilliseconds` imellem, uanset antal scopes, så Mambeno ikke belastes.
- 408, 429 og 5xx prøves igen op til `MaxRetries` gange med stigende pause (`RetryBaseDelaySeconds`).
- WordPress returnerer `null` for et helt meta-felt, hvis én værdi ikke passer til feltets skema. Derfor de "lenient" JSON-convertere og fallbacken til opskriftssiden.
- **Billeder:** linket til et billede er Yoasts `yoast_head_json.og_image[0].url` (opskrifter og kategorier), som kommer med i de samme kald. Selve billedet hentes aldrig. `yoast_head_json` og `og_image` læses tolerant (`LenientObjectJsonConverter`, `LenientListJsonConverter`), så et skævt felt giver "intet billede" og ikke en sprunget opskrift. Har en kategori intet billede, mangler `og_image` helt. Enkelte opskrifter har `yoast_head_json: []`, selv om de har et udvalgt billede (`featured_media`). For dem hentes linket med `GetMediaUrlsAsync` (kun dem, der mangler, i ét kald pr. batch).
- Fejl kastes som `MambenoException` med den statuskode, appen skal svare med (se `GlobalExceptionHandler`).
