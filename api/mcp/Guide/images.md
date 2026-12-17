# Images

Recipes and categories have `imageUrl`: an absolute link to their picture on mambeno.dk. Only the link is stored here; the picture itself is loaded from mambeno.dk by whoever shows it, and no API key is needed for it.

## The default image
When Mambeno has no picture of a recipe or a category, `imageUrl` is the URL of the default image instead: a light grey PNG (1200×800) with a picture icon and the Danish text "Billede ikke fundet" (picture not found). So `imageUrl` is never empty.

- The server serves it itself at `GET /api/Images/GetDefault`, without a key. An administrator can point it to another picture with the setting `Images:DefaultImageUrl`.
- `images_get_default` returns the URL `imageUrl` has when there is no picture, and the server's own PNG.
- Nearly all recipes have a picture. About a quarter of the categories have none (e.g. "Aftensmad").

## Rules
- Show the picture from `imageUrl` when your client can show images, e.g. at the top of a recipe.
- Don't present the default image as a picture of the dish. You recognise it by its URL: it's the URL `images_get_default` returns (by default ending in `/api/Images/GetDefault`). Then say there is no picture, or leave it out.
- The pictures belong to Mambeno. Use them to show the recipes, and link to `sourceUrl` for the full page.

## Example
`recipes_get_by_id` with `{ "id": 28 }` → `{ "id": 28, "title": "Lasagne med ricotta og tomatsalat – til to dage", "imageUrl": "https://mambeno.dk/wp-content/uploads/2015/01/Fuldkornslasagne-med-ricotta-og-tomatsalat-scaled.jpg", … }`.

`categories_get_by_id` with `{ "id": 18 }` → `{ "id": 18, "name": "Aftensmad", …, "imageUrl": "http://localhost:5193/api/Images/GetDefault" }` (no picture at Mambeno, so the default image on the server you called).
