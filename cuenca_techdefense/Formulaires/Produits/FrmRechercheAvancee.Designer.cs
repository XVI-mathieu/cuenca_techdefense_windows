namespace cuenca_techdefense
{
    partial class FrmRechercheAvancee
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
            this.components = new System.ComponentModel.Container();
            this.rbClients = new System.Windows.Forms.RadioButton();
            this.rbProduits = new System.Windows.Forms.RadioButton();
            this.rbCommandes = new System.Windows.Forms.RadioButton();
            this.lblRecherche = new System.Windows.Forms.Label();
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.btnRechercher = new BoutonTD();
            this.btnEffacer = new BoutonTD();
            this.lblNbResultats = new System.Windows.Forms.Label();
            this.dgvResultats = new GrilleTD();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultats)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // rbClients
            // 
            this.rbClients.UseVisualStyleBackColor = true;
            this.rbClients.Location = new System.Drawing.Point(12, 101);
            this.rbClients.Name = "rbClients";
            this.rbClients.Size = new System.Drawing.Size(100, 23);
            this.rbClients.TabIndex = 0;
            this.rbClients.Text = "Clients";
            // 
            // rbProduits
            // 
            this.rbProduits.UseVisualStyleBackColor = true;
            this.rbProduits.Location = new System.Drawing.Point(120, 101);
            this.rbProduits.Name = "rbProduits";
            this.rbProduits.Size = new System.Drawing.Size(100, 23);
            this.rbProduits.TabIndex = 1;
            this.rbProduits.Text = "Produits";
            //
            // rbCommandes
            //
            this.rbCommandes.UseVisualStyleBackColor = true;
            this.rbCommandes.Location = new System.Drawing.Point(228, 101);
            this.rbCommandes.Name = "rbCommandes";
            this.rbCommandes.Size = new System.Drawing.Size(120, 23);
            this.rbCommandes.TabIndex = 6;
            this.rbCommandes.Text = "Commandes";
            //
            // lblRecherche
            // 
            this.lblRecherche.Location = new System.Drawing.Point(12, 141);
            this.lblRecherche.Name = "lblRecherche";
            this.lblRecherche.Size = new System.Drawing.Size(120, 23);
            this.lblRecherche.TabIndex = 2;
            this.lblRecherche.Text = "Rechercher :";
            this.lblRecherche.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtRecherche
            // 
            this.txtRecherche.Location = new System.Drawing.Point(140, 141);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(380, 23);
            this.txtRecherche.TabIndex = 2;
            this.txtRecherche.TextChanged += new System.EventHandler(this.txtRecherche_TextChanged);
            this.txtRecherche.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRecherche_KeyDown);
            // 
            // btnRechercher
            // 
            this.btnRechercher.Location = new System.Drawing.Point(536, 139);
            this.btnRechercher.Name = "btnRechercher";
            this.btnRechercher.Size = new System.Drawing.Size(120, 27);
            this.btnRechercher.TabIndex = 3;
            this.btnRechercher.Text = "Rechercher";
            this.btnRechercher.Click += new System.EventHandler(this.btnRechercher_Click);
            // 
            // btnEffacer
            // 
            this.btnEffacer.Location = new System.Drawing.Point(665, 139);
            this.btnEffacer.Name = "btnEffacer";
            this.btnEffacer.Size = new System.Drawing.Size(100, 27);
            this.btnEffacer.TabIndex = 4;
            this.btnEffacer.Text = "Effacer";
            this.btnEffacer.Click += new System.EventHandler(this.btnEffacer_Click);
            // 
            // lblNbResultats
            // 
            this.lblNbResultats.Location = new System.Drawing.Point(12, 176);
            this.lblNbResultats.Name = "lblNbResultats";
            this.lblNbResultats.Size = new System.Drawing.Size(300, 20);
            this.lblNbResultats.TabIndex = 5;
            // 
            // dgvResultats
            // 
            this.dgvResultats.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvResultats.ReadOnly = true;
            this.dgvResultats.Location = new System.Drawing.Point(12, 201);
            this.dgvResultats.Name = "dgvResultats";
            this.dgvResultats.Size = new System.Drawing.Size(780, 340);
            this.dgvResultats.TabIndex = 5;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // FrmRechercheAvancee
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(808, 561);
            this.Controls.Add(this.rbClients);
            this.Controls.Add(this.rbProduits);
            this.Controls.Add(this.rbCommandes);
            this.Controls.Add(this.lblRecherche);
            this.Controls.Add(this.txtRecherche);
            this.Controls.Add(this.btnRechercher);
            this.Controls.Add(this.btnEffacer);
            this.Controls.Add(this.lblNbResultats);
            this.Controls.Add(this.dgvResultats);
            this.Name = "FrmRechercheAvancee";
            this.Text = "Recherche avancée";
            this.Load += new System.EventHandler(this.FrmRechercheAvancee_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultats)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.RadioButton rbClients;
        private System.Windows.Forms.RadioButton rbProduits;
        private System.Windows.Forms.RadioButton rbCommandes;
        private System.Windows.Forms.Label       lblRecherche;
        private System.Windows.Forms.TextBox     txtRecherche;
        private BoutonTD                         btnRechercher;
        private BoutonTD                         btnEffacer;
        private System.Windows.Forms.Label       lblNbResultats;
        private GrilleTD                         dgvResultats;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
