using GestionBudgetsWeb.Dtos;

namespace GestionBudgetsWeb.Services;

public interface IObjectifService
{
    Task<List<ObjectifDto>> ListerAsync(string utilisateurId);
    Task<string?> AjouterAsync(CreerObjectifDto dto, string utilisateurId);
    Task<string?> SupprimerAsync(int id, string utilisateurId);
}