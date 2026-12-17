using System;
using System.Data;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace cuenca_techdefense
{
    /// <summary>Liste des fournisseurs avec ajout, modification et suppression.</summary>
    public partial class FrmListeFournisseurs : FormTD
    {
        #region Initialisation

        /// <summary>Construit le formulaire (l'apparence vient du Designer et de FormTD).</summary>
        public FrmListeFournisseurs()
        {
            InitializeComponent();
        }

        /// <summary>Chargement du formulaire : connexion à la base puis affichage des données.</summary>
        private void FrmListeFournisseurs_Load(object sender, EventArgs e)
        {
            GestionBoutique.seConnecter();
            ChargerFournisseurs();
        }

        #endregion

        #region Chargement et affichage

        /// <summary>Charge fournisseurs depuis la base de données et met à jour l'écran.</summary>
        private void ChargerFournisseurs()
        {
            dgvListeFournisseurs.DataSource = GestionFournisseurs.getTuples();
            GestionInterface.remplirComboBox(cbFournisseurs, GestionFournisseurs.getPatronymes(), "Patronyme", "id");
            cbFournisseurs.Text = "";
            txtNom.Clear();
            txtVille.Clear();
        }

        #endregion

        #region Événements des contrôles

        /// <summary>Changement de sélection dans la liste déroulante « fournisseurs ».</summary>
        private void cbFournisseurs_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int idFournisseur = (int)cbFournisseurs.SelectedValue;
                DataRow leFournisseur = GestionFournisseurs.getTupleById(idFournisseur);
                txtNom.Text   = leFournisseur["nom"].ToString();
                txtVille.Text = leFournisseur["ville"].ToString();
                GestionInterface.selectionnerLigneDataGridViewDepuisCombo(cbFournisseurs, dgvListeFournisseurs);
            }
            catch { }
        }

        /// <summary>Clic sur le bouton « ajouter ».</summary>
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            Form frm = new FrmAjoutFournisseur();
            frm.MdiParent = this.MdiParent;
            frm.FormClosed += (s, ev) => ChargerFournisseurs();
            frm.Show();
        }

        /// <summary>Clic sur le bouton « modifier ».</summary>
        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (cbFournisseurs.SelectedValue == null)
            {
                GestionInterface.afficherAttention("Sélectionnez un fournisseur à modifier.");
                return;
            }
            int id = (int)cbFournisseurs.SelectedValue;
            Form frm = new FrmAjoutFournisseur(id);
            frm.MdiParent = this.MdiParent;
            frm.FormClosed += (s, ev) => ChargerFournisseurs();
            frm.Show();
        }

        /// <summary>Clic sur le bouton « supprimer ».</summary>
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (cbFournisseurs.SelectedValue == null)
            {
                GestionInterface.afficherAttention("Sélectionnez un fournisseur à supprimer.");
                return;
            }
            try
            {
                int nbProduits = GestionFournisseurs.getNbProduits((int)cbFournisseurs.SelectedValue);
                string avertissement = nbProduits > 0
                    ? "Supprimer ce fournisseur ?\nSes " + nbProduits + " produit(s) seront conservés, sans fournisseur."
                    : "Supprimer ce fournisseur ?";
                if (!GestionInterface.confirmer(avertissement))
                    return;
                GestionFournisseurs.supprimer((int)cbFournisseurs.SelectedValue);
                GestionInterface.afficherSucces("Fournisseur supprimé.");
                ChargerFournisseurs();
            }
            catch (Exception ex)
            {
                GestionInterface.afficherErreur(ex);
            }
        }

        #endregion
    }
}
