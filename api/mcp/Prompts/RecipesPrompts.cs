using System.ComponentModel;
using ModelContextProtocol.Server;

namespace api.Mcp.Prompts;

[McpServerPromptType]
public class RecipesPrompts
{
    [McpServerPrompt(Name = "recipes_find", Title = "Find a recipe")]
    [Description("""
        Step by step: find a recipe from a wish (dish, ingredient or time), let the user choose, and show ingredients and method, optionally for a number of people.
        Access: All keys (the master key and issued keys).
        """)]
    public static string Find(
        [Description("What the user wants, e.g. \"something with chicken under 30 minutes\" or \"lasagne\".")] string wish,
        [Description("Optional. The number of people (servings, 1-100) to show the recipe for, e.g. 5. Leave out to use the server's default (usually the recipe's own servings).")] int? servings = null)
    {
        var getStep = servings is null
            ? "Call `recipes_get_by_id` with the chosen id"
            : $"Call `recipes_get_by_id` with the chosen id and `request` {{ \"servings\": {servings} }}, so the server scales the amounts to {servings} people. If `servings` in the answer isn't {servings}, the recipe has no servings and couldn't be scaled; tell the user";

        return $"""
            Find a recipe for this wish: {wish}. Follow the steps:

            1. Translate the main words of the wish to Danish (the recipes are in Danish), e.g. chicken = "kylling".
            2. Call `recipes_search` with `search` (and `maxTotalMinutes`, `ingredient` or `categoryId` from `categories_get_all` if the wish has them) and `pageSize` 10.
            3. If there are no results, try fewer or broader words. If there are still none, tell the user.
            4. Show the titles with total time and servings, and ask the user to choose one.
            5. {getStep}.
            6. Present the recipe: the picture from `imageUrl` if you can show images (leave it out if it's the default image "Billede ikke fundet", whose URL ends in `/api/Images/GetDefault`), the title, the number of servings (`servings`; if it differs from `originalServings`, also that the recipe was scaled from `originalServings` = `servingsDescription`, e.g. "2 voksne og 2 børn") and the total time. Then the ingredients as a list of their `text` lines in the given order, under a heading for each `group` when they have one, and the steps as a numbered list. Translate to the user's language if it isn't Danish. End with `sourceUrl`.
            """;
    }

    [McpServerPrompt(Name = "recipes_shopping_list", Title = "Make a shopping list")]
    [Description("""
        Step by step: make one combined shopping list for one or more recipes, scaled to a number of servings, split into groceries to buy and pantry staples to check at home.
        Access: All keys (the master key and issued keys).
        """)]
    public static string ShoppingList(
        [Description("The recipes, as ids from recipes_search or as titles, separated by commas.")] string recipes,
        [Description("The number of servings (people, 1-100) to cook for each recipe, e.g. 4.")] int servings) => $$"""
        Make one shopping list for these recipes: {{recipes}}, each for {{servings}} servings. Follow the steps:

        1. For each recipe given as a title, call `recipes_search` with `search` to find its id. Ask the user if there are several matches.
        2. Call `recipes_get_by_id` for each recipe with `request` { "servings": {{servings}} }. The server scales and rounds the amounts. If `servings` in an answer isn't {{servings}}, that recipe has no servings and couldn't be scaled; say so.
        3. Merge lines with the same `name` and `unit` across the recipes by adding their `quantity`. A line that isn't merged is shown as its `text`. Write a merged line in the same style as `text`: fractions ¼ ½ ¾, decimals with a comma, 1000 g or more as kg, 10 dl or more as l, and the unit in plural from 2 (e.g. "2 dåser"). Lines without `quantity` (e.g. "salt") are listed once.
        4. Split the list in two by `isStaple`: "To buy" with the lines where `isStaple` is false, grouped (e.g. vegetables, meat and fish, dairy, bread, dry goods), and "Check you have" with the pantry staples where `isStaple` is true (e.g. salt, spices, oil, flour), with their amounts.
        5. Show it in the user's language with the recipe titles and the number of servings at the top.
        """;
}
