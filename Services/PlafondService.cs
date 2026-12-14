using GestionBudgetsWeb.Data;
using GestionBudgetsWeb.Dtos;
using GestionBudgetsWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionBudgetsWeb.Services;

public class PlafondService(AppDbContext context) : IPlafondService
{
    public Task<List<SuiviPlafondDto>> ListerAsync(int budgetId, string utilisateurId) =>
        context.Plafonds
            .Where(p => p.BudgetId == budgetId &&
                context.Budgets.Any(b => b.Id == budgetId && b.UtilisateurId == utilisateurId))
            .OrderBy(p => p.Categorie!.Nom)
            .Select(p => new SuiviPlafondDto(
                p.CategorieId,
                p.Categorie!.Nom,
                p.MontantPrevu,
                context.Operations
                    .Where(o => o.BudgetId == budgetId && o.CategorieId == p.CategorieId)
                    .Sum(o => o.Montant)))
            .ToListAsync();

    public async Task<string?> DefinirAsync(int budgetId, SaisirPlafondDto dto, string utilisateurId)
    {
        var erreur = await VerifierBudgetAsync(budgetId, utilisateurId);
        if (erreur is not null) return erreur;

        var categorieId = dto.CategorieId!.Value;

        if (!await context.Categories.AnyAsync(c =>
                c.Id == categorieId && c.Type == TypeCategorie.Depense))
            return "Choisis une catégorie de dépense.";

        var plafond = await context.Plafonds.FindAsync(budgetId, categorieId);

        if (plafond is null)
            context.Plafonds.Add(new Plafond(budgetId, categorieId, dto.MontantPrevu!.Value));
        else
            plafond.Modifier(dto.MontantPrevu!.Value);

        await context.SaveChangesAsync();
        return null;
    }

    public async Task<string?> SupprimerAsync(int budgetId, int categorieId, string utilisateurId)
    {
        var erreur = await VerifierBudgetAsync(budgetId, utilisateurId);
        if (erreur is not null) return erreur;

        var plafond = await context.Plafonds.FindAsync(budgetId, categorieId);
        if (plafond is null) return "Plafond introuvable.";

        context.Plafonds.Remove(plafond);
        await context.SaveChangesAsync();
        return null;
    }

    private async Task<string?> VerifierBudgetAsync(int budgetId, string utilisateurId)
    {
        var budget = await context.Budgets
            .FirstOrDefaultAsync(b => b.Id == budgetId && b.UtilisateurId == utilisateurId);

        if (budget is null) return "Budget introuvable.";
        return budget.Statut == StatutBudget.Cloture ? "Ce budget est clôturé." : null;
    }
}