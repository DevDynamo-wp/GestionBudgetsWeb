using System.Security.Claims;
using GestionBudgetsWeb.Dtos;
using GestionBudgetsWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionBudgetsWeb.Pages;

public class IndexModel(
    IBudgetService budgets,
    IOperationService operations,
    IPlafondService plafonds,
    IObjectifService objectifs) : PageModel
{
    public bool EstConnecte => User.Identity?.IsAuthenticated == true;

    public BudgetResumeDto? BudgetCourant { get; private set; }
    public List<BudgetResumeDto> Historique { get; private set; } = [];
    public List<OperationDto> DernieresOperations { get; private set; } = [];
    public List<SuiviPlafondDto> Plafonds { get; private set; } = [];
    public List<ObjectifDto> Objectifs { get; private set; } = [];

    // Part de l'argent disponible déjà dépensée (même calcul que le bilan)
    public decimal? TauxConsommation =>
        BudgetCourant is { } b && b.MontantReporte + b.Revenus > 0
            ? b.Depenses / (b.MontantReporte + b.Revenus) * 100
            : null;

    public async Task OnGetAsync()
    {
        if (!EstConnecte) return;

        var utilisateurId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var aujourdhui = DateTime.Today;

        var tous = await budgets.ListerAsync(utilisateurId);
        BudgetCourant = tous.FirstOrDefault(b => b.Annee == aujourdhui.Year && b.Mois == aujourdhui.Month);
        Historique = tous.Where(b => b.Id != BudgetCourant?.Id).Take(4).ToList();

        // Les awaits restent à la suite : un DbContext ne gère qu'une requête à la fois
        Objectifs = (await objectifs.ListerAsync(utilisateurId)).Take(3).ToList();

        if (BudgetCourant is null) return;

        DernieresOperations = (await operations.ListerAsync(BudgetCourant.Id, utilisateurId)).Take(5).ToList();
        Plafonds = await plafonds.ListerAsync(BudgetCourant.Id, utilisateurId);
    }
}