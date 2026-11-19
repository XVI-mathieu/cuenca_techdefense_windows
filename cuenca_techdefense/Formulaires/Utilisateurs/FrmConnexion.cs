using System;
using System.Data;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace cuenca_techdefense
{
    /// <summary>Formulaire de connexion : vérifie le login puis reconnecte l'application avec le compte MySQL du rôle.</summary>
    public partial class FrmConnexion : FormTD
    {
        #region Initialisation

        /// <summary>Construit le formulaire (l'apparence vient du Designer et de FormTD).</summary>
        public FrmConnexion()
        {
            InitializeComponent();
        }

        /// <summary>Chargement du formulaire : connexion à la base puis affichage des données.</summary>
        private void FrmConnexion_Load(object sender, EventArgs e)
        {
            btnConnexion.Enabled = false;
            txtBoxPasse.UseSystemPasswordChar = true;
        }

        #endregion

        #region Événements des contrôles

        /// <summary>Saisie dans le zone de texte « box login ».</summary>
        private void txtBoxLogin_TextChanged(object sender, EventArgs e) => VerifierChamps();

        /// <summary>Saisie dans le zone de texte « box passe ».</summary>
        private void txtBoxPasse_TextChanged_1(object sender, EventArgs e) => VerifierChamps();

        // Bouton Connexion
        /// <summary>Clic sur le bouton « connexion ».</summary>
        private void btnConnexion_Click_1(object sender, EventArgs e)
        {
            string login = txtBoxLogin.Text.Trim();
            string motDePasse = txtBoxPasse.Text;

            try
            {
                // Se connecter à la base de données (connexion MySQL avec les paramètres par défaut)
                GestionBoutique.seConnecter();

                // Vérifier les identifiants dans la table utilisateur
                DataRow utilisateur = GestionUtilisateurs.seConnecter(login, motDePasse);

                if (utilisateur == null)
                {
                    MessageBox.Show(
                        "Login ou mot de passe incorrect.",
                        "Connexion refusée",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtBoxPasse.Clear();
                    txtBoxPasse.Focus();
                    return;
                }

                // Rôle de l'utilisateur : lecteur, gestionnaire ou admin (isAdmin = 1 reste administrateur)
                string role = "lecteur";
                if (utilisateur.Table.Columns.Contains("role") && utilisateur["role"] != DBNull.Value)
                {
                    role = Convert.ToString(utilisateur["role"]);
                }
                if (Convert.ToInt32(utilisateur["isAdmin"]) == 1)
                {
                    role = "admin";
                }
                Session.Ouvrir(login, role);

                // Multi-connexions : à partir de maintenant, les requêtes s'exécutent avec le compte MySQL du rôle
                GestionBoutique.seReconnecterPourRole(role);

                // Informer le formulaire parent des droits obtenus
                FrmDemarrage parent = (FrmDemarrage)this.MdiParent;
                parent.EstConnecter();

                this.Close();
            }
            catch (Exception ex)
            {
                GestionInterface.afficherErreur("Erreur lors de la connexion :\n" + GestionBoutique.messageErreur(ex));
            }
        }

        // Annuler
        /// <summary>Clic sur le bouton « annuler ».</summary>
        private void btnAnnuler_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Contrôles de saisie

        // Vérification des champs
        /// <summary>Verifier champs.</summary>
        private void VerifierChamps()
        {
            btnConnexion.Enabled =
                !string.IsNullOrWhiteSpace(txtBoxLogin.Text) &&
                !string.IsNullOrWhiteSpace(txtBoxPasse.Text);
        }

        #endregion
    }
}
