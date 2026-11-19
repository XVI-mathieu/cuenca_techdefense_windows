namespace cuenca_techdefense
{
    partial class FrmGestionCommandes
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            this.lblCommandes = new System.Windows.Forms.Label();
            this.dgvCommandes = new GrilleTD();
            this.btnNouvelleCommande = new BoutonTD();
            this.btnSupprimerCommande = new BoutonTD();
            this.lblLignes = new System.Windows.Forms.Label();
            this.dgvLignes = new GrilleTD();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnAjouterProduit = new BoutonTD();
            this.btnSupprimerLigne = new BoutonTD();
            this.btnRecapPdf = new BoutonTD();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCommandes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLignes)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCommandes
            // 
            this.lblCommandes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCommandes.Location = new System.Drawing.Point(12, 96);
            this.lblCommandes.Name = "lblCommandes";
            this.lblCommandes.Size = new System.Drawing.Size(200, 20);
            this.lblCommandes.TabIndex = 1;
            this.lblCommandes.Text = "Liste des commandes";
            // 
            // dgvCommandes
            // 
            this.dgvCommandes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.dgvCommandes.ReadOnly = true;
            this.dgvCommandes.MultiSelect = false;
            this.dgvCommandes.Location = new System.Drawing.Point(12, 121);
            this.dgvCommandes.Name = "dgvCommandes";
            this.dgvCommandes.Size = new System.Drawing.Size(479, 250);
            this.dgvCommandes.TabIndex = 1;
            this.dgvCommandes.SelectionChanged += new System.EventHandler(this.dgvCommandes_SelectionChanged);
            // 
            // btnNouvelleCommande
            // 
            this.btnNouvelleCommande.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnNouvelleCommande.Location = new System.Drawing.Point(12, 381);
            this.btnNouvelleCommande.Name = "btnNouvelleCommande";
            this.btnNouvelleCommande.Size = new System.Drawing.Size(160, 30);
            this.btnNouvelleCommande.TabIndex = 2;
            this.btnNouvelleCommande.Text = "Nouvelle commande";
            this.btnNouvelleCommande.Click += new System.EventHandler(this.btnNouvelleCommande_Click);
            // 
            // btnSupprimerCommande
            // 
            this.btnSupprimerCommande.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnSupprimerCommande.Location = new System.Drawing.Point(186, 381);
            this.btnSupprimerCommande.Name = "btnSupprimerCommande";
            this.btnSupprimerCommande.Size = new System.Drawing.Size(160, 30);
            this.btnSupprimerCommande.TabIndex = 3;
            this.btnSupprimerCommande.Text = "Supprimer commande";
            this.btnSupprimerCommande.Click += new System.EventHandler(this.btnSupprimerCommande_Click);
            // 
            // lblLignes
            // 
            this.lblLignes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLignes.Location = new System.Drawing.Point(510, 96);
            this.lblLignes.Name = "lblLignes";
            this.lblLignes.Size = new System.Drawing.Size(300, 20);
            this.lblLignes.TabIndex = 4;
            this.lblLignes.Text = "Lignes de la commande sélectionnée";
            // 
            // dgvLignes
            // 
            this.dgvLignes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvLignes.ReadOnly = true;
            this.dgvLignes.MultiSelect = false;
            this.dgvLignes.Location = new System.Drawing.Point(510, 121);
            this.dgvLignes.Name = "dgvLignes";
            this.dgvLignes.Size = new System.Drawing.Size(470, 250);
            this.dgvLignes.TabIndex = 4;
            this.dgvLignes.SelectionChanged += new System.EventHandler(this.dgvLignes_SelectionChanged);
            // 
            // lblTotal
            // 
            this.lblTotal.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(510, 381);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(200, 30);
            this.lblTotal.TabIndex = 5;
            this.lblTotal.Text = "Total : 0,00 €";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnAjouterProduit
            // 
            this.btnAjouterProduit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnAjouterProduit.Location = new System.Drawing.Point(720, 381);
            this.btnAjouterProduit.Name = "btnAjouterProduit";
            this.btnAjouterProduit.Size = new System.Drawing.Size(130, 30);
            this.btnAjouterProduit.TabIndex = 5;
            this.btnAjouterProduit.Text = "Ajouter produit";
            this.btnAjouterProduit.Click += new System.EventHandler(this.btnAjouterProduit_Click);
            // 
            // btnSupprimerLigne
            // 
            this.btnSupprimerLigne.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnSupprimerLigne.Location = new System.Drawing.Point(860, 381);
            this.btnSupprimerLigne.Name = "btnSupprimerLigne";
            this.btnSupprimerLigne.Size = new System.Drawing.Size(120, 30);
            this.btnSupprimerLigne.TabIndex = 6;
            this.btnSupprimerLigne.Text = "Retirer produit";
            this.btnSupprimerLigne.Click += new System.EventHandler(this.btnSupprimerLigne_Click);
            // 
            // btnRecapPdf
            // 
            this.btnRecapPdf.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnRecapPdf.Location = new System.Drawing.Point(358, 381);
            this.btnRecapPdf.Name = "btnRecapPdf";
            this.btnRecapPdf.Size = new System.Drawing.Size(140, 30);
            this.btnRecapPdf.TabIndex = 7;
            this.btnRecapPdf.Text = "Récapitulatif PDF";
            this.btnRecapPdf.Click += new System.EventHandler(this.btnRecapPdf_Click);
            // 
            // FrmGestionCommandes
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1004, 431);
            this.Controls.Add(this.lblCommandes);
            this.Controls.Add(this.dgvCommandes);
            this.Controls.Add(this.btnNouvelleCommande);
            this.Controls.Add(this.btnSupprimerCommande);
            this.Controls.Add(this.lblLignes);
            this.Controls.Add(this.dgvLignes);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnAjouterProduit);
            this.Controls.Add(this.btnSupprimerLigne);
            this.Controls.Add(this.btnRecapPdf);
            this.Name = "FrmGestionCommandes";
            this.Text = "Gestion des Commandes";
            this.Load += new System.EventHandler(this.FrmGestionCommandes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCommandes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLignes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblCommandes;
        private GrilleTD                   dgvCommandes;
        private BoutonTD                   btnNouvelleCommande;
        private BoutonTD                   btnSupprimerCommande;
        private System.Windows.Forms.Label lblLignes;
        private GrilleTD                   dgvLignes;
        private System.Windows.Forms.Label lblTotal;
        private BoutonTD                   btnAjouterProduit;
        private BoutonTD                   btnSupprimerLigne;
        private BoutonTD                   btnRecapPdf;
    }
}
