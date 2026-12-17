using System.Linq.Expressions;
using api.Data.Models;
using api.Repositories.Categories.Dtos;

namespace api.Repositories.Categories.Mappers;

public static class CategoryMapper
{
    public static readonly Expression<Func<Category, CategoryDto>> ToDtoExpression = x => new CategoryDto
    {
        Id = x.Id,
        Name = x.Name,
        Icon = x.Icon,
        ImageUrl = x.ImageUrl,
        RecipeCount = x.Recipes.Count,
        ParentId = x.ParentId
    };

    private static readonly Func<Category, CategoryDto> CompiledToDto = ToDtoExpression.Compile();

    /// <summary>Til en kategori i hukommelsen. RecipeCount kræver, at Recipes er indlæst.</summary>
    public static CategoryDto ToDto(this Category entity) => CompiledToDto(entity);

    public static readonly Expression<Func<Category, CategorySyncStateDto>> ToSyncStateExpression = x => new CategorySyncStateDto
    {
        Id = x.Id,
        MambenoId = x.MambenoId,
        Name = x.Name
    };

    public static Category ToEntity(this SourceCategoryDto dto, DateTime now) => new()
    {
        MambenoId = dto.MambenoId,
        Name = dto.Name,
        Slug = dto.Slug,
        ImageUrl = dto.ImageUrl,
        CreatedAt = now,
        UpdatedAt = now
    };

    /// <summary>Opdaterer navn, slug og billedlink. Returnerer true, hvis noget blev ændret. Forælderen sættes af repositoriet.</summary>
    public static bool ApplyTo(this SourceCategoryDto dto, Category entity, DateTime now)
    {
        if (entity.Name == dto.Name && entity.Slug == dto.Slug && entity.ImageUrl == dto.ImageUrl)
        {
            return false;
        }

        entity.Name = dto.Name;
        entity.Slug = dto.Slug;
        entity.ImageUrl = dto.ImageUrl;
        entity.UpdatedAt = now;
        return true;
    }
}
