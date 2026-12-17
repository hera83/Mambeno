Mambeno API: a local copy of the recipes and categories from the Danish recipe site mambeno.dk, synced every night. Use it to find recipes, read ingredients and methods, and build shopping lists. This server has the same functions as the REST API under /api, and the API key gives the same access in both places.

- Tools are named `<area>_<action>` (e.g. `recipes_get_by_id`), and each tool matches one API endpoint, which is written last in its description.
- You only see the tools and prompts your API key has access to, and the line `Access:` in each tool shows who can use it. If a tool you need is missing, the key doesn't have access to it.
- The recipe data is in Danish (titles, ingredients, steps, category names). Search with Danish words, e.g. "kylling" (chicken), "kartofler" (potatoes), "kage" (cake), and translate for the user when needed.
- Recipe and category ids are integers, API key ids are GUIDs. Find them with `recipes_search`, `categories_get_all` or `keys_get_all`, and never guess them.
- Most recipes are for 4 servings ("2 voksne og 2 børn"). For another number of people, pass `servings` (`request` `{ "servings": 5 }`); the server scales. Show ingredients by their `text`.
- Times are UTC in ISO 8601.
- Errors start with a status code: 400 = fix the input, 404 = wrong id, 409 = conflict, 5xx = try again later or contact an administrator.
- Tools with `destructiveHint` (e.g. `keys_delete`, `keys_rollover`) change data permanently. Confirm with the user first.
- The recipes are read-only here: they can only be changed at mambeno.dk and are updated by the nightly sync. `health_get` tells when the data was last synced.
- Read `get_guide` (without topic) for concepts and workflows before you work in an area the first time.
