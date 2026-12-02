namespace MediaLib.Catalog.Api.Entities;

public class Categorie
{
    public int Id { get; set; }
    public string Libelle { get; set; } = "";

    public List<Livre> Livres { get; set; } = [];
}