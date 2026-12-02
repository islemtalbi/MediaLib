using Microsoft.AspNetCore.Identity;

namespace MediaLib.Identity.Api.Entities;

public class Utilisateur : IdentityUser
{
    public string Nom { get; set; } = "";
    public string Prenom { get; set; } = "";
    public DateTime DateInscription { get; set; } = DateTime.UtcNow;
}