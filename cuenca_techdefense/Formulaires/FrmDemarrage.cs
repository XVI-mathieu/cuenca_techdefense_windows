using System;
using System.Windows.Forms;

namespace cuenca_techdefense
{
    /// <summary>Fenêtre principale (MDI) : menus affichés selon les droits de l'utilisateur connecté.</summary>
    public partial class FrmDemarrage : Form
    {
        #region Initialisation

        /// <summary>Construit la fenêtre principale et applique le thème TechDefense.</summary>
        public FrmDemarrage()
        {
            InitializeComponent();
            if (ThemeTechDefense.Icone != null) this.Icon = ThemeTechDefense.Icone;
            quitterToolStripMenuItem.Click += quitterToolStripMenuItem_Click;

            // Le message d'accueil n'est visible que lorsqu'aucune fenêtre n'est ouverte
            this.MdiChildActivate += (s, e) => lblDemarrage.Visible = this.ActiveMdiChild == null;
        }

        /// <summary>Au démarrage, seuls « Fichier » et « Connexion » sont visibles : les autres menus attendent la connexion.</summary>
        private void FrmDemarrage_Load_1(object sender, EventArgs e)
        {
            // La connexion à la base est testée dans Program.Main avant l'ouverture de cette fenêtre
            AfficherMenus(false);
        }

        #endregion

        #region Droits et menus

        /// <summary>
        /// Affiche les menus autorisés pour le rôle de l'utilisateur connecté (voir Session) :
        /// lecteur = consultation, gestionnaire = + modifications, admin = + gestion des utilisateurs.
        /// </summary>
        public void EstConnecter()
        {
            AfficherMenus(true);

            string compte = "";
            try { compte = GestionBD.MySQL.GestionBoutique.getCompteMySql(); } catch (Exception) { }
            this.Text = "TechDefense — Back Office — " + Session.Login + " (" + Session.Role + ")" +
                        (compte != "" ? "   [MySQL : " + compte + "]" : "");
        }

        /// <summary>Montre ou cache les menus de travail ; le menu Admin n'apparaît que pour un administrateur.</summary>
        /// <param name="connecte">true après une connexion réussie</param>
        private void AfficherMenus(bool connecte)
        {
            connexionToolStripMenuItem.Visible        = !connecte;
            deconnexionToolStripMenuItem.Visible      = connecte;
            produitsToolStripMenuItem.Visible         = connecte;
            categorieToolStripMenuItem.Visible        = connecte;
            rechercheAvanceeToolStripMenuItem.Visible = connecte;
            commandeToolStripMenuItem.Visible         = connecte;
            adminToolStripMenuItem.Visible            = connecte && Session.PeutAdministrer;
        }

        #endregion

        #region Ouverture des fenêtres

        /// <summary>
        /// Ouvre une « page » : la fenêtre remplit toute la zone de travail et remplace la page précédente
        /// (le bouton « Fermer » du bandeau la referme).
        /// </summary>
        /// <typeparam name="T">Formulaire à ouvrir</typeparam>
        private void OuvrirPage<T>() where T : Form, new()
        {
            foreach (Form enfant in this.MdiChildren)
                enfant.Close();

            T page = new T();
            page.MdiParent = this;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;
            page.Show();
            lblDemarrage.Visible = false;
        }

        /// <summary>Ouvre une petite fenêtre flottante (connexion, inscription).</summary>
        /// <typeparam name="T">Formulaire à ouvrir</typeparam>
        private void OuvrirFenetre<T>() where T : Form, new()
        {
            T fenetre = new T();
            fenetre.MdiParent = this;
            fenetre.Show();
            lblDemarrage.Visible = false;
        }

        #endregion

        #region Événements des menus

        private void connexionToolStripMenuItem_Click(object sender, EventArgs e)   { OuvrirFenetre<FrmConnexion>(); }
        private void inscriptionToolStripMenuItem_Click(object sender, EventArgs e) { OuvrirFenetre<FrmInscription>(); }

        /// <summary>Ferme toutes les fenêtres, oublie l'utilisateur et revient au compte MySQL par défaut.</summary>
        private void deconnexionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form enfant in this.MdiChildren)
                enfant.Close();

            Session.Fermer();
            GestionBD.MySQL.GestionBoutique.seReconnecterParDefaut();
            this.Text = "TechDefense — Back Office";
            AfficherMenus(false);
        }

        private void quitterToolStripMenuItem_Click(object sender, EventArgs e) { Application.Exit(); }

        // Plusieurs entrées de menu ouvrent la même page : les gestionnaires restent distincts (liés par le Designer)
        private void produitsToolStripMenuItem_Click(object sender, EventArgs e)              { OuvrirPage<FrmListeProduits>(); }
        private void listeDesProduitsToolStripMenuItem_Click(object sender, EventArgs e)      { OuvrirPage<FrmListeProduits>(); }
        private void clientsToolStripMenuItem_Click(object sender, EventArgs e)               { OuvrirPage<FrmListeClients>(); }
        private void listeDesClientsToolStripMenuItem_Click(object sender, EventArgs e)       { OuvrirPage<FrmListeClients>(); }
        private void categorieToolStripMenuItem_Click(object sender, EventArgs e)             { OuvrirPage<FrmListeCategorie>(); }
        private void fournisseursToolStripMenuItem_Click(object sender, EventArgs e)          { OuvrirPage<FrmListeFournisseurs>(); }
        private void rechercheAvanceeToolStripMenuItem_Click(object sender, EventArgs e)      { OuvrirPage<FrmRechercheAvancee>(); }
        private void commandeToolStripMenuItem_Click(object sender, EventArgs e)              { OuvrirPage<FrmGestionCommandes>(); }
        private void commandesToolStripMenuItem1_Click(object sender, EventArgs e)            { OuvrirPage<FrmGestionCommandes>(); }
        private void utilisateursToolStripMenuItem_Click(object sender, EventArgs e)          { OuvrirPage<FrmListeUtilisateurs>(); }

        #endregion
    }
}