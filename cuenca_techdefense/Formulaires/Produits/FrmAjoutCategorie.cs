using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace cuenca_techdefense
{
    /// <summary>Formulaire d'ajout et de modification d'une catégorie de produits.</summary>
    public partial class FrmAjoutCategorie : FormTD
    {
        #region Champs et propriétés

        private int _idCategorie = -1;

        private ErrorProvider _erreurs;

        #endregion

        #region Initialisation

        // Constructeur Ajout
        /// <summary>Construit le formulaire (l'apparence vient du Designer et de FormTD).</summary>
        public FrmAjoutCategorie()
        {
            InitializeComponent();
        }

        // Constructeur Modification
        /// <summary>Construit le formulaire (l'apparence vient du Designer et de FormTD).</summary>
        public FrmAjoutCategorie(int idCategorie)
        {
            InitializeComponent();
            _idCategorie = idCategorie;
        }

        /// <summary>Chargement du formulaire : connexion à la base puis affichage des données.</summary>
        private void FrmAjoutCategorie_Load(object sender, EventArgs e)
        {
            if (_idCategorie > 0)
            {
                this.Text = "Modifier la Catégorie";
                try
                {
                    DataRow categorie = GestionCategorie.getTupleById(_idCategorie);
                    txtLibelle.Text = categorie["libelle"].ToString();
                }
                catch (Exception ex)
                {
                    GestionInterface.afficherErreur("Erreur de chargement : " + GestionBoutique.messageErreur(ex));
                }
            }
            else
            {
                this.Text = "Ajouter une Catégorie";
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
                if (_idCategorie > 0)
                {
                    GestionCategorie.modifier(_idCategorie, txtLibelle.Text.Trim());
                    GestionInterface.afficherSucces("Catégorie modifiée avec succès.");
                }
                else
                {
                    GestionCategorie.ajouter(txtLibelle.Text.Trim());
                    GestionInterface.afficherSucces("Catégorie ajoutée avec succès.");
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
            if (_erreurs == null) _erreurs = GestionInterface.creerErrorProvider(this, txtLibelle);
            return GestionInterface.valider(_erreurs, txtLibelle,
                Regex.IsMatch(txtLibelle.Text.Trim(), @"^[\p{L}0-9][\p{L}0-9 .&'\-]{1,19}$"),
                "Libellé obligatoire : 2 à 20 caractères (lettres, chiffres, espaces, . & ' -).");
        }

        #endregion
    }
}
