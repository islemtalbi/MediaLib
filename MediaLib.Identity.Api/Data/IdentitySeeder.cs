using MediaLib.Identity.Api.Entities;
using MediaLib.Shared.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Identity.Api.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider sp)
    {
        var db = sp.GetRequiredService<AppIdentityDbContext>();
        await db.Database.MigrateAsync();

        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = sp.GetRequiredService<UserManager<Utilisateur>>();

        foreach (var role in new[] { Roles.Membre, Roles.Bibliothecaire, Roles.Admin })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        await CreerSiAbsent(userManager, "membre@medialib.tn", "Ben Ali", "Sami", "Membre123", Roles.Membre);
        await CreerSiAbsent(userManager, "biblio@medialib.tn", "Trabelsi", "Leila", "Biblio123", Roles.Bibliothecaire);
        await CreerSiAbsent(userManager, "admin@medialib.tn", "Gharbi", "Karim", "Admin123", Roles.Admin);
    }

    private static async Task CreerSiAbsent(UserManager<Utilisateur> um, string email,
        string nom, string prenom, string mdp, string role)
    {
        if (await um.FindByEmailAsync(email) is not null) return;

        var user = new Utilisateur
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            Nom = nom,
            Prenom = prenom
        };
        var res = await um.CreateAsync(user, mdp);
        if (res.Succeeded) await um.AddToRoleAsync(user, role);
    }
}