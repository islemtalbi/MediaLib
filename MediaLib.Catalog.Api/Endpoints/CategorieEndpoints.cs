using MediaLib.Catalog.Api.Services;
using MediaLib.Shared.Auth;
using MediaLib.Shared.Catalog;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MediaLib.Catalog.Api.Endpoints;

public static class CategorieEndpoints
{
    public static void MapCategorieEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/categories").WithTags("Catégories");

        // GET /api/categories (anonyme)
        group.MapGet("/", async (ICategorieService svc) =>
                TypedResults.Ok(await svc.ListerAsync()))
            .WithName("ListerCategories")
            .WithSummary("Liste des catégories");

        // GET /api/categories/{id} (anonyme)
        group.MapGet("/{id:int}", async Task<Results<Ok<CategorieDto>, NotFound>> (int id, ICategorieService svc) =>
                await svc.ObtenirAsync(id) is { } c
                    ? TypedResults.Ok(c)
                    : TypedResults.NotFound())
            .WithName("ObtenirCategorie")
            .WithSummary("Détail d'une catégorie");

        // POST /api/categories (Bibliothécaire, Admin)
        group.MapPost("/", async Task<Results<Created<CategorieDto>, Conflict<string>, ValidationProblem>>
                (CategorieCreateDto dto, ICategorieService svc) =>
        {
            if (!MiniValidator.TryValidate(dto, out var errors))
                return TypedResults.ValidationProblem(errors);

            var r = await svc.CreerAsync(dto);
            return r.Status == ResultStatus.Ok
                ? TypedResults.Created($"/api/categories/{r.Value!.Id}", r.Value)
                : TypedResults.Conflict(r.Error!);
        })
            .RequireAuthorization(Policies.PeutGererCatalogue)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .WithName("CreerCategorie")
            .WithSummary("Créer une catégorie");

        // PUT /api/categories/{id} (Bibliothécaire, Admin)
        group.MapPut("/{id:int}", async Task<Results<Ok<CategorieDto>, NotFound<string>, Conflict<string>, ValidationProblem>>
                (int id, CategorieCreateDto dto, ICategorieService svc) =>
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
            .WithName("ModifierCategorie")
            .WithSummary("Modifier une catégorie");

        // DELETE /api/categories/{id} (Bibliothécaire, Admin)
        group.MapDelete("/{id:int}", async Task<Results<NoContent, NotFound<string>, Conflict<string>>>
                (int id, ICategorieService svc) =>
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
            .WithName("SupprimerCategorie")
            .WithSummary("Supprimer une catégorie (refusé si elle est liée à un livre)");
    }
}