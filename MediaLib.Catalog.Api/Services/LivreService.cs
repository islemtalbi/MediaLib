using MediaLib.Catalog.Api.Data;
using MediaLib.Catalog.Api.Entities;
using MediaLib.Shared.Catalog;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Catalog.Api.Services;

public class LivreService(CatalogDbContext db) : ILivreService
{
    public async Task<ServiceResult<LivreDto>> ReserverAsync(int id)
    {
        var livre = await db.Livres.FindAsync(id);
        if (livre is null) return new(ResultStatus.NotFound, Error: "Livre introuvable.");
        if (livre.NombreDisponibles <= 0)
            return new(ResultStatus.Conflict, Error: "Aucun exemplaire disponible.");

        livre.NombreDisponibles--;
        await db.SaveChangesAsync();
        return new(ResultStatus.Ok, (await ObtenirAsync(id))!);
    }

    public async Task<ServiceResult<bool>> LibererAsync(int id)
    {
        var livre = await db.Livres.FindAsync(id);
        if (livre is null) return new(ResultStatus.NotFound, Error: "Livre introuvable.");

        if (livre.NombreDisponibles < livre.NombreExemplaires)
            livre.NombreDisponibles++;
        await db.SaveChangesAsync();
        return new(ResultStatus.Ok, true);
    }
    public async Task<PagedResult<LivreDto>> ListerAsync(
        string? recherche, int? categorieId, string? tri, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Livres.AsNoTracking()
            .Include(l => l.Auteur)
            .Include(l => l.Categorie)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(recherche))
        {
            var r = recherche.Trim().ToLower();
            query = query.Where(l => l.Titre.ToLower().Contains(r)
                || l.Auteur.Nom.ToLower().Contains(r)
                || l.Auteur.Prenom.ToLower().Contains(r));
        }

        if (categorieId is not null)
            query = query.Where(l => l.CategorieId == categorieId);

        query = tri?.ToLower() switch
        {
            "titre_desc" => query.OrderByDescending(l => l.Titre),
            "annee" => query.OrderBy(l => l.AnneePublication),
            "annee_desc" => query.OrderByDescending(l => l.AnneePublication),
            "recent" => query.OrderByDescending(l => l.Id),
            _ => query.OrderBy(l => l.Titre)
        };

        var total = await query.CountAsync();

        var livres = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var items = livres.Select(ToDto).ToList();

        return new PagedResult<LivreDto>(items, page, pageSize, total);
    }

    public async Task<LivreDto?> ObtenirAsync(int id)
    {
        var l = await db.Livres.AsNoTracking()
            .Include(x => x.Auteur)
            .Include(x => x.Categorie)
            .FirstOrDefaultAsync(x => x.Id == id);

        return l is null ? null : ToDto(l);
    }

    public async Task<ServiceResult<LivreDto>> CreerAsync(LivreCreateDto dto)
    {
        if (!await db.Auteurs.AnyAsync(a => a.Id == dto.AuteurId))
            return new(ResultStatus.NotFound, Error: "Auteur introuvable.");
        if (!await db.Categories.AnyAsync(c => c.Id == dto.CategorieId))
            return new(ResultStatus.NotFound, Error: "Catégorie introuvable.");
        if (await db.Livres.AnyAsync(l => l.Isbn == dto.Isbn))
            return new(ResultStatus.Conflict, Error: "Cet ISBN existe déjà.");

        var livre = new Livre
        {
            Titre = dto.Titre,
            Isbn = dto.Isbn,
            Resume = dto.Resume,
            AnneePublication = dto.AnneePublication,
            NombreExemplaires = dto.NombreExemplaires,
            NombreDisponibles = dto.NombreExemplaires,
            CouvertureUrl = dto.CouvertureUrl,
            AuteurId = dto.AuteurId,
            CategorieId = dto.CategorieId
        };

        db.Livres.Add(livre);
        await db.SaveChangesAsync();

        return new(ResultStatus.Ok, (await ObtenirAsync(livre.Id))!);
    }

    public async Task<ServiceResult<LivreDto>> ModifierAsync(int id, LivreCreateDto dto)
    {
        var livre = await db.Livres.FindAsync(id);
        if (livre is null)
            return new(ResultStatus.NotFound, Error: "Livre introuvable.");
        if (!await db.Auteurs.AnyAsync(a => a.Id == dto.AuteurId))
            return new(ResultStatus.NotFound, Error: "Auteur introuvable.");
        if (!await db.Categories.AnyAsync(c => c.Id == dto.CategorieId))
            return new(ResultStatus.NotFound, Error: "Catégorie introuvable.");
        if (await db.Livres.AnyAsync(l => l.Isbn == dto.Isbn && l.Id != id))
            return new(ResultStatus.Conflict, Error: "Cet ISBN existe déjà.");

        // Exemplaires actuellement empruntés : on ne peut pas descendre en dessous
        var empruntes = livre.NombreExemplaires - livre.NombreDisponibles;
        if (dto.NombreExemplaires < empruntes)
            return new(ResultStatus.Conflict,
                Error: $"{empruntes} exemplaire(s) sont actuellement empruntés.");

        livre.Titre = dto.Titre;
        livre.Isbn = dto.Isbn;
        livre.Resume = dto.Resume;
        livre.AnneePublication = dto.AnneePublication;
        livre.NombreExemplaires = dto.NombreExemplaires;
        livre.NombreDisponibles = dto.NombreExemplaires - empruntes;
        livre.CouvertureUrl = dto.CouvertureUrl;
        livre.AuteurId = dto.AuteurId;
        livre.CategorieId = dto.CategorieId;

        await db.SaveChangesAsync();
        return new(ResultStatus.Ok, (await ObtenirAsync(id))!);
    }

    public async Task<ServiceResult<bool>> SupprimerAsync(int id)
    {
        var livre = await db.Livres.FindAsync(id);
        if (livre is null)
            return new(ResultStatus.NotFound, Error: "Livre introuvable.");
        if (livre.NombreDisponibles < livre.NombreExemplaires)
            return new(ResultStatus.Conflict, Error: "Des exemplaires sont empruntés.");

        db.Livres.Remove(livre);
        await db.SaveChangesAsync();
        return new(ResultStatus.Ok, true);
    }

    private static LivreDto ToDto(Livre l) => new(
        l.Id, l.Titre, l.Isbn, l.Resume, l.AnneePublication,
        l.NombreExemplaires, l.NombreDisponibles, l.CouvertureUrl,
        l.AuteurId, l.Auteur.Prenom + " " + l.Auteur.Nom,
        l.CategorieId, l.Categorie.Libelle);
}