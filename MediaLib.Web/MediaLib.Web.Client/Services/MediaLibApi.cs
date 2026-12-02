using System.Net;
using System.Net.Http.Json;
using MediaLib.Shared.Auth;
using MediaLib.Shared.Catalog;
using MediaLib.Shared.Loans;

namespace MediaLib.Web.Client.Services;

public record ApiResult<T>(bool Ok, T? Value = default, string? Error = null);

public class MediaLibApi(IHttpClientFactory factory)
{
    private readonly HttpClient http = factory.CreateClient("api");

    private async Task<ApiResult<T>> SendAsync<T>(HttpMethod method, string url, object? body = null)
    {
        try
        {
            using var req = new HttpRequestMessage(method, url);
            if (body is not null) req.Content = JsonContent.Create(body, body.GetType());
            using var res = await http.SendAsync(req);

            if (!res.IsSuccessStatusCode) return new(false, default, await ApiErrors.LireAsync(res));
            if (res.StatusCode == HttpStatusCode.NoContent || res.Content.Headers.ContentLength == 0)
                return new(true);
            return new(true, await res.Content.ReadFromJsonAsync<T>());
        }
        catch (HttpRequestException) { return new(false, default, "Le serveur est injoignable."); }
    }

    // ---- Catalogue
    public Task<ApiResult<PagedResult<LivreDto>>> LivresAsync(
        string? recherche, int? categorieId, string? tri, int page, int pageSize)
    {
        var q = $"api/livres?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrWhiteSpace(recherche)) q += $"&recherche={Uri.EscapeDataString(recherche)}";
        if (categorieId is not null) q += $"&categorieId={categorieId}";
        if (!string.IsNullOrEmpty(tri)) q += $"&tri={tri}";
        return SendAsync<PagedResult<LivreDto>>(HttpMethod.Get, q);
    }

    public Task<ApiResult<LivreDto>> LivreAsync(int id) => SendAsync<LivreDto>(HttpMethod.Get, $"api/livres/{id}");
    public Task<ApiResult<LivreDto>> CreerLivreAsync(LivreCreateDto d) => SendAsync<LivreDto>(HttpMethod.Post, "api/livres", d);
    public Task<ApiResult<LivreDto>> ModifierLivreAsync(int id, LivreCreateDto d) => SendAsync<LivreDto>(HttpMethod.Put, $"api/livres/{id}", d);
    public Task<ApiResult<object>> SupprimerLivreAsync(int id) => SendAsync<object>(HttpMethod.Delete, $"api/livres/{id}");

    public Task<ApiResult<List<AuteurDto>>> AuteursAsync() => SendAsync<List<AuteurDto>>(HttpMethod.Get, "api/auteurs");
    public Task<ApiResult<AuteurDto>> CreerAuteurAsync(AuteurCreateDto d) => SendAsync<AuteurDto>(HttpMethod.Post, "api/auteurs", d);
    public Task<ApiResult<AuteurDto>> ModifierAuteurAsync(int id, AuteurCreateDto d) => SendAsync<AuteurDto>(HttpMethod.Put, $"api/auteurs/{id}", d);
    public Task<ApiResult<object>> SupprimerAuteurAsync(int id) => SendAsync<object>(HttpMethod.Delete, $"api/auteurs/{id}");

    public Task<ApiResult<List<CategorieDto>>> CategoriesAsync() => SendAsync<List<CategorieDto>>(HttpMethod.Get, "api/categories");
    public Task<ApiResult<CategorieDto>> CreerCategorieAsync(CategorieCreateDto d) => SendAsync<CategorieDto>(HttpMethod.Post, "api/categories", d);
    public Task<ApiResult<CategorieDto>> ModifierCategorieAsync(int id, CategorieCreateDto d) => SendAsync<CategorieDto>(HttpMethod.Put, $"api/categories/{id}", d);
    public Task<ApiResult<object>> SupprimerCategorieAsync(int id) => SendAsync<object>(HttpMethod.Delete, $"api/categories/{id}");

    // ---- Emprunts
    public Task<ApiResult<EmpruntDto>> EmprunterAsync(int livreId) =>
        SendAsync<EmpruntDto>(HttpMethod.Post, "api/emprunts", new EmpruntCreateDto { LivreId = livreId });
    public Task<ApiResult<List<EmpruntDto>>> MesEmpruntsAsync() => SendAsync<List<EmpruntDto>>(HttpMethod.Get, "api/emprunts/moi");
    public Task<ApiResult<List<EmpruntDto>>> TousLesEmpruntsAsync(bool enRetard) =>
        SendAsync<List<EmpruntDto>>(HttpMethod.Get, enRetard ? "api/emprunts?enRetard=true" : "api/emprunts");
    public Task<ApiResult<EmpruntDto>> RetournerAsync(int id) => SendAsync<EmpruntDto>(HttpMethod.Post, $"api/emprunts/{id}/retour");

    // ---- Profil et administration
    public Task<ApiResult<ProfilDto>> MoiAsync() => SendAsync<ProfilDto>(HttpMethod.Get, "api/auth/moi");
    public Task<ApiResult<ProfilDto>> ModifierProfilAsync(UpdateProfilDto d) => SendAsync<ProfilDto>(HttpMethod.Put, "api/auth/moi", d);
    public Task<ApiResult<List<UtilisateurAdminDto>>> UtilisateursAsync() => SendAsync<List<UtilisateurAdminDto>>(HttpMethod.Get, "api/utilisateurs");
    public Task<ApiResult<object>> ChangerRoleAsync(string id, string role) =>
        SendAsync<object>(HttpMethod.Put, $"api/utilisateurs/{id}/role", new ChangerRoleDto { Role = role });
    public Task<ApiResult<object>> ActiverAsync(string id) => SendAsync<object>(HttpMethod.Post, $"api/utilisateurs/{id}/activer");
    public Task<ApiResult<object>> DesactiverAsync(string id) => SendAsync<object>(HttpMethod.Post, $"api/utilisateurs/{id}/desactiver");
}