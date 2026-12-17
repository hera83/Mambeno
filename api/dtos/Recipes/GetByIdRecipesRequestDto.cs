using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using api.Managers.Recipes;
using Microsoft.AspNetCore.Mvc;

namespace api.Dtos.Recipes;

// Query-parametre til GET /api/v1/recipes/{id}. Mors Opskrifter har ingen; servings er en tilføjelse i Mambeno-API'et.
[Description("Options for getting a single recipe. All fields are optional.")]
public class GetByIdRecipesRequestDto
{
    [Description("Scale the ingredient amounts to this number of servings (1-100). One serving is one person; most Mambeno recipes are for 4 servings = 2 adults and 2 children, so adults may need more. Leave out to get the recipe as at Mambeno. Amounts are rounded to kitchen-friendly values; lines without an amount, steps and times are unchanged. A recipe without servings (0) can't be scaled and is returned unchanged.")]
    [FromQuery(Name = "servings")]
    [Range(RecipeScaler.MinServings, RecipeScaler.MaxServings, ErrorMessage = "servings must be between {1} and {2}.")]
    public int? Servings { get; set; }
}
