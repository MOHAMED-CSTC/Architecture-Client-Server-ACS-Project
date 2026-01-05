using System;
using System.Collections.Generic;
using DataAccessLayer.DAL;
using DataAccessLayer.Entities;

namespace BusinessLogicLayer
{
    // =========================================================================
    // FOURNISSEUR BLL
    // =========================================================================

    /// <summary>
    /// Business Logic Layer pour les Fournisseurs
    /// </summary>
    public class FournisseurBLL
    {
        private readonly FournisseurDAL _fournisseurDAL;

        public FournisseurBLL()
        {
            _fournisseurDAL = new FournisseurDAL();
        }

        public List<Fournisseur> GetAllFournisseurs()
        {
            try
            {
                return _fournisseurDAL.GetAllFournisseurs();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public Fournisseur GetFournisseurById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("L'ID du fournisseur doit être supérieur à 0.");

            try
            {
                return _fournisseurDAL.GetFournisseurById(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public int AddFournisseur(Fournisseur fournisseur)
        {
            ValidateFournisseur(fournisseur);

            try
            {
                return _fournisseurDAL.AddFournisseur(fournisseur);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public bool UpdateFournisseur(Fournisseur fournisseur)
        {
            ValidateFournisseur(fournisseur);

            if (fournisseur.IdFournisseur <= 0)
                throw new ArgumentException("L'ID du fournisseur doit être supérieur à 0.");

            try
            {
                return _fournisseurDAL.UpdateFournisseur(fournisseur);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public bool DeleteFournisseur(int id)
        {
            if (id <= 0)
                throw new ArgumentException("L'ID du fournisseur doit être supérieur à 0.");

            // Vérifier s'il y a des produits
            int nombreProduits = _fournisseurDAL.CountProduitsFromFournisseur(id);
            if (nombreProduits > 0)
            {
                throw new InvalidOperationException(
                    $"Impossible de supprimer ce fournisseur car {nombreProduits} produit(s) y sont associés.");
            }

            try
            {
                return _fournisseurDAL.DeleteFournisseur(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public List<Fournisseur> SearchFournisseurs(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAllFournisseurs();

            try
            {
                return _fournisseurDAL.SearchFournisseurs(searchTerm);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        private void ValidateFournisseur(Fournisseur fournisseur)
        {
            if (fournisseur == null)
                throw new ArgumentNullException(nameof(fournisseur));

            if (string.IsNullOrWhiteSpace(fournisseur.Nom))
                throw new ArgumentException("Le nom du fournisseur est obligatoire.");

            if (fournisseur.Nom.Length < 2)
                throw new ArgumentException("Le nom du fournisseur doit contenir au moins 2 caractères.");

            if (fournisseur.Nom.Length > 150)
                throw new ArgumentException("Le nom du fournisseur ne peut pas dépasser 150 caractères.");

            // Validation email si fourni
            if (!string.IsNullOrWhiteSpace(fournisseur.Email) && !IsValidEmail(fournisseur.Email))
                throw new ArgumentException("L'adresse email n'est pas valide.");

            // Validation téléphone si fourni
            if (!string.IsNullOrWhiteSpace(fournisseur.Telephone) && fournisseur.Telephone.Length > 20)
                throw new ArgumentException("Le numéro de téléphone ne peut pas dépasser 20 caractères.");
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }

    // =========================================================================
    // PRODUIT BLL
    // =========================================================================

    /// <summary>
    /// Business Logic Layer pour les Produits
    /// </summary>
    public class ProduitBLL
    {
        private readonly ProduitDAL _produitDAL;

        public ProduitBLL()
        {
            _produitDAL = new ProduitDAL();
        }

        public List<Produit> GetAllProduits()
        {
            try
            {
                return _produitDAL.GetAllProduits();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public Produit GetProduitById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("L'ID du produit doit être supérieur à 0.");

            try
            {
                return _produitDAL.GetProduitById(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public Produit GetProduitByReference(string reference)
        {
            if (string.IsNullOrWhiteSpace(reference))
                throw new ArgumentException("La référence ne peut pas être vide.");

            try
            {
                return _produitDAL.GetProduitByReference(reference);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public int AddProduit(Produit produit)
        {
            ValidateProduit(produit);

            try
            {
                return _produitDAL.AddProduit(produit);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public bool UpdateProduit(Produit produit)
        {
            ValidateProduit(produit);

            if (produit.IdProduit <= 0)
                throw new ArgumentException("L'ID du produit doit être supérieur à 0.");

            try
            {
                return _produitDAL.UpdateProduit(produit);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public bool DeleteProduit(int id)
        {
            if (id <= 0)
                throw new ArgumentException("L'ID du produit doit être supérieur à 0.");

            try
            {
                return _produitDAL.DeleteProduit(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public List<Produit> SearchProduits(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAllProduits();

            try
            {
                return _produitDAL.SearchProduits(searchTerm);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public List<Produit> GetProduitsEnAlerte()
        {
            try
            {
                return _produitDAL.GetProduitsEnAlerte();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public List<Produit> GetProduitsByCategorie(int categorieId)
        {
            if (categorieId <= 0)
                throw new ArgumentException("L'ID de la catégorie doit être supérieur à 0.");

            try
            {
                return _produitDAL.GetProduitsByCategorie(categorieId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public bool VerifierStockDisponible(int produitId, int quantiteDemandee, out int stockActuel)
        {
            if (produitId <= 0)
                throw new ArgumentException("L'ID du produit doit être supérieur à 0.");

            if (quantiteDemandee <= 0)
                throw new ArgumentException("La quantité demandée doit être supérieure à 0.");

            try
            {
                return _produitDAL.VerifierStockDisponible(produitId, quantiteDemandee, out stockActuel);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        private void ValidateProduit(Produit produit)
        {
            if (produit == null)
                throw new ArgumentNullException(nameof(produit));

            if (string.IsNullOrWhiteSpace(produit.Reference))
                throw new ArgumentException("La référence du produit est obligatoire.");

            if (produit.Reference.Length < 2 || produit.Reference.Length > 50)
                throw new ArgumentException("La référence doit contenir entre 2 et 50 caractères.");

            if (string.IsNullOrWhiteSpace(produit.Nom))
                throw new ArgumentException("Le nom du produit est obligatoire.");

            if (produit.Nom.Length < 2 || produit.Nom.Length > 150)
                throw new ArgumentException("Le nom doit contenir entre 2 et 150 caractères.");

            if (produit.PrixUnitaire < 0)
                throw new ArgumentException("Le prix unitaire ne peut pas être négatif.");

            if (produit.QuantiteStock < 0)
                throw new ArgumentException("La quantité en stock ne peut pas être négative.");

            if (produit.SeuilAlerte < 0)
                throw new ArgumentException("Le seuil d'alerte ne peut pas être négatif.");

            if (produit.IdCategorie <= 0)
                throw new ArgumentException("Une catégorie valide doit être sélectionnée.");

            if (produit.IdFournisseur <= 0)
                throw new ArgumentException("Un fournisseur valide doit être sélectionné.");
        }
    }

    // =========================================================================
    // MOUVEMENT BLL
    // =========================================================================

    /// <summary>
    /// Business Logic Layer pour les Mouvements de stock
    /// </summary>
    public class MouvementBLL
    {
        private readonly MouvementDAL _mouvementDAL;

        public MouvementBLL()
        {
            _mouvementDAL = new MouvementDAL();
        }

        public List<Mouvement> GetAllMouvements()
        {
            try
            {
                return _mouvementDAL.GetAllMouvements();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public List<Mouvement> GetMouvementsByProduit(int produitId)
        {
            if (produitId <= 0)
                throw new ArgumentException("L'ID du produit doit être supérieur à 0.");

            try
            {
                return _mouvementDAL.GetMouvementsByProduit(produitId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public List<Mouvement> GetMouvementsByPeriode(DateTime dateDebut, DateTime dateFin)
        {
            if (dateDebut > dateFin)
                throw new ArgumentException("La date de début doit être antérieure à la date de fin.");

            try
            {
                return _mouvementDAL.GetMouvementsByPeriode(dateDebut, dateFin);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public List<Mouvement> GetMouvementsByType(string typeMouvement)
        {
            if (string.IsNullOrWhiteSpace(typeMouvement))
                throw new ArgumentException("Le type de mouvement ne peut pas être vide.");

            try
            {
                return _mouvementDAL.GetMouvementsByType(typeMouvement);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public int AddEntreeStock(int produitId, int quantite, int utilisateurId, string commentaire, decimal? prixUnitaire)
        {
            ValidateMouvementParameters(produitId, quantite, utilisateurId);

            if (prixUnitaire.HasValue && prixUnitaire.Value < 0)
                throw new ArgumentException("Le prix unitaire ne peut pas être négatif.");

            try
            {
                return _mouvementDAL.AddEntreeStock(produitId, quantite, utilisateurId, commentaire, prixUnitaire);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public int AddSortieStock(int produitId, int quantite, int utilisateurId, string commentaire, decimal? prixUnitaire)
        {
            ValidateMouvementParameters(produitId, quantite, utilisateurId);

            try
            {
                return _mouvementDAL.AddSortieStock(produitId, quantite, utilisateurId, commentaire, prixUnitaire);
            }
            catch (InvalidOperationException ex)
            {
                // Propager l'exception de stock insuffisant
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public int AddAjustementStock(int produitId, int nouvelleQuantite, int utilisateurId, string commentaire)
        {
            if (produitId <= 0)
                throw new ArgumentException("L'ID du produit doit être supérieur à 0.");

            if (nouvelleQuantite < 0)
                throw new ArgumentException("La nouvelle quantité ne peut pas être négative.");

            if (utilisateurId <= 0)
                throw new ArgumentException("L'ID de l'utilisateur doit être supérieur à 0.");

            try
            {
                return _mouvementDAL.AddAjustementStock(produitId, nouvelleQuantite, utilisateurId, commentaire);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public Dictionary<string, int> GetStatistiquesMouvements(DateTime? dateDebut = null, DateTime? dateFin = null)
        {
            if (dateDebut.HasValue && dateFin.HasValue && dateDebut.Value > dateFin.Value)
                throw new ArgumentException("La date de début doit être antérieure à la date de fin.");

            try
            {
                return _mouvementDAL.GetStatistiquesMouvements(dateDebut, dateFin);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        private void ValidateMouvementParameters(int produitId, int quantite, int utilisateurId)
        {
            if (produitId <= 0)
                throw new ArgumentException("L'ID du produit doit être supérieur à 0.");

            if (quantite <= 0)
                throw new ArgumentException("La quantité doit être supérieure à 0.");

            if (utilisateurId <= 0)
                throw new ArgumentException("L'ID de l'utilisateur doit être supérieur à 0.");
        }
    }

    // =========================================================================
    // UTILISATEUR BLL
    // =========================================================================

    /// <summary>
    /// Business Logic Layer pour les Utilisateurs
    /// </summary>
    public class UtilisateurBLL
    {
        private readonly UtilisateurDAL _utilisateurDAL;

        public UtilisateurBLL()
        {
            _utilisateurDAL = new UtilisateurDAL();
        }

        public Utilisateur Authenticate(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Le nom d'utilisateur est obligatoire.");

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Le mot de passe est obligatoire.");

            try
            {
                return _utilisateurDAL.Authenticate(username, password);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public List<Utilisateur> GetAllUtilisateurs()
        {
            try
            {
                return _utilisateurDAL.GetAllUtilisateurs();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public Utilisateur GetUtilisateurById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("L'ID de l'utilisateur doit être supérieur à 0.");

            try
            {
                return _utilisateurDAL.GetUtilisateurById(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public int AddUtilisateur(Utilisateur utilisateur, string password)
        {
            ValidateUtilisateur(utilisateur);
            ValidatePassword(password);

            if (_utilisateurDAL.UsernameExists(utilisateur.Username))
            {
                throw new InvalidOperationException($"Le nom d'utilisateur '{utilisateur.Username}' existe déjà.");
            }

            try
            {
                return _utilisateurDAL.AddUtilisateur(utilisateur, password);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public bool UpdateUtilisateur(Utilisateur utilisateur)
        {
            ValidateUtilisateur(utilisateur);

            if (utilisateur.IdUtilisateur <= 0)
                throw new ArgumentException("L'ID de l'utilisateur doit être supérieur à 0.");

            if (_utilisateurDAL.UsernameExists(utilisateur.Username, utilisateur.IdUtilisateur))
            {
                throw new InvalidOperationException($"Le nom d'utilisateur '{utilisateur.Username}' est déjà utilisé.");
            }

            try
            {
                return _utilisateurDAL.UpdateUtilisateur(utilisateur);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public bool ChangePassword(int utilisateurId, string ancienPassword, string nouveauPassword)
        {
            if (utilisateurId <= 0)
                throw new ArgumentException("L'ID de l'utilisateur doit être supérieur à 0.");

            if (string.IsNullOrWhiteSpace(ancienPassword))
                throw new ArgumentException("L'ancien mot de passe est obligatoire.");

            ValidatePassword(nouveauPassword);

            if (ancienPassword == nouveauPassword)
                throw new ArgumentException("Le nouveau mot de passe doit être différent de l'ancien.");

            try
            {
                return _utilisateurDAL.ChangePassword(utilisateurId, ancienPassword, nouveauPassword);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public bool ResetPassword(int utilisateurId, string nouveauPassword)
        {
            if (utilisateurId <= 0)
                throw new ArgumentException("L'ID de l'utilisateur doit être supérieur à 0.");

            ValidatePassword(nouveauPassword);

            try
            {
                return _utilisateurDAL.ResetPassword(utilisateurId, nouveauPassword);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        public bool DeleteUtilisateur(int id)
        {
            if (id <= 0)
                throw new ArgumentException("L'ID de l'utilisateur doit être supérieur à 0.");

            try
            {
                return _utilisateurDAL.DeleteUtilisateur(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier: {ex.Message}", ex);
            }
        }

        private void ValidateUtilisateur(Utilisateur utilisateur)
        {
            if (utilisateur == null)
                throw new ArgumentNullException(nameof(utilisateur));

            if (string.IsNullOrWhiteSpace(utilisateur.Username))
                throw new ArgumentException("Le nom d'utilisateur est obligatoire.");

            if (utilisateur.Username.Length < 3 || utilisateur.Username.Length > 50)
                throw new ArgumentException("Le nom d'utilisateur doit contenir entre 3 et 50 caractères.");

            if (string.IsNullOrWhiteSpace(utilisateur.Nom))
                throw new ArgumentException("Le nom est obligatoire.");

            if (string.IsNullOrWhiteSpace(utilisateur.Prenom))
                throw new ArgumentException("Le prénom est obligatoire.");

            if (!string.IsNullOrWhiteSpace(utilisateur.Email) && !IsValidEmail(utilisateur.Email))
                throw new ArgumentException("L'adresse email n'est pas valide.");

            if (string.IsNullOrWhiteSpace(utilisateur.Role))
                throw new ArgumentException("Le rôle est obligatoire.");

            if (utilisateur.Role != "Admin" && utilisateur.Role != "Gestionnaire" && utilisateur.Role != "Utilisateur")
                throw new ArgumentException("Le rôle doit être Admin, Gestionnaire ou Utilisateur.");
        }

        private void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Le mot de passe est obligatoire.");

            if (password.Length < 6)
                throw new ArgumentException("Le mot de passe doit contenir au moins 6 caractères.");

            if (password.Length > 50)
                throw new ArgumentException("Le mot de passe ne peut pas dépasser 50 caractères.");
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
