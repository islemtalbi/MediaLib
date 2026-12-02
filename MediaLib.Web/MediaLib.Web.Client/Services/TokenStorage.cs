using System.Text.Json;
using MediaLib.Shared.Auth;
using Microsoft.JSInterop;

namespace MediaLib.Web.Client.Services;

public class TokenStorage(IJSRuntime js)
{
    private const string Key = "medialib.session";

    public async Task<AuthResponseDto?> GetSessionAsync()
    {
        var json = await js.InvokeAsync<string?>("localStorage.getItem", Key);
        return json is null ? null : JsonSerializer.Deserialize<AuthResponseDto>(json);
    }

    public ValueTask SetSessionAsync(AuthResponseDto s) =>
        js.InvokeVoidAsync("localStorage.setItem", Key, JsonSerializer.Serialize(s));

    public ValueTask RemoveAsync() => js.InvokeVoidAsync("localStorage.removeItem", Key);
}