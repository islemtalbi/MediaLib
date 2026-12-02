using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using MediaLib.Identity.Api.Data;
using MediaLib.Identity.Api.Entities;
using MediaLib.Identity.Api.Services;
using MediaLib.Shared.Auth;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.RateLimiting;
namespace MediaLib.Identity.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth").RequireRateLimiting("auth");
        group.MapPost("/inscription", Inscription)
            .WithName("Inscription").WithSummary("Créer un compte (rôle Membre)");
        group.MapPost("/connexion", Connexion)
            .WithName("Connexion").WithSummary("Se connecter : renvoie un access token et un refresh token");
        group.MapPost("/refresh", Refresh)
            .WithName("RefreshToken").WithSummary("Renouveler l'access token");
        group.MapPost("/deconnexion", Deconnexion)
            .WithName("Deconnexion").WithSummary("Révoquer le refresh token");
        group.MapGet("/moi", Moi)
            .RequireAuthorization()
            .WithName("Moi").WithSummary("Profil de l'utilisateur connecté");
        group.MapPut("/moi", ModifierProfil)
    .RequireAuthorization()
    .WithName("ModifierProfil").WithSummary("Modifier mon profil");
    }

    private static async Task<Results<Created, ValidationProblem>> Inscription(
        InscriptionDto dto, UserManager<Utilisateur> um)
    {
        var errors = Valider(dto);
        if (errors.Count > 0) return TypedResults.ValidationProblem(errors);

        var user = new Utilisateur
        {
            UserName = dto.Email,
            Email = dto.Email,
            Nom = dto.Nom,
            Prenom = dto.Prenom
        };
        var res = await um.CreateAsync(user, dto.MotDePasse);
        if (!res.Succeeded)
            return TypedResults.ValidationProblem(
                res.Errors.GroupBy(e => e.Code).ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray()));

        await um.AddToRoleAsync(user, Roles.Membre);
        return TypedResults.Created($"/api/auth/moi");
    }
    private static async Task<Results<Ok<ProfilDto>, NotFound, ValidationProblem>> ModifierProfil(
    UpdateProfilDto dto, ClaimsPrincipal principal, UserManager<Utilisateur> um)
    {
        var errors = Valider(dto);
        if (errors.Count > 0) return TypedResults.ValidationProblem(errors);

        var id = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = id is null ? null : await um.FindByIdAsync(id);
        if (user is null) return TypedResults.NotFound();

        user.Nom = dto.Nom;
        user.Prenom = dto.Prenom;
        await um.UpdateAsync(user);

        var roles = await um.GetRolesAsync(user);
        return TypedResults.Ok(new ProfilDto(
            user.Id, user.Email!, user.Nom, user.Prenom, user.DateInscription, roles.ToList()));
    }

    private static async Task<Results<Ok<AuthResponseDto>, UnauthorizedHttpResult, ValidationProblem, StatusCodeHttpResult>> Connexion(
        ConnexionDto dto, UserManager<Utilisateur> um, ITokenService tokens,
        AppIdentityDbContext db, IConfiguration config)
    {
        var errors = Valider(dto);
        if (errors.Count > 0) return TypedResults.ValidationProblem(errors);

        var user = await um.FindByEmailAsync(dto.Email);
        if (user is null) return TypedResults.Unauthorized();

        if (await um.IsLockedOutAsync(user))
            return TypedResults.StatusCode(StatusCodes.Status423Locked);

        if (!await um.CheckPasswordAsync(user, dto.MotDePasse))
        {
            await um.AccessFailedAsync(user);   // compte les échecs, verrouille à 5
            return TypedResults.Unauthorized();
        }

        await um.ResetAccessFailedCountAsync(user);
        return TypedResults.Ok(await EmettreJetons(user, um, tokens, db, config));
    }

    private static async Task<Results<Ok<AuthResponseDto>, UnauthorizedHttpResult, ValidationProblem>> Refresh(
        RefreshDto dto, UserManager<Utilisateur> um, ITokenService tokens,
        AppIdentityDbContext db, IConfiguration config)
    {
        var errors = Valider(dto);
        if (errors.Count > 0) return TypedResults.ValidationProblem(errors);

        var hash = tokens.Hasher(dto.RefreshToken);
        var rt = await db.RefreshTokens.Include(t => t.Utilisateur)
            .FirstOrDefaultAsync(t => t.TokenHash == hash);

        if (rt is null || !rt.EstActif || await um.IsLockedOutAsync(rt.Utilisateur))
            return TypedResults.Unauthorized();

        // rotation : l'ancien refresh token est révoqué, un nouveau est émis
        rt.RevokedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return TypedResults.Ok(await EmettreJetons(rt.Utilisateur, um, tokens, db, config));
    }

    private static async Task<Results<NoContent, ValidationProblem>> Deconnexion(
        RefreshDto dto, ITokenService tokens, AppIdentityDbContext db)
    {
        var errors = Valider(dto);
        if (errors.Count > 0) return TypedResults.ValidationProblem(errors);

        var hash = tokens.Hasher(dto.RefreshToken);
        var rt = await db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash);
        if (rt is { RevokedAt: null })
        {
            rt.RevokedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
        }
        return TypedResults.NoContent();
    }

    private static async Task<Results<Ok<ProfilDto>, NotFound>> Moi(
        ClaimsPrincipal principal, UserManager<Utilisateur> um)
    {
        var id = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = id is null ? null : await um.FindByIdAsync(id);
        if (user is null) return TypedResults.NotFound();

        var roles = await um.GetRolesAsync(user);
        return TypedResults.Ok(new ProfilDto(
            user.Id, user.Email!, user.Nom, user.Prenom, user.DateInscription, roles.ToList()));
    }

    private static async Task<AuthResponseDto> EmettreJetons(
        Utilisateur user, UserManager<Utilisateur> um, ITokenService tokens,
        AppIdentityDbContext db, IConfiguration config)
    {
        var roles = await um.GetRolesAsync(user);
        var (access, expires) = tokens.CreerAccessToken(user, roles);
        var (refresh, hash) = tokens.CreerRefreshToken();

        db.RefreshTokens.Add(new RefreshToken
        {
            UtilisateurId = user.Id,
            TokenHash = hash,
            ExpiresAt = DateTime.UtcNow.AddDays(config.GetValue("Jwt:RefreshTokenDays", 7))
        });
        await db.SaveChangesAsync();

        return new AuthResponseDto(access, refresh, expires);
    }

    private static Dictionary<string, string[]> Valider<T>(T model) where T : notnull
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, true);
        return results
            .SelectMany(r => (r.MemberNames.Any() ? r.MemberNames : new[] { "" })
                .Select(m => (Member: m, Message: r.ErrorMessage ?? "Invalide")))
            .GroupBy(x => x.Member)
            .ToDictionary(g => g.Key, g => g.Select(x => x.Message).ToArray());
    }
}