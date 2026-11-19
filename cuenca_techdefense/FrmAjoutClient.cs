using System;
using System.Data;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace cuenca_techdefense
{
    /// <summary>Formulaire d'ajout et de modification d'un client (contrôles de saisie par expressions régulières).</summary>
    public partial class FrmAjoutClient : FormTD
    {
        #region Champs et propriétés

        private int _idClient = -1;

        #endregion

        #region Initialisation

        /// <summary>Construit le formulaire (l'apparence vient du Designer et de FormTD).</summary>
        public FrmAjoutClient()
        {
            InitializeComponent();
        }

        /// <summary>Construit le formulaire (l'apparence vient du Designer et de FormTD).</summary>
        public FrmAjoutClient(int idClient)
        {
            InitializeComponent();
            _idClient = idClient;
        }

        /// <summary>Chargement du formulaire : connexion à la base puis affichage des données.</summary>
        private void FrmAjoutClient_Load(object sender, EventArgs e)
        {
            if (_idClient > 0)
            {
                this.Text = "Modifier le Client";
                try
                {
                    DataRow client = GestionClients.getTupleById(_idClient);
                    txtNom.Text        = client["nom"].ToString();
                    txtPrenom.Text     = client["prenom"].ToString();
                    txtRue.Text        = client["rue"].ToString();
                    txtCodePostal.Text = client["codePostal"].ToString();
                    txtVille.Text      = client["ville"].ToString();
                    txtTel.Text        = client["tel"].ToString();
                    txtEmail.Text      = client["email"].ToString();
                }
                catch (Exception ex)
                {
                    GestionInterface.afficherErreur("Erreur de chargement : " + GestionBoutique.messageErreur(ex));
                }
            }
            else
            {
                this.Text = "Ajouter un Client";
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
                if (_idClient > 0)
                {
                    int cp = 0;
                    int.TryParse(txtCodePostal.Text, out cp);
                    GestionClients.modifier(_idClient,
                        txtNom.Text.Trim(), txtPrenom.Text.Trim(),
                        txtRue.Text.Trim(), cp,
                        txtVille.Text.Trim(), txtTel.Text.Trim(),
                        txtEmail.Text.Trim());
                    GestionInterface.afficherSucces("Client modifié avec succès.");
                }
                else
                {
                    GestionClients.ajouter(
                        txtNom.Text.Trim(), txtPrenom.Text.Trim(),
                        txtRue.Text.Trim(), txtCodePostal.Text.Trim(),
                        txtVille.Text.Trim(), txtTel.Text.Trim(),
                        txtEmail.Text.Trim());
                    GestionInterface.afficherSucces("Client ajouté avec succès.");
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
        /// <summary>Contrôle chaque champ ; les messages s'affichent à côté du champ en erreur.</summary>
        private bool ValiderChamps()
        {
            bool ok = true;
            ok &= GestionInterface.validerRegex(errorProvider1, txtNom, GestionInterface.REGEX_NOM, "Nom invalide (lettres et tirets uniquement, 2 car. min.).");
            ok &= GestionInterface.validerRegex(errorProvider1, txtPrenom, GestionInterface.REGEX_NOM, "Prénom invalide (lettres et tirets uniquement, 2 car. min.).");
            ok &= GestionInterface.validerRegex(errorProvider1, txtCodePostal, GestionInterface.REGEX_CODE_POSTAL, "Code postal : 5 chiffres obligatoires.");
            ok &= GestionInterface.validerRegex(errorProvider1, txtTel, GestionInterface.REGEX_TELEPHONE, "Téléphone invalide (ex : 0612345678).", true);
            ok &= GestionInterface.validerRegex(errorProvider1, txtEmail, GestionInterface.REGEX_EMAIL, "Adresse email invalide.", true);
            return ok;
        }

        #endregion
    }
}
