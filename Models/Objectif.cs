namespace GestionBudgetsWeb.Models;
//une table Objectif (épargne).
public class Objectif
{
    public int Id { get; private set; }
    public string UtilisateurId { get; private set; }
    public string Nom { get; private set; }
    public decimal MontantCible { get; private set; }

    public Objectif(string utilisateurId, string nom, decimal montantCible)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nom);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(montantCible);
        UtilisateurId = utilisateurId;
        Nom = nom.Trim();
        MontantCible = montantCible;
    }
}