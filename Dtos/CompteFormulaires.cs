using System.ComponentModel.DataAnnotations;

namespace GestionBudgetsWeb.Dtos;

public class ConnexionDto
{
    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Email invalide.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe")]
    public string MotDePasse { get; set; } = string.Empty;

    [Display(Name = "Se souvenir de moi")]
    public bool SeSouvenir { get; set; }
}

public class InscriptionDto
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(100, ErrorMessage = "100 caractères maximum.")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Email invalide.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe")]
    public string MotDePasse { get; set; } = string.Empty;

    [Compare(nameof(MotDePasse), ErrorMessage = "Les mots de passe diffèrent.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmation")]
    public string Confirmation { get; set; } = string.Empty;
}