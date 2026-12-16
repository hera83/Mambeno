namespace api.Repositories.Categories.Dtos;

/// <summary>Det, sync'en skal vide om en gemt kategori.</summary>
public class CategorySyncStateDto
{
    public int Id { get; set; }
    public int MambenoId { get; set; }
    public string Name { get; set; } = string.Empty;
}
