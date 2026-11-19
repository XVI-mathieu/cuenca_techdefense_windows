using System;
using System.Data;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace cuenca_techdefense
{
    /// <summary>Gestion des utilisateurs et de leurs rôles (réservé aux administrateurs).</summary>
    public partial class FrmListeUtilisateurs : FormTD
    {
        #region Initialisation

        /// <summary>Construit le formulaire (l'apparence vient du Designer et de FormTD).</summary>
        public FrmListeUtilisateurs()
        {
            InitializeComponent();
        }

        /// <summary>Chargement du formulaire : connexion à la base puis affichage des données.</summary>
        private void FrmListeUtilisateurs_Load(object sender, EventArgs e)
        {
            GestionBoutique.seConnecter();
            ChargerUtilisateurs();
        }

        #endregion

        #region Chargement et affichage

        /// <summary>Charge utilisateurs depuis la base de données et met à jour l'écran.</summary>
        private void ChargerUtilisateurs()
        {
            dgvListeUtilisateurs.DataSource = GestionUtilisateursAdmin.getTuples();
            txtLogin.Clear();
            txtEmail.Clear();
            chkIsAdmin.Checked = false;
            btnPromouvoir.Enabled = false;
            btnRetirerAdmin.Enabled = false;
            btnSupprimer.Enabled = false;
            btnReinitialiseMdp.Enabled = false;
        }

        #endregion

        #region Événements des contrôles

        // Appliquer le rôle choisi (met aussi isAdmin à jour pour le site web)
        /// <summary>Clic sur le bouton « appliquer role ».</summary>
        private void btnAppliquerRole_Click(object sender, EventArgs e)
        {
            int id = GetSelectedId();
            if (id < 0 || cbRole.SelectedItem == null) return;
            try
            {
                GestionUtilisateursAdmin.changerRole(id, cbRole.SelectedItem.ToString());
                GestionInterface.afficherSucces("Rôle mis à jour : " + cbRole.SelectedItem + ".");
                ChargerUtilisateurs();
            }
            catch (Exception ex)
            {
                GestionInterface.afficherErreur(ex);
            }
        }

        /// <summary>Changement de sélection dans la grille « liste utilisateurs ».</summary>
        private void dgvListeUtilisateurs_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvListeUtilisateurs.CurrentRow == null) return;
            DataGridViewRow row = dgvListeUtilisateurs.CurrentRow;

            txtLogin.Text   = row.Cells["login"].Value?.ToString() ?? "";
            txtEmail.Text   = row.Cells["email"].Value?.ToString() ?? "";
            bool isAdmin    = Convert.ToInt32(row.Cells["isAdmin"].Value) == 1;
            chkIsAdmin.Checked = isAdmin;
            if (row.Cells["role"] != null && row.Cells["role"].Value != null) cbRole.SelectedItem = row.Cells["role"].Value.ToString();

            btnPromouvoir.Enabled      = !isAdmin;
            btnRetirerAdmin.Enabled    = isAdmin;
            btnSupprimer.Enabled       = true;
            btnReinitialiseMdp.Enabled = true;
        }

        /// <summary>Clic sur le bouton « promouvoir ».</summary>
        private void btnPromouvoir_Click(object sender, EventArgs e)
        {
            int id = GetSelectedId();
            if (id < 0) return;
            if (!GestionInterface.confirmer("Donner les droits admin à cet utilisateur ?")) return;
            try
            {
                GestionUtilisateursAdmin.promouvoirAdmin(id);
                GestionInterface.afficherSucces("Utilisateur promu administrateur.");
                ChargerUtilisateurs();
            }
            catch (Exception ex)
            {
                GestionInterface.afficherErreur(ex);
            }
        }

        /// <summary>Clic sur le bouton « retirer admin ».</summary>
        private void btnRetirerAdmin_Click(object sender, EventArgs e)
        {
            int id = GetSelectedId();
            if (id < 0) return;
            if (!GestionInterface.confirmer("Retirer les droits admin de cet utilisateur ?")) return;
            try
            {
                GestionUtilisateursAdmin.retirerAdmin(id);
                GestionInterface.afficherSucces("Droits admin retirés.");
                ChargerUtilisateurs();
            }
            catch (Exception ex)
            {
                GestionInterface.afficherErreur(ex);
            }
        }

        /// <summary>Clic sur le bouton « supprimer ».</summary>
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            int id = GetSelectedId();
            if (id < 0) return;
            if (!GestionInterface.confirmer("Supprimer cet utilisateur définitivement ?")) return;
            try
            {
                GestionUtilisateursAdmin.supprimer(id);
                GestionInterface.afficherSucces("Utilisateur supprimé.");
                ChargerUtilisateurs();
            }
            catch (Exception ex)
            {
                GestionInterface.afficherErreur(ex);
            }
        }

        /// <summary>Clic sur le bouton « reinitialise mdp ».</summary>
        private void btnReinitialiseMdp_Click(object sender, EventArgs e)
        {
            int id = GetSelectedId();
            if (id < 0) return;

            // Boîte de saisie native WinForms (pas de dépendance Microsoft.VisualBasic)
            string nouveauMdp = "";
            using (Form dlg = new Form())
            {
                dlg.Text            = "Réinitialiser le mot de passe";
                dlg.Width           = 380;
                dlg.Height          = 150;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition   = FormStartPosition.CenterParent;
                dlg.MaximizeBox     = false;
                dlg.MinimizeBox     = false;

                Label lbl = new Label  { Text = "Nouveau mot de passe :", Left = 10, Top = 20, Width = 200 };
                TextBox txt = new TextBox { Left = 10, Top = 45, Width = 340, UseSystemPasswordChar = true };
                Button ok  = new Button { Text = "Valider",  Left = 180, Top = 75, Width = 80, DialogResult = DialogResult.OK };
                Button ann = new Button { Text = "Annuler", Left = 270, Top = 75, Width = 80, DialogResult = DialogResult.Cancel };
                dlg.Controls.AddRange(new System.Windows.Forms.Control[] { lbl, txt, ok, ann });
                dlg.AcceptButton = ok;
                dlg.CancelButton = ann;

                if (dlg.ShowDialog() != DialogResult.OK) return;
                nouveauMdp = txt.Text;
            }

            if (string.IsNullOrWhiteSpace(nouveauMdp)) return;

            try
            {
                GestionUtilisateursAdmin.reinitialiserMotDePasse(id, nouveauMdp);
                GestionInterface.afficherSucces("Mot de passe réinitialisé avec succès.");
            }
            catch (Exception ex)
            {
                GestionInterface.afficherErreur(ex);
            }
        }

        /// <summary>Clic sur le bouton « actualiser ».</summary>
        private void btnActualiser_Click(object sender, EventArgs e)
        {
            ChargerUtilisateurs();
        }

        #endregion

        #region Méthodes

        /// <summary>Get selected id.</summary>
        private int GetSelectedId()
        {
            if (dgvListeUtilisateurs.CurrentRow == null) return -1;
            return Convert.ToInt32(dgvListeUtilisateurs.CurrentRow.Cells["id"].Value);
        }

        #endregion
    }
}
