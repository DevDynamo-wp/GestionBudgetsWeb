using System.Security.Claims;
using GestionBudgetsWeb.Dtos;
using GestionBudgetsWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionBudgetsWeb.Pages.Budgets;

public class BilanModel(IBilanService service) : PageModel
{
    [BindProperty]
    public CloturerBudgetDto Input { get; set; } = new();

    public BilanDto Bilan { get; private set; } = null!;

    private string UtilisateurId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (!await ChargerAsync(id)) return NotFound();

        Input.MontantReporte = Math.Max(Bilan.Budget.Solde, 0);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (ModelState.IsValid)
        {
            var erreur = await service.CloturerAsync(id, Input.MontantReporte!.Value, UtilisateurId);
            if (erreur is null) return RedirectToPage(new { id });

            ModelState.AddModelError(string.Empty, erreur);
        }

        return await ChargerAsync(id) ? Page() : NotFound();
    }

    private async Task<bool> ChargerAsync(int id)
    {
        var bilan = await service.ObtenirAsync(id, UtilisateurId);
        if (bilan is null) return false;

        Bilan = bilan;
        return true;
    }
}