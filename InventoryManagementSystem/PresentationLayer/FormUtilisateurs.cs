using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using BusinessLogicLayer;
using DataAccessLayer.Entities;

namespace PresentationLayer
{
    /// <summary>
    /// Formulaire de gestion des Utilisateurs - Architecture 3-tiers
    /// Réservé aux Administrateurs
    /// Couche Présentation
    /// </summary>
    public partial class FormUtilisateurs : Form
    {
        private readonly UtilisateurBLL _utilisateurBLL;
        private readonly Utilisateur _utilisateurConnecte;

        // Contrôles
        private DataGridView dgvUtilisateurs;
        private TextBox txtUsername;
        private TextBox txtNom;
        private TextBox txtPrenom;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private ComboBox cmbRole;
        private CheckBox chkActif;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnResetPassword;
        private Button btnSupprimer;
        private Button btnRafraichir;
        private Panel panelPassword;

        private int? _utilisateurIdSelection = null;

        public FormUtilisateurs(Utilisateur utilisateur)
        {
            InitializeComponent();
            _utilisateurConnecte = utilisateur ?? throw new ArgumentNullException(nameof(utilisateur));

            // Vérification des droits
            if (_utilisateurConnecte.Role != "Admin")
            {
                MessageBox.Show("Accès réservé aux administrateurs uniquement.",
                    "Accès refusé",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            _utilisateurBLL = new UtilisateurBLL();
            InitializeCustomComponents();
            ChargerUtilisateurs();
        }

        private void InitializeCustomComponents()
        {
            // Configuration du formulaire
            this.Text = "Gestion des Utilisateurs [ADMIN]";
            this.Size = new Size(1150, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // ===== AVERTISSEMENT ADMIN =====
            Panel panelWarning = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(1090, 50),
                BackColor = Color.FromArgb(255, 243, 224),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblWarning = new Label
            {
                Text = "⚠️ ADMINISTRATION : Cette section est réservée aux administrateurs. Soyez prudent lors de la modification des utilisateurs.",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(230, 81, 0),
                Location = new Point(15, 15),
                AutoSize = true
            };

            panelWarning.Controls.Add(lblWarning);

            // ===== PANEL SUPÉRIEUR - ACTIONS =====
            Panel panelActions = new Panel
            {
                Location = new Point(20, 90),
                Size = new Size(1090, 60),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTitre = new Label
            {
                Text = "👥 Liste des Utilisateurs",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 150, 243),
                Location = new Point(15, 18),
                AutoSize = true
            };

            btnRafraichir = new Button
            {
                Text = "🔄 Rafraîchir",
                Location = new Point(950, 12),
                Size = new Size(120, 35),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRafraichir.FlatAppearance.BorderSize = 0;
            btnRafraichir.Click += (s, e) => ChargerUtilisateurs();

            panelActions.Controls.AddRange(new Control[] { lblTitre, btnRafraichir });

            // ===== DATAGRIDVIEW - LISTE DES UTILISATEURS =====
            dgvUtilisateurs = new DataGridView
            {
                Location = new Point(20, 170),
                Size = new Size(700, 480),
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

            dgvUtilisateurs.SelectionChanged += DgvUtilisateurs_SelectionChanged;

            // Définition des colonnes
            dgvUtilisateurs.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "IdUtilisateur", HeaderText = "ID", DataPropertyName = "IdUtilisateur", Width = 50, Visible = false },
                new DataGridViewTextBoxColumn { Name = "Username", HeaderText = "Nom d'utilisateur", DataPropertyName = "Username", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "Nom", HeaderText = "Nom", DataPropertyName = "Nom", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "Prenom", HeaderText = "Prénom", DataPropertyName = "Prenom", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "Email", HeaderText = "Email", DataPropertyName = "Email", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "Role", HeaderText = "Rôle", DataPropertyName = "Role", Width = 100 },
                new DataGridViewCheckBoxColumn { Name = "Actif", HeaderText = "Actif", DataPropertyName = "Actif", Width = 60 },
                new DataGridViewTextBoxColumn
                {
                    Name = "DateCreation",
                    HeaderText = "Date de création",
                    DataPropertyName = "DateCreation",
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" },
                    Width = 120
                }
            });

            // Style du header
            dgvUtilisateurs.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 150, 243);
            dgvUtilisateurs.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUtilisateurs.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvUtilisateurs.ColumnHeadersHeight = 35;
            dgvUtilisateurs.EnableHeadersVisualStyles = false;
            dgvUtilisateurs.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvUtilisateurs.CellFormatting += DgvUtilisateurs_CellFormatting;

            // ===== PANEL FORMULAIRE - DROITE =====
            Panel panelFormulaire = new Panel
            {
                Location = new Point(740, 170),
                Size = new Size(370, 480),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true
            };

            int yPos = 15;

            Label lblTitreForm = new Label
            {
                Text = "📝 Formulaire Utilisateur",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 150, 243),
                Location = new Point(15, yPos),
                AutoSize = true
            };
            yPos += 45;

            // Username
            Label lblUsername = new Label { Text = "Nom d'utilisateur *", Font = new Font("Segoe UI", 9), Location = new Point(15, yPos), AutoSize = true };
            yPos += 20;
            txtUsername = new TextBox { Location = new Point(15, yPos), Size = new Size(330, 25), Font = new Font("Segoe UI", 10), MaxLength = 50 };
            yPos += 35;

            // Nom
            Label lblNom = new Label { Text = "Nom *", Font = new Font("Segoe UI", 9), Location = new Point(15, yPos), AutoSize = true };
            yPos += 20;
            txtNom = new TextBox { Location = new Point(15, yPos), Size = new Size(330, 25), Font = new Font("Segoe UI", 10), MaxLength = 100 };
            yPos += 35;

            // Prénom
            Label lblPrenom = new Label { Text = "Prénom *", Font = new Font("Segoe UI", 9), Location = new Point(15, yPos), AutoSize = true };
            yPos += 20;
            txtPrenom = new TextBox { Location = new Point(15, yPos), Size = new Size(330, 25), Font = new Font("Segoe UI", 10), MaxLength = 100 };
            yPos += 35;

            // Email
            Label lblEmail = new Label { Text = "Email", Font = new Font("Segoe UI", 9), Location = new Point(15, yPos), AutoSize = true };
            yPos += 20;
            txtEmail = new TextBox { Location = new Point(15, yPos), Size = new Size(330, 25), Font = new Font("Segoe UI", 10), MaxLength = 100 };
            yPos += 35;

            // Rôle
            Label lblRole = new Label { Text = "Rôle *", Font = new Font("Segoe UI", 9), Location = new Point(15, yPos), AutoSize = true };
            yPos += 20;
            cmbRole = new ComboBox { Location = new Point(15, yPos), Size = new Size(330, 25), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new string[] { "Admin", "Gestionnaire", "Utilisateur" });
            yPos += 35;

            // Actif
            chkActif = new CheckBox
            {
                Text = "Compte actif",
                Font = new Font("Segoe UI", 10),
                Location = new Point(15, yPos),
                AutoSize = true,
                Checked = true
            };
            yPos += 35;

            // ===== PANEL MOT DE PASSE =====
            panelPassword = new Panel
            {
                Location = new Point(15, yPos),
                Size = new Size(330, 120),
                BackColor = Color.FromArgb(245, 245, 245),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblPasswordTitle = new Label
            {
                Text = "🔐 Mot de passe (nouveau utilisateur)",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 150, 243),
                Location = new Point(10, 10),
                AutoSize = true
            };

            Label lblPassword = new Label { Text = "Mot de passe *", Font = new Font("Segoe UI", 8), Location = new Point(10, 40), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(10, 58), Size = new Size(310, 22), Font = new Font("Segoe UI", 9), UseSystemPasswordChar = true, MaxLength = 50 };

            Label lblConfirmPassword = new Label { Text = "Confirmer *", Font = new Font("Segoe UI", 8), Location = new Point(10, 85), AutoSize = true };
            txtConfirmPassword = new TextBox { Location = new Point(10, 103), Size = new Size(310, 22), Font = new Font("Segoe UI", 9), UseSystemPasswordChar = true };

            panelPassword.Controls.AddRange(new Control[] { lblPasswordTitle, lblPassword, txtPassword, lblConfirmPassword, txtConfirmPassword });
            yPos += 135;

            // Boutons d'action
            btnAjouter = new Button
            {
                Text = "➕ Ajouter l'utilisateur",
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
                Size = new Size(160, 38),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(255, 152, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnModifier.FlatAppearance.BorderSize = 0;
            btnModifier.Click += BtnModifier_Click;

            btnResetPassword = new Button
            {
                Text = "🔑 Réinit. MDP",
                Location = new Point(185, yPos),
                Size = new Size(160, 38),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(156, 39, 176),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnResetPassword.FlatAppearance.BorderSize = 0;
            btnResetPassword.Click += BtnResetPassword_Click;
            yPos += 48;

            btnSupprimer = new Button
            {
                Text = "🗑️ Supprimer",
                Location = new Point(15, yPos),
                Size = new Size(330, 38),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnSupprimer.FlatAppearance.BorderSize = 0;
            btnSupprimer.Click += BtnSupprimer_Click;
            yPos += 48;

            Label lblNote = new Label
            {
                Text = "* Champs obligatoires\n⚠️ Minimum 6 caractères pour le mot de passe",
                Font = new Font("Segoe UI", 7, FontStyle.Italic),
                ForeColor = Color.Gray,
                Location = new Point(15, yPos),
                AutoSize = true
            };

            panelFormulaire.Controls.AddRange(new Control[]
            {
                lblTitreForm,
                lblUsername, txtUsername,
                lblNom, txtNom,
                lblPrenom, txtPrenom,
                lblEmail, txtEmail,
                lblRole, cmbRole,
                chkActif,
                panelPassword,
                btnAjouter, btnModifier, btnResetPassword, btnSupprimer,
                lblNote
            });

            // Ajout des contrôles au formulaire
            this.Controls.AddRange(new Control[]
            {
                panelWarning,
                panelActions,
                dgvUtilisateurs,
                panelFormulaire
            });
        }

        private void ChargerUtilisateurs()
        {
            try
            {
                List<Utilisateur> utilisateurs = _utilisateurBLL.GetAllUtilisateurs();
                dgvUtilisateurs.DataSource = utilisateurs;
                this.Text = $"Gestion des Utilisateurs [ADMIN] ({utilisateurs.Count} utilisateur(s))";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des utilisateurs :\n{ex.Message}",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DgvUtilisateurs_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvUtilisateurs.Columns[e.ColumnIndex].Name == "Role" && e.RowIndex >= 0)
            {
                string role = e.Value?.ToString();
                if (role == "Admin")
                    e.CellStyle.ForeColor = Color.FromArgb(244, 67, 54);
                else if (role == "Gestionnaire")
                    e.CellStyle.ForeColor = Color.FromArgb(255, 152, 0);
                else
                    e.CellStyle.ForeColor = Color.FromArgb(33, 150, 243);
            }
        }

        private void DgvUtilisateurs_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUtilisateurs.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvUtilisateurs.SelectedRows[0];
                _utilisateurIdSelection = Convert.ToInt32(row.Cells["IdUtilisateur"].Value);

                txtUsername.Text = row.Cells["Username"].Value?.ToString();
                txtNom.Text = row.Cells["Nom"].Value?.ToString();
                txtPrenom.Text = row.Cells["Prenom"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
                cmbRole.SelectedItem = row.Cells["Role"].Value?.ToString();
                chkActif.Checked = Convert.ToBoolean(row.Cells["Actif"].Value);

                panelPassword.Visible = false;
                btnModifier.Enabled = true;
                btnResetPassword.Enabled = true;
                btnSupprimer.Enabled = (_utilisateurIdSelection.Value != _utilisateurConnecte.IdUtilisateur);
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
                if (!ValiderFormulaire(true)) return;

                if (txtPassword.Text != txtConfirmPassword.Text)
                {
                    MessageBox.Show("Les mots de passe ne correspondent pas.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtConfirmPassword.Focus();
                    return;
                }

                Utilisateur nouvelUtilisateur = new Utilisateur
                {
                    Username = txtUsername.Text.Trim(),
                    Nom = txtNom.Text.Trim(),
                    Prenom = txtPrenom.Text.Trim(),
                    Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                    Role = cmbRole.SelectedItem.ToString(),
                    Actif = chkActif.Checked
                };

                int id = _utilisateurBLL.AddUtilisateur(nouvelUtilisateur, txtPassword.Text);

                MessageBox.Show($"L'utilisateur '{nouvelUtilisateur.Username}' a été créé avec succès (ID: {id}).",
                    "Succès",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ViderFormulaire();
                ChargerUtilisateurs();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Nom d'utilisateur existant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                if (!_utilisateurIdSelection.HasValue) return;
                if (!ValiderFormulaire(false)) return;

                Utilisateur utilisateur = new Utilisateur
                {
                    IdUtilisateur = _utilisateurIdSelection.Value,
                    Username = txtUsername.Text.Trim(),
                    Nom = txtNom.Text.Trim(),
                    Prenom = txtPrenom.Text.Trim(),
                    Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                    Role = cmbRole.SelectedItem.ToString(),
                    Actif = chkActif.Checked
                };

                bool succes = _utilisateurBLL.UpdateUtilisateur(utilisateur);

                if (succes)
                {
                    MessageBox.Show($"L'utilisateur '{utilisateur.Username}' a été modifié avec succès.",
                        "Succès",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ViderFormulaire();
                    ChargerUtilisateurs();
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Nom d'utilisateur existant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la modification :\n{ex.Message}",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnResetPassword_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_utilisateurIdSelection.HasValue) return;

                // Demander le nouveau mot de passe
                using (var formPassword = new Form())
                {
                    formPassword.Text = "Réinitialiser le mot de passe";
                    formPassword.Size = new Size(400, 220);
                    formPassword.StartPosition = FormStartPosition.CenterParent;
                    formPassword.FormBorderStyle = FormBorderStyle.FixedDialog;
                    formPassword.MaximizeBox = false;
                    formPassword.MinimizeBox = false;

                    Label lblInfo = new Label { Text = $"Réinitialiser le mot de passe de : {txtUsername.Text}", Location = new Point(20, 20), Size = new Size(350, 20) };
                    Label lblNewPass = new Label { Text = "Nouveau mot de passe :", Location = new Point(20, 60), AutoSize = true };
                    TextBox txtNewPass = new TextBox { Location = new Point(20, 85), Size = new Size(340, 25), UseSystemPasswordChar = true };
                    Label lblConfirm = new Label { Text = "Confirmer :", Location = new Point(20, 120), AutoSize = true };
                    TextBox txtConfirm = new TextBox { Location = new Point(20, 145), Size = new Size(340, 25), UseSystemPasswordChar = true };

                    Button btnOk = new Button { Text = "✔️ Réinitialiser", Location = new Point(150, 185), Size = new Size(120, 30), DialogResult = DialogResult.OK };
                    Button btnCancel = new Button { Text = "❌ Annuler", Location = new Point(280, 185), Size = new Size(80, 30), DialogResult = DialogResult.Cancel };

                    formPassword.Controls.AddRange(new Control[] { lblInfo, lblNewPass, txtNewPass, lblConfirm, txtConfirm, btnOk, btnCancel });
                    formPassword.AcceptButton = btnOk;
                    formPassword.CancelButton = btnCancel;

                    if (formPassword.ShowDialog() == DialogResult.OK)
                    {
                        if (string.IsNullOrWhiteSpace(txtNewPass.Text) || txtNewPass.Text.Length < 6)
                        {
                            MessageBox.Show("Le mot de passe doit contenir au moins 6 caractères.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        if (txtNewPass.Text != txtConfirm.Text)
                        {
                            MessageBox.Show("Les mots de passe ne correspondent pas.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        bool succes = _utilisateurBLL.ResetPassword(_utilisateurIdSelection.Value, txtNewPass.Text);

                        if (succes)
                        {
                            MessageBox.Show($"Le mot de passe de '{txtUsername.Text}' a été réinitialisé avec succès.",
                                "Succès",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la réinitialisation :\n{ex.Message}",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_utilisateurIdSelection.HasValue) return;

                if (_utilisateurIdSelection.Value == _utilisateurConnecte.IdUtilisateur)
                {
                    MessageBox.Show("Vous ne pouvez pas supprimer votre propre compte.",
                        "Opération interdite",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirmation = MessageBox.Show(
                    $"Êtes-vous sûr de vouloir supprimer l'utilisateur '{txtUsername.Text}' ?\n\n" +
                    "Cette action est irréversible.",
                    "Confirmation de suppression",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmation == DialogResult.Yes)
                {
                    bool succes = _utilisateurBLL.DeleteUtilisateur(_utilisateurIdSelection.Value);

                    if (succes)
                    {
                        MessageBox.Show($"L'utilisateur '{txtUsername.Text}' a été supprimé avec succès.",
                            "Succès",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        ViderFormulaire();
                        ChargerUtilisateurs();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la suppression :\n{ex.Message}",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool ValiderFormulaire(bool nouveauUtilisateur)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Le nom d'utilisateur est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                MessageBox.Show("Le nom est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNom.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                MessageBox.Show("Le prénom est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrenom.Focus();
                return false;
            }

            if (cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un rôle.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRole.Focus();
                return false;
            }

            if (nouveauUtilisateur)
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Le mot de passe est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return false;
                }

                if (txtPassword.Text.Length < 6)
                {
                    MessageBox.Show("Le mot de passe doit contenir au moins 6 caractères.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return false;
                }
            }

            return true;
        }

        private void ViderFormulaire()
        {
            txtUsername.Clear();
            txtNom.Clear();
            txtPrenom.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            cmbRole.SelectedIndex = -1;
            chkActif.Checked = true;
            _utilisateurIdSelection = null;
            panelPassword.Visible = true;
            btnModifier.Enabled = false;
            btnResetPassword.Enabled = false;
            btnSupprimer.Enabled = false;
            btnAjouter.Text = "➕ Ajouter l'utilisateur";
            dgvUtilisateurs.ClearSelection();
        }
    }
}
