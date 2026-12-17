using System.ComponentModel;
using api.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authorization;
using ModelContextProtocol.Server;

namespace api.Mcp.Prompts;

[McpServerPromptType]
public class IngredientsPrompts
{
    [Authorize(Policy = AuthorizationPolicies.MasterKeyOnly)]
    [McpServerPrompt(Name = "ingredients_review_staples", Title = "Review pantry staples")]
    [Description("""
        Step by step: review the most used ingredients that the built-in rules classify as pantry staple or grocery, suggest corrections, and save the ones the user confirms.
        Access: Master key only.
        """)]
    public static string ReviewStaples(
        [Description("Optional. How many of the most used ingredients to review (1-500), e.g. 100. Default 50.")] int? count = null)
    {
        var pageSize = Math.Clamp(count ?? 50, 1, 500);
        return $$"""
            Review whether the {{pageSize}} most used ingredients are classified correctly as pantry staples or groceries. Follow the steps:

            1. Call `ingredients_search` with `isManual` false and `pageSize` {{pageSize}}. These are the most used ingredients that the built-in rules decide (`isManual` true are already corrected by hand; leave them).
            2. Go through them. A pantry staple (`isStaple` true) is something a normal kitchen already has and doesn't buy for one recipe: salt, pepper, dried spices, oil, vinegar, flour, sugar, baking powder, stock, soy sauce, ketchup, mustard, honey, tomato paste, garlic, butter, water, baking paper and foil. A grocery (`isStaple` false) is bought for the recipe: dairy, meat, fish, eggs, fruit and vegetables, fresh herbs, pasta, rice, bread and canned goods. The names are in Danish.
            3. Show the user only the ingredients you would change, as a list with the Danish name (and a translation if the user doesn't speak Danish), the number of recipes (`recipeCount`), the current value, your suggestion and a short reason. If there are none, say so and stop.
            4. Ask the user which suggestions to save. The user decides: what counts as a staple depends on their household (some always have rice or onions at home).
            5. For each confirmed ingredient, call `ingredients_update` with its `id` and `request` { "isStaple": true } or { "isStaple": false }.
            6. Tell the user what was changed, that it applies at once to the ingredient in every recipe for all clients, and that a correction can be undone with `ingredients_update` and { "isStaple": null }.
            """;
    }
}
