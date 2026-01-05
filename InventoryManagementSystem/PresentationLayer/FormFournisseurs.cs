using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using BusinessLogicLayer;
using DataAccessLayer.Entities;

namespace PresentationLayer
{
    /// <summary>
    /// Formulaire de gestion des Fournisseurs - Architecture 3-tiers
    /// Couche Présentation
    /// </summary>
    public partial class FormFournisseurs : Form
    {
        private readonly FournisseurBLL _fournisseurBLL;
        private readonly Utilisateur _utilisateurConnecte;

        // Contrôles
        private DataGridView dgvFournisseurs;
        private TextBox txtNom;
        private TextBox txtAdresse;
        private TextBox txtTelephone;
        private TextBox txtEmail;
        private TextBox txtRecherche;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnSupprimer;
        private Button btnRafraichir;

        private int? _fournisseurIdSelection = null;

        public FormFournisseurs(Utilisateur utilisateur)
        {
            InitializeComponent();
            _utilisateurConnecte = utilisateur ?? throw new ArgumentNullException(nameof(utilisateur));
            _fournisseurBLL = new FournisseurBLL();

            InitializeCustomComponents();
            ChargerFournisseurs();
        }

        private void InitializeCustomComponents()
        {
            // Configuration du formulaire
            this.Text = "Gestion des Fournisseurs";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // ===== PANEL SUPÉRIEUR - RECHERCHE =====
            Panel panelRecherche = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(1040, 60),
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
                Size = new Size(350, 25),
                Font = new Font("Segoe UI", 10)
            };
            txtRecherche.TextChanged += TxtRecherche_TextChanged;

            btnRafraichir = new Button
            {
                Text = "🔄 Rafraîchir",
                Location = new Point(900, 12),
                Size = new Size(120, 35),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRafraichir.FlatAppearance.BorderSize = 0;
            btnRafraichir.Click += (s, e) => ChargerFournisseurs();

            panelRecherche.Controls.AddRange(new Control[]
            {
                lblRecherche, txtRecherche, btnRafraichir
            });

            // ===== DATAGRIDVIEW - LISTE DES FOURNISSEURS =====
            dgvFournisseurs = new DataGridView
            {
                Location = new Point(20, 100),
                Size = new Size(680, 540),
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

            dgvFournisseurs.SelectionChanged += DgvFournisseurs_SelectionChanged;

            // Définition des colonnes
            dgvFournisseurs.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn
                {
                    Name = "IdFournisseur",
                    HeaderText = "ID",
                    DataPropertyName = "IdFournisseur",
                    Width = 50,
                    Visible = false
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Nom",
                    HeaderText = "Nom du Fournisseur",
                    DataPropertyName = "Nom",
                    Width = 180
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Adresse",
                    HeaderText = "Adresse",
                    DataPropertyName = "Adresse",
                    Width = 180
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Telephone",
                    HeaderText = "Téléphone",
                    DataPropertyName = "Telephone",
                    Width = 120
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Email",
                    HeaderText = "Email",
                    DataPropertyName = "Email",
                    Width = 180
                }
            });

            // Style du header
            dgvFournisseurs.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 150, 243);
            dgvFournisseurs.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFournisseurs.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvFournisseurs.ColumnHeadersHeight = 35;
            dgvFournisseurs.EnableHeadersVisualStyles = false;

            // Alternance de couleurs des lignes
            dgvFournisseurs.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);

            // ===== PANEL FORMULAIRE - DROITE =====
            Panel panelFormulaire = new Panel
            {
                Location = new Point(720, 100),
                Size = new Size(340, 540),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTitreForm = new Label
            {
                Text = "📝 Formulaire Fournisseur",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 150, 243),
                Location = new Point(15, 15),
                AutoSize = true
            };

            // Champ Nom
            Label lblNom = new Label
            {
                Text = "Nom du fournisseur *",
                Font = new Font("Segoe UI", 9),
                Location = new Point(15, 60),
                AutoSize = true
            };

            txtNom = new TextBox
            {
                Location = new Point(15, 82),
                Size = new Size(310, 25),
                Font = new Font("Segoe UI", 10),
                MaxLength = 150
            };

            // Champ Adresse
            Label lblAdresse = new Label
            {
                Text = "Adresse",
                Font = new Font("Segoe UI", 9),
                Location = new Point(15, 120),
                AutoSize = true
            };

            txtAdresse = new TextBox
            {
                Location = new Point(15, 142),
                Size = new Size(310, 60),
                Font = new Font("Segoe UI", 10),
                Multiline = true,
                MaxLength = 250,
                ScrollBars = ScrollBars.Vertical
            };

            // Champ Téléphone
            Label lblTelephone = new Label
            {
                Text = "Téléphone",
                Font = new Font("Segoe UI", 9),
                Location = new Point(15, 215),
                AutoSize = true
            };

            txtTelephone = new TextBox
            {
                Location = new Point(15, 237),
                Size = new Size(310, 25),
                Font = new Font("Segoe UI", 10),
                MaxLength = 20
            };

            // Champ Email
            Label lblEmail = new Label
            {
                Text = "Email",
                Font = new Font("Segoe UI", 9),
                Location = new Point(15, 275),
                AutoSize = true
            };

            txtEmail = new TextBox
            {
                Location = new Point(15, 297),
                Size = new Size(310, 25),
                Font = new Font("Segoe UI", 10),
                MaxLength = 100
            };

            // Boutons d'action
            btnAjouter = new Button
            {
                Text = "➕ Ajouter",
                Location = new Point(15, 350),
                Size = new Size(310, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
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
                Location = new Point(15, 405),
                Size = new Size(310, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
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
                Location = new Point(15, 460),
                Size = new Size(310, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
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
                Location = new Point(15, 510),
                AutoSize = true
            };

            panelFormulaire.Controls.AddRange(new Control[]
            {
                lblTitreForm,
                lblNom, txtNom,
                lblAdresse, txtAdresse,
                lblTelephone, txtTelephone,
                lblEmail, txtEmail,
                btnAjouter, btnModifier, btnSupprimer,
                lblNote
            });

            // Ajout des contrôles au formulaire
            this.Controls.AddRange(new Control[]
            {
                panelRecherche,
                dgvFournisseurs,
                panelFormulaire
            });
        }

        private void ChargerFournisseurs()
        {
            try
            {
                List<Fournisseur> fournisseurs = _fournisseurBLL.GetAllFournisseurs();
                dgvFournisseurs.DataSource = fournisseurs;

                this.Text = $"Gestion des Fournisseurs ({fournisseurs.Count} fournisseur(s))";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des fournisseurs :\n{ex.Message}",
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
                List<Fournisseur> fournisseurs = _fournisseurBLL.SearchFournisseurs(recherche);
                dgvFournisseurs.DataSource = fournisseurs;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la recherche :\n{ex.Message}",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DgvFournisseurs_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvFournisseurs.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvFournisseurs.SelectedRows[0];
                _fournisseurIdSelection = Convert.ToInt32(row.Cells["IdFournisseur"].Value);

                txtNom.Text = row.Cells["Nom"].Value?.ToString();
                txtAdresse.Text = row.Cells["Adresse"].Value?.ToString();
                txtTelephone.Text = row.Cells["Telephone"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();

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
                    MessageBox.Show("Le nom du fournisseur est obligatoire.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtNom.Focus();
                    return;
                }

                // Créer l'objet Fournisseur
                Fournisseur nouveauFournisseur = new Fournisseur
                {
                    Nom = txtNom.Text.Trim(),
                    Adresse = string.IsNullOrWhiteSpace(txtAdresse.Text) ? null : txtAdresse.Text.Trim(),
                    Telephone = string.IsNullOrWhiteSpace(txtTelephone.Text) ? null : txtTelephone.Text.Trim(),
                    Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim()
                };

                // Appel BLL
                int id = _fournisseurBLL.AddFournisseur(nouveauFournisseur);

                MessageBox.Show($"Le fournisseur '{nouveauFournisseur.Nom}' a été ajouté avec succès (ID: {id}).",
                    "Succès",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ViderFormulaire();
                ChargerFournisseurs();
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
                if (!_fournisseurIdSelection.HasValue)
                {
                    MessageBox.Show("Veuillez sélectionner un fournisseur à modifier.",
                        "Sélection requise",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Validation
                if (string.IsNullOrWhiteSpace(txtNom.Text))
                {
                    MessageBox.Show("Le nom du fournisseur est obligatoire.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtNom.Focus();
                    return;
                }

                // Créer l'objet Fournisseur
                Fournisseur fournisseur = new Fournisseur
                {
                    IdFournisseur = _fournisseurIdSelection.Value,
                    Nom = txtNom.Text.Trim(),
                    Adresse = string.IsNullOrWhiteSpace(txtAdresse.Text) ? null : txtAdresse.Text.Trim(),
                    Telephone = string.IsNullOrWhiteSpace(txtTelephone.Text) ? null : txtTelephone.Text.Trim(),
                    Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim()
                };

                // Appel BLL
                bool succes = _fournisseurBLL.UpdateFournisseur(fournisseur);

                if (succes)
                {
                    MessageBox.Show($"Le fournisseur '{fournisseur.Nom}' a été modifié avec succès.",
                        "Succès",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ViderFormulaire();
                    ChargerFournisseurs();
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
                if (!_fournisseurIdSelection.HasValue)
                {
                    MessageBox.Show("Veuillez sélectionner un fournisseur à supprimer.",
                        "Sélection requise",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string nomFournisseur = txtNom.Text;

                DialogResult confirmation = MessageBox.Show(
                    $"Êtes-vous sûr de vouloir supprimer le fournisseur '{nomFournisseur}' ?\n\n" +
                    "Cette action est irréversible.",
                    "Confirmation de suppression",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmation == DialogResult.Yes)
                {
                    bool succes = _fournisseurBLL.DeleteFournisseur(_fournisseurIdSelection.Value);

                    if (succes)
                    {
                        MessageBox.Show($"Le fournisseur '{nomFournisseur}' a été supprimé avec succès.",
                            "Succès",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        ViderFormulaire();
                        ChargerFournisseurs();
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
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
            txtAdresse.Clear();
            txtTelephone.Clear();
            txtEmail.Clear();
            _fournisseurIdSelection = null;
            btnModifier.Enabled = false;
            btnSupprimer.Enabled = false;
            btnAjouter.Text = "➕ Ajouter";
            dgvFournisseurs.ClearSelection();
        }
    }
}
