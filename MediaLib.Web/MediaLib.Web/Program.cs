using MediaLib.Web.Components;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

// Le serveur ne fait que servir l'application WebAssembly :
// il laisse passer toutes les requêtes. La sécurité réelle est assurée par
// le client (AuthorizeRouteView) et par les API (JWT + rôles).
builder.Services.AddAuthentication("Passthrough")
    .AddScheme<AuthenticationSchemeOptions, PassthroughHandler>("Passthrough", null);
builder.Services.AddAuthorization(o =>
{
    o.FallbackPolicy = null;
    o.DefaultPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAssertion(_ => true).Build();
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(MediaLib.Web.Client._Imports).Assembly);

app.Run();

// Schéma qui authentifie toujours : le serveur ne bloque rien
class PassthroughHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.Role, "Membre"), new Claim(ClaimTypes.Role, "Bibliothecaire"),
             new Claim(ClaimTypes.Role, "Admin")], "Passthrough");
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), "Passthrough");
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}