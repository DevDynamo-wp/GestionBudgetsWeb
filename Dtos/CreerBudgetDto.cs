using System.ComponentModel.DataAnnotations;

namespace GestionBudgetsWeb.Dtos;

public class CreerBudgetDto
{
    [Range(1, 12, ErrorMessage = "Mois invalide.")]
    [Display(Name = "Mois")]
    public int Mois { get; set; }

    [Range(2000, 2100, ErrorMessage = "Année invalide.")]
    [Display(Name = "Année")]
    public int Annee { get; set; }

    [Range(typeof(decimal), "1", "999999999", ErrorMessage = "Montant invalide.")]
    [Display(Name = "Revenu du mois (FCFA)")]
    public decimal? RevenuInitial { get; set; }
}