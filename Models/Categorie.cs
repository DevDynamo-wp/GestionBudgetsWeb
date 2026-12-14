namespace GestionBudgetsWeb.Models;

public enum TypeCategorie { Revenu, Depense }

public class Categorie
{
    public int Id { get; private set; }
    public string Nom { get; private set; }
    public TypeCategorie Type { get; private set; }

    public Categorie(string nom, TypeCategorie type)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nom);
        Nom = nom.Trim();
        Type = type;
    }

    public void Renommer(string nom)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nom);
        Nom = nom.Trim();
    }
}