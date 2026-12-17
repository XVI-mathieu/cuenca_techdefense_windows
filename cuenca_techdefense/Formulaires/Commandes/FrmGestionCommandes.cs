using System;
using System.Data;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace cuenca_techdefense
{
    /// <summary>Gestion des commandes : liste, lignes, ajout et retrait de produits, récapitulatif PDF.</summary>
    public partial class FrmGestionCommandes : FormTD
    {
        #region Champs et propriétés

        private int _idCommandeCourante = -1;

        #endregion

        #region Initialisation

        /// <summary>Construit le formulaire (l'apparence vient du Designer et de FormTD).</summary>
        public FrmGestionCommandes()
        {
            InitializeComponent();
            // Les commandes passées sur le site apparaissent ici : la liste est relue dans la base (Hostinger)
            // à chaque retour sur la fenêtre et avec la touche F5.
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.F5) ActualiserListe(false); };
            this.Activated += (s, e) => { if (_chargee) ActualiserListe(true); };
        }

        private bool _chargee = false;
        private bool _actualisationEnCours = false;

        /// <summary>Relit les commandes dans la base en conservant la commande sélectionnée.</summary>
        /// <param name="silencieux">true : aucune boîte de dialogue en cas d'erreur (évite une boucle de messages au retour sur la fenêtre)</param>
        private void ActualiserListe(bool silencieux)
        {
            if (_actualisationEnCours) return;
            _actualisationEnCours = true;
            try
            {
                int selection = _idCommandeCourante;
                ChargerCommandes();
                if (selection > 0)
                {
                    foreach (DataGridViewRow row in dgvCommandes.Rows)
                    {
                        if (Convert.ToInt32(row.Cells["id"].Value) == selection)
                        {
                            dgvCommandes.CurrentCell = row.Cells[0];
                            row.Selected = true;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (!silencieux) GestionInterface.afficherErreur(ex);
            }
            finally
            {
                _actualisationEnCours = false;
            }
        }

        /// <summary>Chargement du formulaire : connexion à la base puis affichage des données.</summary>
        private void FrmGestionCommandes_Load(object sender, EventArgs e)
        {
            GestionBoutique.seConnecter();
            ChargerCommandes();
            _chargee = true;
        }

        #endregion

        #region Chargement et affichage

        /// <summary>Charge commandes depuis la base de données et met à jour l'écran.</summary>
        private void ChargerCommandes()
        {
            dgvCommandes.DataSource = GestionCommandes.getTuples();
            _idCommandeCourante = -1;
            dgvLignes.DataSource = null;
            lblTotal.Text = "Total : 0,00 €";
            btnSupprimerLigne.Enabled = false;
        }

        /// <summary>Charge lignes depuis la base de données et met à jour l'écran.</summary>
        private void ChargerLignes()
        {
            if (_idCommandeCourante < 0) return;
            dgvLignes.DataSource = GestionCommandes.getLignes(_idCommandeCourante);
            double total = GestionCommandes.getTotal(_idCommandeCourante);
            lblTotal.Text = "Total : " + total.ToString("F2") + " €";
            btnSupprimerLigne.Enabled = false;
        }

        #endregion

        #region Événements des contrôles

        /// <summary>Clic sur le bouton « recap pdf ».</summary>
        private void btnRecapPdf_Click(object sender, EventArgs e)
        {
            if (_idCommandeCourante < 0)
            {
                GestionInterface.afficherAttention("Sélectionnez une commande.");
                return;
            }
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Title = "Enregistrer le récapitulatif de la commande";
                dlg.Filter = "Document PDF (*.pdf)|*.pdf";
                dlg.FileName = "Commande_" + _idCommandeCourante + ".pdf";
                dlg.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    RecapitulatifCommandePdf.Generer(_idCommandeCourante, dlg.FileName);
                    System.Diagnostics.Process.Start(dlg.FileName);   // ouvre le PDF dans le lecteur par défaut
                }
                catch (Exception ex)
                {
                    GestionInterface.afficherErreur(ex);
                }
            }
        }

        // Sélection d'une commande → affiche ses lignes
        /// <summary>Changement de sélection dans la grille « commandes ».</summary>
        private void dgvCommandes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCommandes.CurrentRow == null) return;
            try
            {
                _idCommandeCourante = Convert.ToInt32(dgvCommandes.CurrentRow.Cells["id"].Value);
                ChargerLignes();
            }
            catch { }
        }

        /// <summary>Changement de sélection dans la grille « lignes ».</summary>
        private void dgvLignes_SelectionChanged(object sender, EventArgs e)
        {
            btnSupprimerLigne.Enabled = dgvLignes.CurrentRow != null;
        }

        /// <summary>Clic sur le bouton « nouvelle commande ».</summary>
        private void btnNouvelleCommande_Click(object sender, EventArgs e)
        {
            // Choisir un client via ComboBox dans un formulaire de sélection
            using (var frm = new FrmSelectionClient())
            {
                frm.ShowDialog();
                if (frm.IdClientChoisi > 0)
                {
                    try
                    {
                        string date = DateTime.Now.ToString("yyyy-MM-dd");
                        int idCmd = GestionCommandes.creer(frm.IdClientChoisi, date);
                        ChargerCommandes();
                        // Sélectionner la nouvelle commande
                        foreach (DataGridViewRow row in dgvCommandes.Rows)
                        {
                            if (Convert.ToInt32(row.Cells["id"].Value) == idCmd)
                            {
                                row.Selected = true;
                                dgvCommandes.CurrentCell = row.Cells[0];
                                break;
                            }
                        }
                        GestionInterface.afficherSucces("Commande créée avec succès.");
                    }
                    catch (Exception ex)
                    {
                        GestionInterface.afficherErreur(ex);
                    }
                }
            }
        }

        /// <summary>Clic sur le bouton « supprimer commande ».</summary>
        private void btnSupprimerCommande_Click(object sender, EventArgs e)
        {
            if (_idCommandeCourante < 0)
            {
                GestionInterface.afficherAttention("Sélectionnez une commande.");
                return;
            }
            if (!GestionInterface.confirmer("Supprimer cette commande et toutes ses lignes ?"))
                return;
            try
            {
                GestionCommandes.supprimer(_idCommandeCourante);
                ChargerCommandes();
                GestionInterface.afficherSucces("Commande supprimée.");
            }
            catch (Exception ex)
            {
                GestionInterface.afficherErreur(ex);
            }
        }

        // Ajouter un produit à la commande courante
        /// <summary>Clic sur le bouton « ajouter produit ».</summary>
        private void btnAjouterProduit_Click(object sender, EventArgs e)
        {
            if (_idCommandeCourante < 0)
            {
                GestionInterface.afficherAttention("Sélectionnez d'abord une commande.");
                return;
            }

            using (var frm = new FrmAjoutLigneCommande())
            {
                frm.ShowDialog();
                if (frm.IdProduitChoisi > 0 && frm.QuantiteChoisie > 0)
                {
                    try
                    {
                        GestionCommandes.ajouterLigne(_idCommandeCourante,
                            frm.IdProduitChoisi, frm.QuantiteChoisie);
                        ChargerLignes();
                    }
                    catch (Exception ex)
                    {
                        GestionInterface.afficherErreur(ex);
                    }
                }
            }
        }

        /// <summary>Clic sur le bouton « supprimer ligne ».</summary>
        private void btnSupprimerLigne_Click(object sender, EventArgs e)
        {
            if (dgvLignes.CurrentRow == null) return;
            if (!GestionInterface.confirmer("Retirer ce produit de la commande ?"))
                return;
            try
            {
                int idProduit = Convert.ToInt32(dgvLignes.CurrentRow.Cells["idProduit"].Value);
                GestionCommandes.supprimerLigne(_idCommandeCourante, idProduit);
                ChargerLignes();
            }
            catch (Exception ex)
            {
                GestionInterface.afficherErreur(ex);
            }
        }

        #endregion
    }
}
