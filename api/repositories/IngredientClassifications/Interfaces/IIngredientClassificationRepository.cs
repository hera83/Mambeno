using api.Repositories.IngredientClassifications.Dtos;

namespace api.Repositories.IngredientClassifications.Interfaces;

public interface IIngredientClassificationRepository
{
    /// <summary>Rettelserne for de givne ingrediens-id'er. Id'er uden rettelse er ikke med.</summary>
    Task<List<IngredientClassificationDto>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default);

    /// <summary>Alle rettelser.</summary>
    Task<List<IngredientClassificationDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Opretter eller retter rettelsen for ingrediensen og returnerer den.</summary>
    Task<IngredientClassificationDto> SetAsync(int id, bool isStaple, CancellationToken cancellationToken = default);

    /// <summary>Sletter rettelsen, så reglerne gælder igen. True, hvis der var en.</summary>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
