using System.ComponentModel.DataAnnotations;

namespace GestionBudgetsWeb.Dtos;

public record LigneBilanDto(string Categorie, decimal Depense, decimal? Prevu);

public record BilanDto(BudgetResumeDto Budget, List<LigneBilanDto> Lignes)
{
    // Part de l'argent disponible qui a été dépensée
    public decimal? TauxConsommation =>
        Budget.MontantReporte + Budget.Revenus > 0
            ? Budget.Depenses / (Budget.MontantReporte + Budget.Revenus) * 100
            : null;
}

public class CloturerBudgetDto
{
    [Required(ErrorMessage = "Indique un montant (0 pour ne rien reporter).")]
    [Range(typeof(decimal), "0", "999999999", ErrorMessage = "Montant invalide.")]
    [Display(Name = "Montant à reporter (FCFA)")]
    public decimal? MontantReporte { get; set; }
}