namespace MediaLib.Loans.Api.Entities;

public class Emprunt
{
    public int Id { get; set; }
    public int LivreId { get; set; }
    public string LivreTitre { get; set; } = "";   // instantané du titre
    public string UtilisateurId { get; set; } = "";
    public string? UtilisateurNom { get; set; }
    public string? UtilisateurEmail { get; set; }
    public DateTime DateEmprunt { get; set; }
    public DateTime DateRetourPrevue { get; set; }
    public DateTime? DateRetourEffective { get; set; }

    public bool EstEnCours => DateRetourEffective is null;
}