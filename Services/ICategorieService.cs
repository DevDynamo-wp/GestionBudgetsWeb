using GestionBudgetsWeb.Dtos;

namespace GestionBudgetsWeb.Services;

public interface ICategorieService
{
    Task<List<CategorieDto>> ListerAsync();
    Task<string?> CreerAsync(CreerCategorieDto dto);
    Task<string?> RenommerAsync(int id, string nom);
    Task<string?> SupprimerAsync(int id);
}