UTILISATEUR (id PK, nom, email UNIQUE, mot_de_passe_hash, role, actif, date_creation)

CATEGORIE (id PK, nom, type)                       -- type : Revenu | Dépense

BUDGET_MENSUEL (id PK, #utilisateur_id, annee, mois, montant_reporte,
                statut, date_cloture)              -- statut : Ouvert | Clôturé
    UNIQUE (utilisateur_id, annee, mois)

PLAFOND (#budget_id, #categorie_id, montant_prevu)
    PK (budget_id, categorie_id)

OPERATION (id PK, #budget_id, #categorie_id, montant, date_operation, libelle)


"Admin:Email" "admin@budget.com"
"Admin:Password" "Password2026!"