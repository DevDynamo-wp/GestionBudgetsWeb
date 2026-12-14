using Microsoft.AspNetCore.Identity;

namespace GestionBudgetsWeb.Models;

public class Utilisateur : IdentityUser
{
    public string Nom { get; set; } = string.Empty;
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
}