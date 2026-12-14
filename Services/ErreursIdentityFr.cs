using Microsoft.AspNetCore.Identity;

namespace GestionBudgetsWeb.Services;

public class ErreursIdentityFr : IdentityErrorDescriber
{
    private static IdentityError Erreur(string code, string message) =>
        new() { Code = code, Description = message };

    public override IdentityError DuplicateUserName(string userName) =>
        Erreur(nameof(DuplicateUserName), "Cet email est déjà utilisé.");

    public override IdentityError DuplicateEmail(string email) =>
        Erreur(nameof(DuplicateEmail), "Cet email est déjà utilisé.");

    public override IdentityError PasswordTooShort(int length) =>
        Erreur(nameof(PasswordTooShort), $"Au moins {length} caractères.");

    public override IdentityError PasswordRequiresDigit() =>
        Erreur(nameof(PasswordRequiresDigit), "Ajoute au moins un chiffre.");

    public override IdentityError PasswordRequiresUpper() =>
        Erreur(nameof(PasswordRequiresUpper), "Ajoute au moins une majuscule.");

    public override IdentityError PasswordRequiresLower() =>
        Erreur(nameof(PasswordRequiresLower), "Ajoute au moins une minuscule.");

    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        Erreur(nameof(PasswordRequiresNonAlphanumeric), "Ajoute au moins un symbole.");
}