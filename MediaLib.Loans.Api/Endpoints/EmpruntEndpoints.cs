using System.Security.Claims;
using MediaLib.Loans.Api.Services;
using MediaLib.Shared.Auth;
using MediaLib.Shared.Loans;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MediaLib.Loans.Api.Endpoints;

public static class EmpruntEndpoints
{
    public static void MapEmpruntEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/emprunts").WithTags("Emprunts");

        // POST /api/emprunts (Membre et plus)
        group.MapPost("/", async Task<Results<Created<EmpruntDto>, NotFound<string>, Conflict<string>, ProblemHttpResult, ValidationProblem>>
                (EmpruntCreateDto dto, ClaimsPrincipal user, HttpRequest request, IEmpruntService svc) =>
        {
            var errors = new Dictionary<string, string[]>();
            if (dto.LivreId < 1) errors["livreId"] = ["Livre invalide."];
            if (errors.Count > 0) return TypedResults.ValidationProblem(errors);

            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var nom = user.FindFirstValue(ClaimTypes.Name);
            var email = user.FindFirstValue(ClaimTypes.Email) ?? user.FindFirstValue("email");
            var token = request.Headers.Authorization.ToString().Replace("Bearer ", "");

            var r = await svc.EmprunterAsync(userId, nom, email, dto.LivreId, token);
            return r.Status switch
            {
                EmpruntStatus.Ok => TypedResults.Created("/api/emprunts/moi", r.Value!),
                EmpruntStatus.NotFound => TypedResults.NotFound(r.Error!),
                EmpruntStatus.Conflict => TypedResults.Conflict(r.Error!),
                _ => TypedResults.Problem(r.Error, statusCode: 502)
            };
        })
            .RequireAuthorization(Policies.PeutEmprunter)
            .WithName("Emprunter")
            .WithSummary("Emprunter un livre (max 5 en cours, durée 21 jours)");

        // GET /api/emprunts/moi (Membre et plus)
        group.MapGet("/moi", async (ClaimsPrincipal user, IEmpruntService svc) =>
                TypedResults.Ok(await svc.MesEmpruntsAsync(user.FindFirstValue(ClaimTypes.NameIdentifier)!)))
            .RequireAuthorization(Policies.PeutEmprunter)
            .WithName("MesEmprunts")
            .WithSummary("Mes emprunts (en cours et historique)");

        // POST /api/emprunts/{id}/retour (Bibliothécaire, Admin)
        group.MapPost("/{id:int}/retour", async Task<Results<Ok<EmpruntDto>, NotFound<string>, Conflict<string>>>
                (int id, HttpRequest request, IEmpruntService svc) =>
        {
            var token = request.Headers.Authorization.ToString().Replace("Bearer ", "");
            var r = await svc.RetournerAsync(id, token);
            return r.Status switch
            {
                EmpruntStatus.Ok => TypedResults.Ok(r.Value!),
                EmpruntStatus.NotFound => TypedResults.NotFound(r.Error!),
                _ => TypedResults.Conflict(r.Error!)
            };
        })
            .RequireAuthorization(Policies.PeutGererCatalogue)
            .WithName("RetournerLivre")
            .WithSummary("Enregistrer un retour");

        // GET /api/emprunts?enRetard=true (Bibliothécaire, Admin)
        group.MapGet("/", async (IEmpruntService svc, bool? enRetard) =>
                TypedResults.Ok(await svc.ListerAsync(enRetard)))
            .RequireAuthorization(Policies.PeutGererCatalogue)
            .WithName("ListerEmprunts")
            .WithSummary("Tous les emprunts, filtrables par retard");
    }
}