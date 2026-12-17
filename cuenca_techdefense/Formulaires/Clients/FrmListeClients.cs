using System;
using System.Data;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace cuenca_techdefense
{
    /// <summary>Liste des clients avec ajout, modification, suppression et accès à leurs commandes.</summary>
    public partial class FrmListeClients : FormTD
    {
        #region Initialisation

        /// <summary>Construit le formulaire (l'apparence vient du Designer et de FormTD).</summary>
        public FrmListeClients()
        {
            InitializeComponent();
            // F5 : relit les clients dans la base (les comptes créés sur le site apparaissent ici)
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.F5) return;
                try { ChargerClients(); } catch (Exception ex) { GestionInterface.afficherErreur(ex); }
            };
        }

        /// <summary>Chargement du formulaire : connexion à la base puis affichage des données.</summary>
        private void FrmListeClients_Load(object sender, EventArgs e)
        {
            GestionBoutique.seConnecter();
            ChargerClients();
        }

        #endregion

        #region Chargement et affichage

        /// <summary>Charge clients depuis la base de données et met à jour l'écran.</summary>
        private void ChargerClients()
        {
            dgvListeClients.DataSource = GestionClients.getTuples();
            GestionInterface.remplirComboBox(cbClients, GestionClients.getPatronymes(), "Patronyme", "id");
            cbClients.Text = "";
            txtNom.Clear();
            txtPrenom.Clear();
        }

        #endregion

        #region Événements des contrôles

        // Commandes du client : appel de la procédure stockée sp_commandes_client
        /// <summary>Clic sur le bouton « commandes client ».</summary>
        private void btnCommandesClient_Click(object sender, EventArgs e)
        {
            if (cbClients.SelectedValue == null)
            {
                GestionInterface.afficherAttention("Sélectionnez un client.");
                return;
            }
            using (FrmCommandesClient frm = new FrmCommandesClient((int)cbClients.SelectedValue, cbClients.Text))
            {
                frm.ShowDialog(this);
            }
        }

        /// <summary>Changement de sélection dans la liste déroulante « clients ».</summary>
        private void cbClients_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int idClient = (int)cbClients.SelectedValue;
                DataRow leClient = GestionClients.getTupleById(idClient);
                txtNom.Text    = leClient[1].ToString();
                txtPrenom.Text = leClient[2].ToString();
                GestionInterface.selectionnerLigneDataGridViewDepuisCombo(cbClients, dgvListeClients);
            }
            catch { }
        }

        /// <summary>Clic sur le bouton « ajouter ».</summary>
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            Form frm = new FrmAjoutClient();
            frm.MdiParent = this.MdiParent;
            frm.FormClosed += (s, ev) => ChargerClients();
            frm.Show();
        }

        /// <summary>Clic sur le bouton « modifier ».</summary>
        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (cbClients.SelectedValue == null)
            {
                GestionInterface.afficherAttention("Sélectionnez un client à modifier.");
                return;
            }
            int id = (int)cbClients.SelectedValue;
            Form frm = new FrmAjoutClient(id);
            frm.MdiParent = this.MdiParent;
            frm.FormClosed += (s, ev) => ChargerClients();
            frm.Show();
        }

        /// <summary>Clic sur le bouton « supprimer ».</summary>
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (cbClients.SelectedValue == null)
            {
                GestionInterface.afficherAttention("Sélectionnez un client à supprimer.");
                return;
            }
            try
            {
                int nbCommandes = GestionClients.getNbCommandes((int)cbClients.SelectedValue);
                string avertissement = nbCommandes > 0
                    ? "Supprimer ce client ?\nSes " + nbCommandes + " commande(s) et son compte de connexion seront aussi supprimés (le stock sera remis à jour)."
                    : "Supprimer ce client ?\nSon compte de connexion éventuel sera aussi supprimé.";
                if (!GestionInterface.confirmer(avertissement))
                    return;
                GestionClients.supprimer((int)cbClients.SelectedValue);
                GestionInterface.afficherSucces("Client supprimé.");
                ChargerClients();
            }
            catch (Exception ex)
            {
                GestionInterface.afficherErreur(ex);
            }
        }

        #endregion
    }
}
