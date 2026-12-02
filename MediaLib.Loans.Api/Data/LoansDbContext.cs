using MediaLib.Loans.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Loans.Api.Data;

public class LoansDbContext(DbContextOptions<LoansDbContext> options) : DbContext(options)
{
    public DbSet<Emprunt> Emprunts => Set<Emprunt>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Emprunt>(e =>
        {
            e.Property(x => x.LivreTitre).HasMaxLength(200).IsRequired();
            e.Property(x => x.UtilisateurId).HasMaxLength(450).IsRequired();
            e.HasIndex(x => x.UtilisateurId);
            e.Ignore(x => x.EstEnCours);
        });
    }
}