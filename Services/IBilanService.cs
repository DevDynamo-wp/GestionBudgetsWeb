using GestionBudgetsWeb.Dtos;

namespace GestionBudgetsWeb.Services;

public interface IBilanService
{
    Task<BilanDto?> ObtenirAsync(int budgetId, string utilisateurId);

    // Retourne null si tout va bien, sinon le message d'erreur
    Task<string?> CloturerAsync(int budgetId, decimal montantReporte, string utilisateurId);
}