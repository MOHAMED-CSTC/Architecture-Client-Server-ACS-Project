using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using BusinessLogicLayer;
using DataAccessLayer.Entities;

namespace PresentationLayer
{
    /// <summary>
    /// Formulaire de gestion des Produits - Architecture 3-tiers
    /// Couche Présentation
    /// </summary>
    public partial class FormProduits : Form
    {
        private readonly ProduitBLL _produitBLL;
        private readonly CategorieBLL _categorieBLL;
        private readonly FournisseurBLL _fournisseurBLL;
        private readonly Utilisateur _utilisateurConnecte;

        // Contrôles
        private DataGridView dgvProduits;
        private TextBox txtReference;
        private TextBox txtNom;
        private TextBox txtDescription;
        private NumericUpDown numPrixUnitaire;
        private NumericUpDown numQuantiteStock;
        private NumericUpDown numSeuilAlerte;
        private ComboBox cmbCategorie;
        private ComboBox cmbFournisseur;
        private TextBox txtRecherche;
        private CheckBox chkAlertes;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnSupprimer;
        private Button btnRafraichir;

        private int? _produitIdSelection = null;

        public FormProduits(Utilisateur utilisateur)
        {
            InitializeComponent();
            _utilisateurConnecte = utilisateur ?? throw new ArgumentNullException(nameof(utilisateur));
            _produitBLL = new ProduitBLL();
            _categorieBLL = new CategorieBLL();
            _fournisseurBLL = new FournisseurBLL();

            InitializeCustomComponents();
            ChargerComboBoxes();
            ChargerProduits();
        }

        private void InitializeCustomComponents()
        {
            // Configuration du formulaire
            this.Text = "Gestion des Produits";
            this.Size = new Size(1250, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // ===== PANEL SUPÉRIEUR - RECHERCHE =====
            Panel panelRecherche = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(1190, 60),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblRecherche = new Label
            {
                Text = "🔍 Rechercher :",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(15, 18),
                AutoSize = true
            };

            txtRecherche = new TextBox
            {
                Location = new Point(130, 15),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10)
            };
            txtRecherche.TextChanged += TxtRecherche_TextChanged;

            chkAlertes = new CheckBox
            {
                Text = "⚠️ Afficher uniquement les alertes stock",
                Location = new Point(450, 17),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(255, 152, 0)
            };
            chkAlertes.CheckedChanged += ChkAlertes_CheckedChanged;

            btnRafraichir = new Button
            {
                Text = "🔄 Rafraîchir",
                Location = new Point(1050, 12),
                Size = new Size(120, 35),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRafraichir.FlatAppearance.BorderSize = 0;
            btnRafraichir.Click += (s, e) => ChargerProduits();

            panelRecherche.Controls.AddRange(new Control[]
            {
                lblRecherche, txtRecherche, chkAlertes, btnRafraichir
            });

            // ===== DATAGRIDVIEW - LISTE DES PRODUITS =====
            dgvProduits = new DataGridView
            {
                Location = new Point(20, 100),
                Size = new Size(800, 600),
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

            dgvProduits.SelectionChanged += DgvProduits_SelectionChanged;
            dgvProduits.CellFormatting += DgvProduits_CellFormatting;

            // Définition des colonnes
            dgvProduits.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "IdProduit", HeaderText = "ID", DataPropertyName = "IdProduit", Visible = false },
                new DataGridViewTextBoxColumn { Name = "Reference", HeaderText = "Référence", DataPropertyName = "Reference", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Nom", HeaderText = "Nom du Produit", DataPropertyName = "Nom", Width = 180 },
                new DataGridViewTextBoxColumn { Name = "NomCategorie", HeaderText = "Catégorie", DataPropertyName = "NomCategorie", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "NomFournisseur", HeaderText = "Fournisseur", DataPropertyName = "NomFournisseur", Width = 130 },
                new DataGridViewTextBoxColumn
                {
                    Name = "PrixUnitaire",
                    HeaderText = "Prix (MAD)",
                    DataPropertyName = "PrixUnitaire",
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" },
                    Width = 100
                },
                new DataGridViewTextBoxColumn { Name = "QuantiteStock", HeaderText = "Stock", DataPropertyName = "QuantiteStock", Width = 70 },
                new DataGridViewTextBoxColumn { Name = "SeuilAlerte", HeaderText = "Seuil", DataPropertyName = "SeuilAlerte", Width = 70 }
            });

            // Style du header
            dgvProduits.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 150, 243);
            dgvProduits.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProduits.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvProduits.ColumnHeadersHeight = 35;
            dgvProduits.EnableHeadersVisualStyles = false;
            dgvProduits.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);

            // ===== PANEL FORMULAIRE - DROITE =====
            Panel panelFormulaire = new Panel
            {
                Location = new Point(840, 100),
                Size = new Size(370, 600),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true
            };

            int yPos = 15;

            Label lblTitreForm = new Label
            {
                Text = "📝 Formulaire Produit",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 150, 243),
                Location = new Point(15, yPos),
                AutoSize = true
            };
            yPos += 50;

            // Référence
            Label lblReference = new Label { Text = "Référence *", Font = new Font("Segoe UI", 9), Location = new Point(15, yPos), AutoSize = true };
            yPos += 22;
            txtReference = new TextBox { Location = new Point(15, yPos), Size = new Size(330, 25), Font = new Font("Segoe UI", 10), MaxLength = 50 };
            yPos += 40;

            // Nom
            Label lblNom = new Label { Text = "Nom du produit *", Font = new Font("Segoe UI", 9), Location = new Point(15, yPos), AutoSize = true };
            yPos += 22;
            txtNom = new TextBox { Location = new Point(15, yPos), Size = new Size(330, 25), Font = new Font("Segoe UI", 10), MaxLength = 150 };
            yPos += 40;

            // Description
            Label lblDescription = new Label { Text = "Description", Font = new Font("Segoe UI", 9), Location = new Point(15, yPos), AutoSize = true };
            yPos += 22;
            txtDescription = new TextBox { Location = new Point(15, yPos), Size = new Size(330, 60), Font = new Font("Segoe UI", 9), Multiline = true, MaxLength = 500, ScrollBars = ScrollBars.Vertical };
            yPos += 75;

            // Prix Unitaire
            Label lblPrix = new Label { Text = "Prix unitaire (MAD) *", Font = new Font("Segoe UI", 9), Location = new Point(15, yPos), AutoSize = true };
            yPos += 22;
            numPrixUnitaire = new NumericUpDown { Location = new Point(15, yPos), Size = new Size(330, 25), Font = new Font("Segoe UI", 10), DecimalPlaces = 2, Maximum = 999999, Minimum = 0 };
            yPos += 40;

            // Quantité en Stock
            Label lblQuantite = new Label { Text = "Quantité en stock *", Font = new Font("Segoe UI", 9), Location = new Point(15, yPos), AutoSize = true };
            yPos += 22;
            numQuantiteStock = new NumericUpDown { Location = new Point(15, yPos), Size = new Size(160, 25), Font = new Font("Segoe UI", 10), Maximum = 999999, Minimum = 0 };
            yPos += 40;

            // Seuil d'Alerte
            Label lblSeuil = new Label { Text = "Seuil d'alerte *", Font = new Font("Segoe UI", 9), Location = new Point(15, yPos), AutoSize = true };
            yPos += 22;
            numSeuilAlerte = new NumericUpDown { Location = new Point(15, yPos), Size = new Size(160, 25), Font = new Font("Segoe UI", 10), Maximum = 999999, Minimum = 0, Value = 10 };
            yPos += 40;

            // Catégorie
            Label lblCategorie = new Label { Text = "Catégorie *", Font = new Font("Segoe UI", 9), Location = new Point(15, yPos), AutoSize = true };
            yPos += 22;
            cmbCategorie = new ComboBox { Location = new Point(15, yPos), Size = new Size(330, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            yPos += 40;

            // Fournisseur
            Label lblFournisseur = new Label { Text = "Fournisseur *", Font = new Font("Segoe UI", 9), Location = new Point(15, yPos), AutoSize = true };
            yPos += 22;
            cmbFournisseur = new ComboBox { Location = new Point(15, yPos), Size = new Size(330, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            yPos += 50;

            // Boutons
            btnAjouter = new Button
            {
                Text = "➕ Ajouter",
                Location = new Point(15, yPos),
                Size = new Size(330, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAjouter.FlatAppearance.BorderSize = 0;
            btnAjouter.Click += BtnAjouter_Click;
            yPos += 50;

            btnModifier = new Button
            {
                Text = "✏️ Modifier",
                Location = new Point(15, yPos),
                Size = new Size(330, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(255, 152, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnModifier.FlatAppearance.BorderSize = 0;
            btnModifier.Click += BtnModifier_Click;
            yPos += 50;

            btnSupprimer = new Button
            {
                Text = "🗑️ Supprimer",
                Location = new Point(15, yPos),
                Size = new Size(330, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnSupprimer.FlatAppearance.BorderSize = 0;
            btnSupprimer.Click += BtnSupprimer_Click;
            yPos += 50;

            Label lblNote = new Label { Text = "* Champs obligatoires", Font = new Font("Segoe UI", 8, FontStyle.Italic), ForeColor = Color.Gray, Location = new Point(15, yPos), AutoSize = true };

            panelFormulaire.Controls.AddRange(new Control[]
            {
                lblTitreForm,
                lblReference, txtReference,
                lblNom, txtNom,
                lblDescription, txtDescription,
                lblPrix, numPrixUnitaire,
                lblQuantite, numQuantiteStock,
                lblSeuil, numSeuilAlerte,
                lblCategorie, cmbCategorie,
                lblFournisseur, cmbFournisseur,
                btnAjouter, btnModifier, btnSupprimer, lblNote
            });

            this.Controls.AddRange(new Control[] { panelRecherche, dgvProduits, panelFormulaire });
        }

        private void ChargerComboBoxes()
        {
            try
            {
                // Catégories
                var categories = _categorieBLL.GetAllCategories();
                cmbCategorie.DataSource = categories;
                cmbCategorie.DisplayMember = "Nom";
                cmbCategorie.ValueMember = "IdCategorie";
                cmbCategorie.SelectedIndex = -1;

                // Fournisseurs
                var fournisseurs = _fournisseurBLL.GetAllFournisseurs();
                cmbFournisseur.DataSource = fournisseurs;
                cmbFournisseur.DisplayMember = "Nom";
                cmbFournisseur.ValueMember = "IdFournisseur";
                cmbFournisseur.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des listes déroulantes :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerProduits()
        {
            try
            {
                List<Produit> produits;

                if (chkAlertes.Checked)
                    produits = _produitBLL.GetProduitsEnAlerte();
                else
                    produits = _produitBLL.GetAllProduits();

                dgvProduits.DataSource = produits;
                this.Text = $"Gestion des Produits ({produits.Count} produit(s))";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des produits :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtRecherche_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string recherche = txtRecherche.Text.Trim();
                var produits = _produitBLL.SearchProduits(recherche);
                dgvProduits.DataSource = produits;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la recherche :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChkAlertes_CheckedChanged(object sender, EventArgs e)
        {
            ChargerProduits();
        }

        private void DgvProduits_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvProduits.Columns[e.ColumnIndex].Name == "QuantiteStock" && e.RowIndex >= 0)
            {
                var quantite = Convert.ToInt32(dgvProduits.Rows[e.RowIndex].Cells["QuantiteStock"].Value);
                var seuil = Convert.ToInt32(dgvProduits.Rows[e.RowIndex].Cells["SeuilAlerte"].Value);

                if (quantite <= seuil)
                {
                    e.CellStyle.BackColor = Color.FromArgb(255, 235, 238);
                    e.CellStyle.ForeColor = Color.FromArgb(198, 40, 40);
                    e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
            }
        }

        private void DgvProduits_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProduits.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvProduits.SelectedRows[0];
                _produitIdSelection = Convert.ToInt32(row.Cells["IdProduit"].Value);

                txtReference.Text = row.Cells["Reference"].Value?.ToString();
                txtNom.Text = row.Cells["Nom"].Value?.ToString();
                txtDescription.Text = row.Cells["Description"].Value?.ToString();
                numPrixUnitaire.Value = Convert.ToDecimal(row.Cells["PrixUnitaire"].Value);
                numQuantiteStock.Value = Convert.ToInt32(row.Cells["QuantiteStock"].Value);
                numSeuilAlerte.Value = Convert.ToInt32(row.Cells["SeuilAlerte"].Value);

                var produit = _produitBLL.GetProduitById(_produitIdSelection.Value);
                cmbCategorie.SelectedValue = produit.IdCategorie;
                cmbFournisseur.SelectedValue = produit.IdFournisseur;

                btnModifier.Enabled = true;
                btnSupprimer.Enabled = true;
                btnAjouter.Text = "➕ Ajouter (Nouveau)";
            }
            else
            {
                ViderFormulaire();
            }
        }

        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValiderFormulaire()) return;

                Produit nouveauProduit = new Produit
                {
                    Reference = txtReference.Text.Trim(),
                    Nom = txtNom.Text.Trim(),
                    Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim(),
                    PrixUnitaire = numPrixUnitaire.Value,
                    QuantiteStock = (int)numQuantiteStock.Value,
                    SeuilAlerte = (int)numSeuilAlerte.Value,
                    IdCategorie = (int)cmbCategorie.SelectedValue,
                    IdFournisseur = (int)cmbFournisseur.SelectedValue
                };

                int id = _produitBLL.AddProduit(nouveauProduit);
                MessageBox.Show($"Le produit '{nouveauProduit.Nom}' a été ajouté avec succès (ID: {id}).", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ViderFormulaire();
                ChargerProduits();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'ajout :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnModifier_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_produitIdSelection.HasValue) return;
                if (!ValiderFormulaire()) return;

                Produit produit = new Produit
                {
                    IdProduit = _produitIdSelection.Value,
                    Reference = txtReference.Text.Trim(),
                    Nom = txtNom.Text.Trim(),
                    Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim(),
                    PrixUnitaire = numPrixUnitaire.Value,
                    QuantiteStock = (int)numQuantiteStock.Value,
                    SeuilAlerte = (int)numSeuilAlerte.Value,
                    IdCategorie = (int)cmbCategorie.SelectedValue,
                    IdFournisseur = (int)cmbFournisseur.SelectedValue
                };

                bool succes = _produitBLL.UpdateProduit(produit);
                if (succes)
                {
                    MessageBox.Show($"Le produit '{produit.Nom}' a été modifié avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ViderFormulaire();
                    ChargerProduits();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la modification :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_produitIdSelection.HasValue) return;

                DialogResult confirmation = MessageBox.Show($"Êtes-vous sûr de vouloir supprimer le produit '{txtNom.Text}' ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmation == DialogResult.Yes)
                {
                    bool succes = _produitBLL.DeleteProduit(_produitIdSelection.Value);
                    if (succes)
                    {
                        MessageBox.Show("Le produit a été supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ViderFormulaire();
                        ChargerProduits();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la suppression :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValiderFormulaire()
        {
            if (string.IsNullOrWhiteSpace(txtReference.Text))
            {
                MessageBox.Show("La référence du produit est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtReference.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                MessageBox.Show("Le nom du produit est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNom.Focus();
                return false;
            }

            if (cmbCategorie.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner une catégorie.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategorie.Focus();
                return false;
            }

            if (cmbFournisseur.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un fournisseur.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbFournisseur.Focus();
                return false;
            }

            return true;
        }

        private void ViderFormulaire()
        {
            txtReference.Clear();
            txtNom.Clear();
            txtDescription.Clear();
            numPrixUnitaire.Value = 0;
            numQuantiteStock.Value = 0;
            numSeuilAlerte.Value = 10;
            cmbCategorie.SelectedIndex = -1;
            cmbFournisseur.SelectedIndex = -1;
            _produitIdSelection = null;
            btnModifier.Enabled = false;
            btnSupprimer.Enabled = false;
            btnAjouter.Text = "➕ Ajouter";
            dgvProduits.ClearSelection();
        }
    }
}
