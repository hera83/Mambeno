# Recipes

The recipes from mambeno.dk, with ingredients, steps, servings, times and categories. All texts are in Danish. The recipes are read-only: they can only be changed at mambeno.dk and are updated by the nightly sync.

## Fields
| Field | Meaning |
|---|---|
| `id` | The recipe's id (integer). |
| `title` | The title. |
| `categoryId`, `category`, `categoryIcon` | The primary (most specific) category. |
| `prepTimeMinutes` | Hands-on time ("Køkkentid") in minutes. 0 if not specified. |
| `cookTimeMinutes` | Waiting time ("Ventetid") in minutes. 0 if not specified. |
| `totalTimeMinutes` | Hands-on time + waiting time. 0 if not specified. |
| `servings` | Number of servings. 0 if not specified. |
| `difficulty` | Always null. Mambeno doesn't specify a difficulty. |
| `author` | Always "Mambeno". |
| `notes` | Mambeno's tip for the recipe. |
| `lastModified` | When the recipe was last modified at mambeno.dk (UTC). |
| `imageUrl` | Always null. Images are not copied. |
| `ingredients` | The ingredients in order: `amount` (text), `quantity` (number or null), `unit`, `name`, `group` (e.g. "Dej", "Dressing") and `linkedRecipeId`. |
| `steps` | The method's steps in order. Grouped steps (e.g. "Dag 1") have the group in front of the first step. |
| `description` | Mambeno's description of the dish. |
| `categories` | All the recipe's categories. |
| `sourceUrl` | Link to the recipe on mambeno.dk. |

## Search filters (`recipes_search`)
| Filter | Meaning |
|---|---|
| `search` | Free text in title, description, category, notes or ingredient names. |
| `category` / `categoryId` | Exact category name or id from `categories_get_all`. |
| `maxTotalMinutes` | Max total time. Recipes without a time (0) are left out. |
| `ingredient` | List of texts. The recipe must have an ingredient containing each of them. |
| `modifiedSince` | Only recipes modified at or after this time (UTC). |
| `difficulty` | `Let`, `Middel` or `Svær`. Always gives an empty list, since Mambeno has no difficulty. |
| `sort` | `Title` (default), `LastModified` or `TotalTime`. |
| `page`, `pageSize` | Paging. `pageSize` 1-200, default 50. Invalid values are corrected. |

The response has `items`, `totalCount`, `page`, `pageSize` and `totalPages`.

## Rules
- Search with Danish words: "kylling" (chicken), "oksekød" (beef), "laks" (salmon), "kartofler" (potatoes), "pasta", "kage" (cake), "suppe" (soup).
- Scale amounts with `quantity` and `servings`. Lines without `quantity` ("salt og peber") can't be scaled.
- If an ingredient has `linkedRecipeId`, it is itself a recipe. Read it with `recipes_get_by_id` when the user wants to make it from scratch.

## Workflows
### Find a recipe
1. `recipes_search` with `search` (and `maxTotalMinutes`, `ingredient` or `categoryId` if the user has wishes). Use a small `pageSize`, e.g. 10.
2. Show the titles with time and servings, and let the user choose.
3. `recipes_get_by_id` with the chosen id, and present ingredients and steps.

The prompt `recipes_find` does the same.

### Make a shopping list
1. `recipes_get_by_id` for each recipe.
2. Scale each recipe's `quantity` to the wanted number of servings (`servings`).
3. Merge lines with the same `name` and `unit`, and group the list (e.g. vegetables, dairy, dry goods).

The prompt `recipes_shopping_list` does the same.

## Example
`recipes_search` with `{ "request": { "search": "lasagne", "pageSize": 5 } }` → `{ "items": [ { "id": 102, "title": "Bechamelsauce", "totalTimeMinutes": 15, "servings": 4, … }, … ], "totalCount": 84, "page": 1, "pageSize": 5, "totalPages": 17 }`. The free-text search also matches ingredients and descriptions, so a lasagne search finds the béchamel sauce for it.
