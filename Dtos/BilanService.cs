using GestionBudgetsWeb.Data;
using GestionBudgetsWeb.Dtos;
using GestionBudgetsWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionBudgetsWeb.Services;

public class BilanService(AppDbContext context, IBudgetService budgets) : IBilanService
{
    public async Task<BilanDto?> ObtenirAsync(int budgetId, string utilisateurId)
    {
        var resume = await budgets.ObtenirAsync(budgetId, utilisateurId);
        if (resume is null) return null;

        var depenses = await context.Operations
            .Where(o => o.BudgetId == budgetId && o.Categorie!.Type == TypeCategorie.Depense)
            .GroupBy(o => o.CategorieId)
            .Select(g => new { Id = g.Key, Total = g.Sum(o => o.Montant) })
            .ToDictionaryAsync(x => x.Id, x => x.Total);

        var plafonds = await context.Plafonds
            .Where(p => p.BudgetId == budgetId)
            .ToDictionaryAsync(p => p.CategorieId, p => p.MontantPrevu);

        var ids = depenses.Keys.Union(plafonds.Keys).ToList();

        var categories = await context.Categories
            .Where(c => ids.Contains(c.Id))
            .OrderBy(c => c.Nom)
            .ToListAsync();

        var lignes = categories
            .Select(c => new LigneBilanDto(
                c.Nom,
                depenses.GetValueOrDefault(c.Id),
                plafonds.TryGetValue(c.Id, out var prevu) ? prevu : null))
            .ToList();

        return new BilanDto(resume, lignes);
    }

    public async Task<string?> CloturerAsync(int budgetId, decimal montantReporte, string utilisateurId)
    {
        var budget = await context.Budgets
            .FirstOrDefaultAsync(b => b.Id == budgetId && b.UtilisateurId == utilisateurId);

        if (budget is null) return "Budget introuvable.";
        if (budget.Statut == StatutBudget.Cloture) return "Ce budget est déjà clôturé.";

        var resume = await budgets.ObtenirAsync(budgetId, utilisateurId);
        var maximum = Math.Max(resume!.Solde, 0);

        if (montantReporte < 0 || montantReporte > maximum)
            return $"Le report doit être compris entre 0 et {maximum:N0} FCFA.";

        var date = new DateOnly(budget.Annee, budget.Mois, 1).AddMonths(1);

        var suivant = await context.Budgets.FirstOrDefaultAsync(b =>
            b.UtilisateurId == utilisateurId && b.Annee == date.Year && b.Mois == date.Month);

        if (suivant is null)
        {
            if (montantReporte > 0)
                context.Budgets.Add(new BudgetMensuel(
                    utilisateurId, date.Year, date.Month, montantReporte));
        }
        else if (suivant.Statut == StatutBudget.Ouvert)
        {
            suivant.DefinirReport(montantReporte);
        }
        else if (montantReporte > 0)
        {
            return "Le mois suivant est déjà clôturé : report impossible.";
        }

        budget.Cloturer();

        // Un seul SaveChanges : la clôture et le report réussissent ou échouent ensemble
        await context.SaveChangesAsync();
        return null;
    }
}