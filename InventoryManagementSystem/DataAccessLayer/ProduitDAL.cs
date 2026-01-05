using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DataAccessLayer.Entities;

namespace DataAccessLayer.DAL
{
    /// <summary>
    /// Data Access Layer pour les Produits
    /// Utilise la vue VW_ProduitsComplets pour récupérer les informations enrichies
    /// Architecture 3-tiers - Couche Data Access Layer avec ADO.Net
    /// </summary>
    public class ProduitDAL
    {
        private readonly string _connectionString;

        public ProduitDAL()
        {
            _connectionString = DatabaseConfig.ConnectionString;
        }

        /// <summary>
        /// Récupère tous les produits actifs avec informations complètes (vue)
        /// </summary>
        public List<Produit> GetAllProduits()
        {
            List<Produit> produits = new List<Produit>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT id_produit, reference, nom_produit, description, prix_unitaire, 
                                       quantite_stock, seuil_alerte, unite_mesure, categorie, fournisseur, 
                                       fournisseur_tel, actif, date_creation, statut_stock
                                FROM VW_ProduitsComplets 
                                WHERE actif = 1
                                ORDER BY nom_produit";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                produits.Add(MapReaderToProduitComplet(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la récupération des produits: {ex.Message}", ex);
                    }
                }
            }

            return produits;
        }

        /// <summary>
        /// Récupère un produit par son ID avec informations complètes
        /// </summary>
        public Produit GetProduitById(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT id_produit, reference, nom_produit, description, prix_unitaire, 
                                       quantite_stock, seuil_alerte, unite_mesure, categorie, fournisseur, 
                                       fournisseur_tel, actif, date_creation, statut_stock
                                FROM VW_ProduitsComplets 
                                WHERE id_produit = @Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return MapReaderToProduitComplet(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la récupération du produit: {ex.Message}", ex);
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Récupère un produit par référence
        /// </summary>
        public Produit GetProduitByReference(string reference)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT id_produit, reference, nom_produit, description, prix_unitaire, 
                                       quantite_stock, seuil_alerte, unite_mesure, categorie, fournisseur, 
                                       fournisseur_tel, actif, date_creation, statut_stock
                                FROM VW_ProduitsComplets 
                                WHERE reference = @Reference";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Reference", reference);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return MapReaderToProduitComplet(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la récupération du produit: {ex.Message}", ex);
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Ajoute un nouveau produit
        /// </summary>
        public int AddProduit(Produit produit)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Produits 
                                (reference, nom, description, prix_unitaire, quantite_stock, seuil_alerte, 
                                 unite_mesure, id_categorie, id_fournisseur, actif, date_creation) 
                                VALUES 
                                (@Reference, @Nom, @Description, @PrixUnitaire, @QuantiteStock, @SeuilAlerte, 
                                 @UniteMesure, @IdCategorie, @IdFournisseur, @Actif, @DateCreation);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Reference", produit.Reference);
                    cmd.Parameters.AddWithValue("@Nom", produit.Nom);
                    cmd.Parameters.AddWithValue("@Description", (object)produit.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PrixUnitaire", produit.PrixUnitaire);
                    cmd.Parameters.AddWithValue("@QuantiteStock", produit.QuantiteStock);
                    cmd.Parameters.AddWithValue("@SeuilAlerte", produit.SeuilAlerte);
                    cmd.Parameters.AddWithValue("@UniteMesure", produit.UniteMesure ?? "Unité");
                    cmd.Parameters.AddWithValue("@IdCategorie", produit.IdCategorie);
                    cmd.Parameters.AddWithValue("@IdFournisseur", produit.IdFournisseur);
                    cmd.Parameters.AddWithValue("@Actif", produit.Actif);
                    cmd.Parameters.AddWithValue("@DateCreation", DateTime.Now);

                    try
                    {
                        conn.Open();
                        int newId = (int)cmd.ExecuteScalar();
                        return newId;
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2627)
                        {
                            throw new Exception("Un produit avec cette référence existe déjà.", ex);
                        }
                        throw new Exception($"Erreur lors de l'ajout du produit: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Met à jour un produit existant
        /// </summary>
        public bool UpdateProduit(Produit produit)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE Produits 
                                SET reference = @Reference, 
                                    nom = @Nom, 
                                    description = @Description, 
                                    prix_unitaire = @PrixUnitaire, 
                                    seuil_alerte = @SeuilAlerte, 
                                    unite_mesure = @UniteMesure, 
                                    id_categorie = @IdCategorie, 
                                    id_fournisseur = @IdFournisseur, 
                                    actif = @Actif,
                                    date_modification = @DateModification
                                WHERE id_produit = @Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", produit.IdProduit);
                    cmd.Parameters.AddWithValue("@Reference", produit.Reference);
                    cmd.Parameters.AddWithValue("@Nom", produit.Nom);
                    cmd.Parameters.AddWithValue("@Description", (object)produit.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PrixUnitaire", produit.PrixUnitaire);
                    cmd.Parameters.AddWithValue("@SeuilAlerte", produit.SeuilAlerte);
                    cmd.Parameters.AddWithValue("@UniteMesure", produit.UniteMesure ?? "Unité");
                    cmd.Parameters.AddWithValue("@IdCategorie", produit.IdCategorie);
                    cmd.Parameters.AddWithValue("@IdFournisseur", produit.IdFournisseur);
                    cmd.Parameters.AddWithValue("@Actif", produit.Actif);
                    cmd.Parameters.AddWithValue("@DateModification", DateTime.Now);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2627)
                        {
                            throw new Exception("Un produit avec cette référence existe déjà.", ex);
                        }
                        throw new Exception($"Erreur lors de la mise à jour du produit: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Supprime un produit (suppression logique)
        /// </summary>
        public bool DeleteProduit(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "UPDATE Produits SET actif = 0 WHERE id_produit = @Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la suppression du produit: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Recherche des produits par terme
        /// </summary>
        public List<Produit> SearchProduits(string searchTerm)
        {
            List<Produit> produits = new List<Produit>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT id_produit, reference, nom_produit, description, prix_unitaire, 
                                       quantite_stock, seuil_alerte, unite_mesure, categorie, fournisseur, 
                                       fournisseur_tel, actif, date_creation, statut_stock
                                FROM VW_ProduitsComplets 
                                WHERE actif = 1 AND 
                                      (reference LIKE @Search OR nom_produit LIKE @Search OR 
                                       description LIKE @Search OR categorie LIKE @Search)
                                ORDER BY nom_produit";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Search", $"%{searchTerm}%");

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                produits.Add(MapReaderToProduitComplet(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la recherche des produits: {ex.Message}", ex);
                    }
                }
            }

            return produits;
        }

        /// <summary>
        /// Récupère les produits en alerte (stock <= seuil)
        /// </summary>
        public List<Produit> GetProduitsEnAlerte()
        {
            List<Produit> produits = new List<Produit>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT id_produit, reference, nom_produit, description, prix_unitaire, 
                                       quantite_stock, seuil_alerte, unite_mesure, categorie, fournisseur, 
                                       fournisseur_tel, actif, date_creation, statut_stock
                                FROM VW_ProduitsComplets 
                                WHERE actif = 1 AND quantite_stock <= seuil_alerte
                                ORDER BY quantite_stock ASC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                produits.Add(MapReaderToProduitComplet(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la récupération des produits en alerte: {ex.Message}", ex);
                    }
                }
            }

            return produits;
        }

        /// <summary>
        /// Récupère les produits par catégorie
        /// </summary>
        public List<Produit> GetProduitsByCategorie(int categorieId)
        {
            List<Produit> produits = new List<Produit>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT p.id_produit, p.reference, p.nom, p.description, p.prix_unitaire, 
                                       p.quantite_stock, p.seuil_alerte, p.unite_mesure, 
                                       p.id_categorie, p.id_fournisseur, p.actif, p.date_creation
                                FROM Produits p
                                WHERE p.id_categorie = @CategorieId AND p.actif = 1
                                ORDER BY p.nom";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CategorieId", categorieId);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                produits.Add(MapReaderToProduitSimple(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la récupération des produits: {ex.Message}", ex);
                    }
                }
            }

            return produits;
        }

        /// <summary>
        /// Vérifie le stock disponible pour une sortie
        /// </summary>
        public bool VerifierStockDisponible(int produitId, int quantiteDemandee, out int stockActuel)
        {
            stockActuel = 0;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT quantite_stock FROM Produits WHERE id_produit = @Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", produitId);

                    try
                    {
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            stockActuel = (int)result;
                            return stockActuel >= quantiteDemandee;
                        }
                        return false;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la vérification du stock: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Mapper pour produit complet (depuis vue)
        /// </summary>
        private Produit MapReaderToProduitComplet(SqlDataReader reader)
        {
            return new Produit
            {
                IdProduit = reader.GetInt32(reader.GetOrdinal("id_produit")),
                Reference = reader.GetString(reader.GetOrdinal("reference")),
                Nom = reader.GetString(reader.GetOrdinal("nom_produit")),
                Description = reader.IsDBNull(reader.GetOrdinal("description"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("description")),
                PrixUnitaire = reader.GetDecimal(reader.GetOrdinal("prix_unitaire")),
                QuantiteStock = reader.GetInt32(reader.GetOrdinal("quantite_stock")),
                SeuilAlerte = reader.GetInt32(reader.GetOrdinal("seuil_alerte")),
                UniteMesure = reader.GetString(reader.GetOrdinal("unite_mesure")),
                NomCategorie = reader.GetString(reader.GetOrdinal("categorie")),
                NomFournisseur = reader.GetString(reader.GetOrdinal("fournisseur")),
                Actif = reader.GetBoolean(reader.GetOrdinal("actif")),
                DateCreation = reader.GetDateTime(reader.GetOrdinal("date_creation")),
                StatutStock = reader.GetString(reader.GetOrdinal("statut_stock"))
            };
        }

        /// <summary>
        /// Mapper pour produit simple (depuis table)
        /// </summary>
        private Produit MapReaderToProduitSimple(SqlDataReader reader)
        {
            return new Produit
            {
                IdProduit = reader.GetInt32(reader.GetOrdinal("id_produit")),
                Reference = reader.GetString(reader.GetOrdinal("reference")),
                Nom = reader.GetString(reader.GetOrdinal("nom")),
                Description = reader.IsDBNull(reader.GetOrdinal("description"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("description")),
                PrixUnitaire = reader.GetDecimal(reader.GetOrdinal("prix_unitaire")),
                QuantiteStock = reader.GetInt32(reader.GetOrdinal("quantite_stock")),
                SeuilAlerte = reader.GetInt32(reader.GetOrdinal("seuil_alerte")),
                UniteMesure = reader.GetString(reader.GetOrdinal("unite_mesure")),
                IdCategorie = reader.GetInt32(reader.GetOrdinal("id_categorie")),
                IdFournisseur = reader.GetInt32(reader.GetOrdinal("id_fournisseur")),
                Actif = reader.GetBoolean(reader.GetOrdinal("actif")),
                DateCreation = reader.GetDateTime(reader.GetOrdinal("date_creation"))
            };
        }
    }
}
