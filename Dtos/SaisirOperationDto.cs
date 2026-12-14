using System.ComponentModel.DataAnnotations;

namespace GestionBudgetsWeb.Dtos;

public class SaisirOperationDto
{
    [Required(ErrorMessage = "Choisis une catégorie.")]
    [Display(Name = "Catégorie")]
    public int? CategorieId { get; set; }

    [Required(ErrorMessage = "Le montant est obligatoire.")]
    [Range(typeof(decimal), "1", "999999999", ErrorMessage = "Montant invalide.")]
    [Display(Name = "Montant (FCFA)")]
    public decimal? Montant { get; set; }

    [Required(ErrorMessage = "La date est obligatoire.")]
    [Display(Name = "Date")]
    public DateOnly? DateOperation { get; set; }

    [Required(ErrorMessage = "Le libellé est obligatoire.")]
    [StringLength(150, ErrorMessage = "150 caractères maximum.")]
    [Display(Name = "Libellé")]
    public string Libelle { get; set; } = string.Empty;
}