using api.Repositories.Categories.Dtos;

namespace api.Dtos.Categories;

public static class CategoriesMapper
{
    /// <summary>Ikonet, når en kategori ikke har fået et (sync'en sætter aldrig ikoner).</summary>
    public const string DefaultIcon = "cookie";

    public static GetAllCategoriesResponseDto ToGetAllCategoriesResponseDto(this CategoryDto category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Icon = category.Icon ?? DefaultIcon,
        RecipeCount = category.RecipeCount,
        ParentId = category.ParentId
    };

    public static GetByIdCategoriesResponseDto ToGetByIdCategoriesResponseDto(this CategoryDto category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Icon = category.Icon ?? DefaultIcon,
        RecipeCount = category.RecipeCount,
        ParentId = category.ParentId
    };
}
