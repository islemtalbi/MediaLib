using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared.Loans;

public record EmpruntDto(
    int Id,
    int LivreId,
    string LivreTitre,
    string UtilisateurId,
    string? UtilisateurNom,
    string? UtilisateurEmail,
    DateTime DateEmprunt,
    DateTime DateRetourPrevue,
    DateTime? DateRetourEffective,
    bool EnRetard);

public class EmpruntCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Livre invalide.")]
    public int LivreId { get; set; }
}