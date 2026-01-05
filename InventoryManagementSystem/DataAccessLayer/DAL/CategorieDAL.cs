using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DataAccessLayer.Entities;

namespace DataAccessLayer.DAL
{
    /// <summary>
    /// Data Access Layer pour les Catégories
    /// Utilise ADO.Net avec SqlConnection, SqlCommand, SqlDataAdapter
    /// Architecture 3-tiers - Couche Data Access Layer
    /// </summary>
    public class CategorieDAL
    {
        private readonly string _connectionString;

        public CategorieDAL()
        {
            _connectionString = DatabaseConfig.ConnectionString;
        }

        /// <summary>
        /// Récupère toutes les catégories actives
        /// </summary>
        public List<Categorie> GetAllCategories()
        {
            List<Categorie> categories = new List<Categorie>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT id_categorie, nom, description, actif, date_creation 
                                FROM Categories
                                ORDER BY nom";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                categories.Add(MapReaderToCategorie(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la récupération des catégories: {ex.Message}", ex);
                    }
                }
            }

            return categories;
        }

        /// <summary>
        /// Récupère une catégorie par son ID
        /// </summary>
        public Categorie GetCategorieById(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT id_categorie, nom, description, actif, date_creation 
                                FROM Categories 
                                WHERE id_categorie = @Id";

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
                                return MapReaderToCategorie(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la récupération de la catégorie: {ex.Message}", ex);
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Ajoute une nouvelle catégorie
        /// </summary>
        public int AddCategorie(Categorie categorie)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Categories (nom, description, actif, date_creation) 
                                VALUES (@Nom, @Description, @Actif, @DateCreation);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nom", categorie.Nom);
                    cmd.Parameters.AddWithValue("@Description", (object)categorie.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Actif", categorie.Actif);
                    cmd.Parameters.AddWithValue("@DateCreation", DateTime.Now);

                    try
                    {
                        conn.Open();
                        int newId = (int)cmd.ExecuteScalar();
                        return newId;
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2627) // Violation de contrainte UNIQUE
                        {
                            throw new Exception("Une catégorie avec ce nom existe déjà.", ex);
                        }
                        throw new Exception($"Erreur lors de l'ajout de la catégorie: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Met à jour une catégorie existante
        /// </summary>
        public bool UpdateCategorie(Categorie categorie)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE Categories 
                                SET nom = @Nom, 
                                    description = @Description, 
                                    actif = @Actif 
                                WHERE id_categorie = @Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", categorie.IdCategorie);
                    cmd.Parameters.AddWithValue("@Nom", categorie.Nom);
                    cmd.Parameters.AddWithValue("@Description", (object)categorie.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Actif", categorie.Actif);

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
                            throw new Exception("Une catégorie avec ce nom existe déjà.", ex);
                        }
                        throw new Exception($"Erreur lors de la mise à jour de la catégorie: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Supprime une catégorie (suppression logique)
        /// </summary>
        public bool DeleteCategorie(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "UPDATE Categories SET actif = 0 WHERE id_categorie = @Id";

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
                        throw new Exception($"Erreur lors de la suppression de la catégorie: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Recherche des catégories par nom
        /// </summary>
        public List<Categorie> SearchCategories(string searchTerm)
        {
            List<Categorie> categories = new List<Categorie>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT id_categorie, nom, description, actif, date_creation 
                                FROM Categories 
                                WHERE actif = 1 AND (nom LIKE @Search OR description LIKE @Search)
                                ORDER BY nom";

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
                                categories.Add(MapReaderToCategorie(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la recherche des catégories: {ex.Message}", ex);
                    }
                }
            }

            return categories;
        }

        /// <summary>
        /// Vérifie si une catégorie existe par son nom
        /// </summary>
        public bool CategorieExistsByName(string nom, int? excludeId = null)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT COUNT(*) FROM Categories WHERE nom = @Nom";

                if (excludeId.HasValue)
                {
                    query += " AND id_categorie != @ExcludeId";
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nom", nom);

                    if (excludeId.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@ExcludeId", excludeId.Value);
                    }

                    try
                    {
                        conn.Open();
                        int count = (int)cmd.ExecuteScalar();
                        return count > 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la vérification de la catégorie: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Compte le nombre de produits dans une catégorie
        /// </summary>
        public int CountProduitsInCategorie(int categorieId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT COUNT(*) FROM Produits WHERE id_categorie = @CategorieId AND actif = 1";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CategorieId", categorieId);

                    try
                    {
                        conn.Open();
                        return (int)cmd.ExecuteScalar();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors du comptage des produits: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Méthode helper pour mapper un SqlDataReader vers un objet Categorie
        /// </summary>
        private Categorie MapReaderToCategorie(SqlDataReader reader)
        {
            return new Categorie
            {
                IdCategorie = reader.GetInt32(reader.GetOrdinal("id_categorie")),
                Nom = reader.GetString(reader.GetOrdinal("nom")),
                Description = reader.IsDBNull(reader.GetOrdinal("description"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("description")),
                Actif = reader.GetBoolean(reader.GetOrdinal("actif")),
                DateCreation = reader.GetDateTime(reader.GetOrdinal("date_creation"))
            };
        }
    }
}
