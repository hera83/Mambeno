using api.Managers.Ingredients.Dtos;

namespace api.Dtos.Ingredients;

public static class IngredientsMapper
{
    public static SearchIngredientsDto ToSearchIngredientsDto(this SearchIngredientsRequestDto request) => new()
    {
        Search = request.Search,
        IsStaple = request.IsStaple,
        IsManual = request.IsManual,
        Page = request.Page,
        PageSize = request.PageSize
    };

    public static SearchIngredientsResponseDto ToSearchIngredientsResponseDto(this IngredientSearchResultDto result) => new()
    {
        Items = result.Items.Select(x => Fill(new IngredientItemDto(), x)).ToList(),
        TotalCount = result.TotalCount,
        Page = result.Page,
        PageSize = result.PageSize
    };

    public static GetByIdIngredientsResponseDto ToGetByIdIngredientsResponseDto(this ClassifiedIngredientDto ingredient) =>
        Fill(new GetByIdIngredientsResponseDto(), ingredient);

    public static UpdateIngredientsResponseDto ToUpdateIngredientsResponseDto(this ClassifiedIngredientDto ingredient) =>
        Fill(new UpdateIngredientsResponseDto(), ingredient);

    private static T Fill<T>(T target, ClassifiedIngredientDto source) where T : IngredientItemDto
    {
        target.Id = source.Id;
        target.Name = source.Name;
        target.IsStaple = source.IsStaple;
        target.IsManual = source.IsManual;
        target.RecipeCount = source.RecipeCount;
        return target;
    }
}
