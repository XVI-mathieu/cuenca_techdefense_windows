using GestionBD.MySQL;
using System;
using System.Data;
using System.Windows.Forms;

namespace cuenca_techdefense
{
    /// <summary>Liste des catégories avec ajout, modification et suppression.</summary>
    public partial class FrmListeCategorie : FormTD
    {
        #region Initialisation

        /// <summary>Construit le formulaire (l'apparence vient du Designer et de FormTD).</summary>
        public FrmListeCategorie()
        {
            InitializeComponent();
        }

        /// <summary>Chargement du formulaire : connexion à la base puis affichage des données.</summary>
        private void FrmListeCategorie_Load(object sender, EventArgs e)
        {
            GestionBoutique.seConnecter();
            ChargerCategorie();
        }

        #endregion

        #region Chargement et affichage

        private void ChargerCategorie()
        {
            GestionBoutique.viderJeuDonnees();
            //dgvListeCategorie.DataSource = GestionCategorie.getTuples();
            //// Utilise getPatronymes() pour avoir id + libelle dans le combo
            //GestionInterface.remplirComboBox(cbCategorie, GestionCategorie.getPatronymes(), "Patronyme", "id");
            //cbCategorie.Text = "";
            //txtLibelle.Clear();

            //tableau de données de la table categorie
            DataTable dt = GestionCategorie.getTuples();
            dgvListeCategorie.DataSource = dt;
            //remplissage du combo avec les données de la table categorie
            GestionInterface.remplirComboBox(cbCategorie, GestionCategorie.getPatronymes(), "libelle", "id");


        }

        #endregion

        #region Événements des contrôles

        /// <summary>Changement de sélection dans la liste déroulante « categorie ».</summary>
        private void cbCategorie_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int idCategorie = (int)cbCategorie.SelectedValue;
                DataRow laCategorie = GestionCategorie.getTupleById(idCategorie);
                txtLibelle.Text = laCategorie["libelle"].ToString();
                GestionInterface.selectionnerLigneDataGridViewDepuisCombo(cbCategorie, dgvListeCategorie);
            }
            catch { }
        }

        /// <summary>Clic sur le bouton « ajouter ».</summary>
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            Form frm = new FrmAjoutCategorie();
            frm.MdiParent = this.MdiParent;
            frm.FormClosed += (s, ev) => ChargerCategorie();
            frm.Show();
        }

        /// <summary>Clic sur le bouton « modifier ».</summary>
        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (cbCategorie.SelectedValue == null)
            {
                GestionInterface.afficherAttention("Sélectionnez une catégorie à modifier.");
                return;
            }
            int id = (int)cbCategorie.SelectedValue;
            Form frm = new FrmAjoutCategorie(id);
            frm.MdiParent = this.MdiParent;
            frm.FormClosed += (s, ev) => ChargerCategorie();
            frm.Show();
        }

        /// <summary>Clic sur le bouton « supprimer ».</summary>
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (cbCategorie.SelectedValue == null)
            {
                GestionInterface.afficherAttention("Sélectionnez une catégorie à supprimer.");
                return;
            }
            try
            {
                int nbProduits = GestionCategorie.getNbProduits((int)cbCategorie.SelectedValue);
                string avertissement = nbProduits > 0
                    ? "Supprimer cette catégorie ?\n" + nbProduits + " produit(s) de cette catégorie (et leurs lignes de commande) seront aussi supprimés."
                    : "Supprimer cette catégorie ?";
                if (!GestionInterface.confirmer(avertissement))
                    return;
                GestionCategorie.supprimer((int)cbCategorie.SelectedValue);
                GestionInterface.afficherSucces("Catégorie supprimée.");
                ChargerCategorie();
            }
            catch (Exception ex)
            {
                GestionInterface.afficherErreur(ex);
            }
        }

        /// <summary>Dgv liste categorie_cell content click.</summary>
        private void dgvListeCategorie_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        #endregion
    }
}
