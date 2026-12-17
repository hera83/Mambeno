using System.Text.RegularExpressions;

namespace api.Managers.Ingredients;

/// <summary>
/// Afgør ud fra en ingrediens' navn (uden Mambenos note), om den er en basisvare, der normalt allerede findes i et
/// køkken (krydderier, mel, olie, salt, bagepapir …), eller en indkøbsvare, der skal købes til opskriften (mælk, kød,
/// æg, grønt …). Ren og uden afhængigheder: RecipeManager og IngredientManager bruger den for både API'et og MCP-delen.
/// En manuel rettelse (tabellen IngredientClassifications) vinder over reglerne, se <see cref="IsStaple(int?, string?, IReadOnlyDictionary{int, bool})"/>.
/// </summary>
/// <remarks>
/// Navnet læses som en dansk navneforbindelse:
/// <list type="number">
/// <item>Alt fra den første forholdsord er en tilføjelse og tæller ikke: "tun i olie" handler om tun, "olie til friture" om olie.</item>
/// <item>"X eller Y" er alternativer. Ingrediensen er en basisvare, hvis ét af dem er det ("ketchup eller tacosauce").</item>
/// <item>Det sidste ord i et alternativ er hovedordet, og ordene foran beskriver det: "tørret oregano", "sød sennep".</item>
/// </list>
/// Hovedordet er en basisvare, hvis det står på listen over basisvarer, ender som en (fx "olivenolie" og "hvedemel"),
/// eller er en krydderurt, der er tørret eller stødt. "Frisk" og "syltet" gør altid en vare til en indkøbsvare.
/// </remarks>
public static partial class StapleClassifier
{
    // Ord, der afslutter selve varen. Resten er en tilføjelse som "i olie", "til friture" eller "efter eget valg".
    private static readonly HashSet<string> Prepositions = ["i", "til", "med", "m.", "m", "på", "uden", "fra", "af", "efter", "som"];

    // Former, der viser, at varen er frisk og skåret, fx "paprika i strimler" (peberfrugt) eller "avocado i tern".
    private static readonly string[] FreshForms = [" i tern", " i skiver", " i strimler", " i stykker", " i både"];

    // Beskrivelser, der altid gør varen til en indkøbsvare: "frisk ingefær", "syltede hvidløg".
    private static readonly HashSet<string> ExcludingModifiers = ["frisk", "friske", "fersk", "ferske", "syltet", "syltede"];

    // Beskrivelser, der gør en krydderurt til et tørret krydderi: "tørret oregano", "stødt koriander".
    private static readonly HashSet<string> DriedModifiers = ["tørret", "tørrede", "stødt", "stødte"];

    // Beskrivelser, der kan stå alene som det ene alternativ: "frisk eller tørret timian" = "frisk timian" eller "tørret timian".
    private static readonly HashSet<string> Adjectives = ["frisk", "friske", "fersk", "ferske", "tørret", "tørrede", "stødt", "stødte", "hel", "hele", "revet", "groft", "grov", "fint", "fin"];

    // Hovedord, der er basisvarer uanset beskrivelsen (bortset fra ExcludingModifiers).
    private static readonly HashSet<string> StapleWords =
    [
        // Salt, peber og krydderier
        "salt", "peber", "peberkorn", "cayennepeber", "citronpeber", "karry", "karrypulver", "paprika", "spidskommen",
        "kanel", "muskat", "muskatnød", "kardemomme", "gurkemeje", "allehånde", "nellike", "nelliker", "stjerneanis",
        "laurbærblad", "laurbærblade", "chiliflager", "chilipulver", "hvidløgspulver", "løgpulver", "ingefærpulver",
        // Hvidløg og fedtstof
        "hvidløg", "smør", "margarine", "olie",
        // Bagning
        "bagepulver", "natron", "tørgær", "majsstivelse", "maizena", "flormelis", "farin", "sirup", "kakao", "kakaopulver",
        "vaniljepulver", "rasp", "pankorasp",
        // Saucer og smag på flaske, glas og tube
        "soya", "sojasauce", "ketchup", "tomatpuré", "tomatkoncentrat", "sovsekulør", "bouillonterning", "bouillonterninger",
        // Vand og is
        "vand", "isterninger",
        // Køkkenrulle, folie, forme og spyd: findes i køkkenet og købes ikke til den enkelte opskrift
        "bagepapir", "alufolie", "staniol", "husholdningsfilm", "plastfolie", "fryseposer", "køkkenrulle", "muffinforme",
        "silikoneforme", "isforme", "træspyd", "grillspyd", "tandstikker", "kødnåle", "kødsnor", "ispinde",
        "sprøjtepose", "patentglas", "patentflasker", "stegetermometer", "spisepinde", "bambusmåtte", "kageudstikkere"
    ];

    // Basisvarer i flere ord.
    private static readonly HashSet<string> StaplePhrases = ["garam masala"];

    // Endelser på sammensatte ord, der er basisvarer: "olivenolie", "balsamicoeddike", "hvedemel", "rørsukker",
    // "flagesalt", "grøntsagsbouillon", "hønsefond", "dijonsennep", "akaciehonning", "kogevand", "allroundkrydderi".
    private static readonly string[] StapleSuffixes = ["olie", "eddike", "mel", "sukker", "salt", "bouillon", "fond", "sennep", "honning", "vand", "krydderi"];

    // Ord, der ender som en basisvare, men ikke er det: slik, drikkevarer og specialmel, der købes til opskriften.
    private static readonly HashSet<string> NotStapleWords =
    [
        "karamel", "krymmel", "kagekrymmel", "kokosmel", "mandelmel",
        "danskvand", "sodavand", "kokosvand", "tonicvand", "mineralvand", "rosenvand"
    ];

    // Krydderurter, der er basisvarer, når de er tørrede eller stødte. Friske krydderurter er indkøbsvarer.
    private static readonly HashSet<string> Herbs =
    [
        "oregano", "timian", "basilikum", "rosmarin", "estragon", "mynte", "persille", "dild", "koriander", "chili",
        "salvie", "merian", "ingefær", "purløg", "fennikelfrø", "kommen"
    ];

    /// <summary>
    /// Basisvare efter en manuel rettelse, hvis ingrediensen har en i <paramref name="corrections"/> (ingrediens-id → IsStaple),
    /// og ellers efter reglerne for navnet.
    /// </summary>
    public static bool IsStaple(int? ingredientId, string? name, IReadOnlyDictionary<int, bool> corrections) =>
        ingredientId is { } id && corrections.TryGetValue(id, out var isStaple) ? isStaple : IsStaple(name);

    /// <summary>True, hvis ingrediensen med navnet <paramref name="name"/> (uden note) er en basisvare efter reglerne.</summary>
    public static bool IsStaple(string? name)
    {
        var text = Normalize(name);
        if (text.Length == 0 || FreshForms.Any(text.Contains))
        {
            return false;
        }

        return Alternatives(Head(text)).Any(IsStapleAlternative);
    }

    // Små bogstaver, ét mellemrum og "el."/"ell."/"," som "eller", så alternativerne kan skilles ad.
    private static string Normalize(string? name)
    {
        var text = (name ?? string.Empty).ToLowerInvariant().Replace('$', ' ').Replace(",", " eller ");
        text = Whitespace().Replace(text, " ").Trim();
        text = ShortOr().Replace(text, " eller ");
        return text.Replace("-eller ", "- eller ").Trim();
    }

    // Navnet frem til det første forholdsord: "olie til friture" → "olie", "salat efter eget valg" → "salat".
    private static string Head(string text)
    {
        var words = text.Split(' ');
        var end = Array.FindIndex(words, 1, word => Prepositions.Contains(word) || word.StartsWith('('));
        return string.Join(' ', end < 0 ? words : words[..end]);
    }

    // "frisk eller tørret timian" → "frisk timian", "tørret timian". "sesam- eller olivenolie" → "olivenolie".
    private static IEnumerable<string> Alternatives(string head)
    {
        var alternatives = head.Split(" eller ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var lastNoun = alternatives.Length == 0 ? string.Empty : alternatives[^1].Split(' ')[^1];
        foreach (var alternative in alternatives)
        {
            if (alternative.EndsWith('-'))
            {
                // Første del af et sammensat ord ("sesam-" i "sesam- eller olivenolie"). Det sidste alternativ dækker det.
                continue;
            }

            yield return Adjectives.Contains(alternative) && alternative != lastNoun
                ? $"{alternative} {lastNoun}"
                : alternative;
        }
    }

    private static bool IsStapleAlternative(string alternative)
    {
        if (StaplePhrases.Contains(alternative))
        {
            return true;
        }

        var words = alternative.Split(' ');
        var noun = words[^1];
        var modifiers = words[..^1];
        if (modifiers.Any(ExcludingModifiers.Contains) || NotStapleWords.Contains(noun))
        {
            return false;
        }

        return StapleWords.Contains(noun)
            || StapleSuffixes.Any(noun.EndsWith)
            || (Herbs.Contains(noun) && modifiers.Any(DriedModifiers.Contains));
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();

    [GeneratedRegex(@"\s+(el|ell)\.?\s+")]
    private static partial Regex ShortOr();
}
