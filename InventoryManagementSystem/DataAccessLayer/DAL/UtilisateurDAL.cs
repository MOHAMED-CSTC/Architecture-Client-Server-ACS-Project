using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using DataAccessLayer.Entities;

namespace DataAccessLayer.DAL
{
    /// <summary>
    /// Data Access Layer pour les Utilisateurs
    /// Gère l'authentification et la gestion des utilisateurs
    /// Architecture 3-tiers - Couche Data Access Layer avec ADO.Net
    /// </summary>
    public class UtilisateurDAL
    {
        private readonly string _connectionString;

        public UtilisateurDAL()
        {
            _connectionString = DatabaseConfig.ConnectionString;
        }

        /// <summary>
        /// Authentifie un utilisateur
        /// </summary>
        public Utilisateur Authenticate(string username, string password)
        {
            string passwordHash = HashPassword(password);

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT id_utilisateur, username, password_hash, nom, prenom, 
                                       email, role, actif, date_creation, derniere_connexion
                                FROM Utilisateurs 
                                WHERE username = @Username AND password_hash = @PasswordHash AND actif = 1";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Utilisateur user = MapReaderToUtilisateur(reader);

                                // Mise à jour de la dernière connexion
                                UpdateDerniereConnexion(user.IdUtilisateur);

                                return user;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de l'authentification: {ex.Message}", ex);
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Récupère tous les utilisateurs
        /// </summary>
        public List<Utilisateur> GetAllUtilisateurs()
        {
            List<Utilisateur> utilisateurs = new List<Utilisateur>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT id_utilisateur, username, password_hash, nom, prenom, 
                                       email, role, actif, date_creation, derniere_connexion
                                FROM Utilisateurs 
                                ORDER BY nom, prenom";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                utilisateurs.Add(MapReaderToUtilisateur(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la récupération des utilisateurs: {ex.Message}", ex);
                    }
                }
            }

            return utilisateurs;
        }

        /// <summary>
        /// Récupère un utilisateur par son ID
        /// </summary>
        public Utilisateur GetUtilisateurById(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT id_utilisateur, username, password_hash, nom, prenom, 
                                       email, role, actif, date_creation, derniere_connexion
                                FROM Utilisateurs 
                                WHERE id_utilisateur = @Id";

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
                                return MapReaderToUtilisateur(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la récupération de l'utilisateur: {ex.Message}", ex);
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Ajoute un nouvel utilisateur
        /// </summary>
        public int AddUtilisateur(Utilisateur utilisateur, string password)
        {
            string passwordHash = HashPassword(password);

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Utilisateurs 
                                (username, password_hash, nom, prenom, email, role, actif, date_creation) 
                                VALUES 
                                (@Username, @PasswordHash, @Nom, @Prenom, @Email, @Role, @Actif, @DateCreation);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", utilisateur.Username);
                    cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                    cmd.Parameters.AddWithValue("@Nom", utilisateur.Nom);
                    cmd.Parameters.AddWithValue("@Prenom", utilisateur.Prenom);
                    cmd.Parameters.AddWithValue("@Email", (object)utilisateur.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Role", utilisateur.Role);
                    cmd.Parameters.AddWithValue("@Actif", utilisateur.Actif);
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
                            throw new Exception("Un utilisateur avec ce nom d'utilisateur existe déjà.", ex);
                        }
                        throw new Exception($"Erreur lors de l'ajout de l'utilisateur: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Met à jour un utilisateur
        /// </summary>
        public bool UpdateUtilisateur(Utilisateur utilisateur)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE Utilisateurs 
                                SET username = @Username, 
                                    nom = @Nom, 
                                    prenom = @Prenom, 
                                    email = @Email, 
                                    role = @Role, 
                                    actif = @Actif 
                                WHERE id_utilisateur = @Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", utilisateur.IdUtilisateur);
                    cmd.Parameters.AddWithValue("@Username", utilisateur.Username);
                    cmd.Parameters.AddWithValue("@Nom", utilisateur.Nom);
                    cmd.Parameters.AddWithValue("@Prenom", utilisateur.Prenom);
                    cmd.Parameters.AddWithValue("@Email", (object)utilisateur.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Role", utilisateur.Role);
                    cmd.Parameters.AddWithValue("@Actif", utilisateur.Actif);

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
                            throw new Exception("Un utilisateur avec ce nom d'utilisateur existe déjà.", ex);
                        }
                        throw new Exception($"Erreur lors de la mise à jour de l'utilisateur: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Change le mot de passe d'un utilisateur
        /// </summary>
        public bool ChangePassword(int utilisateurId, string ancienPassword, string nouveauPassword)
        {
            string ancienHash = HashPassword(ancienPassword);
            string nouveauHash = HashPassword(nouveauPassword);

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                // Vérifier d'abord l'ancien mot de passe
                string verifyQuery = "SELECT COUNT(*) FROM Utilisateurs WHERE id_utilisateur = @Id AND password_hash = @AncienHash";

                using (SqlCommand verifyCmd = new SqlCommand(verifyQuery, conn))
                {
                    verifyCmd.Parameters.AddWithValue("@Id", utilisateurId);
                    verifyCmd.Parameters.AddWithValue("@AncienHash", ancienHash);

                    try
                    {
                        conn.Open();
                        int count = (int)verifyCmd.ExecuteScalar();

                        if (count == 0)
                        {
                            throw new Exception("L'ancien mot de passe est incorrect.");
                        }

                        // Mettre à jour avec le nouveau mot de passe
                        string updateQuery = "UPDATE Utilisateurs SET password_hash = @NouveauHash WHERE id_utilisateur = @Id";

                        using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                        {
                            updateCmd.Parameters.AddWithValue("@Id", utilisateurId);
                            updateCmd.Parameters.AddWithValue("@NouveauHash", nouveauHash);

                            int rowsAffected = updateCmd.ExecuteNonQuery();
                            return rowsAffected > 0;
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors du changement de mot de passe: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Réinitialise le mot de passe d'un utilisateur (Admin uniquement)
        /// </summary>
        public bool ResetPassword(int utilisateurId, string nouveauPassword)
        {
            string nouveauHash = HashPassword(nouveauPassword);

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "UPDATE Utilisateurs SET password_hash = @PasswordHash WHERE id_utilisateur = @Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", utilisateurId);
                    cmd.Parameters.AddWithValue("@PasswordHash", nouveauHash);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Erreur lors de la réinitialisation du mot de passe: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Désactive un utilisateur
        /// </summary>
        public bool DeleteUtilisateur(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "UPDATE Utilisateurs SET actif = 0 WHERE id_utilisateur = @Id";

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
                        throw new Exception($"Erreur lors de la désactivation de l'utilisateur: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Vérifie si un nom d'utilisateur existe
        /// </summary>
        public bool UsernameExists(string username, int? excludeId = null)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT COUNT(*) FROM Utilisateurs WHERE username = @Username";

                if (excludeId.HasValue)
                {
                    query += " AND id_utilisateur != @ExcludeId";
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);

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
                        throw new Exception($"Erreur lors de la vérification du nom d'utilisateur: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Met à jour la date de dernière connexion
        /// </summary>
        private void UpdateDerniereConnexion(int utilisateurId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "UPDATE Utilisateurs SET derniere_connexion = @Date WHERE id_utilisateur = @Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", utilisateurId);
                    cmd.Parameters.AddWithValue("@Date", DateTime.Now);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                    catch
                    {
                        // Ne pas bloquer l'authentification si la mise à jour échoue
                    }
                }
            }
        }

        /// <summary>
        /// Hash un mot de passe avec MD5 (pour correspondre aux données de test)
        /// Note: En production, utiliser un algorithme plus sécurisé (bcrypt, Argon2, PBKDF2)
        /// </summary>
        private string HashPassword(string password)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.ASCII.GetBytes(password);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2"));
                }
                return sb.ToString();
            }
        }

        /// <summary>
        /// Mapper pour utilisateur
        /// </summary>
        private Utilisateur MapReaderToUtilisateur(SqlDataReader reader)
        {
            return new Utilisateur
            {
                IdUtilisateur = reader.GetInt32(reader.GetOrdinal("id_utilisateur")),
                Username = reader.GetString(reader.GetOrdinal("username")),
                PasswordHash = reader.GetString(reader.GetOrdinal("password_hash")),
                Nom = reader.GetString(reader.GetOrdinal("nom")),
                Prenom = reader.GetString(reader.GetOrdinal("prenom")),
                Email = reader.IsDBNull(reader.GetOrdinal("email"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("email")),
                Role = reader.GetString(reader.GetOrdinal("role")),
                Actif = reader.GetBoolean(reader.GetOrdinal("actif")),
                DateCreation = reader.GetDateTime(reader.GetOrdinal("date_creation")),
                DerniereConnexion = reader.IsDBNull(reader.GetOrdinal("derniere_connexion"))
                    ? (DateTime?)null
                    : reader.GetDateTime(reader.GetOrdinal("derniere_connexion"))
            };
        }
    }
}
