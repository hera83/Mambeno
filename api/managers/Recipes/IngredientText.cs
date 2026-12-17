using System.Globalization;
using System.Text.RegularExpressions;
using api.Repositories.Recipes.Dtos;

namespace api.Managers.Recipes;

/// <summary>
/// Skriver en ingredienslinje, så den er let at læse på dansk, fx "2½ dl mælk", "1,2 kg hakket oksekød",
/// "3 dåser hakkede tomater" eller "salt". Ren og uden afhængigheder: RecipesMapper bruger den til feltet text,
/// så linjen er den samme i API'et og MCP-delen. De strukturerede felter (amount, quantity, unit, name) ændres ikke.
/// </summary>
public static partial class IngredientText
{
    // Enheder, der skrives i deres korte form.
    private static readonly Dictionary<string, string> UnitAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["gram"] = "g",
        ["g"] = "g",
        ["kilo"] = "kg",
        ["kg"] = "kg",
        ["liter"] = "l",
        ["l"] = "l",
        ["ml"] = "ml",
        ["dl"] = "dl",
        ["stk"] = "stk",
        ["styk"] = "stk",
        ["stykker"] = "stk"
    };

    // Enheder, der bøjes efter antallet: ental under 2 ("1½ dåse"), flertal fra 2 ("2 dåser"). Begge former slås op.
    private static readonly (string Singular, string Plural)[] InflectedUnits =
    [
        ("bakke", "bakker"), ("blad", "blade"), ("brev", "breve"), ("bundt", "bundter"), ("bøtte", "bøtter"),
        ("dråbe", "dråber"), ("dåse", "dåser"), ("flaske", "flasker"), ("helt", "hele"), ("håndfuld", "håndfulde"),
        ("knivspids", "knivspidser"), ("kugle", "kugler"), ("kvist", "kviste"), ("pakke", "pakker"), ("plade", "plader"),
        ("portion", "portioner"), ("pose", "poser"), ("potte", "potter"), ("rulle", "ruller"), ("skive", "skiver"),
        ("stang", "stænger"), ("stængel", "stængler"), ("terning", "terninger")
    ];

    /// <summary>Hele linjen til visning: mængde, enhed og navn, med de dele, der findes.</summary>
    public static string Format(RecipeIngredientDto ingredient) =>
        Format(ingredient.Amount, ingredient.Quantity, ingredient.Unit, ingredient.Name);

    /// <summary>
    /// Hele linjen til visning. Mængden skrives med ¼, ½ og ¾ og ellers med decimalkomma. 1000 g eller mere vises som
    /// kg, når det er et rundt tal (1200 g → 1,2 kg, 1250 g → 1¼ kg, men 1050 g forbliver g), 10 dl eller mere som l,
    /// under 1 l som dl og under 1 kg som g. Enheden skrives i sin korte form (gram → g) og bøjes efter antallet
    /// (dåse/dåser), og den udelades, hvis den er det samme som navnet ("5 æg", ikke "5 æg æg"). Et interval som "1-2"
    /// bevares. Uden mængde (eller med mængden 0, som Mambeno bruger til "efter smag") er linjen kun navnet.
    /// </summary>
    public static string Format(string amount, double? quantity, string unit, string name)
    {
        var (amountText, unitText) = FormatAmountAndUnit(amount, quantity, unit);
        var trimmedName = name.Trim();
        if (unitText.Equals(trimmedName, StringComparison.OrdinalIgnoreCase))
        {
            unitText = string.Empty;
        }

        return string.Join(" ", new[] { amountText, unitText, trimmedName }.Where(x => x.Length > 0));
    }

    /// <summary>Et tal som i en opskrift: "2", "½", "1¾", "0,2" eller "1,3". Højst to decimaler.</summary>
    public static string FormatNumber(double value)
    {
        var rounded = Math.Round(value, 2);
        var whole = Math.Floor(rounded);
        var fraction = Math.Round(rounded - whole, 2);
        var wholeText = whole.ToString("0", CultureInfo.InvariantCulture);
        string? glyph = fraction switch
        {
            0.25 => "¼",
            0.5 => "½",
            0.75 => "¾",
            _ => null
        };

        if (fraction == 0)
        {
            return wholeText;
        }

        return glyph is null
            ? rounded.ToString("0.##", CultureInfo.InvariantCulture).Replace('.', ',')
            : (whole == 0 ? string.Empty : wholeText) + glyph;
    }

    /// <summary>Om mængden er et interval som "1-2" eller "0.5-1", og i så fald dets to ender.</summary>
    public static bool TryParseRange(string amount, out double from, out double to)
    {
        from = to = 0;
        var match = RangePattern().Match(amount);
        return match.Success &&
               TryParseNumber(match.Groups[1].Value, out from) &&
               TryParseNumber(match.Groups[2].Value, out to);
    }

    /// <summary>Enheden uden mellemrum og afsluttende punktum og i sin korte form (gram → g, Stk → stk).</summary>
    public static string NormalizeUnit(string unit)
    {
        var trimmed = unit.Trim().TrimEnd('.').Trim();
        return UnitAliases.TryGetValue(trimmed, out var alias) ? alias : trimmed;
    }

    private static (string Amount, string Unit) FormatAmountAndUnit(string amount, double? quantity, string unit)
    {
        var normalizedUnit = NormalizeUnit(unit);
        if (TryParseRange(amount, out var from, out var to))
        {
            return ($"{FormatNumber(from)}-{FormatNumber(to)}", Inflect(normalizedUnit, to));
        }

        if (quantity is null)
        {
            // Mambeno har altid et tal, når der er en mængde, men en mængde, der ikke kan læses som tal, vises, som den står.
            var text = amount.Trim();
            return text.Length == 0 ? (string.Empty, string.Empty) : (text, Inflect(normalizedUnit, 1));
        }

        if (quantity <= 0)
        {
            return (string.Empty, string.Empty);
        }

        var (value, convertedUnit) = ToReadableUnit(quantity.Value, normalizedUnit);
        return (FormatNumber(value), Inflect(convertedUnit, value));
    }

    // Skifter til den enhed, der er lettest at læse og måle: 1200 g → 1,2 kg, 15 dl → 1½ l, 0,5 l → 5 dl.
    // g og ml skifter kun ved runde tal, fordi "1050 g" er lettere at læse og veje af end "1,05 kg".
    private static (double Value, string Unit) ToReadableUnit(double quantity, string unit) => unit switch
    {
        "g" when quantity >= 1000 && IsRoundThousandth(quantity) => (Math.Round(quantity / 1000, 4), "kg"),
        "ml" when quantity >= 1000 && IsRoundThousandth(quantity) => (Math.Round(quantity / 1000, 4), "l"),
        "dl" when quantity >= 10 => (Math.Round(quantity / 10, 4), "l"),
        "kg" when quantity < 1 => (Math.Round(quantity * 1000, 4), "g"),
        "l" when quantity < 1 => (Math.Round(quantity * 10, 4), "dl"),
        _ => (quantity, unit)
    };

    // Hele 100 eller hele 250, så det bliver 1,2 eller 1¼ og ikke 1,05.
    private static bool IsRoundThousandth(double quantity) =>
        Math.Abs(quantity % 100) < 0.0001 || Math.Abs(quantity % 250) < 0.0001;

    private static string Inflect(string unit, double value)
    {
        foreach (var (singular, plural) in InflectedUnits)
        {
            if (unit.Equals(singular, StringComparison.OrdinalIgnoreCase) || unit.Equals(plural, StringComparison.OrdinalIgnoreCase))
            {
                return value >= 2 ? plural : singular;
            }
        }

        return unit;
    }

    private static bool TryParseNumber(string text, out double value) =>
        double.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value);

    [GeneratedRegex(@"^\s*(\d+(?:[.,]\d+)?)\s*-\s*(\d+(?:[.,]\d+)?)\s*$")]
    private static partial Regex RangePattern();
}
