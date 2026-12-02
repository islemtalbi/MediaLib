using System.Net;
using System.Text.Json;

namespace MediaLib.Web.Client.Services;

public static class ApiErrors
{
    public static async Task<string> LireAsync(HttpResponseMessage res)
    {
        if (res.StatusCode == HttpStatusCode.Unauthorized) return "Session expirée ou non connecté.";
        if (res.StatusCode == HttpStatusCode.Forbidden) return "Vous n'avez pas les droits nécessaires.";
        if ((int)res.StatusCode == 429) return "Trop de requêtes, réessayez dans une minute.";

        var body = await res.Content.ReadAsStringAsync();
        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            if (root.ValueKind == JsonValueKind.String) return root.GetString() ?? "Erreur.";
            if (root.TryGetProperty("errors", out var errs))
                return string.Join(" ", errs.EnumerateObject()
                    .SelectMany(p => p.Value.EnumerateArray().Select(v => v.GetString())));
            if (root.TryGetProperty("detail", out var d)) return d.GetString() ?? "Erreur.";
        }
        catch (JsonException) { }
        return $"Erreur {(int)res.StatusCode}.";
    }
}