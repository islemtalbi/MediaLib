using MediaLib.Catalog.Api.Services;
using MediaLib.Shared.Auth;
using MediaLib.Shared.Catalog;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MediaLib.Catalog.Api.Endpoints;

public static class LivreEndpoints
{
    public static void MapLivreEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/livres").WithTags("Livres");

        // GET /api/livres (anonyme)
        group.MapGet("/", async (ILivreService svc, string? recherche, int? categorieId,
                string? tri, int page = 1, int pageSize = 10) =>
                TypedResults.Ok(await svc.ListerAsync(recherche, categorieId, tri, page, pageSize)))
            .WithName("ListerLivres")
            .WithSummary("Liste paginée des livres (recherche, filtre catégorie, tri)");

        // GET /api/livres/{id} (anonyme)
        group.MapGet("/{id:int}", async Task<Results<Ok<LivreDto>, NotFound>> (int id, ILivreService svc) =>
                await svc.ObtenirAsync(id) is { } livre
                    ? TypedResults.Ok(livre)
                    : TypedResults.NotFound())
            .WithName("ObtenirLivre")
            .WithSummary("Détail d'un livre");

        // POST /api/livres (Bibliothécaire, Admin)
        group.MapPost("/", async Task<Results<Created<LivreDto>, NotFound<string>, Conflict<string>, ValidationProblem>>
                (LivreCreateDto dto, ILivreService svc) =>
        {
            if (!MiniValidator.TryValidate(dto, out var errors))
                return TypedResults.ValidationProblem(errors);

            var r = await svc.CreerAsync(dto);
            return r.Status switch
            {
                ResultStatus.Ok => TypedResults.Created($"/api/livres/{r.Value!.Id}", r.Value),
                ResultStatus.NotFound => TypedResults.NotFound(r.Error!),
                _ => TypedResults.Conflict(r.Error!)
            };
        })
            .RequireAuthorization(Policies.PeutGererCatalogue)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .WithName("CreerLivre")
            .WithSummary("Créer un livre");

        // PUT /api/livres/{id} (Bibliothécaire, Admin)
        group.MapPut("/{id:int}", async Task<Results<Ok<LivreDto>, NotFound<string>, Conflict<string>, ValidationProblem>>
                (int id, LivreCreateDto dto, ILivreService svc) =>
        {
            if (!MiniValidator.TryValidate(dto, out var errors))
                return TypedResults.ValidationProblem(errors);

            var r = await svc.ModifierAsync(id, dto);
            return r.Status switch
            {
                ResultStatus.Ok => TypedResults.Ok(r.Value!),
                ResultStatus.NotFound => TypedResults.NotFound(r.Error!),
                _ => TypedResults.Conflict(r.Error!)
            };
        })
            .RequireAuthorization(Policies.PeutGererCatalogue)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .WithName("ModifierLivre")
            .WithSummary("Modifier un livre");

        // DELETE /api/livres/{id} (Bibliothécaire, Admin)
        group.MapDelete("/{id:int}", async Task<Results<NoContent, NotFound<string>, Conflict<string>>>
                (int id, ILivreService svc) =>
        {
            var r = await svc.SupprimerAsync(id);
            return r.Status switch
            {
                ResultStatus.Ok => TypedResults.NoContent(),
                ResultStatus.NotFound => TypedResults.NotFound(r.Error!),
                _ => TypedResults.Conflict(r.Error!)
            };
        })
            .RequireAuthorization(Policies.PeutGererCatalogue)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .WithName("SupprimerLivre")
            .WithSummary("Supprimer un livre");
        // Routes appelées par le service Loans (rôle Membre et plus)
        group.MapPost("/{id:int}/reserver", async Task<Results<Ok<LivreDto>, NotFound<string>, Conflict<string>>>
                (int id, ILivreService svc) =>
        {
            var r = await svc.ReserverAsync(id);
            return r.Status switch
            {
                ResultStatus.Ok => TypedResults.Ok(r.Value!),
                ResultStatus.NotFound => TypedResults.NotFound(r.Error!),
                _ => TypedResults.Conflict(r.Error!)
            };
        })
            .RequireAuthorization(Policies.PeutEmprunter)
            .WithName("ReserverLivre")
            .WithSummary("Réserver un exemplaire (usage interne, appelé par Loans)");

        group.MapPost("/{id:int}/liberer", async Task<Results<NoContent, NotFound<string>>>
                (int id, ILivreService svc) =>
        {
            var r = await svc.LibererAsync(id);
            return r.Status == ResultStatus.Ok
                ? TypedResults.NoContent()
                : TypedResults.NotFound(r.Error!);
        })
            .RequireAuthorization(Policies.PeutEmprunter)
            .WithName("LibererLivre")
            .WithSummary("Libérer un exemplaire (usage interne, appelé par Loans)");
    }

}