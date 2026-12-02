using MediaLib.Catalog.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Catalog.Api.Data;

public static class CatalogSeeder
{
    public static async Task SeedAsync(CatalogDbContext db)
    {
        await db.Database.MigrateAsync();

        if (await db.Livres.AnyAsync()) return;

        var auteurs = new List<Auteur>
        {
            new() { Nom = "Hugo", Prenom = "Victor", Biographie = "Écrivain français du XIXe siècle, figure majeure du romantisme." },
            new() { Nom = "Camus", Prenom = "Albert", Biographie = "Écrivain et philosophe français, prix Nobel de littérature 1957." },
            new() { Nom = "Zola", Prenom = "Émile", Biographie = "Chef de file du naturalisme." },
            new() { Nom = "Flaubert", Prenom = "Gustave", Biographie = "Romancier français, maître du réalisme." },
            new() { Nom = "Saint-Exupéry", Prenom = "Antoine de", Biographie = "Écrivain et aviateur français." },
            new() { Nom = "Orwell", Prenom = "George", Biographie = "Écrivain britannique, auteur de romans dystopiques." },
            new() { Nom = "Christie", Prenom = "Agatha", Biographie = "Reine du roman policier britannique." },
            new() { Nom = "Asimov", Prenom = "Isaac", Biographie = "Auteur de science-fiction et vulgarisateur scientifique." },
            new() { Nom = "Mahfouz", Prenom = "Naguib", Biographie = "Écrivain égyptien, prix Nobel de littérature 1988." },
            new() { Nom = "Verne", Prenom = "Jules", Biographie = "Pionnier du roman d'aventures et d'anticipation." }
        };

        var categories = new List<Categorie>
        {
            new() { Libelle = "Roman" },
            new() { Libelle = "Policier" },
            new() { Libelle = "Science-fiction" },
            new() { Libelle = "Classique" },
            new() { Libelle = "Jeunesse" }
        };

        db.Auteurs.AddRange(auteurs);
        db.Categories.AddRange(categories);
        await db.SaveChangesAsync(); // génère les Id

        var a = auteurs; var c = categories;
        int isbn = 1000;
        Livre L(string titre, int annee, Auteur auteur, Categorie cat, int ex) => new()
        {
            Titre = titre,
            Isbn = "978200000" + (isbn++).ToString(),   // 13 chiffres
            Resume = $"Résumé de « {titre} ».",
            AnneePublication = annee,
            NombreExemplaires = ex,
            NombreDisponibles = ex,
            AuteurId = auteur.Id,
            CategorieId = cat.Id
        };

        db.Livres.AddRange(
            L("Les Misérables", 1862, a[0], c[3], 3),
            L("Notre-Dame de Paris", 1831, a[0], c[3], 2),
            L("Les Contemplations", 1856, a[0], c[3], 1),
            L("L'Étranger", 1942, a[1], c[0], 4),
            L("La Peste", 1947, a[1], c[0], 3),
            L("Le Mythe de Sisyphe", 1942, a[1], c[3], 2),
            L("Germinal", 1885, a[2], c[0], 3),
            L("L'Assommoir", 1877, a[2], c[0], 2),
            L("Nana", 1880, a[2], c[0], 2),
            L("Madame Bovary", 1857, a[3], c[3], 4),
            L("L'Éducation sentimentale", 1869, a[3], c[3], 2),
            L("Salammbô", 1862, a[3], c[3], 1),
            L("Le Petit Prince", 1943, a[4], c[4], 5),
            L("Vol de nuit", 1931, a[4], c[0], 2),
            L("Terre des hommes", 1939, a[4], c[0], 2),
            L("1984", 1949, a[5], c[2], 4),
            L("La Ferme des animaux", 1945, a[5], c[2], 3),
            L("Hommage à la Catalogne", 1938, a[5], c[0], 1),
            L("Le Crime de l'Orient-Express", 1934, a[6], c[1], 3),
            L("Dix petits nègres", 1939, a[6], c[1], 3),
            L("Mort sur le Nil", 1937, a[6], c[1], 2),
            L("Fondation", 1951, a[7], c[2], 3),
            L("Les Robots", 1950, a[7], c[2], 2),
            L("La Fin de l'éternité", 1955, a[7], c[2], 1),
            L("Impasse des deux palais", 1956, a[8], c[0], 2),
            L("Les Fils de la médina", 1959, a[8], c[0], 2),
            L("Le Voleur et les Chiens", 1961, a[8], c[0], 1),
            L("Vingt mille lieues sous les mers", 1870, a[9], c[4], 4),
            L("Le Tour du monde en quatre-vingts jours", 1872, a[9], c[4], 3),
            L("Voyage au centre de la Terre", 1864, a[9], c[4], 3)
        );

        await db.SaveChangesAsync();
    }
}