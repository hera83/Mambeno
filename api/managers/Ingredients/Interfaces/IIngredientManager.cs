using api.Managers.Ingredients.Dtos;

namespace api.Managers.Ingredients.Interfaces;

public interface IIngredientManager
{
    /// <summary>
    /// Søger i alle ingredienser, der findes i mindst én opskrift, med klassificeringen. De mest brugte kommer først.
    /// Siden rettes til mindst 1 og sidestørrelsen til 1-500.
    /// </summary>
    Task<IngredientSearchResultDto> SearchAsync(SearchIngredientsDto search, CancellationToken cancellationToken = default);

    /// <summary>Én ingrediens med klassificeringen, eller null, hvis ingen opskrift har den.</summary>
    Task<ClassifiedIngredientDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retter klassificeringen: true = basisvare, false = indkøbsvare, null = tilbage til reglerne (rettelsen slettes).
    /// Returnerer ingrediensen, som den er nu, eller null, hvis ingen opskrift har den (så gemmes intet).
    /// </summary>
    Task<ClassifiedIngredientDto?> UpdateAsync(int id, bool? isStaple, CancellationToken cancellationToken = default);
}
