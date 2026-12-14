using System.Security.Claims;
using GestionBudgetsWeb.Dtos;
using GestionBudgetsWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestionBudgetsWeb.Pages.Budgets;

public class DetailsModel(IBudgetService budgets, IOperationService operations)
    : PageModel, IFormulaireOperation
{
    [BindProperty]
    public SaisirOperationDto Input { get; set; } = new();

    public BudgetResumeDto Budget { get; private set; } = null!;
    public List<OperationDto> Operations { get; private set; } = [];
    public List<SelectListItem> Categories { get; private set; } = [];

    private string UtilisateurId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (!await ChargerAsync(id)) return NotFound();

        var aujourdhui = DateOnly.FromDateTime(DateTime.Today);
        Input.DateOperation = aujourdhui.Year == Budget.Annee && aujourdhui.Month == Budget.Mois
            ? aujourdhui
            : new DateOnly(Budget.Annee, Budget.Mois, 1);

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (ModelState.IsValid)
        {
            var erreur = await operations.AjouterAsync(id, Input, UtilisateurId);
            if (erreur is null) return RedirectToPage(new { id });

            ModelState.AddModelError(string.Empty, erreur);
        }

        return await ChargerAsync(id) ? Page() : NotFound();
    }

    public async Task<IActionResult> OnPostSupprimerAsync(int id, int operationId)
    {
        var erreur = await operations.SupprimerAsync(operationId, id, UtilisateurId);
        if (erreur is not null) TempData["Erreur"] = erreur;

        return RedirectToPage(new { id });
    }

    private async Task<bool> ChargerAsync(int id)
    {
        var budget = await budgets.ObtenirAsync(id, UtilisateurId);
        if (budget is null) return false;

        Budget = budget;
        Operations = await operations.ListerAsync(id, UtilisateurId);
        Categories = ListeCategories.Creer(await operations.ListerCategoriesAsync());
        return true;
    }
}