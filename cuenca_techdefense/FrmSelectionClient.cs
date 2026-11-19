using System;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace cuenca_techdefense
{
    /// <summary>Boîte de dialogue : choix du client d'une nouvelle commande.</summary>
    public partial class FrmSelectionClient : FormTD
    {
        #region Champs et propriétés

        public int IdClientChoisi { get; private set; }

 = -1;

        #endregion

        #region Initialisation

        /// <summary>Construit le formulaire (l'apparence vient du Designer et de FormTD).</summary>
        public FrmSelectionClient()
        {
            InitializeComponent();
        }

        /// <summary>Chargement du formulaire : connexion à la base puis affichage des données.</summary>
        private void FrmSelectionClient_Load(object sender, EventArgs e)
        {
            GestionInterface.remplirComboBox(cbClients, GestionClients.getPatronymes(), "Patronyme", "id");
            cbClients.Text = "";
        }

        #endregion

        #region Événements des contrôles

        /// <summary>Clic sur le bouton « valider ».</summary>
        private void btnValider_Click(object sender, EventArgs e)
        {
            if (cbClients.SelectedValue == null)
            {
                GestionInterface.afficherAttention("Sélectionnez un client.");
                return;
            }
            IdClientChoisi = (int)cbClients.SelectedValue;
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
