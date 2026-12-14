using GestionBudgetsWeb.Dtos;

namespace GestionBudgetsWeb.Services;

public interface IBudgetService
{
    Task<List<BudgetResumeDto>> ListerAsync(string utilisateurId);
    Task<BudgetResumeDto?> ObtenirAsync(int id, string utilisateurId);

    // Retourne null si le budget de ce mois existe déjà
    Task<int?> CreerAsync(CreerBudgetDto dto, string utilisateurId);
}