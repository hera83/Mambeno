using System.Globalization;
using api.Repositories.Categories.Dtos;
using api.Repositories.Recipes.Dtos;
using api.Services.Mambeno.Dtos.Common;
using MambenoCategories = api.Services.Mambeno.Dtos.Categories;
using MambenoRecipes = api.Services.Mambeno.Dtos.Recipes;

namespace api.Managers.RecipeSync.Mappers;

/// <summary>Oversætter Mambenos WordPress-format til repositoriernes kilde-Dtos: ren tekst, hele minutter og UTC.</summary>
public static class RecipeSourceMapper
{
    /// <summary>Længste billedlink, der gemmes (kolonnen ImageUrl i Recipes og Categories).</summary>
    public const int MaxImageUrlLength = 1000;

    public static SourceCategoryDto ToSourceCategoryDto(this MambenoCategories.CategoryDto category) => new()
    {
        MambenoId = category.Id,
        Name = HtmlText.ToPlainText(category.Name),
        Slug = category.Slug,
        ImageUrl = ToImageUrl(category.YoastHeadJson),
        // 0 betyder, at kategorien ligger øverst.
        ParentMambenoId = category.Parent == 0 ? null : category.Parent
    };

    public static SourceRecipeDto ToSourceRecipeDto(
        this MambenoRecipes.RecipeDto recipe,
        List<MambenoRecipes.RecipeIngredientDto> ingredients,
        List<MambenoRecipes.RecipeInstructionDto> instructions,
        DateTime fetchedAt,
        string? featuredImageUrl = null)
    {
        var meta = recipe.Meta;
        return new SourceRecipeDto
        {
            MambenoId = recipe.Id,
            Title = HtmlText.ToPlainText(recipe.Title.Rendered),
            Slug = recipe.Slug,
            SourceUrl = recipe.Link,
            Description = HtmlText.ToPlainTextOrNull(meta.RecipeDescription),
            ImageUrl = ToImageUrl(recipe.YoastHeadJson) ?? ToImageUrl(featuredImageUrl),
            KitchenTimeMinutes = ToWholeNumber(meta.RecipePrepTime),
            WaitingTimeMinutes = ToWholeNumber(meta.RecipeCookTime),
            Servings = ToPositiveWholeNumber(meta.RecipeServingsNormalized) ?? ToPositiveWholeNumber(meta.RecipeServings),
            ServingsDescription = HtmlText.ToPlainTextOrNull(meta.RecipeServingsType),
            Notes = HtmlText.ToPlainTextOrNull(meta.RecipeNotes),
            PublishedAt = AsUtc(recipe.DateGmt),
            SourceModifiedAt = AsUtc(recipe.ModifiedGmt),
            FetchedAt = fetchedAt,
            Ingredients = ingredients.Select(ToSourceIngredientDto).OfType<SourceRecipeIngredientDto>().ToList(),
            Steps = instructions.Select(ToSourceStepDto).OfType<SourceRecipeStepDto>().ToList(),
            CategoryMambenoIds = recipe.Categories
        };
    }

    /// <summary>
    /// Linket til billedet: det første billede i Yoasts og_image, hvis det er et absolut http(s)-link på højst
    /// <see cref="MaxImageUrlLength"/> tegn. Ellers null, så API'et viser standardbilledet. Kun linket gemmes, aldrig billedet.
    /// </summary>
    public static string? ToImageUrl(YoastHeadJsonDto? yoast) =>
        ToImageUrl(yoast?.OgImage?.Select(x => x.Url).FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)));

    /// <summary>Linket, hvis det er et absolut http(s)-link på højst <see cref="MaxImageUrlLength"/> tegn, ellers null.</summary>
    public static string? ToImageUrl(string? imageUrl)
    {
        var url = imageUrl?.Trim();
        return url is { Length: > 0 and <= MaxImageUrlLength }
               && Uri.TryCreate(url, UriKind.Absolute, out var uri)
               && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
            ? url
            : null;
    }

    /// <summary>Mambenos ændringsdato er UTC uden tidszone-markering.</summary>
    public static DateTime AsUtc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);

    // Tomme linjer (hverken navn eller mængde) springes over.
    private static SourceRecipeIngredientDto? ToSourceIngredientDto(MambenoRecipes.RecipeIngredientDto ingredient)
    {
        var name = HtmlText.ToPlainText(ingredient.Ingredient);
        var amount = ingredient.Amount.Trim();
        if (name.Length == 0 && amount.Length == 0)
        {
            return null;
        }

        return new SourceRecipeIngredientDto
        {
            GroupName = HtmlText.ToPlainTextOrNull(ingredient.Group),
            Amount = amount,
            Quantity = amount.Length == 0 ? null : ingredient.AmountNormalized ?? ParseQuantity(amount),
            Unit = ingredient.Unit.Trim(),
            Name = name,
            Notes = HtmlText.ToPlainTextOrNull(ingredient.Notes),
            MambenoIngredientId = ingredient.IngredientId
        };
    }

    // Tomme trin springes over.
    private static SourceRecipeStepDto? ToSourceStepDto(MambenoRecipes.RecipeInstructionDto instruction)
    {
        var text = HtmlText.ToPlainText(instruction.Description);
        return text.Length == 0
            ? null
            : new SourceRecipeStepDto { GroupName = HtmlText.ToPlainTextOrNull(instruction.Group), Text = text };
    }

    private static int? ToWholeNumber(double? value) => value is null ? null : (int)Math.Round(value.Value);

    private static int? ToPositiveWholeNumber(double? value) => value is > 0 ? (int)Math.Round(value.Value) : null;

    private static double? ParseQuantity(string amount) =>
        double.TryParse(amount.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : null;
}
