using System;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogicLayer;
using DataAccessLayer.Entities;

namespace PresentationLayer
{
    /// <summary>
    /// Formulaire de connexion - Architecture 3-tiers
    /// Couche Présentation
    /// </summary>
    public partial class FormLogin : Form
    {
        private readonly UtilisateurBLL _utilisateurBLL;

        // Propriété pour récupérer l'utilisateur connecté
        public Utilisateur UtilisateurConnecte { get; private set; }

        public FormLogin()
        {
            InitializeComponent();
            _utilisateurBLL = new UtilisateurBLL();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            // Configuration du formulaire
            this.Text = "Système de Gestion d'Inventaire - Connexion";
            this.Size = new Size(450, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Panel principal avec ombre
            Panel mainPanel = new Panel
            {
                Size = new Size(380, 320),
                Location = new Point(35, 30),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            // Titre
            Label lblTitre = new Label
            {
                Text = "CONNEXION",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 150, 243),
                AutoSize = true,
                Location = new Point(115, 30)
            };

            Label lblSousTitre = new Label
            {
                Text = "Gestion d'Inventaire",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(130, 65)
            };

            // Nom d'utilisateur
            Label lblUsername = new Label
            {
                Text = "Nom d'utilisateur",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(60, 60, 60),
                AutoSize = true,
                Location = new Point(40, 110)
            };

            txtUsername = new TextBox
            {
                Size = new Size(300, 30),
                Location = new Point(40, 135),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Mot de passe
            Label lblPassword = new Label
            {
                Text = "Mot de passe",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(60, 60, 60),
                AutoSize = true,
                Location = new Point(40, 175)
            };

            txtPassword = new TextBox
            {
                Size = new Size(300, 30),
                Location = new Point(40, 200),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = true
            };

            // Bouton Se connecter
            btnLogin = new Button
            {
                Text = "SE CONNECTER",
                Size = new Size(300, 40),
                Location = new Point(40, 250),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            // Gestion de la touche Entrée
            txtUsername.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    txtPassword.Focus();
                    e.Handled = true;
                }
            };

            txtPassword.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    BtnLogin_Click(btnLogin, EventArgs.Empty);
                    e.Handled = true;
                }
            };

            // Ajout des contrôles au panel principal
            mainPanel.Controls.AddRange(new Control[]
            {
                lblTitre, lblSousTitre,
                lblUsername, txtUsername,
                lblPassword, txtPassword,
                btnLogin
            });

            // Ajout du panel au formulaire
            this.Controls.Add(mainPanel);

            // Focus initial sur le champ username
            this.Load += (s, e) => txtUsername.Focus();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation des champs
                if (string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    MessageBox.Show("Veuillez saisir votre nom d'utilisateur.",
                        "Champ requis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsername.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Veuillez saisir votre mot de passe.",
                        "Champ requis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return;
                }

                // Désactiver le bouton pendant l'authentification
                btnLogin.Enabled = false;
                btnLogin.Text = "CONNEXION EN COURS...";
                this.Cursor = Cursors.WaitCursor;

                // Authentification via BLL
                UtilisateurConnecte = _utilisateurBLL.Authenticate(
                    txtUsername.Text.Trim(),
                    txtPassword.Text
                );

                if (UtilisateurConnecte != null)
                {
                    // Connexion réussie
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    // Échec de connexion
                    MessageBox.Show("Nom d'utilisateur ou mot de passe incorrect.",
                        "Erreur d'authentification",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    // Réinitialiser les champs
                    txtPassword.Clear();
                    txtUsername.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la connexion :\n{ex.Message}",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Réactiver le bouton
                btnLogin.Enabled = true;
                btnLogin.Text = "SE CONNECTER";
                this.Cursor = Cursors.Default;
            }
        }

        #region Contrôles du formulaire
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        #endregion

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
