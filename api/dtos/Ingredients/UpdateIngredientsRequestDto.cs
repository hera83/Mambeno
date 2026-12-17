using System.ComponentModel;

namespace api.Dtos.Ingredients;

[Description("The ingredient's classification. Applies to the ingredient in every recipe.")]
public class UpdateIngredientsRequestDto
{
    [Description("true = pantry staple, false = grocery to buy. null (or left out) removes the manual correction, so the built-in rules decide again.")]
    public bool? IsStaple { get; set; }
}
