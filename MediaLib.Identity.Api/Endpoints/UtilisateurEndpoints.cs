using System.Security.Claims;
using MediaLib.Identity.Api.Entities;
using MediaLib.Shared.Auth;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Identity.Api.Endpoints;

public static class UtilisateurEndpoints
{
    public static void MapUtilisateurEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/utilisateurs").WithTags("Utilisateurs")
            .RequireAuthorization(Policies.EstAdmin);

        g.MapGet("/", Lister).WithName("ListerUtilisateurs").WithSummary("Liste des utilisateurs (Admin)");
        g.MapPut("/{id}/role", ChangerRole).WithName("ChangerRole").WithSummary("Changer le rôle d'un utilisateur");
        g.MapPost("/{id}/desactiver", Desactiver).WithName("DesactiverUtilisateur").WithSummary("Désactiver un compte");
        g.MapPost("/{id}/activer", Activer).WithName("ActiverUtilisateur").WithSummary("Réactiver un compte");
    }

    private static async Task<Ok<List<UtilisateurAdminDto>>> Lister(UserManager<Utilisateur> um)
    {
        var users = await um.Users.AsNoTracking().OrderBy(u => u.Nom).ToListAsync();
        var list = new List<UtilisateurAdminDto>();
        foreach (var u in users)
        {
            var roles = await um.GetRolesAsync(u);
            var actif = !(u.LockoutEnd.HasValue && u.LockoutEnd > DateTimeOffset.UtcNow);
            list.Add(new(u.Id, u.Email!, u.Nom, u.Prenom, u.DateInscription,
                roles.FirstOrDefault() ?? "", actif));
        }
        return TypedResults.Ok(list);
    }

    private static async Task<Results<NoContent, NotFound, BadRequest<string>>> ChangerRole(
        string id, ChangerRoleDto dto, ClaimsPrincipal me, UserManager<Utilisateur> um)
    {
        if (!new[] { Roles.Membre, Roles.Bibliothecaire, Roles.Admin }.Contains(dto.Role))
            return TypedResults.BadRequest("Rôle inconnu.");
        if (id == me.FindFirstValue(ClaimTypes.NameIdentifier))
            return TypedResults.BadRequest("Vous ne pouvez pas modifier votre propre rôle.");

        var user = await um.FindByIdAsync(id);
        if (user is null) return TypedResults.NotFound();

        await um.RemoveFromRolesAsync(user, await um.GetRolesAsync(user));
        await um.AddToRoleAsync(user, dto.Role);
        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound, BadRequest<string>>> Desactiver(
        string id, ClaimsPrincipal me, UserManager<Utilisateur> um)
    {
        if (id == me.FindFirstValue(ClaimTypes.NameIdentifier))
            return TypedResults.BadRequest("Vous ne pouvez pas désactiver votre propre compte.");
        var user = await um.FindByIdAsync(id);
        if (user is null) return TypedResults.NotFound();

        await um.SetLockoutEnabledAsync(user, true);
        await um.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> Activer(string id, UserManager<Utilisateur> um)
    {
        var user = await um.FindByIdAsync(id);
        if (user is null) return TypedResults.NotFound();

        await um.SetLockoutEndDateAsync(user, null);
        await um.ResetAccessFailedCountAsync(user);
        return TypedResults.NoContent();
    }
}