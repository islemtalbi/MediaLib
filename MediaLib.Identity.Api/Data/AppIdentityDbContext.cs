using MediaLib.Identity.Api.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Identity.Api.Data;

public class AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options)
    : IdentityDbContext<Utilisateur>(options)
{
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);   // indispensable pour les tables Identity

        builder.Entity<Utilisateur>(e =>
        {
            e.Property(u => u.Nom).HasMaxLength(100).IsRequired();
            e.Property(u => u.Prenom).HasMaxLength(100).IsRequired();
        });

        builder.Entity<RefreshToken>(e =>
        {
            e.HasIndex(t => t.TokenHash).IsUnique();
            e.HasOne(t => t.Utilisateur).WithMany()
                .HasForeignKey(t => t.UtilisateurId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}