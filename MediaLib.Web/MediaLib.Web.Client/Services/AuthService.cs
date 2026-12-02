using System.Net;
using System.Net.Http.Json;
using MediaLib.Shared.Auth;

namespace MediaLib.Web.Client.Services;

public class AuthService(IHttpClientFactory factory, TokenStorage storage, JwtAuthStateProvider provider)
{
    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task<(bool Ok, string? Error)> ConnexionAsync(ConnexionDto dto)
    {
        try
        {
            var res = await factory.CreateClient("anon").PostAsJsonAsync("api/auth/connexion", dto);
            if (res.StatusCode == HttpStatusCode.Unauthorized)
                return (false, "Email ou mot de passe incorrect.");
            if ((int)res.StatusCode == 423)
                return (false, "Compte verrouillé ou désactivé.");
            if (!res.IsSuccessStatusCode)
                return (false, await ApiErrors.LireAsync(res));

            await storage.SetSessionAsync((await res.Content.ReadFromJsonAsync<AuthResponseDto>())!);
            provider.Notifier();
            return (true, null);
        }
        catch (HttpRequestException) { return (false, "Le serveur est injoignable."); }
    }

    public async Task<(bool Ok, string? Error)> InscriptionAsync(InscriptionDto dto)
    {
        try
        {
            var res = await factory.CreateClient("anon").PostAsJsonAsync("api/auth/inscription", dto);
            return res.IsSuccessStatusCode ? (true, null) : (false, await ApiErrors.LireAsync(res));
        }
        catch (HttpRequestException) { return (false, "Le serveur est injoignable."); }
    }

    /// <summary>Renvoie un access token valide, en le rafraîchissant si besoin. Null = déconnecté.</summary>
    public async Task<string?> GetAccessTokenAsync()
    {
        var s = await storage.GetSessionAsync();
        if (s is null) return null;
        if (s.ExpiresAt > DateTime.UtcNow.AddSeconds(30)) return s.AccessToken;

        await _lock.WaitAsync();
        try
        {
            s = await storage.GetSessionAsync();
            if (s is null) return null;
            if (s.ExpiresAt > DateTime.UtcNow.AddSeconds(30)) return s.AccessToken;

            var res = await factory.CreateClient("anon")
                .PostAsJsonAsync("api/auth/refresh", new RefreshDto { RefreshToken = s.RefreshToken });
            if (!res.IsSuccessStatusCode)
            {
                await storage.RemoveAsync();      // déconnexion propre
                provider.Notifier();
                return null;
            }
            var nouvelle = (await res.Content.ReadFromJsonAsync<AuthResponseDto>())!;
            await storage.SetSessionAsync(nouvelle);
            return nouvelle.AccessToken;
        }
        finally { _lock.Release(); }
    }

    public async Task DeconnexionAsync()
    {
        var s = await storage.GetSessionAsync();
        if (s is not null)
        {
            try
            {
                await factory.CreateClient("anon").PostAsJsonAsync("api/auth/deconnexion",
                    new RefreshDto { RefreshToken = s.RefreshToken });
            }
            catch (HttpRequestException) { }
        }
        await storage.RemoveAsync();
        provider.Notifier();
    }
}