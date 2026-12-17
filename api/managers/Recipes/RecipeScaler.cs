using System.Globalization;
using System.Text.RegularExpressions;
using api.Repositories.Recipes.Dtos;

namespace api.Managers.Recipes;

/// <summary>
/// Regner en opskrifts ingrediensmængder om til et andet antal portioner og afrunder dem til mængder, man kan
/// måle i et køkken. Ren og uden afhængigheder: RecipeManager bruger den for både API'et og MCP-delen.
/// </summary>
public static partial class RecipeScaler
{
    /// <summary>Mindste antal portioner, en opskrift kan regnes om til.</summary>
    public const int MinServings = 1;

    /// <summary>Største antal portioner, API'et og MCP-delen tillader (valideres på RequestDto'erne).</summary>
    public const int MaxServings = 100;

    // Enheder, der afrundes til hele gram/milliliter, nærmeste 5 eller nærmeste 10.
    private static readonly HashSet<string> SmallMetricUnits = new(StringComparer.OrdinalIgnoreCase) { "gram", "g", "ml" };

    // Enheder, der afrundes til nærmeste 0,05 eller 0,1.
    private static readonly HashSet<string> LargeMetricUnits = new(StringComparer.OrdinalIgnoreCase) { "kg", "kilo", "l", "liter" };

    // Enheder for ting, der tælles (efter IngredientText.NormalizeUnit). Mambeno skriver også "æg" som enhed.
    private static readonly HashSet<string> CountUnits = new(StringComparer.OrdinalIgnoreCase) { "stk", "", "æg" };

    // Enheder, hvor en halv ikke giver mening, uanset ingrediensen (et fed hvidløg, en skive rugbrød, ost eller skinke).
    private static readonly HashSet<string> WholeUnits = new(StringComparer.OrdinalIgnoreCase) { "fed", "skive", "skiver" };

    /// <summary>
    /// Opskriften til <paramref name="servings"/> portioner. Har opskriften intet antal portioner, eller er antallet
    /// allerede det ønskede, returneres den samme opskrift uændret. Ellers returneres en ny opskrift, hvor Servings er
    /// det ønskede antal, og hver ingrediens med en mængde er regnet om og afrundet (se <see cref="RoundScaled"/>).
    /// Et interval som "1-2" regnes om i begge ender. Ingredienser uden mængde, trin, tider og OriginalServings er
    /// uændrede.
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

    /// <summary>
    /// Afrunder en omregnet mængde af en bestemt ingrediens. Ting, der kun findes i hele stk (se <see cref="IsWholeItem"/>),
    /// rundes til nærmeste hele med halve opad og mindst 1, så 3 æg til 6 personer bliver 5 og ikke 4,5. Alt andet
    /// afrundes med <see cref="RoundForKitchen"/>.
    /// </summary>
    public static double RoundScaled(double quantity, string unit, string name)
    {
        if (quantity <= 0)
        {
            return quantity;
        }

        return IsWholeItem(unit, name)
            ? Math.Max(1, Math.Round(Math.Round(quantity, 9), MidpointRounding.AwayFromZero))
            : RoundForKitchen(quantity, unit);
    }

    /// <summary>
    /// Om ingrediensen kun findes i hele stk: alt i fed og skiver, og når enheden er stk (eller ingen) æg, æggeblommer,
    /// æggehvider, boller, pitabrød, naanbrød, pølsebrød, tortillas, tarteletter, pølser, frikadeller og miniflutes.
    /// Et løg, en citron eller en flute kan godt være ½.
    /// </summary>
    public static bool IsWholeItem(string unit, string name)
    {
        var normalized = IngredientText.NormalizeUnit(unit);
        return WholeUnits.Contains(normalized) || (CountUnits.Contains(normalized) && WholeItemName().IsMatch(name));
    }

    /// <summary>Mængden som tekst med punktum som decimaltegn og højst to decimaler, fx "2.5" og "0.25", som Mambeno oftest skriver den.</summary>
    public static string FormatAmount(double quantity) => quantity.ToString("0.##", CultureInfo.InvariantCulture);

    private static RecipeIngredientDto Scale(RecipeIngredientDto ingredient, double factor)
    {
        if (ingredient.Quantity is not > 0)
        {
            return ingredient;
        }

        double Round(double value) => RoundScaled(value * factor, ingredient.Unit, ingredient.Name);

        var quantity = Round(ingredient.Quantity.Value);
        var amount = FormatAmount(quantity);
        if (IngredientText.TryParseRange(ingredient.Amount, out var from, out var to))
        {
            // Mambeno har kun intervallets ene ende i Quantity. Begge ender regnes om, så intervallet bevares.
            var (scaledFrom, scaledTo) = (Round(from), Round(to));
            amount = scaledFrom == scaledTo ? FormatAmount(scaledFrom) : $"{FormatAmount(scaledFrom)}-{FormatAmount(scaledTo)}";
        }

        return new RecipeIngredientDto
        {
            Amount = amount,
            Quantity = quantity,
            Unit = ingredient.Unit,
            Name = ingredient.Name,
            GroupName = ingredient.GroupName,
            LinkedRecipeId = ingredient.LinkedRecipeId,
            IngredientId = ingredient.IngredientId,
            IngredientName = ingredient.IngredientName,
            IsStaple = ingredient.IsStaple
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

    private static string NormalizeUnit(string unit) => IngredientText.NormalizeUnit(unit);

    // Navne på ting, der kun findes i hele stk. Æg skal stå som eget ord, så "æggesalat", "pålæg" og "påskeæg" ikke
    // rammes. De andre må være sidst i et sammensat ord ("burgerbolle", "grillpølser", "fuldkornstortillas").
    [GeneratedRegex(@"(?<!\p{L})(æg|æggeblommer?|æggehvider?)(?!\p{L})|(boller?|pitabrød|naanbrød|pølsebrød|tortillas?|tortillapandekager?|tarteletter?|pølser?|frikadeller?|miniflutes?)(?!\p{L})",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex WholeItemName();
}
