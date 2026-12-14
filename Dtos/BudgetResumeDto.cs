using System.Globalization;

namespace GestionBudgetsWeb.Dtos;

public record BudgetResumeDto(
    int Id, int Annee, int Mois, decimal MontantReporte,
    decimal Revenus, decimal Depenses, bool EstCloture)
{
    public decimal Solde => MontantReporte + Revenus - Depenses;

    public string Periode => new DateOnly(Annee, Mois, 1)
        .ToString("MMMM yyyy", CultureInfo.GetCultureInfo("fr-FR"));
}