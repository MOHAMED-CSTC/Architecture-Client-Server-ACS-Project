using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using BusinessLogicLayer;
using DataAccessLayer.Entities;

namespace PresentationLayer
{
    /// <summary>
    /// Formulaire de gestion des Mouvements de Stock - Architecture 3-tiers
    /// Couche Présentation
    /// </summary>
    public partial class FormMouvements : Form
    {
        private readonly MouvementBLL _mouvementBLL;
        private readonly ProduitBLL _produitBLL;
        private readonly Utilisateur _utilisateurConnecte;

        // Contrôles
        private DataGridView dgvMouvements;
        private ComboBox cmbProduit;
        private ComboBox cmbTypeMouvement;
        private NumericUpDown numQuantite;
        private TextBox txtCommentaire;
        private NumericUpDown numPrixUnitaire;
        private DateTimePicker dtpDateDebut;
        private DateTimePicker dtpDateFin;
        private ComboBox cmbFiltreType;
        private Button btnEnregistrer;
        private Button btnRafraichir;
        private Label lblStockActuel;
        private Panel panelStats;

        public FormMouvements(Utilisateur utilisateur)
        {
            InitializeComponent();
            _utilisateurConnecte = utilisateur ?? throw new ArgumentNullException(nameof(utilisateur));
            _mouvementBLL = new MouvementBLL();
            _produitBLL = new ProduitBLL();

            InitializeCustomComponents();
            ChargerProduits();
            ChargerMouvements();
            ChargerStatistiques();
        }

        private void InitializeCustomComponents()
        {
            // Configuration du formulaire
            this.Text = "Gestion des Mouvements de Stock";
            this.Size = new Size(1300, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // ===== PANEL STATISTIQUES =====
            panelStats = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(1240, 80),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTitreStats = new Label
            {
                Text = "📊 Statistiques",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 150, 243),
                Location = new Point(15, 15),
                AutoSize = true
            };

            Label lblStatsEntrees = new Label
            {
                Text = "Entrées : 0",
                Font = new Font("Segoe UI", 10),
                Location = new Point(150, 48),
                AutoSize = true,
                ForeColor = Color.FromArgb(76, 175, 80)
            };
            lblStatsEntrees.Name = "lblStatsEntrees";

            Label lblStatsSorties = new Label
            {
                Text = "Sorties : 0",
                Font = new Font("Segoe UI", 10),
                Location = new Point(350, 48),
                AutoSize = true,
                ForeColor = Color.FromArgb(244, 67, 54)
            };
            lblStatsSorties.Name = "lblStatsSorties";

            Label lblStatsAjustements = new Label
            {
                Text = "Ajustements : 0",
                Font = new Font("Segoe UI", 10),
                Location = new Point(550, 48),
                AutoSize = true,
                ForeColor = Color.FromArgb(255, 152, 0)
            };
            lblStatsAjustements.Name = "lblStatsAjustements";

            panelStats.Controls.AddRange(new Control[] { lblTitreStats, lblStatsEntrees, lblStatsSorties, lblStatsAjustements });

            // ===== PANEL FILTRES =====
            Panel panelFiltres = new Panel
            {
                Location = new Point(20, 120),
                Size = new Size(1240, 70),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblFiltres = new Label
            {
                Text = "🔍 Filtres :",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(15, 20),
                AutoSize = true
            };

            Label lblDateDebut = new Label { Text = "Du :", Font = new Font("Segoe UI", 9), Location = new Point(120, 22), AutoSize = true };
            dtpDateDebut = new DateTimePicker { Location = new Point(155, 18), Size = new Size(150, 25), Format = DateTimePickerFormat.Short };

            Label lblDateFin = new Label { Text = "Au :", Font = new Font("Segoe UI", 9), Location = new Point(320, 22), AutoSize = true };
            dtpDateFin = new DateTimePicker { Location = new Point(355, 18), Size = new Size(150, 25), Format = DateTimePickerFormat.Short, Value = DateTime.Now };

            Label lblType = new Label { Text = "Type :", Font = new Font("Segoe UI", 9), Location = new Point(520, 22), AutoSize = true };
            cmbFiltreType = new ComboBox { Location = new Point(570, 18), Size = new Size(150, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFiltreType.Items.AddRange(new string[] { "Tous", "Entrée", "Sortie", "Ajustement" });
            cmbFiltreType.SelectedIndex = 0;
            cmbFiltreType.SelectedIndexChanged += (s, e) => FiltrerMouvements();

            Button btnFiltrer = new Button
            {
                Text = "Filtrer",
                Location = new Point(740, 16),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnFiltrer.FlatAppearance.BorderSize = 0;
            btnFiltrer.Click += (s, e) => FiltrerMouvements();

            btnRafraichir = new Button
            {
                Text = "🔄 Rafraîchir",
                Location = new Point(1110, 16),
                Size = new Size(110, 30),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRafraichir.FlatAppearance.BorderSize = 0;
            btnRafraichir.Click += (s, e) => { ChargerMouvements(); ChargerStatistiques(); };

            panelFiltres.Controls.AddRange(new Control[] { lblFiltres, lblDateDebut, dtpDateDebut, lblDateFin, dtpDateFin, lblType, cmbFiltreType, btnFiltrer, btnRafraichir });

            // ===== DATAGRIDVIEW - HISTORIQUE =====
            dgvMouvements = new DataGridView
            {
                Location = new Point(20, 210),
                Size = new Size(850, 480),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9)
            };

            dgvMouvements.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "IdMouvement", HeaderText = "ID", DataPropertyName = "IdMouvement", Visible = false },
                new DataGridViewTextBoxColumn
                {
                    Name = "DateMouvement",
                    HeaderText = "Date",
                    DataPropertyName = "DateMouvement",
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" },
                    Width = 140
                },
                new DataGridViewTextBoxColumn { Name = "TypeMouvement", HeaderText = "Type", DataPropertyName = "TypeMouvement", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "NomProduit", HeaderText = "Produit", DataPropertyName = "NomProduit", Width = 180 },
                new DataGridViewTextBoxColumn { Name = "Quantite", HeaderText = "Quantité", DataPropertyName = "Quantite", Width = 80 },
                new DataGridViewTextBoxColumn
                {
                    Name = "PrixUnitaire",
                    HeaderText = "Prix (MAD)",
                    DataPropertyName = "PrixUnitaire",
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", NullValue = "-" },
                    Width = 100
                },
                new DataGridViewTextBoxColumn { Name = "NomUtilisateur", HeaderText = "Utilisateur", DataPropertyName = "NomUtilisateur", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "Commentaire", HeaderText = "Commentaire", DataPropertyName = "Commentaire", Width = 200 }
            });

            dgvMouvements.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 150, 243);
            dgvMouvements.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMouvements.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvMouvements.ColumnHeadersHeight = 35;
            dgvMouvements.EnableHeadersVisualStyles = false;
            dgvMouvements.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvMouvements.CellFormatting += DgvMouvements_CellFormatting;

            // ===== PANEL FORMULAIRE - NOUVEAU MOUVEMENT =====
            Panel panelFormulaire = new Panel
            {
                Location = new Point(890, 210),
                Size = new Size(370, 480),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            int yPos = 15;

            Label lblTitreForm = new Label
            {
                Text = "📝 Nouveau Mouvement",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 150, 243),
                Location = new Point(15, yPos),
                AutoSize = true
            };
            yPos += 50;

            // Produit
            Label lblProduit = new Label { Text = "Produit *", Font = new Font("Segoe UI", 9), Location = new Point(15, yPos), AutoSize = true };
            yPos += 22;
            cmbProduit = new ComboBox { Location = new Point(15, yPos), Size = new Size(330, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbProduit.SelectedIndexChanged += CmbProduit_SelectedIndexChanged;
            yPos += 40;

            // Stock actuel
            lblStockActuel = new Label
            {
                Text = "Stock actuel : -",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 150, 243),
                Location = new Point(15, yPos),
                AutoSize = true
            };
            yPos += 35;

            // Type de mouvement
            Label lblType2 = new Label { Text = "Type de mouvement *", Font = new Font("Segoe UI", 9), Location = new Point(15, yPos), AutoSize = true };
            yPos += 22;
            cmbTypeMouvement = new ComboBox { Location = new Point(15, yPos), Size = new Size(330, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTypeMouvement.Items.AddRange(new string[] { "Entrée", "Sortie", "Ajustement" });
            cmbTypeMouvement.SelectedIndex = 0;
            cmbTypeMouvement.SelectedIndexChanged += CmbTypeMouvement_SelectedIndexChanged;
            yPos += 40;

            // Quantité
            Label lblQuantite = new Label { Text = "Quantité *", Font = new Font("Segoe UI", 9), Location = new Point(15, yPos), AutoSize = true };
            yPos += 22;
            numQuantite = new NumericUpDown { Location = new Point(15, yPos), Size = new Size(160, 25), Font = new Font("Segoe UI", 10), Maximum = 999999, Minimum = 0, Value = 1 };
            yPos += 40;

            // Prix unitaire
            Label lblPrix = new Label { Text = "Prix unitaire (MAD)", Font = new Font("Segoe UI", 9), Location = new Point(15, yPos), AutoSize = true };
            yPos += 22;
            numPrixUnitaire = new NumericUpDown { Location = new Point(15, yPos), Size = new Size(160, 25), Font = new Font("Segoe UI", 10), DecimalPlaces = 2, Maximum = 999999, Minimum = 0 };
            yPos += 40;

            // Commentaire
            Label lblCommentaire = new Label { Text = "Commentaire", Font = new Font("Segoe UI", 9), Location = new Point(15, yPos), AutoSize = true };
            yPos += 22;
            txtCommentaire = new TextBox { Location = new Point(15, yPos), Size = new Size(330, 60), Font = new Font("Segoe UI", 9), Multiline = true, MaxLength = 250, ScrollBars = ScrollBars.Vertical };
            yPos += 75;

            // Bouton Enregistrer
            btnEnregistrer = new Button
            {
                Text = "✔️ Enregistrer le Mouvement",
                Location = new Point(15, yPos),
                Size = new Size(330, 45),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEnregistrer.FlatAppearance.BorderSize = 0;
            btnEnregistrer.Click += BtnEnregistrer_Click;

            panelFormulaire.Controls.AddRange(new Control[]
            {
                lblTitreForm,
                lblProduit, cmbProduit,
                lblStockActuel,
                lblType2, cmbTypeMouvement,
                lblQuantite, numQuantite,
                lblPrix, numPrixUnitaire,
                lblCommentaire, txtCommentaire,
                btnEnregistrer
            });

            this.Controls.AddRange(new Control[] { panelStats, panelFiltres, dgvMouvements, panelFormulaire });
        }

        private void ChargerProduits()
        {
            try
            {
                var produits = _produitBLL.GetAllProduits();
                cmbProduit.DataSource = produits;
                cmbProduit.DisplayMember = "Nom";
                cmbProduit.ValueMember = "IdProduit";
                cmbProduit.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des produits :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerMouvements()
        {
            try
            {
                var mouvements = _mouvementBLL.GetAllMouvements();
                dgvMouvements.DataSource = mouvements;
                this.Text = $"Gestion des Mouvements de Stock ({mouvements.Count} mouvement(s))";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des mouvements :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerStatistiques()
        {
            try
            {
                var stats = _mouvementBLL.GetStatistiquesMouvements();

                var lblEntrees = panelStats.Controls.Find("lblStatsEntrees", false)[0] as Label;
                var lblSorties = panelStats.Controls.Find("lblStatsSorties", false)[0] as Label;
                var lblAjustements = panelStats.Controls.Find("lblStatsAjustements", false)[0] as Label;

                lblEntrees.Text = $"Entrées : {(stats.ContainsKey("Entrée") ? stats["Entrée"] : 0)}";
                lblSorties.Text = $"Sorties : {(stats.ContainsKey("Sortie") ? stats["Sortie"] : 0)}";
                lblAjustements.Text = $"Ajustements : {(stats.ContainsKey("Ajustement") ? stats["Ajustement"] : 0)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des statistiques :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltrerMouvements()
        {
            try
            {
                List<Mouvement> mouvements;

                if (cmbFiltreType.SelectedIndex > 0)
                {
                    mouvements = _mouvementBLL.GetMouvementsByType(cmbFiltreType.SelectedItem.ToString());
                }
                else
                {
                    mouvements = _mouvementBLL.GetMouvementsByPeriode(dtpDateDebut.Value.Date, dtpDateFin.Value.Date.AddDays(1).AddSeconds(-1));
                }

                dgvMouvements.DataSource = mouvements;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du filtrage :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbProduit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduit.SelectedIndex >= 0)
            {
                try
                {
                    int produitId = (int)cmbProduit.SelectedValue;
                    var produit = _produitBLL.GetProduitById(produitId);
                    lblStockActuel.Text = $"Stock actuel : {produit.QuantiteStock} unité(s)";

                    if (produit.QuantiteStock <= produit.SeuilAlerte)
                    {
                        lblStockActuel.ForeColor = Color.FromArgb(244, 67, 54);
                        lblStockActuel.Text += " ⚠️";
                    }
                    else
                    {
                        lblStockActuel.ForeColor = Color.FromArgb(76, 175, 80);
                    }
                }
                catch { }
            }
        }

        private void CmbTypeMouvement_SelectedIndexChanged(object sender, EventArgs e)
        {
            string type = cmbTypeMouvement.SelectedItem?.ToString();

            if (type == "Ajustement")
            {
                numQuantite.Enabled = true;
                numPrixUnitaire.Enabled = false;
            }
            else
            {
                numQuantite.Enabled = true;
                numPrixUnitaire.Enabled = true;
            }
        }

        private void DgvMouvements_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvMouvements.Columns[e.ColumnIndex].Name == "TypeMouvement" && e.RowIndex >= 0)
            {
                string type = e.Value?.ToString();
                if (type == "Entrée")
                    e.CellStyle.ForeColor = Color.FromArgb(76, 175, 80);
                else if (type == "Sortie")
                    e.CellStyle.ForeColor = Color.FromArgb(244, 67, 54);
                else if (type == "Ajustement")
                    e.CellStyle.ForeColor = Color.FromArgb(255, 152, 0);
            }
        }

        private void BtnEnregistrer_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbProduit.SelectedIndex == -1)
                {
                    MessageBox.Show("Veuillez sélectionner un produit.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (numQuantite.Value <= 0)
                {
                    MessageBox.Show("La quantité doit être supérieure à 0.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int produitId = (int)cmbProduit.SelectedValue;
                int quantite = (int)numQuantite.Value;
                string type = cmbTypeMouvement.SelectedItem.ToString();
                string commentaire = txtCommentaire.Text.Trim();
                decimal? prix = numPrixUnitaire.Value > 0 ? numPrixUnitaire.Value : (decimal?)null;

                int mouvementId = 0;

                switch (type)
                {
                    case "Entrée":
                        mouvementId = _mouvementBLL.AddEntreeStock(produitId, quantite, _utilisateurConnecte.IdUtilisateur, commentaire, prix);
                        break;
                    case "Sortie":
                        mouvementId = _mouvementBLL.AddSortieStock(produitId, quantite, _utilisateurConnecte.IdUtilisateur, commentaire, prix);
                        break;
                    case "Ajustement":
                        mouvementId = _mouvementBLL.AddAjustementStock(produitId, quantite, _utilisateurConnecte.IdUtilisateur, commentaire);
                        break;
                }

                MessageBox.Show($"Le mouvement a été enregistré avec succès (ID: {mouvementId}).", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ViderFormulaire();
                ChargerMouvements();
                ChargerStatistiques();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Stock insuffisant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'enregistrement :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ViderFormulaire()
        {
            cmbProduit.SelectedIndex = -1;
            cmbTypeMouvement.SelectedIndex = 0;
            numQuantite.Value = 1;
            numPrixUnitaire.Value = 0;
            txtCommentaire.Clear();
            lblStockActuel.Text = "Stock actuel : -";
            lblStockActuel.ForeColor = Color.FromArgb(33, 150, 243);
        }
    }
}
