using System;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace cuenca_techdefense
{
    /// <summary>Boîte de dialogue : choix d'un produit et d'une quantité pour une ligne de commande.</summary>
    public partial class FrmAjoutLigneCommande : FormTD
    {
        #region Champs et propriétés

        public int IdProduitChoisi  { get; private set; }

 = -1;

        public int QuantiteChoisie  { get; private set; }

 = 0;

        #endregion

        #region Initialisation

        /// <summary>Construit le formulaire (l'apparence vient du Designer et de FormTD).</summary>
        public FrmAjoutLigneCommande()
        {
            InitializeComponent();
        }

        /// <summary>Chargement du formulaire : connexion à la base puis affichage des données.</summary>
        private void FrmAjoutLigneCommande_Load(object sender, EventArgs e)
        {
            GestionInterface.remplirComboBox(cbProduits, GestionProduits.getPatronymes(), "Patronyme", "id");
            cbProduits.Text = "";
            nudQuantite.Minimum = 1;
            nudQuantite.Maximum = 999;
            nudQuantite.Value   = 1;
        }

        #endregion

        #region Événements des contrôles

        /// <summary>Clic sur le bouton « valider ».</summary>
        private void btnValider_Click(object sender, EventArgs e)
        {
            if (cbProduits.SelectedValue == null)
            {
                GestionInterface.afficherAttention("Sélectionnez un produit.");
                return;
            }
            IdProduitChoisi = (int)cbProduits.SelectedValue;
            QuantiteChoisie = (int)nudQuantite.Value;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        /// <summary>Clic sur le bouton « annuler ».</summary>
        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion
    }
}
