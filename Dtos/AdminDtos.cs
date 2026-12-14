using System.ComponentModel.DataAnnotations;
using GestionBudgetsWeb.Models;

namespace GestionBudgetsWeb.Dtos;

public record CompteDto(string Id, string Nom, string Email, bool EstActif, bool EstAdmin);

public class CreerCategorieDto
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(60, ErrorMessage = "60 caractères maximum.")]
    [Display(Name = "Nom")]
    public string Nom { get; set; } = string.Empty;

    [Display(Name = "Type")]
    public TypeCategorie Type { get; set; } = TypeCategorie.Depense;
}