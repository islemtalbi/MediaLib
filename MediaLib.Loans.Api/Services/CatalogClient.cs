using System.Net;
using System.Net.Http.Headers;
using MediaLib.Shared.Catalog;

namespace MediaLib.Loans.Api.Services;

public enum ReservationStatus { Ok, NotFound, Indisponible, Erreur }

public interface ICatalogClient
{
    Task<(ReservationStatus Status, LivreDto? Livre)> ReserverAsync(int livreId, string bearerToken);
    Task LibererAsync(int livreId, string bearerToken);
}

public class CatalogClient(HttpClient http) : ICatalogClient
{
    public async Task<(ReservationStatus, LivreDto?)> ReserverAsync(int livreId, string bearerToken)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, $"/api/livres/{livreId}/reserver");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

        var res = await http.SendAsync(req);
        return res.StatusCode switch
        {
            HttpStatusCode.OK => (ReservationStatus.Ok, await res.Content.ReadFromJsonAsync<LivreDto>()),
            HttpStatusCode.NotFound => (ReservationStatus.NotFound, null),
            HttpStatusCode.Conflict => (ReservationStatus.Indisponible, null),
            _ => (ReservationStatus.Erreur, null)
        };
    }

    public async Task LibererAsync(int livreId, string bearerToken)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, $"/api/livres/{livreId}/liberer");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
        await http.SendAsync(req);
    }
}