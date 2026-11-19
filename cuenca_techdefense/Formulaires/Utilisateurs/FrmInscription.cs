using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace cuenca_techdefense
{
    /// <summary>Formulaire de création d'un compte utilisateur.</summary>
    public partial class FrmInscription : FormTD
    {
        #region Champs et propriétés

        private ErrorProvider _erreurs;

        #endregion

        #region Initialisation

        /// <summary>Construit le formulaire (l'apparence vient du Designer et de FormTD).</summary>
        public FrmInscription()
        {
            InitializeComponent();
        }

        /// <summary>Chargement du formulaire : connexion à la base puis affichage des données.</summary>
        private void Inscription_Load(object sender, EventArgs e)
        {
            btnInscrire.Enabled             = false;
            txtPasse.UseSystemPasswordChar  = true;
        }

        #endregion

        #region Événements des contrôles

        /// <summary>Saisie dans le zone de texte « login ».</summary>
        private void txtLogin_TextChanged(object sender, EventArgs e) => VerifierChamps();

        /// <summary>Saisie dans le zone de texte « passe ».</summary>
        private void txtPasse_TextChanged(object sender, EventArgs e) => VerifierChamps();

        /// <summary>Saisie dans le zone de texte « email ».</summary>
        private void txtEmail_TextChanged(object sender, EventArgs e) => VerifierChamps();

        /// <summary>Clic sur le bouton « inscrire ».</summary>
        private void btnInscrire_Click(object sender, EventArgs e)
        {
            string login      = txtLogin.Text.Trim();
            string motDePasse = txtPasse.Text;
            string email      = txtEmail.Text.Trim();

            if (!ValiderChamps()) return;

            try
            {
                GestionUtilisateurs.inscrire(login, motDePasse, email);
                MessageBox.Show(
                    "Compte créé avec succès !\nVous pouvez maintenant vous connecter.",
                    "Inscription réussie",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                GestionInterface.afficherErreur("Erreur lors de l'inscription :\n" + GestionBoutique.messageErreur(ex));
            }
        }

        /// <summary>Clic sur le bouton « annuler ».</summary>
        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Contrôles de saisie

        /// <summary>Verifier champs.</summary>
        private void VerifierChamps()
        {
            btnInscrire.Enabled =
                !string.IsNullOrWhiteSpace(txtLogin.Text) &&
                !string.IsNullOrWhiteSpace(txtPasse.Text) &&
                !string.IsNullOrWhiteSpace(txtEmail.Text);
        }

        // Contrôles de saisie (expressions régulières + ErrorProvider)
        /// <summary>Contrôle la saisie ; les erreurs s'affichent à côté des champs.</summary>
        private bool ValiderChamps()
        {
            if (_erreurs == null) _erreurs = GestionInterface.creerErrorProvider(this, txtLogin, txtPasse, txtEmail);
            bool ok = true;
            ok &= GestionInterface.valider(_erreurs, txtLogin, Regex.IsMatch(txtLogin.Text.Trim(), @"^[A-Za-z0-9_.\-]{3,30}$"),
                "Login : 3 à 30 caractères (lettres, chiffres, _ . -).");
            ok &= GestionInterface.valider(_erreurs, txtPasse, Regex.IsMatch(txtPasse.Text, @"^(?=.*[A-Za-z])(?=.*\d).{6,}$"),
                "Mot de passe : 6 caractères minimum, avec au moins une lettre et un chiffre.");
            ok &= GestionInterface.valider(_erreurs, txtEmail, Regex.IsMatch(txtEmail.Text.Trim(), GestionInterface.REGEX_EMAIL),
                "Adresse email invalide.");
            return ok;
        }

        #endregion
    }
}
