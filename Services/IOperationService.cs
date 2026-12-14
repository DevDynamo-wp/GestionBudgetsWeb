using GestionBudgetsWeb.Dtos;

namespace GestionBudgetsWeb.Services;

public interface IOperationService
{
    Task<List<OperationDto>> ListerAsync(int budgetId, string utilisateurId);
    Task<List<CategorieDto>> ListerCategoriesAsync();
    Task<SaisirOperationDto?> ObtenirAsync(int id, int budgetId, string utilisateurId);

    // Les méthodes suivantes retournent null si tout va bien, sinon le message d'erreur
    Task<string?> AjouterAsync(int budgetId, SaisirOperationDto dto, string utilisateurId);
    Task<string?> ModifierAsync(int id, int budgetId, SaisirOperationDto dto, string utilisateurId);
    Task<string?> SupprimerAsync(int id, int budgetId, string utilisateurId);
}