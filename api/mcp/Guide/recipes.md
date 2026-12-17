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
| `servings` | Number of servings the ingredient amounts are for: the requested `servings` if the recipe was scaled, otherwise the recipe's own. 0 if not specified. |
| `difficulty` | Always null. Mambeno doesn't specify a difficulty. |
| `author` | Always "Mambeno". |
| `notes` | Mambeno's tip for the recipe. |
| `lastModified` | When the recipe was last modified at mambeno.dk (UTC). |
| `imageUrl` | Link to the recipe's picture on mambeno.dk (no key needed), or to the default image ("Billede ikke fundet") when it has none. Never null. See the guide topic `images`. |
| `ingredients` | The ingredients in order: `amount` (text), `quantity` (number or null), `unit`, `name`, `group` (e.g. "Dej", "Dressing"), `linkedRecipeId`, `text` (the whole line ready to show, see Showing a recipe), `ingredientId` (Mambeno's id for the ingredient, the same in every recipe) and `isStaple` (pantry staple or grocery, see Pantry staples). |
| `steps` | The method's steps in order. Grouped steps (e.g. "Dag 1") have the group in front of the first step. |
| `description` | Mambeno's description of the dish. |
| `categories` | All the recipe's categories. |
| `sourceUrl` | Link to the recipe on mambeno.dk. |
| `originalServings` | The recipe's own number of servings at Mambeno, before any scaling. 0 if not specified. |
| `servingsDescription` | Mambeno's text for the original servings, e.g. "2 voksne og 2 børn" or "12 stk.". |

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
| `servings` | Scale every recipe on the page to this number of servings (1-100). See Servings below. |

The response has `items`, `totalCount`, `page`, `pageSize` and `totalPages`.

## Showing a recipe
Each ingredient has `text`, the whole line written the way a Danish recipe writes it, e.g. "2½ dl mælk", "1,2 kg hakket oksekød", "3 dåser hakkede tomater", "2 fed hvidløg" or just "salt":
- fractions are ¼ ½ ¾ and other decimals have a comma ("0,2 dl"),
- 1000 g or more is shown in kg when it's a round number ("1,2 kg", "1¼ kg", but "1050 g"), 10 dl or more in l, less than 1 l in dl and less than 1 kg in g,
- "gram" is written "g", and units are in plural from 2 ("1½ dåse", "2 dåser"); ingredient names are not inflected, so "stk" stays ("2 stk agurk"),
- a range such as "1-2 tsk" is kept, and a line without an amount is only the name.

Present a recipe like this: the picture from `imageUrl` if your client can show images (not the default image, see the topic `images`), the title, the number of servings and the total time, then the ingredients as a list of their `text` lines in the given order with a heading for each `group`, then the steps as a numbered list, and `sourceUrl` at the end. Use `amount`, `quantity` and `unit` only to calculate, e.g. to merge a shopping list. Translate if the user doesn't read Danish.

## Pantry staples (`isStaple`)
Each ingredient has `isStaple`. It's true for a pantry staple, something a normal kitchen already has and that isn't bought for one recipe, and false for a grocery to buy for the recipe. The server decides it from the ingredient's name, unless the ingredient has a manual correction, so the same ingredient is the same in every recipe and in every amount:
- staples: salt, pepper and dried or ground spices ("tørret oregano", "stødt kanel", "karry", "paprika"), oil, vinegar, flour, sugar, syrup, honey, baking powder, baking soda, dry yeast, cornstarch, cocoa, breadcrumbs, stock ("bouillon", "fond"), soy sauce, ketchup, mustard, tomato paste, garlic, butter, water and ice cubes, and kitchen supplies like baking paper, foil, freezer bags, muffin cups and skewers,
- groceries: everything else, e.g. milk, cream and cheese, meat and fish, eggs, fruit and vegetables, onions, fresh herbs ("frisk basilikum", "persille", "dild"), fresh yeast ("gær"), pasta, rice and bread, canned tomatoes, mayonnaise and other sauces.

The word "frisk" (fresh) or "syltet" (pickled) always makes an ingredient a grocery, and only the ingredient itself counts, not what it comes in: "tun i olie" (tuna in oil) is a grocery, "olie til friture" (oil for frying) a staple. With alternatives ("frisk eller tørret timian") the ingredient is a staple if one of them is.

`isStaple` is a guide, not a promise: tell the user to check the staples at home rather than leaving them out silently.

The master key can correct an ingredient's `isStaple` with `ingredients_update` (the `id` is the ingredient's `ingredientId`). The correction wins over the rules in every recipe. See the guide topic `ingredients`.

## Servings (scaling to a number of people)
Most recipes are for 4 servings, which Mambeno describes as "2 voksne og 2 børn" (2 adults and 2 children). One serving is one person, but adults eat more than children, so 5 adults may need 6 servings.

Pass `servings` (1-100) to get the recipe for another number of people: `recipes_get_by_id` with `{ "id": 28, "request": { "servings": 5 } }`, or `servings` in the `request` of `recipes_search`. Without it, the recipe is returned for the server's default: the recipe's own servings, unless the server is set up with another default number (then all recipes come for that number). The answer's `servings` always tells the number. The server:
- multiplies each ingredient's `quantity` by `servings` / `originalServings` and rounds it to a kitchen-friendly value, rounding halves up and never to 0: gram, g and ml to whole numbers below 10, to the nearest 5 below 100 and to the nearest 10 above; kg, kilo, l and liter to the nearest 0.05 below 1 and 0.1 above; all other units (stk, fed, dåse, spsk, tsk, dl …) to the nearest ¼ below 1, ½ below 10 and whole numbers above,
- rounds things that only come whole to whole pieces, halves up and at least 1: eggs (also yolks and whites), buns, pita and naan bread, hot dog buns, tortillas, tartlets, sausages, meatballs and mini baguettes, and everything in cloves ("fed", e.g. garlic) and slices ("skive"). So 3 eggs for 6 people are 5, not 4.5. An onion, a lemon or a baguette can still be ½,
- scales both ends of a range ("1-2 tsk" for 6 people is "1.5-3"),
- writes the rounded amount in `amount` with a dot as decimal separator (e.g. "2.5") and in `text` the readable way (e.g. "2½ stk løg"), and sets `servings` to the requested number,
- leaves lines without `quantity` ("salt", "peber"), the steps, the times and the notes unchanged. Amounts written inside the steps are not scaled.

A recipe without servings (`originalServings` 0) can't be scaled and is returned unchanged, so check that `servings` in the answer is the number you asked for. Asking for the recipe's own number returns it unchanged. Values outside 1-100 give `400 Bad Request`.

## Rules
- Search with Danish words: "kylling" (chicken), "oksekød" (beef), "laks" (salmon), "kartofler" (potatoes), "pasta", "kage" (cake), "suppe" (soup).
- Let the server scale with `servings` instead of calculating yourself, so the amounts are rounded the same way everywhere.
- Show ingredients with their `text`, not by joining `amount`, `unit` and `name` yourself.
- If an ingredient has `linkedRecipeId`, it is itself a recipe. Read it with `recipes_get_by_id` when the user wants to make it from scratch.

## Workflows
### Find a recipe
1. `recipes_search` with `search` (and `maxTotalMinutes`, `ingredient` or `categoryId` if the user has wishes). Use a small `pageSize`, e.g. 10.
2. Show the titles with time and servings, and let the user choose.
3. `recipes_get_by_id` with the chosen id (and `request` `{ "servings": N }` if the user wants it for N people), and present it as in Showing a recipe.

The prompt `recipes_find` does the same.

### Make a shopping list
1. `recipes_get_by_id` for each recipe with `request` `{ "servings": N }`, so the server scales the amounts.
2. Merge lines with the same `name` and `unit` by adding their `quantity`, and write a merged line in the same style as `text`. Lines that aren't merged are shown as their `text`.
3. Split the list in two by `isStaple`: "To buy" (false), grouped (e.g. vegetables, meat and fish, dairy, dry goods), and "Check you have" (true), the pantry staples the recipes use.

The prompt `recipes_shopping_list` does the same.

## Example
`recipes_search` with `{ "request": { "search": "lasagne", "pageSize": 5 } }` → `{ "items": [ { "id": 102, "title": "Bechamelsauce", "totalTimeMinutes": 15, "servings": 4, … }, … ], "totalCount": 84, "page": 1, "pageSize": 5, "totalPages": 17 }`. The free-text search also matches ingredients and descriptions, so a lasagne search finds the béchamel sauce for it.

`recipes_get_by_id` with `{ "id": 28, "request": { "servings": 5 } }` → `{ "id": 28, "title": "Lasagne med ricotta og tomatsalat – til to dage", "servings": 5, "ingredients": [ { "amount": "2.5", "quantity": 2.5, "unit": "stk", "name": "løg", "text": "2½ stk løg", … }, { "amount": "1000", "quantity": 1000, "unit": "gram", "name": "hakket oksekød", "text": "1 kg hakket oksekød", … }, { "amount": "4", "quantity": 4, "unit": "stk", "name": "æg", "text": "4 stk æg", "ingredientId": 30, "isStaple": false, … }, { "amount": "", "quantity": null, "unit": "", "name": "salt", "text": "salt", "ingredientId": 34, "isStaple": true, … }, … ], "originalServings": 4, "servingsDescription": "2 voksne og 2 børn", … }`.
