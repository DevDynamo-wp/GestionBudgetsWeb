using System.ComponentModel.DataAnnotations;

namespace GestionBudgetsWeb.Dtos;

public class SaisirPlafondDto
{
    [Required(ErrorMessage = "Choisis une catégorie.")]
    [Display(Name = "Catégorie")]
    public int? CategorieId { get; set; }

    [Required(ErrorMessage = "Le montant est obligatoire.")]
    [Range(typeof(decimal), "1", "999999999", ErrorMessage = "Montant invalide.")]
    [Display(Name = "Plafond (FCFA)")]
    public decimal? MontantPrevu { get; set; }
}

public record SuiviPlafondDto(int CategorieId, string Categorie, decimal Prevu, decimal Depense)
{
    public decimal Reste => Prevu - Depense;
}