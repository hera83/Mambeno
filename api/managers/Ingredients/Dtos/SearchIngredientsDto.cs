namespace api.Managers.Ingredients.Dtos;

/// <summary>Filtre og sider til søgningen i ingredienserne. Alle filtre er valgfri og kombineres (AND).</summary>
public class SearchIngredientsDto
{
    /// <summary>Tekst i navnet (uden forskel på store og små bogstaver).</summary>
    public string? Search { get; set; }

    /// <summary>Kun basisvarer (true) eller kun indkøbsvarer (false).</summary>
    public bool? IsStaple { get; set; }

    /// <summary>Kun manuelt rettede (true) eller kun dem, reglerne afgør (false).</summary>
    public bool? IsManual { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}
