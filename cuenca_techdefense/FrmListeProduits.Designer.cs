namespace cuenca_techdefense
{
    partial class FrmListeProduits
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
            this.dgvListeProduits = new GrilleTD();
            this.lblProduits = new System.Windows.Forms.Label();
            this.cbProduits = new System.Windows.Forms.ComboBox();
            this.lblNom = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.lblPrix = new System.Windows.Forms.Label();
            this.txtPrix = new System.Windows.Forms.TextBox();
            this.btnAjouter = new BoutonTD();
            this.btnModifier = new BoutonTD();
            this.btnSupprimer = new BoutonTD();
            this.btnHistoriquePrix = new BoutonTD();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeProduits)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvListeProduits
            // 
            this.dgvListeProduits.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvListeProduits.ReadOnly = true;
            this.dgvListeProduits.Location = new System.Drawing.Point(14, 60);
            this.dgvListeProduits.Name = "dgvListeProduits";
            this.dgvListeProduits.Size = new System.Drawing.Size(1120, 438);
            this.dgvListeProduits.TabIndex = 0;
            // 
            // lblProduits
            // 
            this.lblProduits.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblProduits.AutoSize = true;
            this.lblProduits.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblProduits.Location = new System.Drawing.Point(14, 521);
            this.lblProduits.Name = "lblProduits";
            this.lblProduits.Size = new System.Drawing.Size(61, 23);
            this.lblProduits.TabIndex = 1;
            this.lblProduits.Text = "Produit :";
            // 
            // cbProduits
            // 
            this.cbProduits.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.cbProduits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cbProduits.FormattingEnabled = true;
            this.cbProduits.Location = new System.Drawing.Point(111, 517);
            this.cbProduits.Name = "cbProduits";
            this.cbProduits.Size = new System.Drawing.Size(256, 23);
            this.cbProduits.TabIndex = 1;
            this.cbProduits.SelectedIndexChanged += new System.EventHandler(this.cbProduits_SelectedIndexChanged);
            // 
            // lblNom
            // 
            this.lblNom.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblNom.AutoSize = true;
            this.lblNom.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNom.Location = new System.Drawing.Point(397, 521);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(44, 23);
            this.lblNom.TabIndex = 2;
            this.lblNom.Text = "Nom :";
            // 
            // txtNom
            // 
            this.txtNom.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.txtNom.Location = new System.Drawing.Point(467, 517);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(186, 23);
            this.txtNom.TabIndex = 2;
            // 
            // lblPrix
            // 
            this.lblPrix.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblPrix.AutoSize = true;
            this.lblPrix.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPrix.Location = new System.Drawing.Point(672, 521);
            this.lblPrix.Name = "lblPrix";
            this.lblPrix.Size = new System.Drawing.Size(38, 23);
            this.lblPrix.TabIndex = 3;
            this.lblPrix.Text = "Prix :";
            // 
            // txtPrix
            // 
            this.txtPrix.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.txtPrix.Location = new System.Drawing.Point(733, 517);
            this.txtPrix.Name = "txtPrix";
            this.txtPrix.Size = new System.Drawing.Size(139, 23);
            this.txtPrix.TabIndex = 3;
            // 
            // btnAjouter
            // 
            this.btnAjouter.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnAjouter.Location = new System.Drawing.Point(14, 565);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(163, 44);
            this.btnAjouter.TabIndex = 4;
            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnModifier.Location = new System.Drawing.Point(196, 565);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(163, 44);
            this.btnModifier.TabIndex = 5;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnSupprimer.Location = new System.Drawing.Point(378, 565);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(163, 44);
            this.btnSupprimer.TabIndex = 6;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // btnHistoriquePrix
            // 
            this.btnHistoriquePrix.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnHistoriquePrix.Location = new System.Drawing.Point(560, 565);
            this.btnHistoriquePrix.Name = "btnHistoriquePrix";
            this.btnHistoriquePrix.Size = new System.Drawing.Size(222, 44);
            this.btnHistoriquePrix.TabIndex = 7;
            this.btnHistoriquePrix.Text = "Historique des prix";
            this.btnHistoriquePrix.Click += new System.EventHandler(this.btnHistoriquePrix_Click);
            // 
            // FrmListeProduits
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1148, 628);
            this.Controls.Add(this.dgvListeProduits);
            this.Controls.Add(this.lblProduits);
            this.Controls.Add(this.cbProduits);
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.txtNom);
            this.Controls.Add(this.lblPrix);
            this.Controls.Add(this.txtPrix);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.btnHistoriquePrix);
            this.Name = "FrmListeProduits";
            this.Text = "Liste des produits";
            this.Load += new System.EventHandler(this.FrmListeProduits_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeProduits)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private GrilleTD                      dgvListeProduits;
        private System.Windows.Forms.Label    lblProduits;
        private System.Windows.Forms.ComboBox cbProduits;
        private System.Windows.Forms.Label    lblNom;
        private System.Windows.Forms.TextBox  txtNom;
        private System.Windows.Forms.Label    lblPrix;
        private System.Windows.Forms.TextBox  txtPrix;
        private BoutonTD                      btnAjouter;
        private BoutonTD                      btnModifier;
        private BoutonTD                      btnSupprimer;
        private BoutonTD                      btnHistoriquePrix;
    }
}
