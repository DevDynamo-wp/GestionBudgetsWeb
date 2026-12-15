using System.ComponentModel.DataAnnotations;

namespace GestionBudgetsWeb.Dtos;

// Pour l'affichage
public record ObjectifDto(int Id, string Nom, decimal MontantCible);

// Pour le formulaire
public class CreerObjectifDto
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(100, ErrorMessage = "100 caractères maximum.")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le montant est obligatoire.")]
    [Range(typeof(decimal), "1", "999999999", ErrorMessage = "Montant invalide.")]
    [Display(Name = "Montant cible (FCFA)")]
    public decimal? MontantCible { get; set; }
}