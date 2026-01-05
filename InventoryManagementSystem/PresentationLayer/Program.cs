using System;
using System.Windows.Forms;
using PresentationLayer;
using DataAccessLayer;

namespace PresentationLayer
{
    /// <summary>
    /// Point d'entrée de l'application - Architecture 3-tiers
    /// Gestion du flux : FormLogin → FormMain
    /// </summary>
    static class Program
    {
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // ===== TEST DE CONNEXION À LA BASE DE DONNÉES =====
            try
            {
                string message;
                if (!DatabaseConfig.TestConnection(out message))
                {
                    MessageBox.Show(
                        "❌ ERREUR DE CONNEXION À LA BASE DE DONNÉES\n\n" +
                        message + "\n\n" +
                        "L'application ne peut pas démarrer sans connexion à la base de données.\n\n" +
                        "Vérifiez :\n" +
                        "• SQL Server est démarré\n" +
                        "• La chaîne de connexion dans App.config est correcte\n" +
                        "• La base de données existe",
                        "Erreur - Système de Gestion d'Inventaire",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return; // Arrêter l'application
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"❌ ERREUR CRITIQUE\n\n{ex.Message}\n\n" +
                    "L'application ne peut pas démarrer.",
                    "Erreur - Système de Gestion d'Inventaire",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return; // Arrêter l'application
            }

            // ===== FORMULAIRE DE CONNEXION =====
            try
            {
                FormLogin formLogin = new FormLogin();

                // Afficher le formulaire de connexion en mode modal
                DialogResult loginResult = formLogin.ShowDialog();

                if (loginResult == DialogResult.OK && formLogin.UtilisateurConnecte != null)
                {
                    // ===== CONNEXION RÉUSSIE → OUVRIR LE FORMULAIRE PRINCIPAL =====

                    // Récupérer l'utilisateur connecté
                    var utilisateurConnecte = formLogin.UtilisateurConnecte;

                    // Message de bienvenue (optionnel)
                    MessageBox.Show(
                        $"Bienvenue {utilisateurConnecte.Prenom} {utilisateurConnecte.Nom} !\n\n" +
                        $"Rôle : {utilisateurConnecte.Role}",
                        "Connexion réussie",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // Fermer le formulaire de connexion
                    formLogin.Dispose();

                    // Ouvrir le formulaire principal
                    Application.Run(new FormMain(utilisateurConnecte));
                }
                else
                {
                    // L'utilisateur a annulé la connexion ou fermé la fenêtre
                    // Ne rien faire, l'application se ferme
                    formLogin.Dispose();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"❌ ERREUR LORS DU DÉMARRAGE DE L'APPLICATION\n\n{ex.Message}\n\n" +
                    $"Détails : {ex.InnerException?.Message}",
                    "Erreur - Système de Gestion d'Inventaire",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
