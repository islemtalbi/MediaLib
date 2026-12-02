using MediaLib.Catalog.Api.Data;
using MediaLib.Catalog.Api.Entities;
using MediaLib.Shared.Catalog;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Catalog.Api.Services;

public class AuteurService(CatalogDbContext db) : IAuteurService
{
    public async Task<List<AuteurDto>> ListerAsync() =>
        await db.Auteurs.AsNoTracking()
            .OrderBy(a => a.Nom).ThenBy(a => a.Prenom)
            .Select(a => new AuteurDto(a.Id, a.Nom, a.Prenom, a.Biographie))
            .ToListAsync();

    public async Task<AuteurDto?> ObtenirAsync(int id) =>
        await db.Auteurs.AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new AuteurDto(a.Id, a.Nom, a.Prenom, a.Biographie))
            .FirstOrDefaultAsync();

    public async Task<ServiceResult<AuteurDto>> CreerAsync(AuteurCreateDto dto)
    {
        var auteur = new Auteur
        {
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            Biographie = dto.Biographie
        };
        db.Auteurs.Add(auteur);
        await db.SaveChangesAsync();
        return new(ResultStatus.Ok, new AuteurDto(auteur.Id, auteur.Nom, auteur.Prenom, auteur.Biographie));
    }

    public async Task<ServiceResult<AuteurDto>> ModifierAsync(int id, AuteurCreateDto dto)
    {
        var auteur = await db.Auteurs.FindAsync(id);
        if (auteur is null)
            return new(ResultStatus.NotFound, Error: "Auteur introuvable.");

        auteur.Nom = dto.Nom;
        auteur.Prenom = dto.Prenom;
        auteur.Biographie = dto.Biographie;
        await db.SaveChangesAsync();
        return new(ResultStatus.Ok, new AuteurDto(auteur.Id, auteur.Nom, auteur.Prenom, auteur.Biographie));
    }

    public async Task<ServiceResult<bool>> SupprimerAsync(int id)
    {
        var auteur = await db.Auteurs.FindAsync(id);
        if (auteur is null)
            return new(ResultStatus.NotFound, Error: "Auteur introuvable.");

        // Règle métier : pas de suppression si au moins un livre est lié
        if (await db.Livres.AnyAsync(l => l.AuteurId == id))
            return new(ResultStatus.Conflict, Error: "Cet auteur est lié à au moins un livre.");

        db.Auteurs.Remove(auteur);
        await db.SaveChangesAsync();
        return new(ResultStatus.Ok, true);
    }
}