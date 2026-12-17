using System.Linq.Expressions;
using api.Data.Models;
using api.Repositories.IngredientClassifications.Dtos;

namespace api.Repositories.IngredientClassifications.Mappers;

public static class IngredientClassificationMapper
{
    public static readonly Expression<Func<IngredientClassification, IngredientClassificationDto>> ToDtoExpression = x => new IngredientClassificationDto
    {
        Id = x.Id,
        IsStaple = x.IsStaple,
        CreatedAt = x.CreatedAt,
        UpdatedAt = x.UpdatedAt
    };

    private static readonly Func<IngredientClassification, IngredientClassificationDto> CompiledToDto = ToDtoExpression.Compile();

    public static IngredientClassificationDto ToDto(this IngredientClassification entity) => CompiledToDto(entity);
}
