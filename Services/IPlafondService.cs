using GestionBudgetsWeb.Dtos;

namespace GestionBudgetsWeb.Services;

public interface IPlafondService
{
    Task<List<SuiviPlafondDto>> ListerAsync(int budgetId, string utilisateurId);

    // Retourne null si tout va bien, sinon le message d'erreur
    Task<string?> DefinirAsync(int budgetId, SaisirPlafondDto dto, string utilisateurId);
    Task<string?> SupprimerAsync(int budgetId, int categorieId, string utilisateurId);
}