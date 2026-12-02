using MediaLib.Web.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
var gateway = new Uri("https://localhost:7000");

builder.Services.AddAuthorizationCore();

// Singletons : en WebAssembly il n'y a qu'un utilisateur, et le handler HTTP
// doit partager la même instance que l'interface.
builder.Services.AddSingleton<TokenStorage>();
builder.Services.AddSingleton<JwtAuthStateProvider>();
builder.Services.AddSingleton<AuthenticationStateProvider>(sp => sp.GetRequiredService<JwtAuthStateProvider>());
builder.Services.AddSingleton<AuthService>();
builder.Services.AddTransient<AuthHandler>();

builder.Services.AddHttpClient("anon", c => c.BaseAddress = gateway);
builder.Services.AddHttpClient("api", c => c.BaseAddress = gateway)
    .AddHttpMessageHandler<AuthHandler>();

builder.Services.AddScoped<MediaLibApi>();

await builder.Build().RunAsync();