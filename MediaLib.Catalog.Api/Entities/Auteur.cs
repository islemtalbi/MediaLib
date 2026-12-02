namespace MediaLib.Catalog.Api.Entities;

public class Auteur
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public string Prenom { get; set; } = "";
    public string? Biographie { get; set; }

    public List<Livre> Livres { get; set; } = [];
}