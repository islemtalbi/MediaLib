using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared.Auth;

public record UtilisateurAdminDto(
    string Id, string Email, string Nom, string Prenom,
    DateTime DateInscription, string Role, bool Actif);

public class ChangerRoleDto
{
    [Required] public string Role { get; set; } = "";
}

public class UpdateProfilDto
{
    [Required, StringLength(100)] public string Nom { get; set; } = "";
    [Required, StringLength(100)] public string Prenom { get; set; } = "";
}