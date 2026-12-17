using System.ComponentModel;
using api.Dtos.Categories;
using api.Infrastructure.Images;
using api.Infrastructure.Mcp;
using api.Repositories.Categories.Interfaces;
using ModelContextProtocol.Server;

namespace api.Mcp.Tools;

[McpServerToolType]
public class CategoriesTools(ICategoryRepository categoryRepository, DefaultImageUrlProvider defaultImageUrlProvider)
{
    [McpServerTool(Name = "categories_get_all", Title = "Get all categories",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("""
        Returns all recipe categories from Mambeno with their recipe count. Category names are in Danish.
        Use it to find a category's id or exact name before recipes_search with categoryId or category.
        Access: All keys (the master key and issued keys).
        Errors: none expected.
        API: GET /api/v1/categories
        """)]
    public async Task<List<GetAllCategoriesResponseDto>> GetAll(CancellationToken cancellationToken)
    {
        var categories = await categoryRepository.GetAllAsync(cancellationToken);
        var defaultImageUrl = defaultImageUrlProvider.GetUrl();
        return categories.Select(x => x.ToGetAllCategoriesResponseDto(defaultImageUrl)).ToList();
    }

    [McpServerTool(Name = "categories_get_by_id", Title = "Get one category",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("""
        Returns one category with its recipe count.
        Find the id with categories_get_all, or from categoryId or categories in a recipe.
        Access: All keys (the master key and issued keys).
        Errors: 404 if the id doesn't exist.
        API: GET /api/v1/categories/{id}
        """)]
    public async Task<GetByIdCategoriesResponseDto> GetById(
        [Description("The category's id (integer) from categories_get_all.")] int id,
        CancellationToken cancellationToken)
    {
        var category = await categoryRepository.GetByIdAsync(id, cancellationToken)
            ?? throw McpErrors.NotFound($"Category {id} doesn't exist. Find valid ids with categories_get_all.");
        return category.ToGetByIdCategoriesResponseDto(defaultImageUrlProvider.GetUrl());
    }
}
