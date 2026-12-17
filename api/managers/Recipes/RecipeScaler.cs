using System.Globalization;
using api.Repositories.Recipes.Dtos;

namespace api.Managers.Recipes;

/// <summary>
/// Regner en opskrifts ingrediensmængder om til et andet antal portioner og afrunder dem til mængder, man kan
/// måle i et køkken. Ren og uden afhængigheder: RecipeManager bruger den for både API'et og MCP-delen.
/// </summary>
public static class RecipeScaler
{
    /// <summary>Mindste antal portioner, en opskrift kan regnes om til.</summary>
    public const int MinServings = 1;

    /// <summary>Største antal portioner, API'et og MCP-delen tillader (valideres på RequestDto'erne).</summary>
    public const int MaxServings = 100;

    // Enheder, der afrundes til hele gram/milliliter, nærmeste 5 eller nærmeste 10.
    private static readonly HashSet<string> SmallMetricUnits = new(StringComparer.OrdinalIgnoreCase) { "gram", "g", "ml" };

    // Enheder, der afrundes til nærmeste 0,05 eller 0,1.
    private static readonly HashSet<string> LargeMetricUnits = new(StringComparer.OrdinalIgnoreCase) { "kg", "kilo", "l", "liter" };

    /// <summary>
    /// Opskriften til <paramref name="servings"/> portioner. Har opskriften intet antal portioner, eller er antallet
    /// allerede det ønskede, returneres den samme opskrift uændret. Ellers returneres en ny opskrift, hvor Servings er
    /// det ønskede antal, og hver ingrediens med en mængde er regnet om og afrundet. Ingredienser uden mængde, trin,
    /// tider og OriginalServings er uændrede.
    /// </summary>
    public static RecipeDto ScaleTo(RecipeDto recipe, int servings)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(servings, MinServings);
        if (recipe.Servings is not > 0 || recipe.Servings == servings)
        {
            return recipe;
        }

        var factor = servings / (double)recipe.Servings.Value;
        return new RecipeDto
        {
            Id = recipe.Id,
            Title = recipe.Title,
            PrimaryCategory = recipe.PrimaryCategory,
            KitchenTimeMinutes = recipe.KitchenTimeMinutes,
            WaitingTimeMinutes = recipe.WaitingTimeMinutes,
            Servings = servings,
            OriginalServings = recipe.OriginalServings,
            ServingsDescription = recipe.ServingsDescription,
            Notes = recipe.Notes,
            Description = recipe.Description,
            SourceModifiedAt = recipe.SourceModifiedAt,
            SourceUrl = recipe.SourceUrl,
            Ingredients = recipe.Ingredients.Select(x => Scale(x, factor)).ToList(),
            Steps = recipe.Steps,
            Categories = recipe.Categories
        };
    }

    /// <summary>
    /// Afrunder en omregnet mængde til noget, man kan måle, med "hellere lidt for meget" ved midtpunkter og aldrig
    /// ned til 0. gram, g og ml: under 10 til hele, under 100 til nærmeste 5, ellers til nærmeste 10. kg, kilo, l og
    /// liter: under 1 til nærmeste 0,05, ellers til nærmeste 0,1. Alle andre enheder (stk, fed, dåse, spsk, tsk, dl …):
    /// under 1 til nærmeste ¼, under 10 til nærmeste ½, ellers til hele.
    /// </summary>
    public static double RoundForKitchen(double quantity, string unit)
    {
        if (quantity <= 0)
        {
            return quantity;
        }

        var step = StepFor(quantity, NormalizeUnit(unit));

        // Den første afrunding fjerner støj fra kommatal (fx 2,4999999 i stedet for 2,5), før midtpunktet afgøres.
        var steps = Math.Round(Math.Round(quantity / step, 9), MidpointRounding.AwayFromZero);
        var rounded = Math.Round(steps * step, 4);
        return rounded > 0 ? rounded : step;
    }

    /// <summary>Mængden som tekst med punktum som decimaltegn og højst to decimaler, fx "2.5" og "0.25", som Mambeno oftest skriver den.</summary>
    public static string FormatAmount(double quantity) => quantity.ToString("0.##", CultureInfo.InvariantCulture);

    private static RecipeIngredientDto Scale(RecipeIngredientDto ingredient, double factor)
    {
        if (ingredient.Quantity is not > 0)
        {
            return ingredient;
        }

        var quantity = RoundForKitchen(ingredient.Quantity.Value * factor, ingredient.Unit);
        return new RecipeIngredientDto
        {
            Amount = FormatAmount(quantity),
            Quantity = quantity,
            Unit = ingredient.Unit,
            Name = ingredient.Name,
            GroupName = ingredient.GroupName,
            LinkedRecipeId = ingredient.LinkedRecipeId
        };
    }

    private static double StepFor(double quantity, string unit)
    {
        if (SmallMetricUnits.Contains(unit))
        {
            return quantity < 10 ? 1 : quantity < 100 ? 5 : 10;
        }

        if (LargeMetricUnits.Contains(unit))
        {
            return quantity < 1 ? 0.05 : 0.1;
        }

        return quantity < 1 ? 0.25 : quantity < 10 ? 0.5 : 1;
    }

    private static string NormalizeUnit(string unit) => unit.Trim().TrimEnd('.');
}
