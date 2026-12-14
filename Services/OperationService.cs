using GestionBudgetsWeb.Data;
using GestionBudgetsWeb.Dtos;
using GestionBudgetsWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionBudgetsWeb.Services;

public class OperationService(AppDbContext context) : IOperationService
{
    // Point de contrôle unique : on ne voit que les opérations de ses propres budgets
    private IQueryable<Operation> OperationsDe(int budgetId, string utilisateurId) =>
        context.Operations.Where(o => o.BudgetId == budgetId &&
            context.Budgets.Any(b => b.Id == budgetId && b.UtilisateurId == utilisateurId));

    public Task<List<OperationDto>> ListerAsync(int budgetId, string utilisateurId) =>
        OperationsDe(budgetId, utilisateurId)
            .OrderByDescending(o => o.DateOperation).ThenByDescending(o => o.Id)
            .Select(o => new OperationDto(o.Id, o.DateOperation, o.Libelle,
                o.Categorie!.Nom, o.Categorie.Type, o.Montant))
            .ToListAsync();

    public Task<List<CategorieDto>> ListerCategoriesAsync() =>
        context.Categories
            .OrderBy(c => c.Nom)
            .Select(c => new CategorieDto(c.Id, c.Nom, c.Type))
            .ToListAsync();

    public Task<SaisirOperationDto?> ObtenirAsync(int id, int budgetId, string utilisateurId) =>
        OperationsDe(budgetId, utilisateurId)
            .Where(o => o.Id == id)
            .Select(o => new SaisirOperationDto
            {
                CategorieId = o.CategorieId,
                Montant = o.Montant,
                DateOperation = o.DateOperation,
                Libelle = o.Libelle
            })
            .FirstOrDefaultAsync();

    public async Task<string?> AjouterAsync(int budgetId, SaisirOperationDto dto, string utilisateurId)
    {
        var erreur = await VerifierAsync(budgetId, utilisateurId, dto);
        if (erreur is not null) return erreur;

        context.Operations.Add(new Operation(budgetId, dto.CategorieId!.Value,
            dto.Montant!.Value, dto.DateOperation!.Value, dto.Libelle));
        await context.SaveChangesAsync();
        return null;
    }

    public async Task<string?> ModifierAsync(int id, int budgetId, SaisirOperationDto dto, string utilisateurId)
    {
        var erreur = await VerifierAsync(budgetId, utilisateurId, dto);
        if (erreur is not null) return erreur;

        var operation = await OperationsDe(budgetId, utilisateurId).FirstOrDefaultAsync(o => o.Id == id);
        if (operation is null) return "Opération introuvable.";

        operation.Modifier(dto.CategorieId!.Value, dto.Montant!.Value,
            dto.DateOperation!.Value, dto.Libelle);
        await context.SaveChangesAsync();
        return null;
    }

    public async Task<string?> SupprimerAsync(int id, int budgetId, string utilisateurId)
    {
        var budget = await TrouverBudgetAsync(budgetId, utilisateurId);
        if (budget is null) return "Budget introuvable.";
        if (budget.Statut == StatutBudget.Cloture) return "Ce budget est clôturé.";

        var operation = await OperationsDe(budgetId, utilisateurId).FirstOrDefaultAsync(o => o.Id == id);
        if (operation is null) return "Opération introuvable.";

        context.Operations.Remove(operation);
        await context.SaveChangesAsync();
        return null;
    }

    private Task<BudgetMensuel?> TrouverBudgetAsync(int budgetId, string utilisateurId) =>
        context.Budgets.FirstOrDefaultAsync(b => b.Id == budgetId && b.UtilisateurId == utilisateurId);

    private async Task<string?> VerifierAsync(int budgetId, string utilisateurId, SaisirOperationDto dto)
    {
        var budget = await TrouverBudgetAsync(budgetId, utilisateurId);
        if (budget is null) return "Budget introuvable.";
        if (budget.Statut == StatutBudget.Cloture) return "Ce budget est clôturé.";

        var date = dto.DateOperation!.Value;
        if (date.Year != budget.Annee || date.Month != budget.Mois)
            return "La date doit être dans le mois du budget.";

        if (!await context.Categories.AnyAsync(c => c.Id == dto.CategorieId))
            return "Catégorie inconnue.";

        return null;
    }
}