using MediaLib.Loans.Api.Data;
using MediaLib.Loans.Api.Entities;
using MediaLib.Shared.Loans;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Loans.Api.Services;

public enum EmpruntStatus { Ok, NotFound, Conflict, Erreur }

public record EmpruntResult<T>(EmpruntStatus Status, T? Value = default, string? Error = null);

public interface IEmpruntService
{
    Task<EmpruntResult<EmpruntDto>> EmprunterAsync(string userId, string? nom, string? email, int livreId, string token);
    Task<List<EmpruntDto>> MesEmpruntsAsync(string userId);
    Task<List<EmpruntDto>> ListerAsync(bool? enRetard);
    Task<EmpruntResult<EmpruntDto>> RetournerAsync(int id, string token);
}

public class EmpruntService(LoansDbContext db, ICatalogClient catalog) : IEmpruntService
{
    private const int MaxEmpruntsEnCours = 5;
    private const int DureeJours = 21;

    public async Task<EmpruntResult<EmpruntDto>> EmprunterAsync(
        string userId, string? nom, string? email, int livreId, string token)
    {
        var enCours = await db.Emprunts.CountAsync(e => e.UtilisateurId == userId && e.DateRetourEffective == null);
        if (enCours >= MaxEmpruntsEnCours)
            return new(EmpruntStatus.Conflict, Error: "Maximum de 5 emprunts en cours atteint.");

        if (await db.Emprunts.AnyAsync(e => e.UtilisateurId == userId && e.LivreId == livreId && e.DateRetourEffective == null))
            return new(EmpruntStatus.Conflict, Error: "Vous avez déjà emprunté ce livre.");

        // 1) réserver un exemplaire dans Catalog
        var (status, livre) = await catalog.ReserverAsync(livreId, token);
        if (status == ReservationStatus.NotFound)
            return new(EmpruntStatus.NotFound, Error: "Livre introuvable.");
        if (status == ReservationStatus.Indisponible)
            return new(EmpruntStatus.Conflict, Error: "Aucun exemplaire disponible.");
        if (status != ReservationStatus.Ok || livre is null)
            return new(EmpruntStatus.Erreur, Error: "Le service Catalog est indisponible.");

        // 2) enregistrer l'emprunt ; en cas d'échec, compensation (libérer l'exemplaire)
        try
        {
            var now = DateTime.UtcNow;
            var emprunt = new Emprunt
            {
                LivreId = livreId,
                LivreTitre = livre.Titre,
                UtilisateurId = userId,
                UtilisateurNom = nom,
                UtilisateurEmail = email,
                DateEmprunt = now,
                DateRetourPrevue = now.AddDays(DureeJours)
            };
            db.Emprunts.Add(emprunt);
            await db.SaveChangesAsync();
            return new(EmpruntStatus.Ok, ToDto(emprunt));
        }
        catch
        {
            await catalog.LibererAsync(livreId, token);
            throw;
        }
    }

    public async Task<List<EmpruntDto>> MesEmpruntsAsync(string userId)
    {
        var list = await db.Emprunts.AsNoTracking()
            .Where(e => e.UtilisateurId == userId)
            .OrderByDescending(e => e.DateEmprunt)
            .ToListAsync();
        return list.Select(ToDto).ToList();
    }

    public async Task<List<EmpruntDto>> ListerAsync(bool? enRetard)
    {
        var query = db.Emprunts.AsNoTracking().AsQueryable();
        if (enRetard == true)
        {
            var now = DateTime.UtcNow;
            query = query.Where(e => e.DateRetourEffective == null && e.DateRetourPrevue < now);
        }
        var list = await query.OrderByDescending(e => e.DateEmprunt).ToListAsync();
        return list.Select(ToDto).ToList();
    }

    public async Task<EmpruntResult<EmpruntDto>> RetournerAsync(int id, string token)
    {
        var emprunt = await db.Emprunts.FindAsync(id);
        if (emprunt is null)
            return new(EmpruntStatus.NotFound, Error: "Emprunt introuvable.");
        if (emprunt.DateRetourEffective is not null)
            return new(EmpruntStatus.Conflict, Error: "Ce livre a déjà été rendu.");

        emprunt.DateRetourEffective = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await catalog.LibererAsync(emprunt.LivreId, token);

        return new(EmpruntStatus.Ok, ToDto(emprunt));
    }

    private static EmpruntDto ToDto(Emprunt e) => new(
        e.Id, e.LivreId, e.LivreTitre,
        e.UtilisateurId, e.UtilisateurNom, e.UtilisateurEmail,
        e.DateEmprunt, e.DateRetourPrevue, e.DateRetourEffective,
        e.DateRetourEffective is null && e.DateRetourPrevue < DateTime.UtcNow);
}