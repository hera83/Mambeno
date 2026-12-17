# Overview

Mambeno API keeps a local copy of the recipes and categories from mambeno.dk, a Danish recipe site. A background job syncs the copy every night, so the data is at most about a day old. The recipes have the same shape as in the API "Mors Opskrifter", so clients can merge the two recipe collections.

All recipe data is in Danish. Search with Danish words and translate for the user when needed.

## Concepts

| Concept | Meaning | Tools | Guide topic |
|---|---|---|---|
| Recipe | A dish with ingredients, steps, servings and times. Read-only. | `recipes_*` | `recipes` |
| Ingredient | An ingredient used in the recipes, with whether it's a pantry staple (`isStaple`). The master key can correct that per ingredient. | `ingredients_*` | `ingredients` |
| Category | A group of recipes (e.g. "Aftensmad", "Supper"). A recipe can be in several categories, and categories can have a parent. | `categories_*` | `categories` |
| Image | The picture of a recipe or category, as a link (`imageUrl`) to mambeno.dk, or to the default image "Billede ikke fundet" when there is none. | `images_get_default` | `images` |
| Status | Whether the server responds and how fresh the recipe data is. | `health_get` | `health` |
| API key | Gives access to the API and to this MCP server. Only the master key can manage keys. | `keys_*` | `keys` |
| Log | The server's log, for troubleshooting. Master key only. | `logs_search` | `logs` |

## Relations
- Each recipe has a primary category (`categoryId`, the most specific one) and a list of all its categories (`categories`). Category ids come from `categories_get_all`.
- Each ingredient has `ingredientId`, Mambeno's id for the ingredient, which is the same in every recipe, and `isStaple`, which tells whether it's a pantry staple (normally already in a kitchen) or a grocery to buy. See the guide topic `recipes`. `ingredientId` is the `id` in `ingredients_*`, where the classification can be seen and corrected (guide topic `ingredients`).
- An ingredient can itself be a recipe (e.g. burger buns). Then `linkedRecipeId` is that recipe's id, which you can read with `recipes_get_by_id`.
- `sourceUrl` links to the original recipe on mambeno.dk. Give it to the user when they want the full page.
- `imageUrl` on recipes and categories links to the picture on mambeno.dk, or to the server's default image when Mambeno has none. The pictures are never copied.
