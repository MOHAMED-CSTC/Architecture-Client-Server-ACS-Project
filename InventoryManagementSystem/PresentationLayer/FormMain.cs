using System;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogicLayer;
using DataAccessLayer.Entities;

namespace PresentationLayer
{
    /// <summary>
    /// Formulaire principal avec tableau de bord - Architecture 3-tiers
    /// Couche Présentation
    /// </summary>
    public partial class FormMain : Form
    {
        private readonly Utilisateur _utilisateurConnecte;
        private readonly ProduitBLL _produitBLL;
        private readonly MouvementBLL _mouvementBLL;

        // Contrôles du tableau de bord
        private Label lblBienvenue;
        private Label lblNombreProduits;
        private Label lblProduitsAlerte;
        private Label lblMouvementsJour;
        private Panel panelDashboard;

        public FormMain(Utilisateur utilisateur)
        {
            InitializeComponent();
            _utilisateurConnecte = utilisateur ?? throw new ArgumentNullException(nameof(utilisateur));
            _produitBLL = new ProduitBLL();
            _mouvementBLL = new MouvementBLL();

            InitializeCustomComponents();
            ChargerTableauDeBord();
        }

        private void InitializeCustomComponents()
        {
            // Configuration du formulaire
            this.Text = "Système de Gestion d'Inventaire - Tableau de Bord";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // ===== MENU SUPÉRIEUR =====
            MenuStrip menuStrip = new MenuStrip
            {
                BackColor = Color.FromArgb(33, 150, 243),
                Font = new Font("Segoe UI", 10),
                Padding = new Padding(10, 5, 10, 5)
            };

            // Menu Gestion
            ToolStripMenuItem menuGestion = new ToolStripMenuItem("📦 Gestion")
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            ToolStripMenuItem itemCategories = new ToolStripMenuItem("Catégories");
            itemCategories.Click += (s, e) => OuvrirFormulaire(new FormCategories(_utilisateurConnecte));

            ToolStripMenuItem itemFournisseurs = new ToolStripMenuItem("Fournisseurs");
            itemFournisseurs.Click += (s, e) => OuvrirFormulaire(new FormFournisseurs(_utilisateurConnecte));

            ToolStripMenuItem itemProduits = new ToolStripMenuItem("Produits");
            itemProduits.Click += (s, e) => OuvrirFormulaire(new FormProduits(_utilisateurConnecte));

            menuGestion.DropDownItems.AddRange(new ToolStripItem[]
            {
                itemCategories,
                itemFournisseurs,
                itemProduits
            });

            // Menu Stock
            ToolStripMenuItem menuStock = new ToolStripMenuItem("📊 Stock")
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            ToolStripMenuItem itemMouvements = new ToolStripMenuItem("Mouvements de Stock");
            itemMouvements.Click += (s, e) => OuvrirFormulaire(new FormMouvements(_utilisateurConnecte));

            menuStock.DropDownItems.Add(itemMouvements);

            // Menu Administration (uniquement pour Admin)
            ToolStripMenuItem menuAdmin = new ToolStripMenuItem("⚙️ Administration")
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Visible = _utilisateurConnecte.Role == "Admin"
            };

            ToolStripMenuItem itemUtilisateurs = new ToolStripMenuItem("Utilisateurs");
            itemUtilisateurs.Click += (s, e) => OuvrirFormulaire(new FormUtilisateurs(_utilisateurConnecte));

            menuAdmin.DropDownItems.Add(itemUtilisateurs);

            // Menu Compte
            ToolStripMenuItem menuCompte = new ToolStripMenuItem($"👤 {_utilisateurConnecte.Prenom} {_utilisateurConnecte.Nom}")
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Alignment = ToolStripItemAlignment.Right
            };

            ToolStripMenuItem itemDeconnexion = new ToolStripMenuItem("🚪 Déconnexion");
            itemDeconnexion.Click += ItemDeconnexion_Click;

            menuCompte.DropDownItems.Add(itemDeconnexion);

            menuStrip.Items.AddRange(new ToolStripItem[]
            {
                menuGestion,
                menuStock,
                menuAdmin,
                menuCompte
            });

            // ===== PANEL PRINCIPAL =====
            panelDashboard = new Panel
            {
                Location = new Point(20, 50),
                Size = new Size(this.ClientSize.Width - 40, this.ClientSize.Height - 90),
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            // Titre du tableau de bord
            lblBienvenue = new Label
            {
                Text = $"Bienvenue, {_utilisateurConnecte.Prenom} {_utilisateurConnecte.Nom}",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 150, 243),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            Label lblRole = new Label
            {
                Text = $"Rôle : {_utilisateurConnecte.Role}",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(20, 60)
            };

            // ===== CARTES DE STATISTIQUES =====
            int cardY = 120;
            int cardWidth = 280;
            int cardHeight = 150;
            int cardSpacing = 30;

            // Carte 1 : Nombre total de produits
            Panel card1 = CreerCarteStat(
                "📦 Produits en Stock",
                "0",
                Color.FromArgb(76, 175, 80),
                new Point(20, cardY),
                new Size(cardWidth, cardHeight)
            );
            lblNombreProduits = (Label)card1.Controls[1];

            // Carte 2 : Produits en alerte
            Panel card2 = CreerCarteStat(
                "⚠️ Alertes Stock",
                "0",
                Color.FromArgb(255, 152, 0),
                new Point(20 + cardWidth + cardSpacing, cardY),
                new Size(cardWidth, cardHeight)
            );
            lblProduitsAlerte = (Label)card2.Controls[1];

            // Carte 3 : Mouvements aujourd'hui
            Panel card3 = CreerCarteStat(
                "📊 Mouvements du Jour",
                "0",
                Color.FromArgb(33, 150, 243),
                new Point(20 + (cardWidth + cardSpacing) * 2, cardY),
                new Size(cardWidth, cardHeight)
            );
            lblMouvementsJour = (Label)card3.Controls[1];

            // ===== BOUTONS D'ACCÈS RAPIDE =====
            int btnY = cardY + cardHeight + 50;

            Button btnGererProduits = CreerBoutonAccesRapide(
                "📦 Gérer les Produits",
                new Point(20, btnY)
            );
            btnGererProduits.Click += (s, e) => OuvrirFormulaire(new FormProduits(_utilisateurConnecte));

            Button btnMouvements = CreerBoutonAccesRapide(
                "📊 Mouvements de Stock",
                new Point(270, btnY)
            );
            btnMouvements.Click += (s, e) => OuvrirFormulaire(new FormMouvements(_utilisateurConnecte));

            Button btnCategories = CreerBoutonAccesRapide(
                "🏷️ Catégories",
                new Point(520, btnY)
            );
            btnCategories.Click += (s, e) => OuvrirFormulaire(new FormCategories(_utilisateurConnecte));

            // Ajout des contrôles au panel dashboard
            panelDashboard.Controls.AddRange(new Control[]
            {
                lblBienvenue, lblRole,
                card1, card2, card3,
                btnGererProduits, btnMouvements, btnCategories
            });

            // Ajout des contrôles au formulaire
            this.Controls.Add(menuStrip);
            this.Controls.Add(panelDashboard);
            this.MainMenuStrip = menuStrip;
        }

        private Panel CreerCarteStat(string titre, string valeur, Color couleur, Point location, Size size)
        {
            Panel card = new Panel
            {
                Location = location,
                Size = size,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTitre = new Label
            {
                Text = titre,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 60, 60),
                AutoSize = true,
                Location = new Point(15, 15)
            };

            Label lblValeur = new Label
            {
                Text = valeur,
                Font = new Font("Segoe UI", 36, FontStyle.Bold),
                ForeColor = couleur,
                AutoSize = true,
                Location = new Point(15, 60)
            };

            card.Controls.AddRange(new Control[] { lblTitre, lblValeur });
            return card;
        }

        private Button CreerBoutonAccesRapide(string texte, Point location)
        {
            Button btn = new Button
            {
                Text = texte,
                Size = new Size(230, 60),
                Location = location,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void ChargerTableauDeBord()
        {
            try
            {
                // Nombre total de produits
                var produits = _produitBLL.GetAllProduits();
                lblNombreProduits.Text = produits.Count.ToString();

                // Produits en alerte
                var produitsAlerte = _produitBLL.GetProduitsEnAlerte();
                lblProduitsAlerte.Text = produitsAlerte.Count.ToString();

                // Mouvements du jour
                DateTime aujourdhui = DateTime.Today;
                var mouvements = _mouvementBLL.GetMouvementsByPeriode(aujourdhui, aujourdhui.AddDays(1));
                lblMouvementsJour.Text = mouvements.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement du tableau de bord :\n{ex.Message}",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void OuvrirFormulaire(Form formulaire)
        {
            formulaire.ShowDialog();
            // Actualiser le tableau de bord après fermeture du formulaire
            ChargerTableauDeBord();
        }

        private void ItemDeconnexion_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Êtes-vous sûr de vouloir vous déconnecter ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                this.Close();
                Application.Restart();
            }
        }
    }
}
