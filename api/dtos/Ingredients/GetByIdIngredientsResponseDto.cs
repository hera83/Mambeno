using System.ComponentModel;

namespace api.Dtos.Ingredients;

[Description("One ingredient with its classification. Same fields as the items in the ingredient search.")]
public class GetByIdIngredientsResponseDto : IngredientItemDto;
