using GestionBudgetsWeb.Data;
using GestionBudgetsWeb.Dtos;
using GestionBudgetsWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionBudgetsWeb.Services;

public class ObjectifService(AppDbContext context) : IObjectifService
{
    public Task<List<ObjectifDto>> ListerAsync(string utilisateurId) =>
        context.Objectifs
            .Where(o => o.UtilisateurId == utilisateurId)   // on ne voit que les siens
            .OrderBy(o => o.Nom)
            .Select(o => new ObjectifDto(o.Id, o.Nom, o.MontantCible))
            .ToListAsync();

    public async Task<string?> AjouterAsync(CreerObjectifDto dto, string utilisateurId)
    {
        if (await context.Objectifs.AnyAsync(o => o.UtilisateurId == utilisateurId && o.Nom == dto.Nom.Trim()))
            return "Tu as déjà un objectif avec ce nom.";

        context.Objectifs.Add(new Objectif(utilisateurId, dto.Nom, dto.MontantCible!.Value));
        await context.SaveChangesAsync();
        return null;   // null = tout va bien (convention du projet)
    }

    public async Task<string?> SupprimerAsync(int id, string utilisateurId)
    {
        var objectif = await context.Objectifs
            .FirstOrDefaultAsync(o => o.Id == id && o.UtilisateurId == utilisateurId);
        if (objectif is null) return "Objectif introuvable.";

        context.Objectifs.Remove(objectif);
        await context.SaveChangesAsync();
        return null;
    }
}