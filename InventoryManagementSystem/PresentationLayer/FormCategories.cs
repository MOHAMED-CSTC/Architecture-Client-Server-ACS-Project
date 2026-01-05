using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using BusinessLogicLayer;
using DataAccessLayer.Entities;

namespace PresentationLayer
{
    /// <summary>
    /// Formulaire de gestion des Catégories - Architecture 3-tiers
    /// Couche Présentation
    /// </summary>
    public partial class FormCategories : Form
    {
        private readonly CategorieBLL _categorieBLL;
        private readonly Utilisateur _utilisateurConnecte;

        // Contrôles
        private DataGridView dgvCategories;
        private TextBox txtNom;
        private TextBox txtDescription;
        private TextBox txtRecherche;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnSupprimer;
        private Button btnRafraichir;

        private int? _categorieIdSelection = null;

        public FormCategories(Utilisateur utilisateur)
        {
            InitializeComponent();
            _utilisateurConnecte = utilisateur ?? throw new ArgumentNullException(nameof(utilisateur));
            _categorieBLL = new CategorieBLL();

            InitializeCustomComponents();
            ChargerCategories();
        }

        private void InitializeCustomComponents()
        {
            // Configuration du formulaire
            this.Text = "Gestion des Catégories";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // ===== PANEL SUPÉRIEUR - RECHERCHE =====
            Panel panelRecherche = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(940, 60),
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

            btnRafraichir = new Button
            {
                Text = "🔄 Rafraîchir",
                Location = new Point(800, 12),
                Size = new Size(120, 35),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRafraichir.FlatAppearance.BorderSize = 0;
            btnRafraichir.Click += (s, e) => ChargerCategories();

            panelRecherche.Controls.AddRange(new Control[]
            {
                lblRecherche, txtRecherche, btnRafraichir
            });

            // ===== DATAGRIDVIEW - LISTE DES CATÉGORIES =====
            dgvCategories = new DataGridView
            {
                Location = new Point(20, 100),
                Size = new Size(580, 500),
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

            dgvCategories.SelectionChanged += DgvCategories_SelectionChanged;

            // Définition des colonnes
            dgvCategories.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn
                {
                    Name = "IdCategorie",
                    HeaderText = "ID",
                    DataPropertyName = "IdCategorie",
                    Width = 50,
                    Visible = false
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Nom",
                    HeaderText = "Nom de la Catégorie",
                    DataPropertyName = "Nom",
                    Width = 200
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Description",
                    HeaderText = "Description",
                    DataPropertyName = "Description",
                    Width = 250
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "DateCreation",
                    HeaderText = "Date de Création",
                    DataPropertyName = "DateCreation",
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" },
                    Width = 120
                }
            });

            // Style du header
            dgvCategories.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 150, 243);
            dgvCategories.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCategories.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvCategories.ColumnHeadersHeight = 35;
            dgvCategories.EnableHeadersVisualStyles = false;

            // Alternance de couleurs des lignes
            dgvCategories.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);

            // ===== PANEL FORMULAIRE - DROITE =====
            Panel panelFormulaire = new Panel
            {
                Location = new Point(620, 100),
                Size = new Size(340, 500),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTitreForm = new Label
            {
                Text = "📝 Formulaire Catégorie",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 150, 243),
                Location = new Point(15, 15),
                AutoSize = true
            };

            // Champ Nom
            Label lblNom = new Label
            {
                Text = "Nom de la catégorie *",
                Font = new Font("Segoe UI", 10),
                Location = new Point(15, 70),
                AutoSize = true
            };

            txtNom = new TextBox
            {
                Location = new Point(15, 95),
                Size = new Size(310, 25),
                Font = new Font("Segoe UI", 10),
                MaxLength = 100
            };

            // Champ Description
            Label lblDescription = new Label
            {
                Text = "Description",
                Font = new Font("Segoe UI", 10),
                Location = new Point(15, 140),
                AutoSize = true
            };

            txtDescription = new TextBox
            {
                Location = new Point(15, 165),
                Size = new Size(310, 80),
                Font = new Font("Segoe UI", 10),
                Multiline = true,
                MaxLength = 500,
                ScrollBars = ScrollBars.Vertical
            };

            // Boutons d'action
            btnAjouter = new Button
            {
                Text = "➕ Ajouter",
                Location = new Point(15, 270),
                Size = new Size(310, 45),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAjouter.FlatAppearance.BorderSize = 0;
            btnAjouter.Click += BtnAjouter_Click;

            btnModifier = new Button
            {
                Text = "✏️ Modifier",
                Location = new Point(15, 330),
                Size = new Size(310, 45),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(255, 152, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnModifier.FlatAppearance.BorderSize = 0;
            btnModifier.Click += BtnModifier_Click;

            btnSupprimer = new Button
            {
                Text = "🗑️ Supprimer",
                Location = new Point(15, 390),
                Size = new Size(310, 45),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnSupprimer.FlatAppearance.BorderSize = 0;
            btnSupprimer.Click += BtnSupprimer_Click;

            // Note
            Label lblNote = new Label
            {
                Text = "* Champ obligatoire",
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = Color.Gray,
                Location = new Point(15, 450),
                AutoSize = true
            };

            panelFormulaire.Controls.AddRange(new Control[]
            {
                lblTitreForm,
                lblNom, txtNom,
                lblDescription, txtDescription,
                btnAjouter, btnModifier, btnSupprimer,
                lblNote
            });

            // Ajout des contrôles au formulaire
            this.Controls.AddRange(new Control[]
            {
                panelRecherche,
                dgvCategories,
                panelFormulaire
            });
        }

        private void ChargerCategories()
        {
            try
            {
                List<Categorie> categories = _categorieBLL.GetAllCategories();
                dgvCategories.DataSource = categories;

                // Actualiser le compteur
                this.Text = $"Gestion des Catégories ({categories.Count} catégorie(s))";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des catégories :\n{ex.Message}",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void TxtRecherche_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string recherche = txtRecherche.Text.Trim();
                List<Categorie> categories = _categorieBLL.SearchCategories(recherche);
                dgvCategories.DataSource = categories;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la recherche :\n{ex.Message}",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DgvCategories_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvCategories.SelectedRows[0];
                _categorieIdSelection = Convert.ToInt32(row.Cells["IdCategorie"].Value);

                txtNom.Text = row.Cells["Nom"].Value?.ToString();
                txtDescription.Text = row.Cells["Description"].Value?.ToString();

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
                // Validation
                if (string.IsNullOrWhiteSpace(txtNom.Text))
                {
                    MessageBox.Show("Le nom de la catégorie est obligatoire.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtNom.Focus();
                    return;
                }

                // Créer l'objet Catégorie
                Categorie nouvelleCategorie = new Categorie
                {
                    Nom = txtNom.Text.Trim(),
                    Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim()
                };

                // Appel BLL
                int id = _categorieBLL.AddCategorie(nouvelleCategorie);

                MessageBox.Show($"La catégorie '{nouvelleCategorie.Nom}' a été ajoutée avec succès (ID: {id}).",
                    "Succès",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ViderFormulaire();
                ChargerCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'ajout :\n{ex.Message}",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnModifier_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_categorieIdSelection.HasValue)
                {
                    MessageBox.Show("Veuillez sélectionner une catégorie à modifier.",
                        "Sélection requise",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Validation
                if (string.IsNullOrWhiteSpace(txtNom.Text))
                {
                    MessageBox.Show("Le nom de la catégorie est obligatoire.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtNom.Focus();
                    return;
                }

                // Créer l'objet Catégorie
                Categorie categorie = new Categorie
                {
                    IdCategorie = _categorieIdSelection.Value,
                    Nom = txtNom.Text.Trim(),
                    Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim()
                };

                // Appel BLL
                bool succes = _categorieBLL.UpdateCategorie(categorie);

                if (succes)
                {
                    MessageBox.Show($"La catégorie '{categorie.Nom}' a été modifiée avec succès.",
                        "Succès",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ViderFormulaire();
                    ChargerCategories();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la modification :\n{ex.Message}",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_categorieIdSelection.HasValue)
                {
                    MessageBox.Show("Veuillez sélectionner une catégorie à supprimer.",
                        "Sélection requise",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string nomCategorie = txtNom.Text;

                DialogResult confirmation = MessageBox.Show(
                    $"Êtes-vous sûr de vouloir supprimer la catégorie '{nomCategorie}' ?\n\n" +
                    "Cette action est irréversible.",
                    "Confirmation de suppression",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmation == DialogResult.Yes)
                {
                    bool succes = _categorieBLL.DeleteCategorie(_categorieIdSelection.Value);

                    if (succes)
                    {
                        MessageBox.Show($"La catégorie '{nomCategorie}' a été supprimée avec succès.",
                            "Succès",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        ViderFormulaire();
                        ChargerCategories();
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                // Exception métier (catégorie avec des produits)
                MessageBox.Show(ex.Message,
                    "Suppression impossible",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la suppression :\n{ex.Message}",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ViderFormulaire()
        {
            txtNom.Clear();
            txtDescription.Clear();
            _categorieIdSelection = null;
            btnModifier.Enabled = false;
            btnSupprimer.Enabled = false;
            btnAjouter.Text = "➕ Ajouter";
            dgvCategories.ClearSelection();
        }
    }
}
