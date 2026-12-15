using System.Security.Claims;
using GestionBudgetsWeb.Dtos;
using GestionBudgetsWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionBudgetsWeb.Pages.Budgets;

public class ObjectifsModel(IObjectifService objectifs) : PageModel
{
    [BindProperty]
    public CreerObjectifDto Input { get; set; } = new();

    public List<ObjectifDto> Liste { get; private set; } = [];

    private string UtilisateurId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task OnGetAsync() =>
        Liste = await objectifs.ListerAsync(UtilisateurId);

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid)
        {
            var erreur = await objectifs.AjouterAsync(Input, UtilisateurId);
            if (erreur is null) return RedirectToPage();
            ModelState.AddModelError(string.Empty, erreur);
        }

        Liste = await objectifs.ListerAsync(UtilisateurId);
        return Page();
    }

    public async Task<IActionResult> OnPostSupprimerAsync(int id)
    {
        var erreur = await objectifs.SupprimerAsync(id, UtilisateurId);
        if (erreur is not null) TempData["Erreur"] = erreur;
        return RedirectToPage();
    }
}