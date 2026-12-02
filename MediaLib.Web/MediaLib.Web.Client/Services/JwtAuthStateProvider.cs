using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;

namespace MediaLib.Web.Client.Services;

public class JwtAuthStateProvider(TokenStorage storage) : AuthenticationStateProvider
{
    private static AuthenticationState Anonyme => new(new ClaimsPrincipal(new ClaimsIdentity()));

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var session = await storage.GetSessionAsync();
        if (session is null) return Anonyme;

        try
        {
            var identity = new ClaimsIdentity(ParseClaims(session.AccessToken), "jwt",
                ClaimTypes.Name, ClaimTypes.Role);
            return new AuthenticationState(new ClaimsPrincipal(identity));
        }
        catch { return Anonyme; }
    }

    public void Notifier() => NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());

    private static List<Claim> ParseClaims(string jwt)
    {
        var payload = jwt.Split('.')[1].Replace('-', '+').Replace('_', '/');
        payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
        using var doc = JsonDocument.Parse(Convert.FromBase64String(payload));

        var claims = new List<Claim>();
        foreach (var p in doc.RootElement.EnumerateObject())
        {
            var type = p.Name switch
            {
                "role" => ClaimTypes.Role,
                "unique_name" => ClaimTypes.Name,
                "nameid" => ClaimTypes.NameIdentifier,
                "email" => ClaimTypes.Email,
                _ => p.Name   // les URI complètes (ClaimTypes.*) passent telles quelles
            };
            if (p.Value.ValueKind == JsonValueKind.Array)
                foreach (var v in p.Value.EnumerateArray()) claims.Add(new Claim(type, v.ToString()));
            else
                claims.Add(new Claim(type, p.Value.ToString()));
        }
        return claims;
    }
}