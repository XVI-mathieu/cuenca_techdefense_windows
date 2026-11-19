using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace cuenca_techdefense
{
    /// <summary>Formulaire d'ajout et de modification d'un fournisseur.</summary>
    public partial class FrmAjoutFournisseur : FormTD
    {
        #region Champs et propriétés

        private int _idFournisseur = -1;

        private ErrorProvider _erreurs;

        #endregion

        #region Initialisation

        /// <summary>Construit le formulaire (l'apparence vient du Designer et de FormTD).</summary>
        public FrmAjoutFournisseur()
        {
            InitializeComponent();
        }

        /// <summary>Construit le formulaire (l'apparence vient du Designer et de FormTD).</summary>
        public FrmAjoutFournisseur(int idFournisseur)
        {
            InitializeComponent();
            _idFournisseur = idFournisseur;
        }

        /// <summary>Chargement du formulaire : connexion à la base puis affichage des données.</summary>
        private void FrmAjoutFournisseur_Load(object sender, EventArgs e)
        {
            if (_idFournisseur > 0)
            {
                this.Text = "Modifier le Fournisseur";
                try
                {
                    DataRow f = GestionFournisseurs.getTupleById(_idFournisseur);
                    txtNom.Text        = f["nom"].ToString();
                    txtRue.Text        = f["rue"].ToString();
                    txtCodePostal.Text = f["codePostal"].ToString();
                    txtVille.Text      = f["ville"].ToString();
                    txtTel.Text        = f["tel"].ToString();
                    txtEmail.Text      = f["email"].ToString();
                }
                catch (Exception ex)
                {
                    GestionInterface.afficherErreur("Erreur de chargement : " + GestionBoutique.messageErreur(ex));
                }
            }
            else
            {
                this.Text = "Ajouter un Fournisseur";
            }
        }

        #endregion

        #region Événements des contrôles

        /// <summary>Clic sur le bouton « valider ».</summary>
        private void btnValider_Click(object sender, EventArgs e)
        {
            if (!ValiderChamps()) return;

            try
            {
                if (_idFournisseur > 0)
                {
                    GestionFournisseurs.modifier(_idFournisseur,
                        txtNom.Text.Trim(), txtRue.Text.Trim(),
                        txtCodePostal.Text.Trim(), txtVille.Text.Trim(),
                        txtTel.Text.Trim(), txtEmail.Text.Trim());
                    GestionInterface.afficherSucces("Fournisseur modifié avec succès.");
                }
                else
                {
                    GestionFournisseurs.ajouter(
                        txtNom.Text.Trim(), txtRue.Text.Trim(),
                        txtCodePostal.Text.Trim(), txtVille.Text.Trim(),
                        txtTel.Text.Trim(), txtEmail.Text.Trim());
                    GestionInterface.afficherSucces("Fournisseur ajouté avec succès.");
                }
                this.Close();
            }
            catch (Exception ex)
            {
                GestionInterface.afficherErreur(ex);
            }
        }

        /// <summary>Clic sur le bouton « annuler ».</summary>
        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Contrôles de saisie

        // Contrôles de saisie (expressions régulières + ErrorProvider)
        /// <summary>Contrôle la saisie ; les erreurs s'affichent à côté des champs.</summary>
        private bool ValiderChamps()
        {
            if (_erreurs == null) _erreurs = GestionInterface.creerErrorProvider(this, txtNom, txtCodePostal, txtTel, txtEmail);
            bool ok = true;
            ok &= GestionInterface.valider(_erreurs, txtNom, Regex.IsMatch(txtNom.Text.Trim(), @"^[\p{L}0-9][\p{L}0-9 .&'\-]{1,29}$"),
                "Nom obligatoire (2 à 30 caractères).");
            ok &= GestionInterface.valider(_erreurs, txtCodePostal,
                txtCodePostal.Text.Trim() == "" || Regex.IsMatch(txtCodePostal.Text.Trim(), GestionInterface.REGEX_CODE_POSTAL), "Code postal : 5 chiffres.");
            ok &= GestionInterface.valider(_erreurs, txtTel,
                txtTel.Text.Trim() == "" || Regex.IsMatch(txtTel.Text.Trim(), GestionInterface.REGEX_TELEPHONE), "Téléphone invalide (ex : 0612345678).");
            ok &= GestionInterface.valider(_erreurs, txtEmail,
                txtEmail.Text.Trim() == "" || Regex.IsMatch(txtEmail.Text.Trim(), GestionInterface.REGEX_EMAIL), "Adresse email invalide.");
            return ok;
        }

        #endregion
    }
}
