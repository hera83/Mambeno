# Categories

The recipe categories from mambeno.dk, e.g. "Aftensmad" (dinner), "Kager, bagværk og sødt" (cakes, baking and sweets) or "Mindre kød og vegetar" (less meat and vegetarian). The names are in Danish.

## Fields
| Field | Meaning |
|---|---|
| `id` | The category's id (integer). Use it as `categoryId` in `recipes_search`. |
| `name` | The category's name in Danish. Use it as `category` in `recipes_search` (exact name). |
| `icon` | Icon name (Material Symbols). `cookie` if none is set. |
| `recipeCount` | Number of recipes in the category. |
| `parentId` | Id of the parent category, or null for a top-level category. |
| `imageUrl` | Link to the category's picture on mambeno.dk, or to the default image ("Billede ikke fundet") when it has none. Never null. See the guide topic `images`. |

## Rules
- Categories are read-only and come from mambeno.dk via the nightly sync.
- A recipe can be in several categories. A category's `recipeCount` counts all recipes that are in it.

## Workflows
### Show the recipes in a category
1. `categories_get_all`: find the category by name (translate the user's word to Danish).
2. `recipes_search` with `categoryId`.

## Example
`categories_get_by_id` with `{ "id": 8 }` → `{ "id": 8, "name": "Gæstemad", "icon": "cookie", "recipeCount": 16, "parentId": 18, "imageUrl": "https://mambeno.dk/wp-content/uploads/2023/10/Kategori-gaestemad.jpg" }` (18 is "Aftensmad"). The numbers change as mambeno.dk adds recipes.
