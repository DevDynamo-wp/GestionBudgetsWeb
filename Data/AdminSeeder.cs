using GestionBudgetsWeb.Models;
using Microsoft.AspNetCore.Identity;

namespace GestionBudgetsWeb.Data;

public static class AdminSeeder
{
    public const string Role = "Admin";

    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<Utilisateur>>();

        if (!await roles.RoleExistsAsync(Role))
            await roles.CreateAsync(new IdentityRole(Role));

        var email = config["Admin:Email"];
        var password = config["Admin:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return;

        if (await users.FindByEmailAsync(email) is not null)
            return;

        var admin = new Utilisateur { UserName = email, Email = email, Nom = "Administrateur" };
        var result = await users.CreateAsync(admin, password);

        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join(" ", result.Errors.Select(e => e.Description)));

        await users.AddToRoleAsync(admin, Role);
    }
}