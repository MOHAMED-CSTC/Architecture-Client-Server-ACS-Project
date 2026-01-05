using System;
using System.Configuration;

namespace DataAccessLayer
{
    /// <summary>
    /// Classe de configuration centralisée pour la connexion à la base de données
    /// Architecture 3-tiers - Couche Data Access Layer (DAL)
    /// </summary>
    public static class DatabaseConfig
    {
        /// <summary>
        /// Chaîne de connexion à la base de données SQL Server
        /// </summary>
        public static string ConnectionString
        {
            get
            {
                // Option 1: Depuis App.config (recommandé en production)
                string connString = ConfigurationManager.ConnectionStrings["InventoryDB"]?.ConnectionString;

                if (!string.IsNullOrEmpty(connString))
                    return connString;

                // Option 2: Chaîne de connexion par défaut (développement local)
                return @"Data Source=.\SQLEXPRESS;Initial Catalog=InventoryDB;Integrated Security=True;TrustServerCertificate=True";
            }
        }

        /// <summary>
        /// Teste la connexion à la base de données
        /// </summary>
        /// <returns>True si la connexion est réussie, False sinon</returns>
        public static bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                using (var conn = new System.Data.SqlClient.SqlConnection(ConnectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
