using MediaLib.Catalog.Api.Services;
using MediaLib.Shared.Auth;
using MediaLib.Shared.Catalog;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MediaLib.Catalog.Api.Endpoints;

public static class AuteurEndpoints
{
    public static void MapAuteurEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auteurs").WithTags("Auteurs");

        // GET /api/auteurs (anonyme)
        group.MapGet("/", async (IAuteurService svc) =>
                TypedResults.Ok(await svc.ListerAsync()))
            .WithName("ListerAuteurs")
            .WithSummary("Liste des auteurs");

        // GET /api/auteurs/{id} (anonyme)
        group.MapGet("/{id:int}", async Task<Results<Ok<AuteurDto>, NotFound>> (int id, IAuteurService svc) =>
                await svc.ObtenirAsync(id) is { } a
                    ? TypedResults.Ok(a)
                    : TypedResults.NotFound())
            .WithName("ObtenirAuteur")
            .WithSummary("Détail d'un auteur");

        // POST /api/auteurs (Bibliothécaire, Admin)
        group.MapPost("/", async Task<Results<Created<AuteurDto>, ValidationProblem>>
                (AuteurCreateDto dto, IAuteurService svc) =>
        {
            if (!MiniValidator.TryValidate(dto, out var errors))
                return TypedResults.ValidationProblem(errors);

            var r = await svc.CreerAsync(dto);
            return TypedResults.Created($"/api/auteurs/{r.Value!.Id}", r.Value);
        })
            .RequireAuthorization(Policies.PeutGererCatalogue)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .WithName("CreerAuteur")
            .WithSummary("Créer un auteur");

        // PUT /api/auteurs/{id} (Bibliothécaire, Admin)
        group.MapPut("/{id:int}", async Task<Results<Ok<AuteurDto>, NotFound<string>, ValidationProblem>>
                (int id, AuteurCreateDto dto, IAuteurService svc) =>
        {
            if (!MiniValidator.TryValidate(dto, out var errors))
                return TypedResults.ValidationProblem(errors);

            var r = await svc.ModifierAsync(id, dto);
            return r.Status == ResultStatus.Ok
                ? TypedResults.Ok(r.Value!)
                : TypedResults.NotFound(r.Error!);
        })
            .RequireAuthorization(Policies.PeutGererCatalogue)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .WithName("ModifierAuteur")
            .WithSummary("Modifier un auteur");

        // DELETE /api/auteurs/{id} (Bibliothécaire, Admin)
        group.MapDelete("/{id:int}", async Task<Results<NoContent, NotFound<string>, Conflict<string>>>
                (int id, IAuteurService svc) =>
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
            .WithName("SupprimerAuteur")
            .WithSummary("Supprimer un auteur (refusé s'il est lié à un livre)");
    }
}