using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace cuenca_techdefense
{
    /// <summary>Formulaire d'ajout et de modification d'un produit.</summary>
    public partial class FrmAjoutProduit : FormTD
    {
        #region Champs et propriétés

        private int _idProduit = -1;

        private ErrorProvider _erreurs;

        #endregion

        #region Initialisation

        /// <summary>Construit le formulaire (l'apparence vient du Designer et de FormTD).</summary>
        public FrmAjoutProduit()
        {
            InitializeComponent();
        }

        /// <summary>Construit le formulaire (l'apparence vient du Designer et de FormTD).</summary>
        public FrmAjoutProduit(int idProduit)
        {
            InitializeComponent();
            _idProduit = idProduit;
        }

        /// <summary>Chargement du formulaire : connexion à la base puis affichage des données.</summary>
        private void FrmAjoutProduit_Load(object sender, EventArgs e)
        {
            // Listes déroulantes : plus de saisie d'identifiant à la main
            try
            {
                GestionInterface.remplirComboBox(cbCategorie, GestionCategorie.getPatronymes(), "libelle", "id");
                GestionInterface.remplirComboBox(cbFournisseur, GestionFournisseurs.getPatronymes(), "Patronyme", "id");
                cbCategorie.SelectedIndex = -1;
                cbFournisseur.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                GestionInterface.afficherErreur("Erreur de chargement : " + GestionBoutique.messageErreur(ex));
            }

            if (_idProduit > 0)
            {
                this.Text = "Modifier le Produit";
                try
                {
                    DataRow produit = GestionProduits.getTupleById(_idProduit);
                    txtNom.Text         = produit["nom"].ToString();
                    txtDescription.Text = produit["description"].ToString();
                    // Gestion virgule/point pour l'affichage
                    txtPrix.Text        = produit["prix"].ToString().Replace(".", ",");
                    txtImage.Text       = produit["image"].ToString();
                    nudStock.Value      = Math.Min(nudStock.Maximum, Math.Max(0, Convert.ToDecimal(produit["stock"])));
                    if (produit["idCategorie"] != DBNull.Value)
                        cbCategorie.SelectedValue = Convert.ToInt32(produit["idCategorie"]);
                    if (produit["idFournisseur"] != DBNull.Value)
                        cbFournisseur.SelectedValue = Convert.ToInt32(produit["idFournisseur"]);
                }
                catch (Exception ex)
                {
                    GestionInterface.afficherErreur("Erreur de chargement : " + GestionBoutique.messageErreur(ex));
                }
            }
            else
            {
                this.Text = "Ajouter un Produit";
            }
        }

        #endregion

        #region Événements des contrôles

        /// <summary>Clic sur le bouton « choix image ».</summary>
        private void btnChoixImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Images (*.jpg;*.jpeg;*.png;*.gif)|*.jpg;*.jpeg;*.png;*.gif|Tous les fichiers|*.*";
                ofd.Title  = "Choisir une image";
                if (ofd.ShowDialog() == DialogResult.OK)
                    txtImage.Text = ofd.FileName;
            }
        }

        /// <summary>Clic sur le bouton « valider ».</summary>
        private void btnValider_Click(object sender, EventArgs e)
        {
            decimal prix;
            if (!ValiderChamps(out prix)) return;
            int idCategorie = Convert.ToInt32(cbCategorie.SelectedValue);
            int idFournisseur = Convert.ToInt32(cbFournisseur.SelectedValue);

            try
            {
                if (_idProduit > 0)
                {
                    GestionProduits.modifier(_idProduit,
                        txtNom.Text.Trim(), txtDescription.Text.Trim(),
                        prix, txtImage.Text.Trim(), idCategorie, idFournisseur, (int)nudStock.Value);
                    GestionInterface.afficherSucces("Produit modifié avec succès.");
                }
                else
                {
                    GestionProduits.ajouter(
                        txtNom.Text.Trim(), txtDescription.Text.Trim(),
                        prix, txtImage.Text.Trim(), idCategorie, idFournisseur, (int)nudStock.Value);
                    GestionInterface.afficherSucces("Produit ajouté avec succès.");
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
        private bool ValiderChamps(out decimal prix)
        {
            if (_erreurs == null) _erreurs = GestionInterface.creerErrorProvider(this, txtNom, txtPrix);
            prix = 0;
            bool ok = true;
            ok &= GestionInterface.valider(_erreurs, txtNom, Regex.IsMatch(txtNom.Text.Trim(), @"^.{2,50}$"), "Nom obligatoire (2 à 50 caractères).");

            // le prix est lu comme un vrai nombre (virgule ou point acceptés), positif et inférieur à 10 000
            string saisie = txtPrix.Text.Trim().Replace('.', ',');
            bool prixOk = Regex.IsMatch(saisie, @"^\d{1,4}(,\d{1,2})?$")
                && decimal.TryParse(saisie, System.Globalization.NumberStyles.Number, new System.Globalization.CultureInfo("fr-FR"), out prix);
            if (!prixOk) prix = 0;
            ok &= GestionInterface.valider(_erreurs, txtPrix, prixOk, "Prix invalide (ex : 129,90), inférieur à 10 000.");

            ok &= GestionInterface.valider(_erreurs, cbCategorie, cbCategorie.SelectedValue != null, "Choisissez une catégorie.");
            ok &= GestionInterface.valider(_erreurs, cbFournisseur, cbFournisseur.SelectedValue != null, "Choisissez un fournisseur.");
            return ok;
        }

        #endregion
    }
}
