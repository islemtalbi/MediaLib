using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared.Catalog;

public record AuteurDto(int Id, string Nom, string Prenom, string? Biographie);

public class AuteurCreateDto
{
    [Required, StringLength(100)]
    public string Nom { get; set; } = "";

    [Required, StringLength(100)]
    public string Prenom { get; set; } = "";

    [StringLength(2000)]
    public string? Biographie { get; set; }
}