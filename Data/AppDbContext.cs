using GestionBudgetsWeb.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestionBudgetsWeb.Data;

//Traduire les classes en tables, relations et contraintes
public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<Utilisateur>(options)
{
    public DbSet<Categorie> Categories => Set<Categorie>();
    public DbSet<BudgetMensuel> Budgets => Set<BudgetMensuel>();
    public DbSet<Plafond> Plafonds => Set<Plafond>();
    public DbSet<Operation> Operations => Set<Operation>();
    public DbSet<Objectif> Objectifs => Set<Objectif>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Utilisateur>().Property(u => u.Nom).HasMaxLength(100);

        builder.Entity<Categorie>(e =>
        {
            e.Property(c => c.Nom).HasMaxLength(60);
            e.HasIndex(c => new { c.Nom, c.Type }).IsUnique();

            // Id négatifs : évite les conflits avec la numérotation automatique
            e.HasData(
                new { Id = -1, Nom = "Salaire", Type = TypeCategorie.Revenu },
                new { Id = -2, Nom = "Autres revenus", Type = TypeCategorie.Revenu },
                new { Id = -3, Nom = "Alimentation", Type = TypeCategorie.Depense },
                new { Id = -4, Nom = "Transport", Type = TypeCategorie.Depense },
                new { Id = -5, Nom = "Logement", Type = TypeCategorie.Depense });
        });

        builder.Entity<BudgetMensuel>(e =>
        {
            e.HasIndex(b => new { b.UtilisateurId, b.Annee, b.Mois }).IsUnique();
            e.Property(b => b.MontantReporte).HasPrecision(12, 2);
            e.HasOne<Utilisateur>().WithMany().HasForeignKey(b => b.UtilisateurId);
            e.ToTable(t => t.HasCheckConstraint("CK_Budget_Mois", "\"Mois\" BETWEEN 1 AND 12"));
        });

        builder.Entity<Plafond>(e =>
        {
            e.HasKey(p => new { p.BudgetId, p.CategorieId });
            e.Property(p => p.MontantPrevu).HasPrecision(12, 2);
            e.HasOne(p => p.Categorie).WithMany()
                .HasForeignKey(p => p.CategorieId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<BudgetMensuel>().WithMany(b => b.Plafonds).HasForeignKey(p => p.BudgetId);
        });

        builder.Entity<Operation>(e =>
        {
            e.Property(o => o.Montant).HasPrecision(12, 2);
            e.Property(o => o.Libelle).HasMaxLength(150);
            e.HasOne(o => o.Categorie).WithMany()
                .HasForeignKey(o => o.CategorieId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<BudgetMensuel>().WithMany(b => b.Operations).HasForeignKey(o => o.BudgetId);
        });

        // dans OnModelCreating, après les autres Entity<...>
        builder.Entity<Objectif>(e =>
        {
            e.Property(o => o.Nom).HasMaxLength(100);
            e.Property(o => o.MontantCible).HasPrecision(12, 2);
            e.HasOne<Utilisateur>().WithMany().HasForeignKey(o => o.UtilisateurId);
        });
    }
}