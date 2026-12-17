# Ingredients and pantry staples

The ingredients used in the recipes, with whether each is a pantry staple (normally already in a kitchen) or a grocery to buy. This is the `isStaple` on every ingredient in a recipe. The built-in rules decide it from the ingredient's name (see Pantry staples in the guide topic `recipes`), and the master key can correct it per ingredient. A correction wins over the rules and applies at once to the ingredient in every recipe, for all clients of the API and MCP.

## Fields
| Field | Meaning |
|---|---|
| `id` | Mambeno's ingredient id (integer). The same as `ingredientId` on the ingredients of a recipe. |
| `name` | The ingredient's name in Danish, without notes. If it is spelled in more than one way, the most used spelling. |
| `isStaple` | true = pantry staple, false = grocery to buy. The same value as on the ingredient in every recipe. |
| `isManual` | true if `isStaple` is a manual correction, false if the rules decide it. |
| `recipeCount` | Number of recipes that use the ingredient. |

## Rules
- The list holds the ingredients used in at least one recipe, the most used first. It changes with the nightly sync.
- `ingredients_search` and `ingredients_get_by_id` work with all keys. `ingredients_update` needs the master key, because a correction changes the answers for every client.
- `ingredients_update` with `{ "isStaple": true }` or `{ "isStaple": false }` saves a correction (`isManual` becomes true), also when it is the same as the rules say; then improved rules won't change it later. `{ "isStaple": null }` removes the correction, so the rules decide again.
- An ingredient that is no longer in any recipe gives 404, but its correction is kept and applies again if the ingredient comes back.
- What counts as a staple depends on the household. Confirm corrections with the user before you save them.

## Workflows
### Correct one ingredient
1. `ingredients_search` with `search` (the Danish name, e.g. "ris"): find the ingredient and its `id`. Or take `ingredientId` from a recipe's ingredient.
2. Confirm with the user, then `ingredients_update` with the `id` and `request` `{ "isStaple": true }` or `{ "isStaple": false }`.

### Review the most used ingredients
1. `ingredients_search` with `isManual` false and `pageSize` 50.
2. Suggest the ones you would change, and let the user confirm.
3. `ingredients_update` for each confirmed one.

The prompt `ingredients_review_staples` does the same.

### See all corrections
`ingredients_search` with `isManual` true.

## Example
`ingredients_search` with `{ "request": { "search": "smør", "pageSize": 1 } }` → `{ "items": [ { "id": 45, "name": "smør", "isStaple": true, "isManual": false, "recipeCount": 447 } ], "totalCount": 5, "page": 1, "pageSize": 1 }`. The numbers change as mambeno.dk adds recipes.
