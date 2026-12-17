using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using api.Managers.Ingredients;
using Microsoft.AspNetCore.Mvc;

namespace api.Dtos.Ingredients;

[Description("Filters and paging for the ingredient overview. All filters are optional and combined (AND).")]
public class SearchIngredientsRequestDto
{
    [Description("Text in the ingredient's name (case-insensitive). The names are in Danish, e.g. \"smør\" or \"mel\".")]
    [FromQuery(Name = "search")]
    public string? Search { get; set; }

    [Description("true = only pantry staples, false = only groceries to buy. Leave out for both.")]
    [FromQuery(Name = "isStaple")]
    public bool? IsStaple { get; set; }

    [Description("true = only manually corrected ingredients, false = only those decided by the rules. Leave out for both.")]
    [FromQuery(Name = "isManual")]
    public bool? IsManual { get; set; }

    [Description("Page number, starting at 1.")]
    [Range(1, int.MaxValue)]
    [FromQuery(Name = "page")]
    public int Page { get; set; } = 1;

    [Description("Ingredients per page (1–500). Default 50.")]
    [Range(1, IngredientManager.MaxPageSize)]
    [FromQuery(Name = "pageSize")]
    public int PageSize { get; set; } = 50;
}
