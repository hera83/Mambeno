using api.Repositories.Categories.Dtos;

namespace api.Dtos.Categories;

public static class CategoriesMapper
{
    /// <summary>Ikonet, når en kategori ikke har fået et (sync'en sætter aldrig ikoner).</summary>
    public const string DefaultIcon = "cookie";

    // defaultImageUrl er linket til standardbilledet (DefaultImageUrlProvider), som bruges, når Mambeno ikke har et billede.

    public static GetAllCategoriesResponseDto ToGetAllCategoriesResponseDto(this CategoryDto category, string defaultImageUrl) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Icon = category.Icon ?? DefaultIcon,
        RecipeCount = category.RecipeCount,
        ParentId = category.ParentId,
        ImageUrl = category.ImageUrl ?? defaultImageUrl
    };

    public static GetByIdCategoriesResponseDto ToGetByIdCategoriesResponseDto(this CategoryDto category, string defaultImageUrl) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Icon = category.Icon ?? DefaultIcon,
        RecipeCount = category.RecipeCount,
        ParentId = category.ParentId,
        ImageUrl = category.ImageUrl ?? defaultImageUrl
    };
}
