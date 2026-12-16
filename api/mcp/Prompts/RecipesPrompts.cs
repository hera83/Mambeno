using System.ComponentModel;
using ModelContextProtocol.Server;

namespace api.Mcp.Prompts;

[McpServerPromptType]
public class RecipesPrompts
{
    [McpServerPrompt(Name = "recipes_find", Title = "Find a recipe")]
    [Description("""
        Step by step: find a recipe from a wish (dish, ingredient or time), let the user choose, and show ingredients and method.
        Access: All keys (the master key and issued keys).
        """)]
    public static string Find(
        [Description("What the user wants, e.g. \"something with chicken under 30 minutes\" or \"lasagne\".")] string wish) => $"""
        Find a recipe for this wish: {wish}. Follow the steps:

        1. Translate the main words of the wish to Danish (the recipes are in Danish), e.g. chicken = "kylling".
        2. Call `recipes_search` with `search` (and `maxTotalMinutes`, `ingredient` or `categoryId` from `categories_get_all` if the wish has them) and `pageSize` 10.
        3. If there are no results, try fewer or broader words. If there are still none, tell the user.
        4. Show the titles with total time and servings, and ask the user to choose one.
        5. Call `recipes_get_by_id` with the chosen id, and present the ingredients and steps in the user's language. Include `sourceUrl`.
        """;

    [McpServerPrompt(Name = "recipes_shopping_list", Title = "Make a shopping list")]
    [Description("""
        Step by step: make one combined shopping list for one or more recipes, scaled to a number of servings.
        Access: All keys (the master key and issued keys).
        """)]
    public static string ShoppingList(
        [Description("The recipes, as ids from recipes_search or as titles, separated by commas.")] string recipes,
        [Description("The number of servings to cook for each recipe, e.g. 4.")] int servings) => $"""
        Make one shopping list for these recipes: {recipes}, each for {servings} servings. Follow the steps:

        1. For each recipe given as a title, call `recipes_search` with `search` to find its id. Ask the user if there are several matches.
        2. Call `recipes_get_by_id` for each recipe.
        3. Scale each ingredient's `quantity` by {servings} / `servings` (if `servings` is 0, don't scale and say so). Lines without `quantity` stay as they are.
        4. Merge lines with the same `name` and `unit` across the recipes.
        5. Group the list (e.g. vegetables, meat and fish, dairy, dry goods, spices), and show it in the user's language with the recipe titles at the top.
        """;
}
