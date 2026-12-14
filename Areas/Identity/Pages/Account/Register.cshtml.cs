using GestionBudgetsWeb.Dtos;
using GestionBudgetsWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionBudgetsWeb.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class RegisterModel(
    UserManager<Utilisateur> users, SignInManager<Utilisateur> signIn) : PageModel
{
    [BindProperty]
    public InscriptionDto Input { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var user = new Utilisateur
        {
            Nom = Input.Nom.Trim(),
            UserName = Input.Email,
            Email = Input.Email
        };

        var result = await users.CreateAsync(user, Input.MotDePasse);

        if (result.Succeeded)
        {
            await signIn.SignInAsync(user, isPersistent: false);
            return LocalRedirect("~/Budgets");
        }

        foreach (var message in result.Errors.Select(e => e.Description).Distinct())
            ModelState.AddModelError(string.Empty, message);

        return Page();
    }
}