using GestionBudgetsWeb.Dtos;

namespace GestionBudgetsWeb.Services;

public interface ICompteService
{
    Task<List<CompteDto>> ListerAsync();

    // Retourne null si tout va bien, sinon le message d'erreur
    Task<string?> ChangerEtatAsync(string id, bool actif);
}