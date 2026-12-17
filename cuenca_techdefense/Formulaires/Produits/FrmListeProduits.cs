using System;
using System.Data;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace cuenca_techdefense
{
    /// <summary>Liste des produits avec ajout, modification, suppression et historique des prix.</summary>
    public partial class FrmListeProduits : FormTD
    {
        #region Initialisation

        /// <summary>Construit le formulaire (l'apparence vient du Designer et de FormTD).</summary>
        public FrmListeProduits()
        {
            InitializeComponent();
            // F5 : relit les produits dans la base (le stock baisse quand une commande est passée sur le site)
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.F5) return;
                try { ChargerProduits(); } catch (Exception ex) { GestionInterface.afficherErreur(ex); }
            };
        }

        /// <summary>Chargement du formulaire : connexion à la base puis affichage des données.</summary>
        private void FrmListeProduits_Load(object sender, EventArgs e)
        {
            GestionBoutique.seConnecter();
            ChargerProduits();
        }

        #endregion

        #region Chargement et affichage

        /// <summary>Charge produits depuis la base de données et met à jour l'écran.</summary>
        private void ChargerProduits()
        {
            GestionBoutique.viderJeuDonnees();
            dgvListeProduits.DataSource = GestionProduits.getTuples();
            GestionInterface.remplirComboBox(cbProduits, GestionProduits.getPatronymes(), "Patronyme", "id");
            cbProduits.Text = "";
            txtNom.Clear();
            txtPrix.Clear();
        }

        #endregion

        #region Événements des contrôles

        // Historique des prix : table alimentée automatiquement par le trigger trg_produit_prix_historique
        /// <summary>Clic sur le bouton « historique prix ».</summary>
        private void btnHistoriquePrix_Click(object sender, EventArgs e)
        {
            using (FrmHistoriquePrix frm = new FrmHistoriquePrix())
            {
                frm.ShowDialog(this);
            }
        }

        /// <summary>Changement de sélection dans la liste déroulante « produits ».</summary>
        private void cbProduits_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int idProduit = (int)cbProduits.SelectedValue;
                DataRow leProduit = GestionProduits.getTupleById(idProduit);
                txtNom.Text  = leProduit[1].ToString();
                txtPrix.Text = leProduit[3].ToString();
                GestionInterface.selectionnerLigneDataGridViewDepuisCombo(cbProduits, dgvListeProduits);
            }
            catch { }
        }

        /// <summary>Clic sur le bouton « ajouter ».</summary>
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            Form frm = new FrmAjoutProduit();
            frm.MdiParent = this.MdiParent;
            frm.FormClosed += (s, ev) => ChargerProduits();
            frm.Show();
        }

        /// <summary>Clic sur le bouton « modifier ».</summary>
        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (cbProduits.SelectedValue == null)
            {
                GestionInterface.afficherAttention("Sélectionnez un produit à modifier.");
                return;
            }
            int id = (int)cbProduits.SelectedValue;
            Form frm = new FrmAjoutProduit(id);
            frm.MdiParent = this.MdiParent;
            frm.FormClosed += (s, ev) => ChargerProduits();
            frm.Show();
        }

        /// <summary>Clic sur le bouton « supprimer ».</summary>
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (cbProduits.SelectedValue == null)
            {
                GestionInterface.afficherAttention("Sélectionnez un produit à supprimer.");
                return;
            }
            if (!GestionInterface.confirmer("Supprimer ce produit ?\nSes lignes de commande et son historique de prix seront aussi supprimés."))
                return;
            try
            {
                GestionProduits.supprimer((int)cbProduits.SelectedValue);
                GestionInterface.afficherSucces("Produit supprimé.");
                ChargerProduits();
            }
            catch (Exception ex)
            {
                GestionInterface.afficherErreur(ex);
            }
        }

        #endregion
    }
}
