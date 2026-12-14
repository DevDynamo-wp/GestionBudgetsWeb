using GestionBudgetsWeb.Models;

namespace GestionBudgetsWeb.Dtos;

public record OperationDto(
    int Id, DateOnly Date, string Libelle, string Categorie,
    TypeCategorie Type, decimal Montant);

public record CategorieDto(int Id, string Nom, TypeCategorie Type);