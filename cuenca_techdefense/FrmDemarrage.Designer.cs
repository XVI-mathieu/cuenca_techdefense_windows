namespace cuenca_techdefense
{
    partial class FrmDemarrage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDemarrage));
            this.menuStrip1 = new MenuTD();
            this.fichierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inscriptionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.connexionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deconnexionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quitterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.categorieToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.produitsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.commandeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rechercheAvanceeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adminToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fournisseursToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.utilisateursToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listeDesProduitsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listeDesClientsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblDemarrage = new System.Windows.Forms.Label();
            this.bandeau = new System.Windows.Forms.Panel();
            this.pnlRouge = new System.Windows.Forms.Panel();
            this.lblTitreApp = new System.Windows.Forms.Label();
            this.lblSousTitre = new System.Windows.Forms.Label();
            this.pnlTricolore = new PanelTricolore();
            this.clientsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.bandeau.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fichierToolStripMenuItem,
            this.categorieToolStripMenuItem,
            this.produitsToolStripMenuItem,
            this.commandeToolStripMenuItem,
            this.rechercheAvanceeToolStripMenuItem,
            this.adminToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1200, 29);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fichierToolStripMenuItem
            // 
            this.fichierToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.inscriptionToolStripMenuItem,
            this.connexionToolStripMenuItem,
            this.deconnexionToolStripMenuItem,
            this.quitterToolStripMenuItem});
            this.fichierToolStripMenuItem.Name = "fichierToolStripMenuItem";
            this.fichierToolStripMenuItem.Size = new System.Drawing.Size(60, 21);
            this.fichierToolStripMenuItem.Text = "Fichier";
            // 
            // inscriptionToolStripMenuItem
            // 
            this.inscriptionToolStripMenuItem.Name = "inscriptionToolStripMenuItem";
            this.inscriptionToolStripMenuItem.Size = new System.Drawing.Size(144, 22);
            this.inscriptionToolStripMenuItem.Text = "Inscription";
            this.inscriptionToolStripMenuItem.Click += new System.EventHandler(this.inscriptionToolStripMenuItem_Click);
            // 
            // connexionToolStripMenuItem
            // 
            this.connexionToolStripMenuItem.Name = "connexionToolStripMenuItem";
            this.connexionToolStripMenuItem.Size = new System.Drawing.Size(144, 22);
            this.connexionToolStripMenuItem.Text = "Connexion";
            this.connexionToolStripMenuItem.Click += new System.EventHandler(this.connexionToolStripMenuItem_Click);
            // 
            // deconnexionToolStripMenuItem
            // 
            this.deconnexionToolStripMenuItem.Name = "deconnexionToolStripMenuItem";
            this.deconnexionToolStripMenuItem.Size = new System.Drawing.Size(144, 22);
            this.deconnexionToolStripMenuItem.Text = "Deconnexion";
            this.deconnexionToolStripMenuItem.Click += new System.EventHandler(this.deconnexionToolStripMenuItem_Click);
            // 
            // quitterToolStripMenuItem
            // 
            this.quitterToolStripMenuItem.Name = "quitterToolStripMenuItem";
            this.quitterToolStripMenuItem.Size = new System.Drawing.Size(144, 22);
            this.quitterToolStripMenuItem.Text = "Quitter";
            // 
            // categorieToolStripMenuItem
            // 
            this.categorieToolStripMenuItem.Name = "categorieToolStripMenuItem";
            this.categorieToolStripMenuItem.Size = new System.Drawing.Size(60, 21);
            this.categorieToolStripMenuItem.Text = "Categorie";
            this.categorieToolStripMenuItem.Click += new System.EventHandler(this.categorieToolStripMenuItem_Click);
            // 
            // produitsToolStripMenuItem
            // 
            this.produitsToolStripMenuItem.Name = "produitsToolStripMenuItem";
            this.produitsToolStripMenuItem.Size = new System.Drawing.Size(60, 21);
            this.produitsToolStripMenuItem.Text = "Produits";
            this.produitsToolStripMenuItem.Click += new System.EventHandler(this.produitsToolStripMenuItem_Click);
            // 
            // commandeToolStripMenuItem
            // 
            this.commandeToolStripMenuItem.Name = "commandeToolStripMenuItem";
            this.commandeToolStripMenuItem.Size = new System.Drawing.Size(60, 21);
            this.commandeToolStripMenuItem.Text = "Commande";
            this.commandeToolStripMenuItem.Click += new System.EventHandler(this.commandeToolStripMenuItem_Click);
            // 
            // rechercheAvanceeToolStripMenuItem
            // 
            this.rechercheAvanceeToolStripMenuItem.Name = "rechercheAvanceeToolStripMenuItem";
            this.rechercheAvanceeToolStripMenuItem.Size = new System.Drawing.Size(60, 21);
            this.rechercheAvanceeToolStripMenuItem.Text = "Recherche";
            this.rechercheAvanceeToolStripMenuItem.Visible = false;
            this.rechercheAvanceeToolStripMenuItem.Click += new System.EventHandler(this.rechercheAvanceeToolStripMenuItem_Click);
            // 
            // adminToolStripMenuItem
            // 
            this.adminToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.clientsToolStripMenuItem,
            this.fournisseursToolStripMenuItem,
            this.utilisateursToolStripMenuItem});
            this.adminToolStripMenuItem.Name = "adminToolStripMenuItem";
            this.adminToolStripMenuItem.Size = new System.Drawing.Size(60, 21);
            this.adminToolStripMenuItem.Text = "Admin";
            // 
            // fournisseursToolStripMenuItem
            // 
            this.fournisseursToolStripMenuItem.Name = "fournisseursToolStripMenuItem";
            this.fournisseursToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.fournisseursToolStripMenuItem.Text = "Fournisseurs";
            this.fournisseursToolStripMenuItem.Click += new System.EventHandler(this.fournisseursToolStripMenuItem_Click);
            // 
            // utilisateursToolStripMenuItem
            // 
            this.utilisateursToolStripMenuItem.Name = "utilisateursToolStripMenuItem";
            this.utilisateursToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.utilisateursToolStripMenuItem.Text = "Utilisateurs";
            this.utilisateursToolStripMenuItem.Click += new System.EventHandler(this.utilisateursToolStripMenuItem_Click);
            // 
            // listeDesProduitsToolStripMenuItem
            // 
            this.listeDesProduitsToolStripMenuItem.Name = "listeDesProduitsToolStripMenuItem";
            this.listeDesProduitsToolStripMenuItem.Size = new System.Drawing.Size(194, 22);
            this.listeDesProduitsToolStripMenuItem.Text = "Liste des Produits";
            this.listeDesProduitsToolStripMenuItem.Click += new System.EventHandler(this.listeDesProduitsToolStripMenuItem_Click);
            // 
            // listeDesClientsToolStripMenuItem
            // 
            this.listeDesClientsToolStripMenuItem.Name = "listeDesClientsToolStripMenuItem";
            this.listeDesClientsToolStripMenuItem.Size = new System.Drawing.Size(194, 22);
            this.listeDesClientsToolStripMenuItem.Text = "Liste des Clients";
            this.listeDesClientsToolStripMenuItem.Click += new System.EventHandler(this.listeDesClientsToolStripMenuItem_Click);
            //
            // lblDemarrage
            //
            this.lblDemarrage.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblDemarrage.AutoSize = true;
            this.lblDemarrage.BackColor = System.Drawing.Color.FromArgb(0, 35, 149);
            this.lblDemarrage.Font = new System.Drawing.Font("Georgia", 24F, System.Drawing.FontStyle.Bold);
            this.lblDemarrage.ForeColor = System.Drawing.Color.White;
            this.lblDemarrage.Location = new System.Drawing.Point(335, 330);
            this.lblDemarrage.Name = "lblDemarrage";
            this.lblDemarrage.Padding = new System.Windows.Forms.Padding(24, 10, 24, 10);
            this.lblDemarrage.Size = new System.Drawing.Size(530, 66);
            this.lblDemarrage.TabIndex = 2;
            this.lblDemarrage.Text = "Bienvenue sur TechDefense";
            //
            // bandeau
            //
            this.bandeau.BackColor = System.Drawing.Color.FromArgb(0, 35, 149);
            this.bandeau.Controls.Add(this.lblTitreApp);
            this.bandeau.Controls.Add(this.lblSousTitre);
            this.bandeau.Controls.Add(this.pnlRouge);
            this.bandeau.Controls.Add(this.pnlTricolore);
            this.bandeau.Dock = System.Windows.Forms.DockStyle.Top;
            this.bandeau.Location = new System.Drawing.Point(0, 0);
            this.bandeau.Name = "bandeau";
            this.bandeau.Size = new System.Drawing.Size(1200, 70);
            this.bandeau.TabIndex = 3;
            //
            // pnlRouge
            //
            this.pnlRouge.BackColor = System.Drawing.Color.FromArgb(237, 41, 57);
            this.pnlRouge.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlRouge.Location = new System.Drawing.Point(0, 0);
            this.pnlRouge.Name = "pnlRouge";
            this.pnlRouge.Size = new System.Drawing.Size(8, 65);
            this.pnlRouge.TabIndex = 0;
            //
            // lblTitreApp
            //
            this.lblTitreApp.AutoSize = true;
            this.lblTitreApp.BackColor = System.Drawing.Color.Transparent;
            this.lblTitreApp.Font = new System.Drawing.Font("Georgia", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitreApp.ForeColor = System.Drawing.Color.White;
            this.lblTitreApp.Location = new System.Drawing.Point(24, 8);
            this.lblTitreApp.Name = "lblTitreApp";
            this.lblTitreApp.Size = new System.Drawing.Size(200, 27);
            this.lblTitreApp.TabIndex = 1;
            this.lblTitreApp.Text = "TECHDEFENSE";
            //
            // lblSousTitre
            //
            this.lblSousTitre.AutoSize = true;
            this.lblSousTitre.BackColor = System.Drawing.Color.Transparent;
            this.lblSousTitre.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSousTitre.ForeColor = System.Drawing.Color.FromArgb(190, 200, 235);
            this.lblSousTitre.Location = new System.Drawing.Point(26, 44);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.Size = new System.Drawing.Size(220, 13);
            this.lblSousTitre.TabIndex = 2;
            this.lblSousTitre.Text = "GESTION DE LA BOUTIQUE — BACK OFFICE";
            //
            // pnlTricolore
            //
            this.pnlTricolore.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTricolore.Location = new System.Drawing.Point(0, 65);
            this.pnlTricolore.Name = "pnlTricolore";
            this.pnlTricolore.Size = new System.Drawing.Size(1200, 5);
            this.pnlTricolore.TabIndex = 3;
            // 
            // clientsToolStripMenuItem
            // 
            this.clientsToolStripMenuItem.Name = "clientsToolStripMenuItem";
            this.clientsToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.clientsToolStripMenuItem.Text = "Clients";
            this.clientsToolStripMenuItem.Click += new System.EventHandler(this.clientsToolStripMenuItem_Click);
            // 
            // FrmDemarrage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.lblDemarrage);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.bandeau);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FrmDemarrage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TechDefense — Back Office";
            this.Load += new System.EventHandler(this.FrmDemarrage_Load_1);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.bandeau.ResumeLayout(false);
            this.bandeau.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MenuTD menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fichierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem connexionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deconnexionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quitterToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem produitsToolStripMenuItem;
        private System.Windows.Forms.Label lblDemarrage;
        private System.Windows.Forms.ToolStripMenuItem adminToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fournisseursToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem utilisateursToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rechercheAvanceeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listeDesProduitsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem categorieToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listeDesClientsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inscriptionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem commandeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clientsToolStripMenuItem;
        private System.Windows.Forms.Panel bandeau;
        private System.Windows.Forms.Panel pnlRouge;
        private System.Windows.Forms.Label lblTitreApp;
        private System.Windows.Forms.Label lblSousTitre;
        private PanelTricolore pnlTricolore;
    }
}