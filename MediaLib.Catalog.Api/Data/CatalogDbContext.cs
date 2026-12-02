using MediaLib.Catalog.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Catalog.Api.Data;

public class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<Livre> Livres => Set<Livre>();
    public DbSet<Auteur> Auteurs => Set<Auteur>();
    public DbSet<Categorie> Categories => Set<Categorie>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Livre>(e =>
        {
            e.HasIndex(l => l.Isbn).IsUnique();
            e.Property(l => l.Titre).HasMaxLength(200).IsRequired();
            e.Property(l => l.Isbn).HasMaxLength(13).IsRequired();

            // Restrict : impossible de supprimer un auteur/une catégorie lié à un livre
            e.HasOne(l => l.Auteur).WithMany(a => a.Livres)
                .HasForeignKey(l => l.AuteurId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(l => l.Categorie).WithMany(c => c.Livres)
                .HasForeignKey(l => l.CategorieId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Auteur>(e =>
        {
            e.Property(a => a.Nom).HasMaxLength(100).IsRequired();
            e.Property(a => a.Prenom).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Categorie>(e =>
        {
            e.Property(c => c.Libelle).HasMaxLength(100).IsRequired();
        });
    }
}