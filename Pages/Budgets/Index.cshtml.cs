using System.Globalization;
using System.Security.Claims;
using GestionBudgetsWeb.Dtos;
using GestionBudgetsWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestionBudgetsWeb.Pages.Budgets;

public class IndexModel(IBudgetService service) : PageModel
{
    [BindProperty]
    public CreerBudgetDto Input { get; set; } = new();

    public List<BudgetResumeDto> Budgets { get; private set; } = [];

    public List<SelectListItem> ListeMois { get; } = Enumerable.Range(1, 12)
        .Select(m => new SelectListItem(
            CultureInfo.GetCultureInfo("fr-FR").DateTimeFormat.GetMonthName(m), m.ToString()))
        .ToList();

    private string UtilisateurId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task OnGetAsync()
    {
        Input = new() { Mois = DateTime.Today.Month, Annee = DateTime.Today.Year };
        Budgets = await service.ListerAsync(UtilisateurId);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid)
        {
            var id = await service.CreerAsync(Input, UtilisateurId);

            if (id is not null)
                return RedirectToPage("Details", new { id });

            ModelState.AddModelError(string.Empty, "Le budget de ce mois existe déjà.");
        }

        Budgets = await service.ListerAsync(UtilisateurId);
        return Page();
    }
}