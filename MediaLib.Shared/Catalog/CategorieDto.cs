using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared.Catalog;

public record CategorieDto(int Id, string Libelle);

public class CategorieCreateDto
{
    [Required, StringLength(100)]
    public string Libelle { get; set; } = "";
}