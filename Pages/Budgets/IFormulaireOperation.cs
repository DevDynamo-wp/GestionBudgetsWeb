using GestionBudgetsWeb.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestionBudgetsWeb.Pages.Budgets;

public interface IFormulaireOperation
{
    SaisirOperationDto Input { get; }
    List<SelectListItem> Categories { get; }
}

public static class ListeCategories
{
    public static List<SelectListItem> Creer(List<CategorieDto> categories)
    {
        var groupes = categories.Select(c => c.Type).Distinct()
            .ToDictionary(t => t, t => new SelectListGroup { Name = t.ToString() });

        return categories
            .Select(c => new SelectListItem(c.Nom, c.Id.ToString()) { Group = groupes[c.Type] })
            .ToList();
    }
}