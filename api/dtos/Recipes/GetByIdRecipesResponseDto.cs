using System.ComponentModel;

namespace api.Dtos.Recipes;

// Samme felter som i listen (RecipeItemDto), som i Mors Opskrifter.
[Description("A recipe with ingredients and method. Same fields as the items in the recipe search.")]
public class GetByIdRecipesResponseDto : RecipeItemDto;
