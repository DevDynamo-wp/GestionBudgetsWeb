using GestionBudgetsWeb.Data;
using GestionBudgetsWeb.Dtos;
using GestionBudgetsWeb.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GestionBudgetsWeb.Services;

public class CompteService(UserManager<Utilisateur> users) : ICompteService
{
    public async Task<List<CompteDto>> ListerAsync()
    {
        var admins = (await users.GetUsersInRoleAsync(AdminSeeder.Role))
            .Select(u => u.Id).ToHashSet();

        var comptes = await users.Users.AsNoTracking().OrderBy(u => u.Email).ToListAsync();

        return comptes.Select(u => new CompteDto(
                u.Id, u.Nom, u.Email ?? "",
                u.LockoutEnd is null || u.LockoutEnd <= DateTimeOffset.UtcNow,
                admins.Contains(u.Id)))
            .ToList();
    }

    public async Task<string?> ChangerEtatAsync(string id, bool actif)
    {
        var user = await users.FindByIdAsync(id);
        if (user is null) return "Compte introuvable.";

        if (await users.IsInRoleAsync(user, AdminSeeder.Role))
            return "Un compte administrateur ne peut pas être désactivé.";

        await users.SetLockoutEnabledAsync(user, true);
        var result = await users.SetLockoutEndDateAsync(user, actif ? null : DateTimeOffset.MaxValue);
        if (!result.Succeeded) return "La mise à jour a échoué.";

        // Invalide les sessions déjà ouvertes
        await users.UpdateSecurityStampAsync(user);
        return null;
    }
}