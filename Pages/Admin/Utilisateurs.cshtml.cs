using GestionBudgetsWeb.Dtos;
using GestionBudgetsWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionBudgetsWeb.Pages.Admin;

public class UtilisateursModel(ICompteService service) : PageModel
{
    public List<CompteDto> Comptes { get; private set; } = [];

    public async Task OnGetAsync() => Comptes = await service.ListerAsync();

    public async Task<IActionResult> OnPostAsync(string id, bool actif)
    {
        var erreur = await service.ChangerEtatAsync(id, actif);
        if (erreur is not null) TempData["Erreur"] = erreur;

        return RedirectToPage();
    }
}