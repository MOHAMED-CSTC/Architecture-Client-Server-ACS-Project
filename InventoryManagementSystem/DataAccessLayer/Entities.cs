using System;

namespace DataAccessLayer.Entities
{
    /// <summary>
    /// Entité Utilisateur
    /// </summary>
    public class Utilisateur
    {
        public int IdUtilisateur { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public bool Actif { get; set; }
        public DateTime DateCreation { get; set; }
        public DateTime? DerniereConnexion { get; set; }

        public override string ToString()
        {
            return $"{Prenom} {Nom} ({Username})";
        }
    }

    /// <summary>
    /// Entité Catégorie
    /// </summary>
    public class Categorie
    {
        public int IdCategorie { get; set; }
        public string Nom { get; set; }
        public string Description { get; set; }
        public bool Actif { get; set; }
        public DateTime DateCreation { get; set; }

        public override string ToString()
        {
            return Nom;
        }
    }

    /// <summary>
    /// Entité Fournisseur
    /// </summary>
    public class Fournisseur
    {
        public int IdFournisseur { get; set; }
        public string Nom { get; set; }
        public string ContactNom { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Adresse { get; set; }
        public string Ville { get; set; }
        public string CodePostal { get; set; }
        public string Pays { get; set; }
        public bool Actif { get; set; }
        public DateTime DateCreation { get; set; }

        public override string ToString()
        {
            return Nom;
        }
    }

    /// <summary>
    /// Entité Produit
    /// </summary>
    public class Produit
    {
        public int IdProduit { get; set; }
        public string Reference { get; set; }
        public string Nom { get; set; }
        public string Description { get; set; }
        public decimal PrixUnitaire { get; set; }
        public int QuantiteStock { get; set; }
        public int SeuilAlerte { get; set; }
        public string UniteMesure { get; set; }
        public int IdCategorie { get; set; }
        public int IdFournisseur { get; set; }
        public bool Actif { get; set; }
        public DateTime DateCreation { get; set; }
        public DateTime? DateModification { get; set; }

        // Propriétés supplémentaires pour l'affichage (non mappées en BDD)
        public string NomCategorie { get; set; }
        public string NomFournisseur { get; set; }
        public string StatutStock { get; set; }

        public override string ToString()
        {
            return $"{Reference} - {Nom}";
        }
    }

    /// <summary>
    /// Entité Mouvement (Historique des stocks)
    /// </summary>
    public class Mouvement
    {
        public int IdMouvement { get; set; }
        public string TypeMouvement { get; set; }
        public int Quantite { get; set; }
        public DateTime DateMouvement { get; set; }
        public int IdProduit { get; set; }
        public int IdUtilisateur { get; set; }
        public string Commentaire { get; set; }
        public decimal? PrixUnitaire { get; set; }

        // Propriétés supplémentaires pour l'affichage
        public string ProduitReference { get; set; }
        public string ProduitNom { get; set; }
        public string Categorie { get; set; }
        public string Username { get; set; }
        public string UtilisateurComplet { get; set; }

        public override string ToString()
        {
            return $"{TypeMouvement} - {ProduitNom} ({Quantite} {DateMouvement:dd/MM/yyyy})";
        }
    }

    /// <summary>
    /// Énumération des types de mouvements
    /// </summary>
    public enum TypeMouvement
    {
        Entrée,
        Sortie,
        Ajustement
    }

    /// <summary>
    /// Énumération des rôles utilisateurs
    /// </summary>
    public enum RoleUtilisateur
    {
        Admin,
        Gestionnaire,
        Utilisateur
    }
}
