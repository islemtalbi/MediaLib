using MediaLib.Catalog.Api.Data;
using MediaLib.Catalog.Api.Entities;
using MediaLib.Shared.Catalog;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Catalog.Api.Services;

public class CategorieService(CatalogDbContext db) : ICategorieService
{
    public async Task<List<CategorieDto>> ListerAsync() =>
        await db.Categories.AsNoTracking()
            .OrderBy(c => c.Libelle)
            .Select(c => new CategorieDto(c.Id, c.Libelle))
            .ToListAsync();

    public async Task<CategorieDto?> ObtenirAsync(int id) =>
        await db.Categories.AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CategorieDto(c.Id, c.Libelle))
            .FirstOrDefaultAsync();

    public async Task<ServiceResult<CategorieDto>> CreerAsync(CategorieCreateDto dto)
    {
        if (await db.Categories.AnyAsync(c => c.Libelle == dto.Libelle))
            return new(ResultStatus.Conflict, Error: "Cette catégorie existe déjà.");

        var cat = new Categorie { Libelle = dto.Libelle };
        db.Categories.Add(cat);
        await db.SaveChangesAsync();
        return new(ResultStatus.Ok, new CategorieDto(cat.Id, cat.Libelle));
    }

    public async Task<ServiceResult<CategorieDto>> ModifierAsync(int id, CategorieCreateDto dto)
    {
        var cat = await db.Categories.FindAsync(id);
        if (cat is null)
            return new(ResultStatus.NotFound, Error: "Catégorie introuvable.");
        if (await db.Categories.AnyAsync(c => c.Libelle == dto.Libelle && c.Id != id))
            return new(ResultStatus.Conflict, Error: "Cette catégorie existe déjà.");

        cat.Libelle = dto.Libelle;
        await db.SaveChangesAsync();
        return new(ResultStatus.Ok, new CategorieDto(cat.Id, cat.Libelle));
    }

    public async Task<ServiceResult<bool>> SupprimerAsync(int id)
    {
        var cat = await db.Categories.FindAsync(id);
        if (cat is null)
            return new(ResultStatus.NotFound, Error: "Catégorie introuvable.");

        if (await db.Livres.AnyAsync(l => l.CategorieId == id))
            return new(ResultStatus.Conflict, Error: "Cette catégorie est liée à au moins un livre.");

        db.Categories.Remove(cat);
        await db.SaveChangesAsync();
        return new(ResultStatus.Ok, true);
    }
}