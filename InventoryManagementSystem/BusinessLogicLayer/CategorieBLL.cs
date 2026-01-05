using System;
using System.Collections.Generic;
using DataAccessLayer.DAL;
using DataAccessLayer.Entities;

namespace BusinessLogicLayer
{
    /// <summary>
    /// Business Logic Layer pour les Catégories
    /// Contient les règles métier et la validation
    /// Architecture 3-tiers - Couche Logique Métier
    /// </summary>
    public class CategorieBLL
    {
        private readonly CategorieDAL _categorieDAL;

        public CategorieBLL()
        {
            _categorieDAL = new CategorieDAL();
        }

        /// <summary>
        /// Récupère toutes les catégories
        /// </summary>
        public List<Categorie> GetAllCategories()
        {
            try
            {
                return _categorieDAL.GetAllCategories();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier lors de la récupération des catégories: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Récupère une catégorie par son ID
        /// </summary>
        public Categorie GetCategorieById(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("L'ID de la catégorie doit être supérieur à 0.");
            }

            try
            {
                return _categorieDAL.GetCategorieById(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier lors de la récupération de la catégorie: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Ajoute une nouvelle catégorie avec validation
        /// </summary>
        public int AddCategorie(Categorie categorie)
        {
            // Validation métier
            ValidateCategorie(categorie);

            // Vérifier si le nom existe déjà
            if (_categorieDAL.CategorieExistsByName(categorie.Nom))
            {
                throw new InvalidOperationException($"Une catégorie nommée '{categorie.Nom}' existe déjà.");
            }

            try
            {
                return _categorieDAL.AddCategorie(categorie);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier lors de l'ajout de la catégorie: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Met à jour une catégorie avec validation
        /// </summary>
        public bool UpdateCategorie(Categorie categorie)
        {
            // Validation métier
            ValidateCategorie(categorie);

            if (categorie.IdCategorie <= 0)
            {
                throw new ArgumentException("L'ID de la catégorie doit être supérieur à 0.");
            }

            // Vérifier si le nom existe déjà (sauf pour la catégorie actuelle)
            if (_categorieDAL.CategorieExistsByName(categorie.Nom, categorie.IdCategorie))
            {
                throw new InvalidOperationException($"Une autre catégorie nommée '{categorie.Nom}' existe déjà.");
            }

            try
            {
                return _categorieDAL.UpdateCategorie(categorie);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier lors de la mise à jour de la catégorie: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Supprime une catégorie après vérification
        /// </summary>
        public bool DeleteCategorie(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("L'ID de la catégorie doit être supérieur à 0.");
            }

            // Vérifier s'il y a des produits dans cette catégorie
            int nombreProduits = _categorieDAL.CountProduitsInCategorie(id);
            if (nombreProduits > 0)
            {
                throw new InvalidOperationException(
                    $"Impossible de supprimer cette catégorie car elle contient {nombreProduits} produit(s). " +
                    "Veuillez d'abord déplacer ou supprimer les produits associés.");
            }

            try
            {
                return _categorieDAL.DeleteCategorie(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier lors de la suppression de la catégorie: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Recherche des catégories
        /// </summary>
        public List<Categorie> SearchCategories(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetAllCategories();
            }

            try
            {
                return _categorieDAL.SearchCategories(searchTerm);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier lors de la recherche des catégories: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Compte le nombre de produits dans une catégorie
        /// </summary>
        public int CountProduitsInCategorie(int categorieId)
        {
            if (categorieId <= 0)
            {
                throw new ArgumentException("L'ID de la catégorie doit être supérieur à 0.");
            }

            try
            {
                return _categorieDAL.CountProduitsInCategorie(categorieId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur métier lors du comptage des produits: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Validation métier d'une catégorie
        /// </summary>
        private void ValidateCategorie(Categorie categorie)
        {
            if (categorie == null)
            {
                throw new ArgumentNullException(nameof(categorie), "La catégorie ne peut pas être nulle.");
            }

            if (string.IsNullOrWhiteSpace(categorie.Nom))
            {
                throw new ArgumentException("Le nom de la catégorie est obligatoire.");
            }

            if (categorie.Nom.Length < 2)
            {
                throw new ArgumentException("Le nom de la catégorie doit contenir au moins 2 caractères.");
            }

            if (categorie.Nom.Length > 100)
            {
                throw new ArgumentException("Le nom de la catégorie ne peut pas dépasser 100 caractères.");
            }

            if (categorie.Description != null && categorie.Description.Length > 500)
            {
                throw new ArgumentException("La description ne peut pas dépasser 500 caractères.");
            }
        }
    }
}
