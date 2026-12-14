using GestionBudgetsWeb.Dtos;
using GestionBudgetsWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionBudgetsWeb.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class LoginModel(SignInManager<Utilisateur> signIn) : PageModel
{
    [BindProperty]
    public ConnexionDto Input { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        if (!ModelState.IsValid) return Page();

        var result = await signIn.PasswordSignInAsync(
            Input.Email, Input.MotDePasse, Input.SeSouvenir, lockoutOnFailure: true);

        if (result.Succeeded)
            return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : "~/");

        ModelState.AddModelError(string.Empty, result.IsLockedOut
            ? "Compte désactivé ou temporairement bloqué."
            : "Email ou mot de passe incorrect.");

        return Page();
    }
}