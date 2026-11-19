using System;
using System.Data;
using GestionBD.MySQL;

namespace cuenca_techdefense
{
    /// <summary>
    /// Historique des changements de prix des produits.
    /// La table historique_prix est remplie AUTOMATIQUEMENT par le TRIGGER trg_produit_prix_historique
    /// chaque fois qu'un UPDATE modifie le prix d'un produit (depuis cette application ou depuis le site).
    /// </summary>
    public partial class FrmHistoriquePrix : FormTD
    {
        #region Initialisation

        /// <summary>Construit la fenêtre et charge l'historique.</summary>
        public FrmHistoriquePrix()
        {
            InitializeComponent();

            try
            {
                DataTable histo = GestionProduits.getHistoriquePrix();
                grille.DataSource = histo;
                lblInfo.Text = histo.Rows.Count == 0
                    ? "Aucun changement de prix enregistré : modifiez le prix d'un produit pour voir le trigger agir."
                    : histo.Rows.Count + " changement(s) de prix enregistré(s) automatiquement par le trigger.";
            }
            catch (Exception ex)
            {
                GestionInterface.afficherErreur(ex);
            }
        }

        #endregion
    }
}
