using System;
using System.Data;
using GestionBD.MySQL;

namespace cuenca_techdefense
{
    /// <summary>
    /// Commandes d'un client avec leur total.
    /// Les données viennent de la PROCÉDURE STOCKÉE de consultation sp_commandes_client (paramètre : id du client),
    /// dont le total est calculé par la FONCTION STOCKÉE fn_total_commande.
    /// </summary>
    public partial class FrmCommandesClient : FormTD
    {
        #region Initialisation

        /// <summary>Construit la fenêtre et charge les commandes du client.</summary>
        /// <param name="idClient">Identifiant du client</param>
        /// <param name="nomClient">Nom affiché dans le titre</param>
        public FrmCommandesClient(int idClient, string nomClient)
        {
            InitializeComponent();
            this.Text = "Commandes de " + nomClient;

            try
            {
                DataTable commandes = GestionCommandes.getCommandesClient(idClient);
                grille.DataSource = commandes;
                double somme = 0;
                foreach (DataRow r in commandes.Rows) { somme += Convert.ToDouble(r["total"]); }
                lblTotal.Text = commandes.Rows.Count + " commande(s) — total cumulé : " + somme.ToString("N2") + " €";
            }
            catch (Exception ex)
            {
                GestionInterface.afficherErreur(ex);
            }
        }

        #endregion
    }
}
