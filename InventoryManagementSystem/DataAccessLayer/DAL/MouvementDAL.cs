using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DataAccessLayer.Entities;

namespace DataAccessLayer.DAL
{
    /// <summary>
    /// Data Access Layer pour les Mouvements de stock
    /// Utilise la vue VW_HistoriqueMouvements et le trigger automatique de mise à jour du stock
    /// Architecture 3-tiers - Couche Data Access Layer avec ADO.Net
    /// </summary>
    public class MouvementDAL
    {
        private readonly string _connectionString;

        public MouvementDAL()
        {
            _connectionString = DatabaseConfig.ConnectionString;
        }

        /// <summary>
        /// Récupère tous les mouvements avec informations complètes (vue)
        /// </summary>
        public List<Mouvement> GetAllMouvements()
        {
            List<Mouvement> mouvements = new List<Mouvement>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT id_mouvement, type_mouvement, quantite, date_mouvement, 
                                       commentaire, prix_unitaire, produit_reference, produit_nom, 
                                       categorie, utilisateur, utilisateur_complet
                                FROM VW_HistoriqueMouvements 
                                ORDER BY date_mouvement DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                mouvements.Add(MapReaderToMouvementComplet(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la récupération des mouvements: {ex.Message}", ex);
                    }
                }
            }

            return mouvements;
        }

        /// <summary>
        /// Récupère les mouvements d'un produit spécifique
        /// </summary>
        public List<Mouvement> GetMouvementsByProduit(int produitId)
        {
            List<Mouvement> mouvements = new List<Mouvement>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT m.id_mouvement, m.type_mouvement, m.quantite, m.date_mouvement, 
                                       m.commentaire, m.prix_unitaire, m.id_produit, m.id_utilisateur
                                FROM Mouvements m
                                WHERE m.id_produit = @ProduitId
                                ORDER BY m.date_mouvement DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProduitId", produitId);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                mouvements.Add(MapReaderToMouvementSimple(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la récupération des mouvements: {ex.Message}", ex);
                    }
                }
            }

            return mouvements;
        }

        /// <summary>
        /// Récupère les mouvements dans une période donnée
        /// </summary>
        public List<Mouvement> GetMouvementsByPeriode(DateTime dateDebut, DateTime dateFin)
        {
            List<Mouvement> mouvements = new List<Mouvement>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT id_mouvement, type_mouvement, quantite, date_mouvement, 
                                       commentaire, prix_unitaire, produit_reference, produit_nom, 
                                       categorie, utilisateur, utilisateur_complet
                                FROM VW_HistoriqueMouvements 
                                WHERE date_mouvement BETWEEN @DateDebut AND @DateFin
                                ORDER BY date_mouvement DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DateDebut", dateDebut.Date);
                    cmd.Parameters.AddWithValue("@DateFin", dateFin.Date.AddDays(1).AddSeconds(-1));

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                mouvements.Add(MapReaderToMouvementComplet(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la récupération des mouvements: {ex.Message}", ex);
                    }
                }
            }

            return mouvements;
        }

        /// <summary>
        /// Récupère les mouvements par type
        /// </summary>
        public List<Mouvement> GetMouvementsByType(string typeMouvement)
        {
            List<Mouvement> mouvements = new List<Mouvement>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT id_mouvement, type_mouvement, quantite, date_mouvement, 
                                       commentaire, prix_unitaire, produit_reference, produit_nom, 
                                       categorie, utilisateur, utilisateur_complet
                                FROM VW_HistoriqueMouvements 
                                WHERE type_mouvement = @Type
                                ORDER BY date_mouvement DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Type", typeMouvement);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                mouvements.Add(MapReaderToMouvementComplet(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la récupération des mouvements: {ex.Message}", ex);
                    }
                }
            }

            return mouvements;
        }

        /// <summary>
        /// Ajoute un mouvement de stock (Entrée)
        /// Le trigger TRG_Mouvements_UpdateStock met à jour automatiquement le stock
        /// </summary>
        public int AddEntreeStock(int produitId, int quantite, int utilisateurId, string commentaire, decimal? prixUnitaire)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Mouvements 
                                (type_mouvement, quantite, date_mouvement, id_produit, id_utilisateur, commentaire, prix_unitaire) 
                                VALUES 
                                ('Entrée', @Quantite, @DateMouvement, @IdProduit, @IdUtilisateur, @Commentaire, @PrixUnitaire);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Quantite", quantite);
                    cmd.Parameters.AddWithValue("@DateMouvement", DateTime.Now);
                    cmd.Parameters.AddWithValue("@IdProduit", produitId);
                    cmd.Parameters.AddWithValue("@IdUtilisateur", utilisateurId);
                    cmd.Parameters.AddWithValue("@Commentaire", (object)commentaire ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PrixUnitaire", (object)prixUnitaire ?? DBNull.Value);

                    try
                    {
                        conn.Open();
                        int newId = (int)cmd.ExecuteScalar();
                        return newId;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de l'ajout de l'entrée de stock: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Ajoute un mouvement de stock (Sortie)
        /// Vérifie d'abord la disponibilité du stock
        /// Le trigger TRG_Mouvements_UpdateStock met à jour automatiquement le stock
        /// </summary>
        public int AddSortieStock(int produitId, int quantite, int utilisateurId, string commentaire, decimal? prixUnitaire)
        {
            // Vérifier d'abord le stock disponible
            ProduitDAL produitDAL = new ProduitDAL();
            if (!produitDAL.VerifierStockDisponible(produitId, quantite, out int stockActuel))
            {
                throw new InvalidOperationException($"Stock insuffisant. Stock actuel: {stockActuel}, Demandé: {quantite}");
            }

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Mouvements 
                                (type_mouvement, quantite, date_mouvement, id_produit, id_utilisateur, commentaire, prix_unitaire) 
                                VALUES 
                                ('Sortie', @Quantite, @DateMouvement, @IdProduit, @IdUtilisateur, @Commentaire, @PrixUnitaire);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Quantite", quantite);
                    cmd.Parameters.AddWithValue("@DateMouvement", DateTime.Now);
                    cmd.Parameters.AddWithValue("@IdProduit", produitId);
                    cmd.Parameters.AddWithValue("@IdUtilisateur", utilisateurId);
                    cmd.Parameters.AddWithValue("@Commentaire", (object)commentaire ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PrixUnitaire", (object)prixUnitaire ?? DBNull.Value);

                    try
                    {
                        conn.Open();
                        int newId = (int)cmd.ExecuteScalar();
                        return newId;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de l'ajout de la sortie de stock: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Ajoute un ajustement de stock
        /// </summary>
        public int AddAjustementStock(int produitId, int nouvelleQuantite, int utilisateurId, string commentaire)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Mouvements 
                                (type_mouvement, quantite, date_mouvement, id_produit, id_utilisateur, commentaire) 
                                VALUES 
                                ('Ajustement', @Quantite, @DateMouvement, @IdProduit, @IdUtilisateur, @Commentaire);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Quantite", nouvelleQuantite);
                    cmd.Parameters.AddWithValue("@DateMouvement", DateTime.Now);
                    cmd.Parameters.AddWithValue("@IdProduit", produitId);
                    cmd.Parameters.AddWithValue("@IdUtilisateur", utilisateurId);
                    cmd.Parameters.AddWithValue("@Commentaire", (object)commentaire ?? DBNull.Value);

                    try
                    {
                        conn.Open();
                        int newId = (int)cmd.ExecuteScalar();
                        return newId;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de l'ajout de l'ajustement de stock: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Obtient des statistiques sur les mouvements
        /// </summary>
        public Dictionary<string, int> GetStatistiquesMouvements(DateTime? dateDebut = null, DateTime? dateFin = null)
        {
            Dictionary<string, int> stats = new Dictionary<string, int>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT type_mouvement, COUNT(*) as nombre
                                FROM Mouvements 
                                WHERE (@DateDebut IS NULL OR date_mouvement >= @DateDebut)
                                  AND (@DateFin IS NULL OR date_mouvement <= @DateFin)
                                GROUP BY type_mouvement";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DateDebut", (object)dateDebut ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DateFin", (object)dateFin ?? DBNull.Value);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string type = reader.GetString(0);
                                int nombre = reader.GetInt32(1);
                                stats[type] = nombre;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la récupération des statistiques: {ex.Message}", ex);
                    }
                }
            }

            return stats;
        }

        /// <summary>
        /// Mapper pour mouvement complet (depuis vue)
        /// </summary>
        private Mouvement MapReaderToMouvementComplet(SqlDataReader reader)
        {
            return new Mouvement
            {
                IdMouvement = reader.GetInt32(reader.GetOrdinal("id_mouvement")),
                TypeMouvement = reader.GetString(reader.GetOrdinal("type_mouvement")),
                Quantite = reader.GetInt32(reader.GetOrdinal("quantite")),
                DateMouvement = reader.GetDateTime(reader.GetOrdinal("date_mouvement")),
                Commentaire = reader.IsDBNull(reader.GetOrdinal("commentaire"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("commentaire")),
                PrixUnitaire = reader.IsDBNull(reader.GetOrdinal("prix_unitaire"))
                    ? (decimal?)null
                    : reader.GetDecimal(reader.GetOrdinal("prix_unitaire")),
                ProduitReference = reader.GetString(reader.GetOrdinal("produit_reference")),
                ProduitNom = reader.GetString(reader.GetOrdinal("produit_nom")),
                Categorie = reader.GetString(reader.GetOrdinal("categorie")),
                Username = reader.GetString(reader.GetOrdinal("utilisateur")),
                UtilisateurComplet = reader.GetString(reader.GetOrdinal("utilisateur_complet"))
            };
        }

        /// <summary>
        /// Mapper pour mouvement simple (depuis table)
        /// </summary>
        private Mouvement MapReaderToMouvementSimple(SqlDataReader reader)
        {
            return new Mouvement
            {
                IdMouvement = reader.GetInt32(reader.GetOrdinal("id_mouvement")),
                TypeMouvement = reader.GetString(reader.GetOrdinal("type_mouvement")),
                Quantite = reader.GetInt32(reader.GetOrdinal("quantite")),
                DateMouvement = reader.GetDateTime(reader.GetOrdinal("date_mouvement")),
                IdProduit = reader.GetInt32(reader.GetOrdinal("id_produit")),
                IdUtilisateur = reader.GetInt32(reader.GetOrdinal("id_utilisateur")),
                Commentaire = reader.IsDBNull(reader.GetOrdinal("commentaire"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("commentaire")),
                PrixUnitaire = reader.IsDBNull(reader.GetOrdinal("prix_unitaire"))
                    ? (decimal?)null
                    : reader.GetDecimal(reader.GetOrdinal("prix_unitaire"))
            };
        }
    }
}
