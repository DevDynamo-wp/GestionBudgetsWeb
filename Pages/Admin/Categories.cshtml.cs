using GestionBudgetsWeb.Dtos;
using GestionBudgetsWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionBudgetsWeb.Pages.Admin;

public class CategoriesModel(ICategorieService service) : PageModel
{
    [BindProperty]
    public CreerCategorieDto Input { get; set; } = new();

    public List<CategorieDto> Categories { get; private set; } = [];

    public async Task OnGetAsync() => Categories = await service.ListerAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid)
        {
            var erreur = await service.CreerAsync(Input);
            if (erreur is null) return RedirectToPage();

            ModelState.AddModelError(string.Empty, erreur);
        }

        Categories = await service.ListerAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostRenommerAsync(int id, string nom)
    {
        TempData["Erreur"] = await service.RenommerAsync(id, nom);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSupprimerAsync(int id)
    {
        TempData["Erreur"] = await service.SupprimerAsync(id);
        return RedirectToPage();
    }
}