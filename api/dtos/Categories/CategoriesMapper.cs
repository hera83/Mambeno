using RepositoryCategoryDto = api.Repositories.Categories.Dtos.CategoryDto;

namespace api.Dtos.Categories;

public static class CategoriesMapper
{
    /// <summary>Ikonet, når en kategori ikke har fået et (sync'en sætter aldrig ikoner).</summary>
    public const string DefaultIcon = "cookie";

    public static CategoryDto ToCategoryDto(this RepositoryCategoryDto category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Icon = category.Icon ?? DefaultIcon,
        RecipeCount = category.RecipeCount,
        ParentId = category.ParentId
    };
}
