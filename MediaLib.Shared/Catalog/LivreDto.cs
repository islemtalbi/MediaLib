using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared.Catalog;

public record LivreDto(
    int Id,
    string Titre,
    string Isbn,
    string? Resume,
    int AnneePublication,
    int NombreExemplaires,
    int NombreDisponibles,
    string? CouvertureUrl,
    int AuteurId,
    string AuteurNom,
    int CategorieId,
    string CategorieLibelle);

public class LivreCreateDto
{
    [Required, StringLength(200)]
    public string Titre { get; set; } = "";

    [Required, RegularExpression(@"^(\d{10}|\d{13})$",
        ErrorMessage = "L'ISBN doit contenir 10 ou 13 chiffres.")]
    public string Isbn { get; set; } = "";

    [StringLength(2000)]
    public string? Resume { get; set; }

    [Range(1000, 2100)]
    public int AnneePublication { get; set; } = DateTime.Now.Year;

    [Range(1, 1000)]
    public int NombreExemplaires { get; set; } = 1;

    [Url]
    public string? CouvertureUrl { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choisissez un auteur.")]
    public int AuteurId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choisissez une catégorie.")]
    public int CategorieId { get; set; }
}