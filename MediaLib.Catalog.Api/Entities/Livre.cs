namespace MediaLib.Catalog.Api.Entities;

public class Livre
{
    public int Id { get; set; }
    public string Titre { get; set; } = "";
    public string Isbn { get; set; } = "";
    public string? Resume { get; set; }
    public int AnneePublication { get; set; }
    public int NombreExemplaires { get; set; }
    public int NombreDisponibles { get; set; }
    public string? CouvertureUrl { get; set; }

    public int AuteurId { get; set; }
    public Auteur Auteur { get; set; } = null!;

    public int CategorieId { get; set; }
    public Categorie Categorie { get; set; } = null!;
}