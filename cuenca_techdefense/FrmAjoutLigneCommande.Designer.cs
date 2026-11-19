namespace cuenca_techdefense
{
    partial class FrmAjoutLigneCommande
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
            this.lblProduit = new System.Windows.Forms.Label();
            this.cbProduits = new System.Windows.Forms.ComboBox();
            this.lblQte = new System.Windows.Forms.Label();
            this.nudQuantite = new System.Windows.Forms.NumericUpDown();
            this.btnValider = new BoutonTD();
            this.btnAnnuler = new BoutonTD();
            this.SuspendLayout();
            // 
            // lblProduit
            // 
            this.lblProduit.Location = new System.Drawing.Point(12, 101);
            this.lblProduit.Name = "lblProduit";
            this.lblProduit.Size = new System.Drawing.Size(80, 23);
            this.lblProduit.TabIndex = 1;
            this.lblProduit.Text = "Produit :";
            this.lblProduit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbProduits
            // 
            this.cbProduits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbProduits.FormattingEnabled = true;
            this.cbProduits.Location = new System.Drawing.Point(100, 101);
            this.cbProduits.Name = "cbProduits";
            this.cbProduits.Size = new System.Drawing.Size(270, 23);
            this.cbProduits.TabIndex = 0;
            // 
            // lblQte
            // 
            this.lblQte.Location = new System.Drawing.Point(12, 136);
            this.lblQte.Name = "lblQte";
            this.lblQte.Size = new System.Drawing.Size(80, 23);
            this.lblQte.TabIndex = 2;
            this.lblQte.Text = "Quantité :";
            this.lblQte.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudQuantite
            // 
            this.nudQuantite.Maximum = new decimal(new int[] { 100, 0, 0, 0});
            this.nudQuantite.Location = new System.Drawing.Point(100, 136);
            this.nudQuantite.Name = "nudQuantite";
            this.nudQuantite.Size = new System.Drawing.Size(80, 23);
            this.nudQuantite.TabIndex = 1;
            this.nudQuantite.Text = "0";
            // 
            // btnValider
            // 
            this.btnValider.Location = new System.Drawing.Point(100, 181);
            this.btnValider.Name = "btnValider";
            this.btnValider.Size = new System.Drawing.Size(120, 30);
            this.btnValider.TabIndex = 2;
            this.btnValider.Text = "Ajouter";
            this.btnValider.Click += new System.EventHandler(this.btnValider_Click);
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Location = new System.Drawing.Point(234, 181);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(120, 30);
            this.btnAnnuler.TabIndex = 3;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // FrmAjoutLigneCommande
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(390, 231);
            this.Controls.Add(this.lblProduit);
            this.Controls.Add(this.cbProduits);
            this.Controls.Add(this.lblQte);
            this.Controls.Add(this.nudQuantite);
            this.Controls.Add(this.btnValider);
            this.Controls.Add(this.btnAnnuler);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmAjoutLigneCommande";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ajouter produit";
            this.Load += new System.EventHandler(this.FrmAjoutLigneCommande_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label         lblProduit;
        private System.Windows.Forms.ComboBox      cbProduits;
        private System.Windows.Forms.Label         lblQte;
        private System.Windows.Forms.NumericUpDown nudQuantite;
        private BoutonTD                           btnValider;
        private BoutonTD                           btnAnnuler;
    }
}
