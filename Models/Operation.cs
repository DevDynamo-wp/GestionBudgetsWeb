namespace GestionBudgetsWeb.Models;

public class Operation
{
    public int Id { get; private set; }
    public int BudgetId { get; private set; }
    public int CategorieId { get; private set; }
    public decimal Montant { get; private set; }
    public DateOnly DateOperation { get; private set; }
    public string Libelle { get; private set; }
    public Categorie? Categorie { get; private set; }

    public Operation(int budgetId, int categorieId, decimal montant, DateOnly dateOperation, string libelle)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(montant);
        ArgumentException.ThrowIfNullOrWhiteSpace(libelle);

        BudgetId = budgetId;
        CategorieId = categorieId;
        Montant = montant;
        DateOperation = dateOperation;
        Libelle = libelle.Trim();
    }

    public void Modifier(int categorieId, decimal montant, DateOnly dateOperation, string libelle)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(montant);
        ArgumentException.ThrowIfNullOrWhiteSpace(libelle);

        CategorieId = categorieId;
        Montant = montant;
        DateOperation = dateOperation;
        Libelle = libelle.Trim();
    }
}