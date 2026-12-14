using GestionBudgetsWeb.Data;
using GestionBudgetsWeb.Dtos;
using GestionBudgetsWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionBudgetsWeb.Services;

public class CategorieService(AppDbContext context) : ICategorieService
{
    // Utilisée par le champ « Revenu du mois »
    private const int CategorieSalaire = -1;

    public Task<List<CategorieDto>> ListerAsync() =>
        context.Categories
            .OrderBy(c => c.Type).ThenBy(c => c.Nom)
            .Select(c => new CategorieDto(c.Id, c.Nom, c.Type))
            .ToListAsync();

    public async Task<string?> CreerAsync(CreerCategorieDto dto)
    {
        if (await ExisteAsync(dto.Nom, dto.Type, null))
            return "Cette catégorie existe déjà.";

        context.Categories.Add(new Categorie(dto.Nom, dto.Type));
        await context.SaveChangesAsync();
        return null;
    }

    public async Task<string?> RenommerAsync(int id, string nom)
    {
        if (string.IsNullOrWhiteSpace(nom) || nom.Trim().Length > 60)
            return "Nom invalide (1 à 60 caractères).";

        var categorie = await context.Categories.FindAsync(id);
        if (categorie is null) return "Catégorie introuvable.";

        if (await ExisteAsync(nom, categorie.Type, id))
            return "Cette catégorie existe déjà.";

        categorie.Renommer(nom);
        await context.SaveChangesAsync();
        return null;
    }

    public async Task<string?> SupprimerAsync(int id)
    {
        if (id == CategorieSalaire)
            return "La catégorie Salaire est nécessaire à l'application.";

        var categorie = await context.Categories.FindAsync(id);
        if (categorie is null) return "Catégorie introuvable.";

        if (await context.Operations.AnyAsync(o => o.CategorieId == id) ||
            await context.Plafonds.AnyAsync(p => p.CategorieId == id))
            return "Catégorie déjà utilisée : suppression impossible.";

        context.Categories.Remove(categorie);
        await context.SaveChangesAsync();
        return null;
    }

    private Task<bool> ExisteAsync(string nom, TypeCategorie type, int? saufId)
    {
        var recherche = nom.Trim().ToLower();

        return context.Categories.AnyAsync(c =>
            c.Type == type && c.Nom.ToLower() == recherche && c.Id != saufId);
    }
}