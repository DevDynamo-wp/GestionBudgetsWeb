namespace GestionBudgetsWeb.Models;

public class Plafond
{
    public int BudgetId { get; private set; }
    public int CategorieId { get; private set; }
    public decimal MontantPrevu { get; private set; }
    public Categorie? Categorie { get; private set; }

    public Plafond(int budgetId, int categorieId, decimal montantPrevu)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(montantPrevu);
        BudgetId = budgetId;
        CategorieId = categorieId;
        MontantPrevu = montantPrevu;
    }

    public void Modifier(decimal montantPrevu)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(montantPrevu);
        MontantPrevu = montantPrevu;
    }
}