namespace GestionBudgetsWeb.Models;
//Décrire les données : utilisateur, catégorie, budget, plafond, opération, avec leurs règles de validité
public enum StatutBudget { Ouvert, Cloture }

public class BudgetMensuel
{
    public int Id { get; private set; }
    public string UtilisateurId { get; private set; }
    public int Annee { get; private set; }
    public int Mois { get; private set; }
    public decimal MontantReporte { get; private set; }
    public StatutBudget Statut { get; private set; } = StatutBudget.Ouvert;
    public DateTime? DateCloture { get; private set; }

    public List<Operation> Operations { get; } = [];
    public List<Plafond> Plafonds { get; } = [];

    public BudgetMensuel(string utilisateurId, int annee, int mois, decimal montantReporte = 0)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(utilisateurId);
        ArgumentOutOfRangeException.ThrowIfLessThan(mois, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(mois, 12);
        ArgumentOutOfRangeException.ThrowIfNegative(montantReporte);

        UtilisateurId = utilisateurId;
        Annee = annee;
        Mois = mois;
        MontantReporte = montantReporte;
    }

    public void DefinirReport(decimal montant)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(montant);

        if (Statut == StatutBudget.Cloture)
            throw new InvalidOperationException("Ce budget est clôturé.");

        MontantReporte = montant;
    }

    public void Cloturer()
    {
        if (Statut == StatutBudget.Cloture)
            throw new InvalidOperationException("Ce budget est déjà clôturé.");

        Statut = StatutBudget.Cloture;
        DateCloture = DateTime.UtcNow;
    }
}