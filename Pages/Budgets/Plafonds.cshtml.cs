using System.Security.Claims;
using GestionBudgetsWeb.Dtos;
using GestionBudgetsWeb.Models;
using GestionBudgetsWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestionBudgetsWeb.Pages.Budgets;

public class PlafondsModel(
    IBudgetService budgets, IOperationService operations, IPlafondService plafonds) : PageModel
{
    [BindProperty]
    public SaisirPlafondDto Input { get; set; } = new();

    public BudgetResumeDto Budget { get; private set; } = null!;
    public List<SuiviPlafondDto> Plafonds { get; private set; } = [];
    public List<SelectListItem> Categories { get; private set; } = [];

    private string UtilisateurId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> OnGetAsync(int id) =>
        await ChargerAsync(id) ? Page() : NotFound();

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (ModelState.IsValid)
        {
            var erreur = await plafonds.DefinirAsync(id, Input, UtilisateurId);
            if (erreur is null) return RedirectToPage(new { id });

            ModelState.AddModelError(string.Empty, erreur);
        }

        return await ChargerAsync(id) ? Page() : NotFound();
    }

    public async Task<IActionResult> OnPostSupprimerAsync(int id, int categorieId)
    {
        var erreur = await plafonds.SupprimerAsync(id, categorieId, UtilisateurId);
        if (erreur is not null) TempData["Erreur"] = erreur;

        return RedirectToPage(new { id });
    }

    private async Task<bool> ChargerAsync(int id)
    {
        var budget = await budgets.ObtenirAsync(id, UtilisateurId);
        if (budget is null) return false;

        Budget = budget;
        Plafonds = await plafonds.ListerAsync(id, UtilisateurId);
        Categories = (await operations.ListerCategoriesAsync())
            .Where(c => c.Type == TypeCategorie.Depense)
            .Select(c => new SelectListItem(c.Nom, c.Id.ToString()))
            .ToList();
        return true;
    }
}