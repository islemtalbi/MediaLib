namespace MediaLib.Identity.Api.Entities;

public class RefreshToken
{
    public int Id { get; set; }
    public string UtilisateurId { get; set; } = "";
    public Utilisateur Utilisateur { get; set; } = null!;

    // on stocke le hash du jeton, jamais le jeton lui-même
    public string TokenHash { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }

    public bool EstActif => RevokedAt is null && ExpiresAt > DateTime.UtcNow;
}