using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace cuenca_techdefense
{
    /// <summary>Recherche avancée de clients, de produits ou de commandes par mot-clé.</summary>
    public partial class FrmRechercheAvancee : FormTD
    {
        #region Initialisation

        /// <summary>Construit le formulaire (l'apparence vient du Designer et de FormTD).</summary>
        public FrmRechercheAvancee()
        {
            InitializeComponent();
        }

        /// <summary>Chargement du formulaire : connexion à la base puis affichage des données.</summary>
        private void FrmRechercheAvancee_Load(object sender, EventArgs e)
        {
            GestionBoutique.seConnecter();
            rbClients.Checked = true;
        }

        #endregion

        #region Événements des contrôles

        /// <summary>Clic sur le bouton « rechercher ».</summary>
        private void btnRechercher_Click(object sender, EventArgs e)
        {
            string motCle = txtRecherche.Text.Trim();

            if (string.IsNullOrWhiteSpace(motCle))
            {
                errorProvider1.SetError(txtRecherche, "Veuillez saisir un terme de recherche.");
                return;
            }

            // Validation : pas de caractères spéciaux dangereux (regex)
            if (!Regex.IsMatch(motCle, @"^[a-zA-Z0-9\s\-@\.éèêëàâùûüîïôçœæ]+$"))
            {
                errorProvider1.SetError(txtRecherche, "Caractères non autorisés dans la recherche.");
                return;
            }

            errorProvider1.Clear();

            try
            {
                if (rbClients.Checked)
                    RechercherClients(motCle);
                else if (rbCommandes.Checked)
                    RechercherCommandes(motCle);
                else
                    RechercherProduits(motCle);
            }
            catch (Exception ex)
            {
                GestionInterface.afficherErreur(ex);
            }
        }

        /// <summary>Saisie dans le zone de texte « recherche ».</summary>
        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            errorProvider1.Clear();
        }

        /// <summary>Clic sur le bouton « effacer ».</summary>
        private void btnEffacer_Click(object sender, EventArgs e)
        {
            txtRecherche.Clear();
            dgvResultats.DataSource = null;
            lblNbResultats.Text = "";
            errorProvider1.Clear();
        }

        // Lancer recherche sur Entrée
        /// <summary>Touche pressée dans le zone de texte « recherche ».</summary>
        private void txtRecherche_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyCode == System.Windows.Forms.Keys.Enter)
                btnRechercher_Click(sender, e);
        }

        #endregion

        #region Méthodes

        /// <summary>Rechercher clients.</summary>
        private void RechercherClients(string motCle)
        {
            DataTable dt = GestionClients.rechercher(motCle);
            dgvResultats.DataSource = dt;
            lblNbResultats.Text = dt.Rows.Count + " résultat(s) trouvé(s)";
        }

        /// <summary>Rechercher commandes (numéro, date, client, ville ou produit commandé).</summary>
        private void RechercherCommandes(string motCle)
        {
            DataTable dt = GestionCommandes.rechercher(motCle);
            dgvResultats.DataSource = dt;
            lblNbResultats.Text = dt.Rows.Count + " résultat(s) trouvé(s)";
        }

        /// <summary>Rechercher produits.</summary>
        private void RechercherProduits(string motCle)
        {
            DataTable dt = GestionProduits.rechercher(motCle);
            dgvResultats.DataSource = dt;
            lblNbResultats.Text = dt.Rows.Count + " résultat(s) trouvé(s)";
        }

        #endregion
    }
}
