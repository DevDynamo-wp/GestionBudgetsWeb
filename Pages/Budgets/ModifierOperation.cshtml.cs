using System.Security.Claims;
using GestionBudgetsWeb.Dtos;
using GestionBudgetsWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestionBudgetsWeb.Pages.Budgets;

public class ModifierOperationModel(IOperationService operations)
    : PageModel, IFormulaireOperation
{
    [BindProperty]
    public SaisirOperationDto Input { get; set; } = new();

    public List<SelectListItem> Categories { get; private set; } = [];

    private string UtilisateurId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> OnGetAsync(int id, int operationId)
    {
        var operation = await operations.ObtenirAsync(operationId, id, UtilisateurId);
        if (operation is null) return NotFound();

        Input = operation;
        Categories = ListeCategories.Creer(await operations.ListerCategoriesAsync());
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, int operationId)
    {
        if (ModelState.IsValid)
        {
            var erreur = await operations.ModifierAsync(operationId, id, Input, UtilisateurId);
            if (erreur is null) return RedirectToPage("Details", new { id });

            ModelState.AddModelError(string.Empty, erreur);
        }

        Categories = ListeCategories.Creer(await operations.ListerCategoriesAsync());
        return Page();
    }
}