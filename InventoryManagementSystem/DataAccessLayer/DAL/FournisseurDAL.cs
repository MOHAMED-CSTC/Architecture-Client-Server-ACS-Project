using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DataAccessLayer.Entities;

namespace DataAccessLayer.DAL
{
    /// <summary>
    /// Data Access Layer pour les Fournisseurs
    /// Architecture 3-tiers - Couche Data Access Layer avec ADO.Net
    /// </summary>
    public class FournisseurDAL
    {
        private readonly string _connectionString;

        public FournisseurDAL()
        {
            _connectionString = DatabaseConfig.ConnectionString;
        }

        /// <summary>
        /// Récupère tous les fournisseurs actifs
        /// </summary>
        public List<Fournisseur> GetAllFournisseurs()
        {
            List<Fournisseur> fournisseurs = new List<Fournisseur>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT id_fournisseur, nom, contact_nom, telephone, email, 
                                       adresse, ville, code_postal, pays, actif, date_creation 
                                FROM Fournisseurs 
                                WHERE actif = 1 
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
                                fournisseurs.Add(MapReaderToFournisseur(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la récupération des fournisseurs: {ex.Message}", ex);
                    }
                }
            }

            return fournisseurs;
        }

        /// <summary>
        /// Récupère un fournisseur par son ID
        /// </summary>
        public Fournisseur GetFournisseurById(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT id_fournisseur, nom, contact_nom, telephone, email, 
                                       adresse, ville, code_postal, pays, actif, date_creation 
                                FROM Fournisseurs 
                                WHERE id_fournisseur = @Id";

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
                                return MapReaderToFournisseur(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la récupération du fournisseur: {ex.Message}", ex);
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Ajoute un nouveau fournisseur
        /// </summary>
        public int AddFournisseur(Fournisseur fournisseur)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Fournisseurs 
                                (nom, contact_nom, telephone, email, adresse, ville, code_postal, pays, actif, date_creation) 
                                VALUES 
                                (@Nom, @ContactNom, @Telephone, @Email, @Adresse, @Ville, @CodePostal, @Pays, @Actif, @DateCreation);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nom", fournisseur.Nom);
                    cmd.Parameters.AddWithValue("@ContactNom", (object)fournisseur.ContactNom ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Telephone", (object)fournisseur.Telephone ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", (object)fournisseur.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Adresse", (object)fournisseur.Adresse ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Ville", (object)fournisseur.Ville ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CodePostal", (object)fournisseur.CodePostal ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Pays", fournisseur.Pays ?? "Maroc");
                    cmd.Parameters.AddWithValue("@Actif", fournisseur.Actif);
                    cmd.Parameters.AddWithValue("@DateCreation", DateTime.Now);

                    try
                    {
                        conn.Open();
                        int newId = (int)cmd.ExecuteScalar();
                        return newId;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de l'ajout du fournisseur: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Met à jour un fournisseur existant
        /// </summary>
        public bool UpdateFournisseur(Fournisseur fournisseur)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE Fournisseurs 
                                SET nom = @Nom, 
                                    contact_nom = @ContactNom, 
                                    telephone = @Telephone, 
                                    email = @Email, 
                                    adresse = @Adresse, 
                                    ville = @Ville, 
                                    code_postal = @CodePostal, 
                                    pays = @Pays, 
                                    actif = @Actif 
                                WHERE id_fournisseur = @Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", fournisseur.IdFournisseur);
                    cmd.Parameters.AddWithValue("@Nom", fournisseur.Nom);
                    cmd.Parameters.AddWithValue("@ContactNom", (object)fournisseur.ContactNom ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Telephone", (object)fournisseur.Telephone ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", (object)fournisseur.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Adresse", (object)fournisseur.Adresse ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Ville", (object)fournisseur.Ville ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CodePostal", (object)fournisseur.CodePostal ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Pays", fournisseur.Pays ?? "Maroc");
                    cmd.Parameters.AddWithValue("@Actif", fournisseur.Actif);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la mise à jour du fournisseur: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Supprime un fournisseur (suppression logique)
        /// </summary>
        public bool DeleteFournisseur(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "UPDATE Fournisseurs SET actif = 0 WHERE id_fournisseur = @Id";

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
                        throw new Exception($"Erreur lors de la suppression du fournisseur: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Recherche des fournisseurs par terme
        /// </summary>
        public List<Fournisseur> SearchFournisseurs(string searchTerm)
        {
            List<Fournisseur> fournisseurs = new List<Fournisseur>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT id_fournisseur, nom, contact_nom, telephone, email, 
                                       adresse, ville, code_postal, pays, actif, date_creation 
                                FROM Fournisseurs 
                                WHERE actif = 1 AND 
                                      (nom LIKE @Search OR contact_nom LIKE @Search OR 
                                       ville LIKE @Search OR telephone LIKE @Search)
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
                                fournisseurs.Add(MapReaderToFournisseur(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la recherche des fournisseurs: {ex.Message}", ex);
                    }
                }
            }

            return fournisseurs;
        }

        /// <summary>
        /// Compte le nombre de produits fournis par un fournisseur
        /// </summary>
        public int CountProduitsFromFournisseur(int fournisseurId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT COUNT(*) FROM Produits WHERE id_fournisseur = @FournisseurId AND actif = 1";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FournisseurId", fournisseurId);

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
        /// Méthode helper pour mapper un SqlDataReader vers un objet Fournisseur
        /// </summary>
        private Fournisseur MapReaderToFournisseur(SqlDataReader reader)
        {
            return new Fournisseur
            {
                IdFournisseur = reader.GetInt32(reader.GetOrdinal("id_fournisseur")),
                Nom = reader.GetString(reader.GetOrdinal("nom")),
                ContactNom = reader.IsDBNull(reader.GetOrdinal("contact_nom"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("contact_nom")),
                Telephone = reader.IsDBNull(reader.GetOrdinal("telephone"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("telephone")),
                Email = reader.IsDBNull(reader.GetOrdinal("email"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("email")),
                Adresse = reader.IsDBNull(reader.GetOrdinal("adresse"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("adresse")),
                Ville = reader.IsDBNull(reader.GetOrdinal("ville"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("ville")),
                CodePostal = reader.IsDBNull(reader.GetOrdinal("code_postal"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("code_postal")),
                Pays = reader.IsDBNull(reader.GetOrdinal("pays"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("pays")),
                Actif = reader.GetBoolean(reader.GetOrdinal("actif")),
                DateCreation = reader.GetDateTime(reader.GetOrdinal("date_creation"))
            };
        }
    }
}
