using System.Linq.Expressions;
using GestionBudgetsWeb.Data;
using GestionBudgetsWeb.Dtos;
using GestionBudgetsWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionBudgetsWeb.Services;

public class BudgetService(AppDbContext context) : IBudgetService
{
    private static readonly Expression<Func<BudgetMensuel, BudgetResumeDto>> VersResume =
        b => new BudgetResumeDto(
            b.Id, b.Annee, b.Mois, b.MontantReporte,
            b.Operations.Where(o => o.Categorie!.Type == TypeCategorie.Revenu).Sum(o => o.Montant),
            b.Operations.Where(o => o.Categorie!.Type == TypeCategorie.Depense).Sum(o => o.Montant),
            b.Statut == StatutBudget.Cloture);

    public Task<List<BudgetResumeDto>> ListerAsync(string utilisateurId) =>
        context.Budgets
            .Where(b => b.UtilisateurId == utilisateurId)
            .OrderByDescending(b => b.Annee).ThenByDescending(b => b.Mois)
            .Select(VersResume)
            .ToListAsync();

    public Task<BudgetResumeDto?> ObtenirAsync(int id, string utilisateurId) =>
        context.Budgets
            .Where(b => b.Id == id && b.UtilisateurId == utilisateurId)
            .Select(VersResume)
            .FirstOrDefaultAsync();

    public async Task<int?> CreerAsync(CreerBudgetDto dto, string utilisateurId)
    {
        var existe = await context.Budgets.AnyAsync(b =>
            b.UtilisateurId == utilisateurId && b.Annee == dto.Annee && b.Mois == dto.Mois);

        if (existe)
            return null;

        var budget = new BudgetMensuel(utilisateurId, dto.Annee, dto.Mois);
        if (dto.RevenuInitial is decimal revenu)
        {
            const int categorieSalaire = -1;

            budget.Operations.Add(new Operation(0, categorieSalaire, revenu,
                new DateOnly(dto.Annee, dto.Mois, 1), "Revenu du mois"));
        }
        context.Budgets.Add(budget);
        await context.SaveChangesAsync();
        return budget.Id;
    }
}